using System.Data;
using System.Globalization;
using GestorAutorizaciones.Aplicacion.Interfaces.Repositorios.ARS;
using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Repositorios.ARS;

public class RepositorioAutorizaciones(ContextoAplicacion contexto)
    : RepositorioBase<Autorizacion>(contexto), IRepositorioAutorizaciones
{
    public Task<Autorizacion?> ObtenerPorClaveIdempotenciaAsync(Guid claveIdempotencia, CancellationToken cancelacion)
    {
        return Contexto.Autorizaciones
            .AsNoTracking()
            .Include(x => x.Afiliado).ThenInclude(a => a.Persona)
            .Include(x => x.Prestador).ThenInclude(p => p.Contacto).ThenInclude(c => c.Persona)
            .Include(x => x.Prestador).ThenInclude(p => p.Contacto).ThenInclude(c => c.Empresa)
            .Include(x => x.Detalles).ThenInclude(d => d.Servicio).ThenInclude(s => s.TipoServicio)
            .FirstOrDefaultAsync(x => x.ClaveIdempotencia == claveIdempotencia, cancelacion);
    }

    public Task<Autorizacion?> ObtenerConDetallesAsync(Guid id, CancellationToken cancelacion)
    {
        return Contexto.Autorizaciones
            .Include(x => x.Afiliado).ThenInclude(a => a.Persona)
            .Include(x => x.Prestador).ThenInclude(p => p.Contacto).ThenInclude(c => c.Persona)
            .Include(x => x.Prestador).ThenInclude(p => p.Contacto).ThenInclude(c => c.Empresa)
            .Include(x => x.Detalles).ThenInclude(d => d.Servicio).ThenInclude(s => s.TipoServicio)
            .FirstOrDefaultAsync(x => x.Id == id, cancelacion);
    }

    public async Task<string> GenerarNumeroAsync(CancellationToken cancelacion)
    {
        var conexion = Contexto.Database.GetDbConnection();
        var estabaCerrada = conexion.State != ConnectionState.Open;
        if (estabaCerrada)
        {
            await conexion.OpenAsync(cancelacion);
        }

        try
        {
            await using var comando = conexion.CreateCommand();
            comando.CommandText = "SELECT NEXT VALUE FOR ARS.SecuenciaAutorizaciones";
            comando.Transaction = Contexto.Database.CurrentTransaction?.GetDbTransaction();
            var numero = Convert.ToInt64(await comando.ExecuteScalarAsync(cancelacion), CultureInfo.InvariantCulture);
            return $"AUT-{numero:D10}";
        }
        finally
        {
            if (estabaCerrada)
            {
                await conexion.CloseAsync();
            }
        }
    }

    public void EstablecerVersionOriginal(Autorizacion autorizacion, byte[] version)
    {
        Contexto.Entry(autorizacion).Property(x => x.VersionFila).OriginalValue = version;
    }

    public void MarcarModificada(Autorizacion autorizacion)
    {
        Contexto.Entry(autorizacion).Property(x => x.UltimaFechaActualizacion).IsModified = true;
    }
}
