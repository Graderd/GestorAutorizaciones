using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.Utilidades;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Aplicacion.Utilidades;

public class GeneradorHashSolicitudPruebas
{
    private static readonly Guid AFILIADO = Guid.NewGuid();
    private static readonly Guid PRESTADOR = Guid.NewGuid();
    private static readonly Guid INTERMEDIARIO = Guid.NewGuid();
    private static readonly Guid SERVICIO_A = Guid.NewGuid();
    private static readonly Guid SERVICIO_B = Guid.NewGuid();

    private static CrearAutorizacionComando Comando(Guid clave, params DetalleSolicitudDto[] detalles) =>
        new(AFILIADO, PRESTADOR, INTERMEDIARIO, detalles.ToList(), clave);

    [Fact]
    public void Es_sha256_hex_en_minusculas()
    {
        var hash = GeneradorHashSolicitud.Calcular(Comando(Guid.NewGuid(), new DetalleSolicitudDto(SERVICIO_A, 10m)));

        hash.Length.ShouldBe(64);
        hash.ShouldBe(hash.ToLowerInvariant());
        hash.All(Uri.IsHexDigit).ShouldBeTrue();
    }

    [Fact]
    public void Ignora_la_clave_el_orden_de_detalles_y_ceros_decimales()
    {
        var a = GeneradorHashSolicitud.Calcular(Comando(Guid.NewGuid(), new DetalleSolicitudDto(SERVICIO_A, 10m), new DetalleSolicitudDto(SERVICIO_B, 20.5m)));
        var b = GeneradorHashSolicitud.Calcular(Comando(Guid.NewGuid(), new DetalleSolicitudDto(SERVICIO_B, 20.50m), new DetalleSolicitudDto(SERVICIO_A, 10.00m)));

        a.ShouldBe(b);
    }

    [Fact]
    public void Cambia_si_cambia_un_monto()
    {
        var clave = Guid.NewGuid();
        var a = GeneradorHashSolicitud.Calcular(Comando(clave, new DetalleSolicitudDto(SERVICIO_A, 10m)));
        var b = GeneradorHashSolicitud.Calcular(Comando(clave, new DetalleSolicitudDto(SERVICIO_A, 10.01m)));

        a.ShouldNotBe(b);
    }
}
