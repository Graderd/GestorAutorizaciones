using GestorAutorizaciones.Aplicacion.Interfaces.UnidadDeTrabajo;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.Comportamientos;

public class ComportamientoTransaccional<TSolicitud, TRespuesta>(IUnidadDeTrabajo unidadDeTrabajo)
    : IPipelineBehavior<TSolicitud, TRespuesta> where TSolicitud : IComandoTransaccional
{
    public Task<TRespuesta> Handle(TSolicitud request, RequestHandlerDelegate<TRespuesta> next, CancellationToken cancellationToken)
    {
        return unidadDeTrabajo.EjecutarEnTransaccionAsync(() => next(cancellationToken), cancellationToken);
    }
}
