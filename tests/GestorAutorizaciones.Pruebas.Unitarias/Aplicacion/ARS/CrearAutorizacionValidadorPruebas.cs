using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.Validadores.ARS.Autorizaciones;
using GestorAutorizaciones.Dominio.Constantes;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Aplicacion.ARS;

public class CrearAutorizacionValidadorPruebas
{
    private readonly CrearAutorizacionValidador _validador = new();

    private static CrearAutorizacionComando Comando(List<DetalleSolicitudDto>? detalles = null, Guid? clave = null) =>
        new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            detalles ?? [new DetalleSolicitudDto(Guid.NewGuid(), 100m)],
            clave ?? Guid.NewGuid());

    [Fact]
    public void Sin_detalles_falla()
    {
        var resultado = _validador.Validate(Comando([]));

        resultado.Errors.ShouldContain(e => e.PropertyName == "Detalles" && e.ErrorMessage == MensajesValidacion.AUTORIZACION_SIN_DETALLES);
    }

    [Fact]
    public void Servicio_repetido_falla()
    {
        var idServicio = Guid.NewGuid();

        var resultado = _validador.Validate(Comando([new(idServicio, 10m), new(idServicio, 20m)]));

        resultado.Errors.ShouldContain(e => e.PropertyName == "Detalles" && e.ErrorMessage == MensajesValidacion.SERVICIO_REPETIDO);
    }

    [Fact]
    public void Detalle_nulo_falla()
    {
        var resultado = _validador.Validate(Comando([null!]));

        resultado.Errors.ShouldContain(e => e.PropertyName == "Detalles[0]" && e.ErrorMessage == MensajesValidacion.DETALLE_NULO);
    }

    [Fact]
    public void Monto_cero_falla()
    {
        var resultado = _validador.Validate(Comando([new(Guid.NewGuid(), 0m)]));

        resultado.Errors.ShouldContain(e => e.PropertyName == "Detalles[0].MontoReclamado" && e.ErrorMessage == MensajesValidacion.MONTO_FUERA_DE_RANGO);
    }

    [Fact]
    public void Monto_con_tres_decimales_falla()
    {
        var resultado = _validador.Validate(Comando([new(Guid.NewGuid(), 0.001m)]));

        resultado.Errors.ShouldContain(e => e.PropertyName == "Detalles[0].MontoReclamado" && e.ErrorMessage == MensajesValidacion.MONTO_MAXIMO_DOS_DECIMALES);
    }

    [Fact]
    public void Monto_sobre_maximo_falla()
    {
        var resultado = _validador.Validate(Comando([new(Guid.NewGuid(), 100_000_000.00m)]));

        resultado.Errors.ShouldContain(e => e.PropertyName == "Detalles[0].MontoReclamado" && e.ErrorMessage == MensajesValidacion.MONTO_FUERA_DE_RANGO);
    }

    [Fact]
    public void Monto_en_el_maximo_pasa()
    {
        var resultado = _validador.Validate(Comando([new(Guid.NewGuid(), LimitesNegocio.MONTO_MAXIMO)]));

        resultado.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Clave_vacia_falla()
    {
        var resultado = _validador.Validate(Comando(clave: Guid.Empty));

        resultado.Errors.ShouldContain(e => e.PropertyName == "ClaveIdempotencia" && e.ErrorMessage == MensajesValidacion.CLAVE_IDEMPOTENCIA_REQUERIDA);
    }

    [Fact]
    public void Ids_vacios_fallan()
    {
        var comando = new CrearAutorizacionComando(Guid.Empty, Guid.Empty, Guid.Empty, [new(Guid.Empty, 10m)], Guid.NewGuid());

        var resultado = _validador.Validate(comando);

        resultado.Errors.Select(e => e.PropertyName).ShouldBe(
            ["IdAfiliado", "IdPrestador", "IdIntermediario", "Detalles[0].IdServicio"],
            ignoreOrder: true);
    }

    [Fact]
    public void Mas_de_50_detalles_falla()
    {
        var detalles = Enumerable.Range(0, LimitesNegocio.MAXIMO_DETALLES + 1)
            .Select(_ => new DetalleSolicitudDto(Guid.NewGuid(), 10m))
            .ToList();

        var resultado = _validador.Validate(Comando(detalles));

        resultado.Errors.ShouldContain(e => e.PropertyName == "Detalles" && e.ErrorMessage == MensajesValidacion.DETALLES_EXCEDEN_MAXIMO);
    }

    [Fact]
    public void Solicitud_valida_pasa()
    {
        var resultado = _validador.Validate(Comando([new(Guid.NewGuid(), 100.50m), new(Guid.NewGuid(), 0.01m)]));

        resultado.IsValid.ShouldBeTrue();
    }
}
