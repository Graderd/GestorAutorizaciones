using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace GestorAutorizaciones.Infraestructura.Persistencia.UnidadDeTrabajo;

public sealed class DetectorFallosTransitorios(DbContext contexto) : SqlServerRetryingExecutionStrategy(contexto)
{
    public bool EsTransitorio(Exception excepcion)
    {
        return CallOnWrappedException(excepcion, ShouldRetryOn);
    }
}
