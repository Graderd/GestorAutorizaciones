using GestorAutorizaciones.Dominio.Entidades.Auditoria;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Infraestructura.Auditoria;

public class ColaAuditoriaPruebas
{
    [Fact]
    public void Cola_llena_descarta_el_mas_antiguo()
    {
        var registro = Substitute.For<ILogger<ColaAuditoria>>();
        registro.IsEnabled(Arg.Any<LogLevel>()).Returns(true);
        var cola = new ColaAuditoria(registro, capacidad: 3);

        for (var i = 1; i <= 5; i++)
        {
            cola.Encolar(new RegistroAuditoria { PrimaryKey = i.ToString(System.Globalization.CultureInfo.InvariantCulture) }).ShouldBeTrue();
        }

        var restantes = new List<string>();
        while (cola.Lector.TryRead(out var elemento))
        {
            restantes.Add(((RegistroAuditoria)elemento).PrimaryKey);
        }

        restantes.ShouldBe(["3", "4", "5"]);
        registro.ReceivedCalls()
            .Count(llamada => llamada.GetMethodInfo().Name == nameof(ILogger.Log))
            .ShouldBe(2);
    }

    [Fact]
    public void Acepta_registros_de_trafico_http()
    {
        var cola = new ColaAuditoria(Substitute.For<ILogger<ColaAuditoria>>());

        cola.Encolar(new RegistroTraficoHttp { Ruta = "/api" }).ShouldBeTrue();

        cola.Lector.TryRead(out var elemento).ShouldBeTrue();
        elemento.ShouldBeOfType<RegistroTraficoHttp>();
    }
}
