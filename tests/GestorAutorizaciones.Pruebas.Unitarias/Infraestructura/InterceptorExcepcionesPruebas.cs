using System.Text.Json;
using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Excepciones;
using GestorAutorizaciones.Infraestructura.Interceptores;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Infraestructura;

public class InterceptorExcepcionesPruebas
{
    private static async Task<(int Codigo, JsonElement Cuerpo, string TipoContenido)> EjecutarAsync(Exception excepcion)
    {
        var contexto = new DefaultHttpContext { TraceIdentifier = "traza-prueba" };
        contexto.Response.Body = new MemoryStream();
        var interceptor = new InterceptorExcepciones(_ => throw excepcion, NullLogger<InterceptorExcepciones>.Instance);

        await interceptor.InvokeAsync(contexto);

        contexto.Response.Body.Position = 0;
        using var documento = await JsonDocument.ParseAsync(contexto.Response.Body);
        return (contexto.Response.StatusCode, documento.RootElement.Clone(), contexto.Response.ContentType ?? string.Empty);
    }

    [Fact]
    public async Task Validacion_devuelve_400_con_errores_por_campo()
    {
        var errores = new Dictionary<string, string[]> { ["Idempotency-Key"] = [MensajesValidacion.CLAVE_IDEMPOTENCIA_REQUERIDA] };

        var (codigo, cuerpo, tipo) = await EjecutarAsync(new ExcepcionValidacion(errores));

        codigo.ShouldBe(400);
        tipo.ShouldStartWith("application/json");
        cuerpo.GetProperty("codigoStatus").GetInt32().ShouldBe(400);
        cuerpo.GetProperty("errores").GetProperty("Idempotency-Key")[0].GetString().ShouldBe(MensajesValidacion.CLAVE_IDEMPOTENCIA_REQUERIDA);
        cuerpo.GetProperty("traceId").GetString().ShouldBe("traza-prueba");
        cuerpo.GetProperty("datos").ValueKind.ShouldBe(JsonValueKind.Null);
    }

    [Fact]
    public async Task Validacion_normaliza_claves_a_camelCase()
    {
        var errores = new Dictionary<string, string[]>
        {
            ["Detalles[0].MontoReclamado"] = [MensajesValidacion.MONTO_FUERA_DE_RANGO],
            ["Cursor"] = [MensajesValidacion.CURSOR_INVALIDO],
            ["If-Match"] = [MensajesValidacion.IF_MATCH_INVALIDO]
        };

        var (_, cuerpo, _) = await EjecutarAsync(new ExcepcionValidacion(errores));

        var claves = cuerpo.GetProperty("errores").EnumerateObject().Select(p => p.Name).ToList();
        claves.ShouldBe(["detalles[0].montoReclamado", "cursor", "If-Match"], ignoreOrder: true);
    }

    [Fact]
    public async Task No_encontrado_devuelve_404_con_su_mensaje()
    {
        var (codigo, cuerpo, _) = await EjecutarAsync(new ExcepcionNoEncontrado(MensajesValidacion.AUTORIZACION_NO_EXISTE));

        codigo.ShouldBe(404);
        cuerpo.GetProperty("codigoStatus").GetInt32().ShouldBe(404);
        cuerpo.GetProperty("mensaje").GetString().ShouldBe(MensajesValidacion.AUTORIZACION_NO_EXISTE);
        cuerpo.GetProperty("errores").ValueKind.ShouldBe(JsonValueKind.Null);
        cuerpo.GetProperty("traceId").GetString().ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public async Task Conflicto_devuelve_409_con_su_mensaje()
    {
        var (codigo, cuerpo, _) = await EjecutarAsync(new ExcepcionConflicto(MensajesValidacion.AUTORIZACION_MODIFICADA_POR_OTRO));

        codigo.ShouldBe(409);
        cuerpo.GetProperty("codigoStatus").GetInt32().ShouldBe(409);
        cuerpo.GetProperty("mensaje").GetString().ShouldBe(MensajesValidacion.AUTORIZACION_MODIFICADA_POR_OTRO);
    }

    [Fact]
    public async Task Sistema_devuelve_500_con_mensaje_controlado()
    {
        var (codigo, cuerpo, _) = await EjecutarAsync(new ExcepcionSistema("Servicio de auditoria no disponible.", new InvalidOperationException("detalle interno")));

        codigo.ShouldBe(500);
        cuerpo.GetProperty("codigoStatus").GetInt32().ShouldBe(500);
        cuerpo.GetProperty("mensaje").GetString().ShouldBe("Servicio de auditoria no disponible.");
        cuerpo.GetRawText().ShouldNotContain("detalle interno");
    }

    [Fact]
    public async Task Excepcion_generica_devuelve_500_sin_filtrar_el_mensaje()
    {
        var (codigo, cuerpo, _) = await EjecutarAsync(new InvalidOperationException("cadena de conexion secreta"));

        codigo.ShouldBe(500);
        cuerpo.GetProperty("codigoStatus").GetInt32().ShouldBe(500);
        cuerpo.GetProperty("mensaje").GetString().ShouldBe(MensajesValidacion.ERROR_INESPERADO);
        cuerpo.GetRawText().ShouldNotContain("secreta");
        cuerpo.GetProperty("traceId").GetString().ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public async Task Sin_excepcion_no_modifica_la_respuesta()
    {
        var contexto = new DefaultHttpContext();
        contexto.Response.Body = new MemoryStream();
        var interceptor = new InterceptorExcepciones(c =>
        {
            c.Response.StatusCode = 204;
            return Task.CompletedTask;
        }, NullLogger<InterceptorExcepciones>.Instance);

        await interceptor.InvokeAsync(contexto);

        contexto.Response.StatusCode.ShouldBe(204);
        contexto.Response.Body.Length.ShouldBe(0);
    }
}
