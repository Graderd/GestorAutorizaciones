using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Excepciones;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Dominio.ARS;

public class AutorizacionPruebas
{
    private static readonly DateTime Fecha = new(2026, 11, 26, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void ReemplazarDetalles_recalcula_totales()
    {
        var regla = new ReglaDistribucion { PorcentajeArs = 70 };
        var autorizacion = new Autorizacion();

        autorizacion.ReemplazarDetalles(
        [
            (Guid.NewGuid(), regla.Calcular(100m)),
            (Guid.NewGuid(), regla.Calcular(50.50m))
        ]);

        autorizacion.Detalles.Count.ShouldBe(2);
        autorizacion.MontoReclamadoTotal.ShouldBe(150.50m);
        autorizacion.MontoArsTotal.ShouldBe(105.35m);
        autorizacion.MontoAfiliadoTotal.ShouldBe(45.15m);
        autorizacion.Detalles.ShouldAllBe(d => d.PorcentajeCobertura == 70m);
    }

    [Fact]
    public void ReemplazarDetalles_reemplaza_los_existentes()
    {
        var regla = new ReglaDistribucion { PorcentajeArs = 70 };
        var autorizacion = new Autorizacion();
        autorizacion.ReemplazarDetalles([(Guid.NewGuid(), regla.Calcular(100m))]);

        autorizacion.ReemplazarDetalles([(Guid.NewGuid(), regla.Calcular(10m))]);

        autorizacion.Detalles.Count.ShouldBe(1);
        autorizacion.MontoReclamadoTotal.ShouldBe(10m);
    }

    [Fact]
    public void ReemplazarDetalles_vacio_lanza()
    {
        var autorizacion = new Autorizacion();

        Should.Throw<ExcepcionValidacion>(() => autorizacion.ReemplazarDetalles([]));
    }

    [Fact]
    public void CambiarParticipantes_actualiza_ids()
    {
        var autorizacion = new Autorizacion();
        var prestador = Guid.NewGuid();
        var intermediario = Guid.NewGuid();

        autorizacion.CambiarParticipantes(prestador, intermediario);

        autorizacion.IdPrestador.ShouldBe(prestador);
        autorizacion.IdIntermediario.ShouldBe(intermediario);
    }

    [Fact]
    public void Inactivar_guarda_motivo_fecha_y_Activo_false()
    {
        var autorizacion = new Autorizacion();

        autorizacion.Inactivar("Error de digitacion", Fecha);

        autorizacion.Activo.ShouldBeFalse();
        autorizacion.MotivoInactivacion.ShouldBe("Error de digitacion");
        autorizacion.FechaInactivacion.ShouldBe(Fecha);
    }

    [Fact]
    public void Inactivar_dos_veces_lanza_conflicto()
    {
        var autorizacion = new Autorizacion();
        autorizacion.Inactivar("x", Fecha);

        Should.Throw<ExcepcionConflicto>(() => autorizacion.Inactivar("y", Fecha));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Inactivar_con_motivo_vacio_lanza_validacion(string motivo)
    {
        var autorizacion = new Autorizacion();

        Should.Throw<ExcepcionValidacion>(() => autorizacion.Inactivar(motivo, Fecha));
        autorizacion.Activo.ShouldBeTrue();
    }

    [Fact]
    public void AsegurarEditable_inactiva_lanza_conflicto()
    {
        var autorizacion = new Autorizacion();
        autorizacion.Inactivar("x", Fecha);

        Should.Throw<ExcepcionConflicto>(autorizacion.AsegurarEditable);
    }

    [Fact]
    public void AsegurarEditable_activa_no_lanza()
    {
        Should.NotThrow(new Autorizacion().AsegurarEditable);
    }
}
