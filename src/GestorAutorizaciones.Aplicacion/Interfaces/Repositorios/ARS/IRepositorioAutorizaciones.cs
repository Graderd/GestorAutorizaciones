using GestorAutorizaciones.Dominio.Entidades.ARS;

namespace GestorAutorizaciones.Aplicacion.Interfaces.Repositorios.ARS;

public interface IRepositorioAutorizaciones : IRepositorioBase<Autorizacion>
{
    Task<Autorizacion?> ObtenerPorClaveIdempotenciaAsync(Guid claveIdempotencia, CancellationToken cancelacion);
    Task<Autorizacion?> ObtenerConDetallesAsync(Guid id, CancellationToken cancelacion);
    Task<string> GenerarNumeroAsync(CancellationToken cancelacion);
    void EstablecerVersionOriginal(Autorizacion autorizacion, byte[] version);
    void MarcarModificada(Autorizacion autorizacion);
}
