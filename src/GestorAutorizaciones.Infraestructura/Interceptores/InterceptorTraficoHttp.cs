using System.Diagnostics;
using System.Security.Claims;
using System.Text;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Dominio.Entidades.Auditoria;
using GestorAutorizaciones.Infraestructura.Filtros;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GestorAutorizaciones.Infraestructura.Interceptores;

public sealed partial class InterceptorTraficoHttp(
    RequestDelegate siguiente,
    IColaAuditoria cola,
    IServicioCifrado cifrado,
    IOptions<OpcionesTraficoHttp> opciones,
    ILogger<InterceptorTraficoHttp> registrador)
{
    public const int LIMITE_BYTES = 32 * 1024;
    public const string SUFIJO_TRUNCADO = "…[truncado]";
    public const string MARCA_CIFRADO_NO_DISPONIBLE = "[cifrado-no-disponible]";
    private const string TIPO_JSON = "application/json";
    private const string VALOR_ENMASCARADO = "***";
    private const string PARAMETRO_DOCUMENTO_AFILIADO = "numeroDocumentoAfiliado";

    private static readonly string[] _rutasExcluidas = ["/salud", "/openapi", "/scalar", "/hubs"];

    public async Task InvokeAsync(HttpContext contexto)
    {
        if (!opciones.Value.Habilitado || EstaExcluida(contexto.Request.Path))
        {
            await siguiente(contexto);
            return;
        }

        var cronometro = Stopwatch.StartNew();
        var marcaTiempo = DateTime.UtcNow;
        var cuerpoSolicitud = await LeerSolicitudAsync(contexto.Request);
        var cuerpoOriginal = contexto.Features.Get<IHttpResponseBodyFeature>()!;
        using var captura = new CapturaCuerpoRespuesta(cuerpoOriginal.Stream, LIMITE_BYTES + 1);
        var envoltorio = new StreamResponseBodyFeature(captura, cuerpoOriginal);
        contexto.Features.Set<IHttpResponseBodyFeature>(envoltorio);

        try
        {
            await siguiente(contexto);
        }
        finally
        {
            await CompletarAsync(envoltorio);
            contexto.Features.Set(cuerpoOriginal);
            cronometro.Stop();
            Encolar(contexto, cuerpoSolicitud, captura, marcaTiempo, cronometro.ElapsedMilliseconds);
        }
    }

    private async Task CompletarAsync(StreamResponseBodyFeature envoltorio)
    {
        try
        {
            await envoltorio.CompleteAsync();
        }
        catch (Exception excepcion) when (excepcion is IOException or InvalidOperationException or OperationCanceledException)
        {
            RegistrarFallo(excepcion);
        }
    }

    public static string? EnmascararQueryString(QueryString consulta)
    {
        if (!consulta.HasValue || consulta.Value is null)
        {
            return null;
        }

        var pares = consulta.Value.TrimStart('?').Split('&');
        for (var i = 0; i < pares.Length; i++)
        {
            var separador = pares[i].IndexOf('=', StringComparison.Ordinal);
            if (separador < 0)
            {
                continue;
            }

            var nombre = Uri.UnescapeDataString(pares[i][..separador].Replace('+', ' '));
            if (string.Equals(nombre, PARAMETRO_DOCUMENTO_AFILIADO, StringComparison.OrdinalIgnoreCase))
            {
                pares[i] = $"{pares[i][..separador]}={VALOR_ENMASCARADO}";
            }
        }

        return "?" + string.Join('&', pares);
    }

    private static bool EstaExcluida(PathString ruta)
    {
        return _rutasExcluidas.Any(prefijo => ruta.StartsWithSegments(prefijo, StringComparison.OrdinalIgnoreCase));
    }

    private static bool EsJson(string? tipoContenido)
    {
        return tipoContenido is not null && tipoContenido.StartsWith(TIPO_JSON, StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<string?> LeerSolicitudAsync(HttpRequest solicitud)
    {
        if (!EsJson(solicitud.ContentType))
        {
            return null;
        }

        try
        {
            solicitud.EnableBuffering();
            var buffer = new byte[LIMITE_BYTES + 1];
            var leidos = 0;
            while (leidos < buffer.Length)
            {
                var n = await solicitud.Body.ReadAsync(buffer.AsMemory(leidos));
                if (n == 0)
                {
                    break;
                }

                leidos += n;
            }

            solicitud.Body.Position = 0;
            return Decodificar(buffer, leidos);
        }
        catch (Exception excepcion) when (excepcion is IOException or InvalidOperationException or BadHttpRequestException)
        {
            return null;
        }
    }

    private static string Decodificar(byte[] datos, int longitud)
    {
        if (longitud > LIMITE_BYTES)
        {
            return Encoding.UTF8.GetString(datos, 0, LIMITE_BYTES) + SUFIJO_TRUNCADO;
        }

        return Encoding.UTF8.GetString(datos, 0, longitud);
    }

    private void Encolar(HttpContext contexto, string? cuerpoSolicitud, CapturaCuerpoRespuesta captura, DateTime marcaTiempo, long duracionMs)
    {
        try
        {
            var cifrar = contexto.GetEndpoint()?.Metadata.GetMetadata<EncriptarSolicitudAttribute>() is not null;
            var usuario = contexto.User;
            var autenticado = usuario.Identity?.IsAuthenticated == true;
            var bytes = captura.Capturado();
            var cuerpoRespuesta = EsJson(contexto.Response.ContentType) && bytes.Length > 0
                ? Decodificar(bytes, bytes.Length)
                : null;
            var agente = contexto.Request.Headers.UserAgent.ToString();
            var registro = new RegistroTraficoHttp
            {
                IdUsuario = autenticado ? usuario.FindFirstValue(ClaimTypes.NameIdentifier) : null,
                NombreUsuario = autenticado ? usuario.FindFirstValue(ClaimTypes.Name) : null,
                DireccionIP = contexto.Connection.RemoteIpAddress?.ToString(),
                Metodo = contexto.Request.Method,
                Ruta = contexto.Request.Path.Value ?? string.Empty,
                QueryString = EnmascararQueryString(contexto.Request.QueryString),
                RequestBody = cifrar ? CifrarCuerpo(cuerpoSolicitud) : cuerpoSolicitud,
                ResponseBody = cifrar ? CifrarCuerpo(cuerpoRespuesta) : cuerpoRespuesta,
                CodigoHttp = contexto.Response.StatusCode,
                DuracionMs = duracionMs,
                AgenteUsuario = agente.Length > 0 ? agente : null,
                Timestamp = marcaTiempo
            };
            cola.Encolar(registro);
        }
        catch (Exception excepcion)
        {
            RegistrarFallo(excepcion);
        }
    }

    private string? CifrarCuerpo(string? cuerpo)
    {
        if (string.IsNullOrEmpty(cuerpo))
        {
            return cuerpo;
        }

        if (!cifrado.Disponible)
        {
            return MARCA_CIFRADO_NO_DISPONIBLE;
        }

        try
        {
            return cifrado.Cifrar(cuerpo);
        }
        catch (Exception excepcion)
        {
            RegistrarFalloCifrado(excepcion);
            return MARCA_CIFRADO_NO_DISPONIBLE;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "No se pudo cifrar el cuerpo del trafico http")]
    private partial void RegistrarFalloCifrado(Exception excepcion);

    [LoggerMessage(Level = LogLevel.Warning, Message = "No se pudo registrar el trafico http")]
    private partial void RegistrarFallo(Exception excepcion);
}
