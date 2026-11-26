using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Excepciones;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Dominio.ARS;

public class ReglaDistribucionPruebas
{
    [Theory]
    [InlineData(100.00, 70, 70.00, 30.00)]
    [InlineData(100.01, 70, 70.01, 30.00)]
    [InlineData(0.01, 70, 0.01, 0.00)]
    [InlineData(333.33, 70, 233.33, 100.00)]
    [InlineData(500.00, 0, 0.00, 500.00)]
    [InlineData(500.00, 100, 500.00, 0.00)]
    public void Calcular_reparte_y_cuadra(double reclamadoD, double pctD, double arsD, double afiliadoD)
    {
        var reclamado = (decimal)reclamadoD;
        var regla = new ReglaDistribucion { PorcentajeArs = (decimal)pctD };

        var resultado = regla.Calcular(reclamado);

        resultado.MontoArs.ShouldBe((decimal)arsD);
        resultado.MontoAfiliado.ShouldBe((decimal)afiliadoD);
        (resultado.MontoArs + resultado.MontoAfiliado).ShouldBe(reclamado);
    }

    [Fact]
    public void Calcular_con_monto_negativo_lanza_ExcepcionValidacion()
    {
        var regla = new ReglaDistribucion { PorcentajeArs = 70 };

        Should.Throw<ExcepcionValidacion>(() => regla.Calcular(-1m));
    }

    [Fact]
    public void EstaVigenteEn_usa_intervalo_semiabierto()
    {
        var desde = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var hasta = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);
        var regla = new ReglaDistribucion { VigenteDesde = desde, VigenteHasta = hasta };

        regla.EstaVigenteEn(desde).ShouldBeTrue();
        regla.EstaVigenteEn(desde.AddTicks(-1)).ShouldBeFalse();
        regla.EstaVigenteEn(hasta.AddTicks(-1)).ShouldBeTrue();
        regla.EstaVigenteEn(hasta).ShouldBeFalse();
        regla.EstaVigenteEn(hasta.AddDays(1)).ShouldBeFalse();
    }
}
