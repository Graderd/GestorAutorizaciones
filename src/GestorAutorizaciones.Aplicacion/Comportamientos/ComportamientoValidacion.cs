using FluentValidation;
using GestorAutorizaciones.Dominio.Excepciones;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.Comportamientos;

public class ComportamientoValidacion<TSolicitud, TRespuesta>(IEnumerable<IValidator<TSolicitud>> validadores)
    : IPipelineBehavior<TSolicitud, TRespuesta> where TSolicitud : notnull
{
    public async Task<TRespuesta> Handle(TSolicitud request, RequestHandlerDelegate<TRespuesta> next, CancellationToken cancellationToken)
    {
        var contexto = new ValidationContext<TSolicitud>(request);
        var fallas = new List<FluentValidation.Results.ValidationFailure>();
        foreach (var validador in validadores)
        {
            var resultado = await validador.ValidateAsync(contexto, cancellationToken);
            fallas.AddRange(resultado.Errors);
        }

        if (fallas.Count > 0)
        {
            var errores = fallas
                .GroupBy(f => f.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).Distinct().ToArray());
            throw new ExcepcionValidacion(errores);
        }

        return await next(cancellationToken);
    }
}
