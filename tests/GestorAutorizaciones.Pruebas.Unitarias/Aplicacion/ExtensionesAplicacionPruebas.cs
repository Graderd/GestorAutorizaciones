using FluentValidation;
using GestorAutorizaciones.Aplicacion;
using GestorAutorizaciones.Aplicacion.Comportamientos;
using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.Interfaces.UnidadDeTrabajo;
using MapsterMapper;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Aplicacion;

public class ExtensionesAplicacionPruebas
{
    public record ConsultaPrueba : IRequest<int>;

    private static ServiceProvider Construir()
    {
        var servicios = new ServiceCollection();
        servicios.AddLogging();
        servicios.AddScoped(_ => Substitute.For<IUnidadDeTrabajo>());
        servicios.AgregarAplicacion();
        return servicios.BuildServiceProvider();
    }

    [Fact]
    public void Comandos_transaccionales_usan_los_tres_comportamientos_en_orden()
    {
        using var proveedor = Construir();
        using var alcance = proveedor.CreateScope();

        var comportamientos = alcance.ServiceProvider
            .GetServices<IPipelineBehavior<CrearAutorizacionComando, ResultadoCreacionAutorizacion>>()
            .Select(c => c.GetType().GetGenericTypeDefinition())
            .ToList();

        comportamientos.ShouldBe([typeof(ComportamientoRegistro<,>), typeof(ComportamientoValidacion<,>), typeof(ComportamientoTransaccional<,>)]);
    }

    [Fact]
    public void Consultas_no_usan_el_comportamiento_transaccional()
    {
        using var proveedor = Construir();
        using var alcance = proveedor.CreateScope();

        var comportamientos = alcance.ServiceProvider
            .GetServices<IPipelineBehavior<ConsultaPrueba, int>>()
            .Select(c => c.GetType().GetGenericTypeDefinition())
            .ToList();

        comportamientos.ShouldBe([typeof(ComportamientoRegistro<,>), typeof(ComportamientoValidacion<,>)]);
    }

    [Fact]
    public void Registra_validadores_y_mapeador()
    {
        using var proveedor = Construir();
        using var alcance = proveedor.CreateScope();

        alcance.ServiceProvider.GetServices<IValidator<CrearAutorizacionComando>>().ShouldNotBeEmpty();
        alcance.ServiceProvider.GetRequiredService<IMapper>().ShouldNotBeNull();
    }
}
