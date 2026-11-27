using GestorAutorizaciones.Aplicacion.CQRS.ARS.Catalogos.Consultas;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Catalogos;
using GestorAutorizaciones.Aplicacion.Validadores.ARS.Catalogos;
using GestorAutorizaciones.Dominio.Constantes;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Aplicacion.ARS;

public class FiltroCatalogoValidadorPruebas
{
    private readonly FiltroCatalogoValidador<ListarAfiliadosConsulta> _validador = new();

    private static ListarAfiliadosConsulta Consulta(int indice = 1, int tamanio = 50, string? texto = null) => new(new FiltroCatalogoDto(texto, indice, tamanio));

    [Theory]
    [InlineData(1)]
    [InlineData(LimitesNegocio.INDICE_PAGINA_MAXIMO)]
    public void Indice_dentro_de_rango_pasa(int indice)
    {
        _validador.Validate(Consulta(indice)).IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(LimitesNegocio.INDICE_PAGINA_MAXIMO + 1)]
    [InlineData(int.MaxValue)]
    public void Indice_fuera_de_rango_falla(int indice)
    {
        var resultado = _validador.Validate(Consulta(indice));

        resultado.Errors.ShouldContain(e => e.PropertyName == "IndicePagina" && e.ErrorMessage == MensajesValidacion.INDICE_PAGINA_INVALIDO);
    }

    [Fact]
    public void Texto_demasiado_largo_falla()
    {
        _validador.Validate(Consulta(texto: new string('a', 101))).Errors.ShouldContain(e => e.PropertyName == "Texto");
    }
}
