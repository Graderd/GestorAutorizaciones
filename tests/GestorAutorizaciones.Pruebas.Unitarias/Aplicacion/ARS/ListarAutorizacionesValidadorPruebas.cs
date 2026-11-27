using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Consultas;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.Utilidades;
using GestorAutorizaciones.Aplicacion.Validadores.ARS.Autorizaciones;
using GestorAutorizaciones.Dominio.Constantes;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Aplicacion.ARS;

public class ListarAutorizacionesValidadorPruebas
{
    private readonly ListarAutorizacionesValidador _validador = new();

    private static ListarAutorizacionesConsulta Consulta(FiltroAutorizacionesDto? filtro = null) => new(filtro ?? new FiltroAutorizacionesDto());

    [Fact]
    public void Filtro_vacio_pasa()
    {
        _validador.Validate(Consulta()).IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Cursor_valido_pasa()
    {
        var cursor = CodificadorCursor.Codificar(DateTime.UtcNow, Guid.NewGuid());

        _validador.Validate(Consulta(new FiltroAutorizacionesDto(Cursor: cursor))).IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Cursor_invalido_falla()
    {
        var resultado = _validador.Validate(Consulta(new FiltroAutorizacionesDto(Cursor: "%%%")));

        resultado.Errors.ShouldContain(e => e.PropertyName == "Cursor" && e.ErrorMessage == MensajesValidacion.CURSOR_INVALIDO);
    }

    [Fact]
    public void FechaDesde_mayor_que_FechaHasta_falla()
    {
        var resultado = _validador.Validate(Consulta(new FiltroAutorizacionesDto(FechaDesde: new DateTime(2026, 2, 1), FechaHasta: new DateTime(2026, 1, 1))));

        resultado.Errors.ShouldContain(e => e.PropertyName == "FechaDesde" && e.ErrorMessage == MensajesValidacion.RANGO_FECHAS_INVALIDO);
    }

    [Fact]
    public void FechaDesde_igual_que_FechaHasta_pasa()
    {
        var fecha = new DateTime(2026, 1, 1);

        _validador.Validate(Consulta(new FiltroAutorizacionesDto(FechaDesde: fecha, FechaHasta: fecha))).IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(201)]
    [InlineData(-5)]
    public void TamanioPagina_fuera_de_rango_falla(int tamanio)
    {
        var resultado = _validador.Validate(Consulta(new FiltroAutorizacionesDto(TamanioPagina: tamanio)));

        resultado.Errors.ShouldContain(e => e.PropertyName == "TamanioPagina" && e.ErrorMessage == MensajesValidacion.TAMANIO_PAGINA_INVALIDO);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(200)]
    public void TamanioPagina_en_los_bordes_pasa(int tamanio)
    {
        _validador.Validate(Consulta(new FiltroAutorizacionesDto(TamanioPagina: tamanio))).IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("0010000000a")]
    [InlineData("0010000000")]
    [InlineData("001000000012")]
    [InlineData("")]
    public void NumeroDocumento_invalido_falla(string documento)
    {
        var resultado = _validador.Validate(Consulta(new FiltroAutorizacionesDto(NumeroDocumentoAfiliado: documento)));

        resultado.Errors.ShouldContain(e => e.PropertyName == "NumeroDocumentoAfiliado" && e.ErrorMessage == MensajesValidacion.DOCUMENTO_AFILIADO_INVALIDO);
    }

    [Fact]
    public void NumeroDocumento_con_11_digitos_pasa()
    {
        _validador.Validate(Consulta(new FiltroAutorizacionesDto(NumeroDocumentoAfiliado: "00100000001"))).IsValid.ShouldBeTrue();
    }

    [Fact]
    public void NumeroAutorizacion_de_21_caracteres_falla_y_de_20_pasa()
    {
        var resultado = _validador.Validate(Consulta(new FiltroAutorizacionesDto(NumeroAutorizacion: new string('a', 21))));

        resultado.Errors.ShouldContain(e => e.PropertyName == "NumeroAutorizacion" && e.ErrorMessage == MensajesValidacion.NUMERO_AUTORIZACION_EXCEDE_MAXIMO);
        _validador.Validate(Consulta(new FiltroAutorizacionesDto(NumeroAutorizacion: new string('a', 20)))).IsValid.ShouldBeTrue();
    }

    [Fact]
    public void NumeroAfiliado_de_21_caracteres_falla_y_de_20_pasa()
    {
        var resultado = _validador.Validate(Consulta(new FiltroAutorizacionesDto(NumeroAfiliado: new string('a', 21))));

        resultado.Errors.ShouldContain(e => e.PropertyName == "NumeroAfiliado" && e.ErrorMessage == MensajesValidacion.NUMERO_AFILIADO_EXCEDE_MAXIMO);
        _validador.Validate(Consulta(new FiltroAutorizacionesDto(NumeroAfiliado: new string('a', 20)))).IsValid.ShouldBeTrue();
    }
}
