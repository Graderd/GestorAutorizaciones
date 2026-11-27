using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Seguridad;
using GestorAutorizaciones.Infraestructura.Seguridad;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Microsoft.IdentityModel.JsonWebTokens;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Infraestructura.Seguridad;

public class ServicioTokensPruebas
{
    private static readonly DateTimeOffset _ahora = new(2026, 11, 26, 12, 0, 0, TimeSpan.Zero);

    private readonly FakeTimeProvider _tiempo = new(_ahora);

    private ServicioTokens CrearServicio() => new(
        Options.Create(new OpcionesJwt
        {
            Emisor = "emisor",
            Audiencia = "audiencia",
            Clave = "clave-de-pruebas-unitarias-0123456789-abc",
            MinutosExpiracion = 60
        }),
        _tiempo);

    [Fact]
    public void Token_contiene_sub_name_y_roles()
    {
        var id = Guid.NewGuid();

        var token = CrearServicio().Generar(id, "admin", ["Administrador", "Auditor"]);

        var leido = new JsonWebTokenHandler().ReadJsonWebToken(token.Token);
        leido.Subject.ShouldBe(id.ToString());
        leido.GetClaim("name").Value.ShouldBe("admin");
        leido.Claims.Where(c => c.Type == "role").Select(c => c.Value).ShouldBe(["Administrador", "Auditor"], ignoreOrder: true);
        leido.Issuer.ShouldBe("emisor");
        leido.Audiences.ShouldBe(["audiencia"]);
    }

    [Fact]
    public void Token_expira_en_60_minutos()
    {
        var token = CrearServicio().Generar(Guid.NewGuid(), "admin", ["Administrador"]);

        token.ExpiraEn.ShouldBe(_ahora.UtcDateTime.AddMinutes(60));
        var leido = new JsonWebTokenHandler().ReadJsonWebToken(token.Token);
        leido.ValidTo.ShouldBe(_ahora.UtcDateTime.AddMinutes(60));
    }
}
