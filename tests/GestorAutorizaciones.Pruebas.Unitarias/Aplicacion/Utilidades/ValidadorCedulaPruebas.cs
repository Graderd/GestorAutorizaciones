using GestorAutorizaciones.Aplicacion.Utilidades;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Aplicacion.Utilidades;

public class ValidadorCedulaPruebas
{
    [Fact]
    public void CalcularDigitoVerificador_devuelve_el_digito_esperado()
    {
        ValidadorCedula.CalcularDigitoVerificador("0010000001").ShouldBe(7);
    }

    [Fact]
    public void CalcularDigitoVerificador_resta_9_a_los_productos_mayores_que_9()
    {
        ValidadorCedula.CalcularDigitoVerificador("0000000500").ShouldBe(9);
    }

    [Fact]
    public void CalcularDigitoVerificador_con_suma_cero_devuelve_cero()
    {
        ValidadorCedula.CalcularDigitoVerificador("0000000000").ShouldBe(0);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("001000000")]
    [InlineData("00100000012")]
    [InlineData("0010000001A")]
    [InlineData("001-0000001")]
    public void CalcularDigitoVerificador_con_entrada_invalida_lanza_ArgumentException(string? base10)
    {
        Should.Throw<ArgumentException>(() => ValidadorCedula.CalcularDigitoVerificador(base10!));
    }

    [Fact]
    public void EsValida_acepta_cedula_con_digito_correcto()
    {
        ValidadorCedula.EsValida("00100000017").ShouldBeTrue();
    }

    [Fact]
    public void EsValida_rechaza_cedula_con_digito_incorrecto()
    {
        ValidadorCedula.EsValida("00100000018").ShouldBeFalse();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("001000000")]
    [InlineData("001000000170")]
    [InlineData("0010000001A")]
    [InlineData("001-0000001-7")]
    public void EsValida_devuelve_falso_si_longitud_o_caracteres_son_invalidos(string? cedula)
    {
        ValidadorCedula.EsValida(cedula!).ShouldBeFalse();
    }
}
