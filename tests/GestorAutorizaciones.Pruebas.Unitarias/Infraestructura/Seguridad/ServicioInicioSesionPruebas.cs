using GestorAutorizaciones.Dominio.Entidades.Seguridad;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Seguridad;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Infraestructura.Seguridad;

public class ServicioInicioSesionPruebas
{
    [Fact]
    public async Task Usuario_inexistente_verifica_un_hash_ficticio_y_falla()
    {
        var almacen = Substitute.For<IUserStore<Usuario>>();
        var administrador = Substitute.For<UserManager<Usuario>>(almacen, null, null, null, null, null, null, null, null);
        administrador.FindByNameAsync("no.existe").Returns(Task.FromResult<Usuario?>(null));
        var inicioSesion = Substitute.For<SignInManager<Usuario>>(
            administrador,
            Substitute.For<IHttpContextAccessor>(),
            Substitute.For<IUserClaimsPrincipalFactory<Usuario>>(),
            Options.Create(new IdentityOptions()),
            NullLogger<SignInManager<Usuario>>.Instance,
            Substitute.For<Microsoft.AspNetCore.Authentication.IAuthenticationSchemeProvider>(),
            Substitute.For<IUserConfirmation<Usuario>>());
        var verificador = Substitute.For<IPasswordHasher<Usuario>>();
        var servicio = new ServicioInicioSesion(administrador, inicioSesion, verificador);

        var resultado = await servicio.ValidarCredencialesAsync("no.existe", "Cualquiera#1", CancellationToken.None);

        resultado.Exitoso.ShouldBeFalse();
        verificador.Received(1).VerifyHashedPassword(Arg.Any<Usuario>(), Arg.Any<string>(), "Cualquiera#1");
    }
}
