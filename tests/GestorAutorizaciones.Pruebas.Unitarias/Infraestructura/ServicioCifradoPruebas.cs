using System.Security.Cryptography;
using GestorAutorizaciones.Dominio.Excepciones;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using GestorAutorizaciones.Infraestructura.Seguridad;
using Microsoft.Extensions.Options;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Infraestructura;

public class ServicioCifradoPruebas
{
    private static ServicioCifrado Crear(string? clave = null)
    {
        var valor = clave ?? Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        return new ServicioCifrado(Options.Create(new OpcionesCifrado { Clave = valor }));
    }

    [Fact]
    public void Cifrar_y_descifrar_ida_y_vuelta()
    {
        var servicio = Crear();

        var cifrado = servicio.Cifrar("{\"contrasenia\":\"Demo#2026\"}");

        cifrado.ShouldNotContain("Demo");
        servicio.Descifrar(cifrado).ShouldBe("{\"contrasenia\":\"Demo#2026\"}");
    }

    [Fact]
    public void Cifrar_dos_veces_da_textos_distintos()
    {
        var servicio = Crear();

        servicio.Cifrar("igual").ShouldNotBe(servicio.Cifrar("igual"));
    }

    [Fact]
    public void Sin_clave_valida_no_esta_disponible_y_cifrar_falla()
    {
        var servicio = Crear("corta");

        servicio.Disponible.ShouldBeFalse();
        Should.Throw<ExcepcionSistema>(() => servicio.Cifrar("x"));
    }
}
