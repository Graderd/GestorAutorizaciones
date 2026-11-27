using GestorAutorizaciones.Dominio.Excepciones;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using GestorAutorizaciones.Infraestructura.Persistencia.UnidadDeTrabajo;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Infraestructura.Persistencia;

public class DetectorFallosTransitoriosPruebas
{
    private static ContextoAplicacion CrearContexto()
    {
        var opciones = new DbContextOptionsBuilder<ContextoAplicacion>()
            .UseSqlServer("Server=localhost;Database=SinConexion;TrustServerCertificate=True")
            .Options;
        return new ContextoAplicacion(opciones, new ServicioAutenticacionSistema(), TimeProvider.System);
    }

    [Fact]
    public void Timeout_es_transitorio()
    {
        using var contexto = CrearContexto();

        new DetectorFallosTransitorios(contexto).EsTransitorio(new TimeoutException()).ShouldBeTrue();
    }

    [Fact]
    public void DbUpdateException_con_timeout_interno_es_transitorio()
    {
        using var contexto = CrearContexto();

        new DetectorFallosTransitorios(contexto).EsTransitorio(new DbUpdateException("fallo", new TimeoutException())).ShouldBeTrue();
    }

    [Fact]
    public void Excepciones_de_negocio_y_genericas_no_son_transitorias()
    {
        using var contexto = CrearContexto();
        var detector = new DetectorFallosTransitorios(contexto);

        detector.EsTransitorio(new InvalidOperationException()).ShouldBeFalse();
        detector.EsTransitorio(new ExcepcionConflicto("x")).ShouldBeFalse();
        detector.EsTransitorio(new ExcepcionTransitoria("x")).ShouldBeFalse();
    }
}
