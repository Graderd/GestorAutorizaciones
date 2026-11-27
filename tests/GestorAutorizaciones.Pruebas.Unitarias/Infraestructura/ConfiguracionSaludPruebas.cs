using GestorAutorizaciones.Infraestructura.Extensiones;
using GestorAutorizaciones.Infraestructura.Mensajeria;
using GestorAutorizaciones.Infraestructura.Salud;
using Shouldly;
using StackExchange.Redis;

namespace GestorAutorizaciones.Pruebas.Unitarias.Infraestructura;

public sealed class ConfiguracionSaludPruebas
{
    [Fact]
    public void Opciones_redis_fijan_tiempos_y_abortConnect_y_conservan_la_contrasenia()
    {
        var opciones = RegistroServicios.CrearOpcionesRedis("redis.local:6379,password=s3creta,ssl=true");

        opciones.AbortOnConnectFail.ShouldBeFalse();
        opciones.ConnectTimeout.ShouldBe(1000);
        opciones.SyncTimeout.ShouldBe(1000);
        opciones.AsyncTimeout.ShouldBe(1000);
        opciones.Password.ShouldBe("s3creta");
    }

    [Fact]
    public void Cadena_pasada_a_la_verificacion_redis_incluye_contrasenia_y_tiempos()
    {
        var cadena = RegistroServicios.CrearOpcionesRedis("redis.local:6379,password=s3creta").ToString(includePassword: true);

        var releida = ConfigurationOptions.Parse(cadena);
        releida.Password.ShouldBe("s3creta");
        releida.AbortOnConnectFail.ShouldBeFalse();
        releida.ConnectTimeout.ShouldBe(1000);
    }

    [Fact]
    public void Fabrica_rabbit_de_salud_limita_el_tiempo_de_conexion()
    {
        var fabrica = ConexionRabbitSalud.CrearFabrica(new OpcionesRabbitMq { Host = "rabbit", Usuario = "u", Contrasenia = "p", VirtualHost = "v" });

        fabrica.RequestedConnectionTimeout.ShouldBe(TimeSpan.FromSeconds(3));
        fabrica.HostName.ShouldBe("rabbit");
        fabrica.VirtualHost.ShouldBe("v");
        fabrica.UserName.ShouldBe("u");
        fabrica.Password.ShouldBe("p");
    }
}
