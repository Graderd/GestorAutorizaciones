using GestorAutorizaciones.Dominio.Entidades.ARS;

namespace GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;

public interface ICalculadoraDistribucionMontos
{
    Task<DistribucionMonto> CalcularAsync(Guid idTipoServicio, decimal montoReclamado, DateTime fechaUtc, CancellationToken cancelacion);
}
