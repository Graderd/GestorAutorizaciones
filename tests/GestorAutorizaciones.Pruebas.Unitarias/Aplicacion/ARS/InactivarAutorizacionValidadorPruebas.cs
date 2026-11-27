using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.Validadores.ARS.Autorizaciones;
using GestorAutorizaciones.Dominio.Constantes;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Aplicacion.ARS;

public class InactivarAutorizacionValidadorPruebas
{
    private readonly InactivarAutorizacionValidador _validador = new();

    private static InactivarAutorizacionComando Comando(string motivo = "Duplicada", byte[]? version = null) =>
        new(Guid.NewGuid(), motivo, version ?? [1, 2, 3, 4, 5, 6, 7, 8]);

    [Fact]
    public void Motivo_vacio_falla()
    {
        var resultado = _validador.Validate(Comando(motivo: " "));

        resultado.Errors.ShouldContain(e => e.PropertyName == "Motivo" && e.ErrorMessage == MensajesValidacion.MOTIVO_INACTIVACION_REQUERIDO);
    }

    [Fact]
    public void Motivo_de_501_caracteres_falla()
    {
        var resultado = _validador.Validate(Comando(motivo: new string('a', LimitesNegocio.LONGITUD_MAXIMA_MOTIVO + 1)));

        resultado.Errors.ShouldContain(e => e.PropertyName == "Motivo" && e.ErrorMessage == MensajesValidacion.MOTIVO_EXCEDE_MAXIMO);
    }

    [Fact]
    public void Motivo_de_500_caracteres_pasa()
    {
        var resultado = _validador.Validate(Comando(motivo: new string('a', LimitesNegocio.LONGITUD_MAXIMA_MOTIVO)));

        resultado.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void VersionFila_vacia_falla()
    {
        var resultado = _validador.Validate(Comando(version: []));

        resultado.Errors.ShouldContain(e => e.PropertyName == "VersionFila" && e.ErrorMessage == MensajesValidacion.VERSION_REQUERIDA);
    }
}

public class ActualizarAutorizacionValidadorPruebas
{
    private readonly ActualizarAutorizacionValidador _validador = new();

    private static ActualizarAutorizacionComando Comando(List<DetalleSolicitudDto>? detalles = null, byte[]? version = null) =>
        new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            detalles ?? [new DetalleSolicitudDto(Guid.NewGuid(), 100m)],
            version ?? [1, 2, 3, 4, 5, 6, 7, 8]);

    [Fact]
    public void VersionFila_vacia_falla()
    {
        var resultado = _validador.Validate(Comando(version: []));

        resultado.Errors.ShouldContain(e => e.PropertyName == "VersionFila" && e.ErrorMessage == MensajesValidacion.VERSION_REQUERIDA);
    }

    [Fact]
    public void Sin_detalles_falla()
    {
        var resultado = _validador.Validate(Comando([]));

        resultado.Errors.ShouldContain(e => e.PropertyName == "Detalles" && e.ErrorMessage == MensajesValidacion.AUTORIZACION_SIN_DETALLES);
    }

    [Fact]
    public void Detalle_nulo_falla()
    {
        var resultado = _validador.Validate(Comando([null!]));

        resultado.Errors.ShouldContain(e => e.PropertyName == "Detalles[0]" && e.ErrorMessage == MensajesValidacion.DETALLE_NULO);
    }

    [Fact]
    public void Servicio_repetido_falla()
    {
        var idServicio = Guid.NewGuid();

        var resultado = _validador.Validate(Comando([new(idServicio, 10m), new(idServicio, 20m)]));

        resultado.Errors.ShouldContain(e => e.PropertyName == "Detalles" && e.ErrorMessage == MensajesValidacion.SERVICIO_REPETIDO);
    }

    [Fact]
    public void Solicitud_valida_pasa()
    {
        _validador.Validate(Comando()).IsValid.ShouldBeTrue();
    }
}
