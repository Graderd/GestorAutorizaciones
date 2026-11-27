using FluentValidation;
using GestorAutorizaciones.Aplicacion.Comportamientos;
using GestorAutorizaciones.Dominio.Excepciones;
using MediatR;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Aplicacion.Comportamientos;

public class ComportamientoValidacionPruebas
{
    public record SolicitudPrueba(string Nombre, int Edad) : IRequest<string>;

    [Fact]
    public async Task Agrupa_los_errores_por_campo_y_no_llama_a_next()
    {
        var validadorA = new InlineValidator<SolicitudPrueba>();
        validadorA.RuleFor(x => x.Nombre).NotEmpty().WithMessage("nombre requerido");
        validadorA.RuleFor(x => x.Edad).GreaterThan(0).WithMessage("edad positiva");
        var validadorB = new InlineValidator<SolicitudPrueba>();
        validadorB.RuleFor(x => x.Nombre).MinimumLength(3).WithMessage("nombre corto");
        var comportamiento = new ComportamientoValidacion<SolicitudPrueba, string>([validadorA, validadorB]);
        var llamadas = 0;

        var excepcion = await Should.ThrowAsync<ExcepcionValidacion>(() => comportamiento.Handle(
            new SolicitudPrueba(string.Empty, 0),
            _ =>
            {
                llamadas++;
                return Task.FromResult("ok");
            },
            CancellationToken.None));

        llamadas.ShouldBe(0);
        excepcion.Errores.Keys.ShouldBe(["Nombre", "Edad"], ignoreOrder: true);
        excepcion.Errores["Nombre"].ShouldBe(["nombre requerido", "nombre corto"], ignoreOrder: true);
        excepcion.Errores["Edad"].ShouldBe(["edad positiva"]);
    }

    [Fact]
    public async Task Cada_validador_aporta_sus_errores_una_sola_vez()
    {
        var validadorA = new InlineValidator<SolicitudPrueba>();
        validadorA.RuleFor(x => x.Nombre).NotEmpty().WithMessage("a");
        var validadorB = new InlineValidator<SolicitudPrueba>();
        validadorB.RuleFor(x => x.Edad).GreaterThan(0).WithMessage("b");
        var validadorC = new InlineValidator<SolicitudPrueba>();
        validadorC.RuleFor(x => x.Nombre).MinimumLength(3).WithMessage("c");
        var comportamiento = new ComportamientoValidacion<SolicitudPrueba, string>([validadorA, validadorB, validadorC]);

        var excepcion = await Should.ThrowAsync<ExcepcionValidacion>(() => comportamiento.Handle(
            new SolicitudPrueba(string.Empty, 0),
            _ => Task.FromResult("ok"),
            CancellationToken.None));

        excepcion.Errores["Nombre"].ShouldBe(["a", "c"]);
        excepcion.Errores["Edad"].ShouldBe(["b"]);
    }

    [Fact]
    public async Task Sin_errores_llama_a_next()
    {
        var validador = new InlineValidator<SolicitudPrueba>();
        validador.RuleFor(x => x.Nombre).NotEmpty();
        var comportamiento = new ComportamientoValidacion<SolicitudPrueba, string>([validador]);

        var resultado = await comportamiento.Handle(
            new SolicitudPrueba("Ana", 30),
            _ => Task.FromResult("ok"),
            CancellationToken.None);

        resultado.ShouldBe("ok");
    }
}
