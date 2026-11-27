using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Dapper;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.DTOS.Compartido.Wrappers;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
using GestorAutorizaciones.Aplicacion.Utilidades;
using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Excepciones;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Servicios.ARS;

public class ConsultasAutorizaciones(ContextoAplicacion contexto, IMapper mapeador) : IConsultasAutorizaciones
{
    private const string SELECCION = """
        SELECT TOP (@TamanioMasUno) a.Id, a.NumeroAutorizacion, a.FechaAutorizacion, af.NumeroAfiliado,
               CONCAT(p.Nombre, ' ', p.Apellido) AS NombreAfiliado, pr.NumeroPrestador,
               COALESCE(pp.Nombre + ' ' + pp.Apellido, ep.Nombre) AS NombrePrestador,
               a.MontoReclamadoTotal, a.MontoArsTotal, a.MontoAfiliadoTotal, a.Activo
        FROM ARS.Autorizaciones a
        JOIN ARS.Afiliados af ON af.Id = a.IdAfiliado
        JOIN Relaciones.Personas p ON p.Id = af.IdPersona
        JOIN ARS.Prestadores pr ON pr.Id = a.IdPrestador
        JOIN Relaciones.Contactos c ON c.Id = pr.IdContacto
        LEFT JOIN Relaciones.Personas pp ON pp.Id = c.IdPersona
        LEFT JOIN Relaciones.Empresas ep ON ep.Id = c.IdEmpresa
        WHERE 1 = 1
        """;

    public async Task<RespuestaPaginacionBase<AutorizacionListadoDto>> ListarAsync(FiltroAutorizacionesDto filtro, CancellationToken cancelacion)
    {
        var parametros = new DynamicParameters();
        var consulta = new StringBuilder(SELECCION);

        parametros.Add("TamanioMasUno", filtro.TamanioPagina + 1, DbType.Int32);

        if (!string.IsNullOrEmpty(filtro.NumeroAutorizacion))
        {
            consulta.Append(" AND a.NumeroAutorizacion = @NumeroAutorizacion");
            parametros.Add("NumeroAutorizacion", filtro.NumeroAutorizacion, DbType.String, size: 20);
        }

        if (filtro.IdAfiliado is not null)
        {
            consulta.Append(" AND a.IdAfiliado = @IdAfiliado");
            parametros.Add("IdAfiliado", filtro.IdAfiliado, DbType.Guid);
        }

        if (!string.IsNullOrEmpty(filtro.NumeroAfiliado))
        {
            consulta.Append(" AND a.IdAfiliado = (SELECT Id FROM ARS.Afiliados WHERE NumeroAfiliado = @NumeroAfiliado)");
            parametros.Add("NumeroAfiliado", filtro.NumeroAfiliado, DbType.String, size: 20);
        }

        if (!string.IsNullOrEmpty(filtro.NumeroDocumentoAfiliado))
        {
            consulta.Append(" AND a.IdAfiliado IN (SELECT af2.Id FROM ARS.Afiliados af2 JOIN Relaciones.Personas p2 ON p2.Id = af2.IdPersona WHERE p2.NumeroDocumento = @Documento)");
            parametros.Add("Documento", filtro.NumeroDocumentoAfiliado, DbType.AnsiStringFixedLength, size: 11);
        }

        if (filtro.IdPrestador is not null)
        {
            consulta.Append(" AND a.IdPrestador = @IdPrestador");
            parametros.Add("IdPrestador", filtro.IdPrestador, DbType.Guid);
        }

        if (filtro.IdIntermediario is not null)
        {
            consulta.Append(" AND a.IdIntermediario = @IdIntermediario");
            parametros.Add("IdIntermediario", filtro.IdIntermediario, DbType.Guid);
        }

        if (filtro.IdContratante is not null)
        {
            consulta.Append(" AND a.IdContratante = @IdContratante");
            parametros.Add("IdContratante", filtro.IdContratante, DbType.Guid);
        }

        if (filtro.IdTipoServicio is not null)
        {
            consulta.Append(" AND EXISTS (SELECT 1 FROM ARS.AutorizacionesDetalle d JOIN ARS.Servicios s ON s.Id = d.IdServicio WHERE d.IdAutorizacion = a.Id AND s.IdTipoServicio = @IdTipoServicio)");
            parametros.Add("IdTipoServicio", filtro.IdTipoServicio, DbType.Guid);
        }

        if (filtro.FechaDesde is not null)
        {
            consulta.Append(" AND a.FechaAutorizacion >= @FechaDesde");
            parametros.Add("FechaDesde", filtro.FechaDesde, DbType.DateTime2);
        }

        if (filtro.FechaHasta is not null)
        {
            consulta.Append(" AND a.FechaAutorizacion <= @FechaHasta");
            parametros.Add("FechaHasta", filtro.FechaHasta, DbType.DateTime2);
        }

        if (filtro.Activo is not null)
        {
            consulta.Append(" AND a.Activo = @Activo");
            parametros.Add("Activo", filtro.Activo, DbType.Boolean);
        }

        if (!string.IsNullOrEmpty(filtro.Cursor))
        {
            if (!CodificadorCursor.IntentarDecodificar(filtro.Cursor, out var cursorFecha, out var cursorId))
            {
                throw new ExcepcionValidacion(new Dictionary<string, string[]> { ["Cursor"] = [MensajesValidacion.CURSOR_INVALIDO] });
            }

            consulta.Append(" AND (a.FechaAutorizacion < @CursorFecha OR (a.FechaAutorizacion = @CursorFecha AND a.Id < @CursorId))");
            parametros.Add("CursorFecha", cursorFecha, DbType.DateTime2);
            parametros.Add("CursorId", cursorId, DbType.Guid);
        }

        consulta.Append(" ORDER BY a.FechaAutorizacion DESC, a.Id DESC");

        var filas = (await EjecutarAsync(consulta.ToString(), parametros, cancelacion)).ToList();

        var tieneMas = filas.Count > filtro.TamanioPagina;
        if (tieneMas)
        {
            filas.RemoveRange(filtro.TamanioPagina, filas.Count - filtro.TamanioPagina);
        }

        var cursorSiguiente = tieneMas ? CodificadorCursor.Codificar(filas[^1].FechaAutorizacion, filas[^1].Id) : null;

        return new RespuestaPaginacionBase<AutorizacionListadoDto>(filas, filtro.TamanioPagina, cursorSiguiente, tieneMas, null, null);
    }

    public async Task<AutorizacionDto?> ObtenerPorIdAsync(Guid id, CancellationToken cancelacion)
    {
        var autorizacion = await contexto.Autorizaciones
            .AsNoTracking()
            .Include(x => x.Afiliado).ThenInclude(a => a.Persona)
            .Include(x => x.Prestador).ThenInclude(p => p.Contacto).ThenInclude(c => c.Persona)
            .Include(x => x.Prestador).ThenInclude(p => p.Contacto).ThenInclude(c => c.Empresa)
            .Include(x => x.Detalles).ThenInclude(d => d.Servicio).ThenInclude(s => s.TipoServicio)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Id == id, cancelacion);

        return autorizacion is null ? null : mapeador.Map<AutorizacionDto>(autorizacion);
    }

    [SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "El SQL se arma solo con fragmentos fijos y todos los valores viajan como parametros")]
    private async Task<IEnumerable<AutorizacionListadoDto>> EjecutarAsync(string sql, DynamicParameters parametros, CancellationToken cancelacion)
    {
        var conexion = contexto.Database.GetDbConnection();
        var comando = new CommandDefinition(sql, parametros, contexto.Database.CurrentTransaction?.GetDbTransaction(), cancellationToken: cancelacion);
        return await conexion.QueryAsync<AutorizacionListadoDto>(comando);
    }
}
