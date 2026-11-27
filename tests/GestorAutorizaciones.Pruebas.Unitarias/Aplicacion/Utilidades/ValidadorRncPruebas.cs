using GestorAutorizaciones.Aplicacion.Utilidades;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Aplicacion.Utilidades;

public class ValidadorRncPruebas
{
    [Fact]
    public void CalcularDigitoVerificador_devuelve_el_digito_esperado()
    {
        ValidadorRnc.CalcularDigitoVerificador("10101063").ShouldBe(2);
    }

    [Fact]
    public void CalcularDigitoVerificador_con_residuo_1_devuelve_1()
    {
        ValidadorRnc.CalcularDigitoVerificador("05000000").ShouldBe(1);
    }

    [Fact]
    public void CalcularDigitoVerificador_con_otro_residuo_devuelve_11_menos_residuo()
    {
        ValidadorRnc.CalcularDigitoVerificador("00000001").ShouldBe(9);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1010106")]
    [InlineData("101010632")]
    [InlineData("1010106A")]
    [InlineData("101-0106")]
    public void CalcularDigitoVerificador_con_entrada_invalida_lanza_ArgumentException(string? base8)
    {
        Should.Throw<ArgumentException>(() => ValidadorRnc.CalcularDigitoVerificador(base8!));
    }

    [Fact]
    public void EsValido_acepta_rnc_con_digito_correcto()
    {
        ValidadorRnc.EsValido("101010632").ShouldBeTrue();
    }

    [Fact]
    public void EsValido_rechaza_rnc_con_digito_incorrecto()
    {
        ValidadorRnc.EsValido("101010633").ShouldBeFalse();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1010106")]
    [InlineData("1010106320")]
    [InlineData("1010106A2")]
    [InlineData("101-01063-2")]
    public void EsValido_devuelve_falso_si_longitud_o_caracteres_son_invalidos(string? rnc)
    {
        ValidadorRnc.EsValido(rnc!).ShouldBeFalse();
    }
}
