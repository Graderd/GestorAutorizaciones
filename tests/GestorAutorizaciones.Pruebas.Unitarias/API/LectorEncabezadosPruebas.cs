using GestorAutorizaciones.API.Servicios;
using GestorAutorizaciones.Dominio.Excepciones;
using Microsoft.AspNetCore.Http;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.API;

public class LectorEncabezadosPruebas
{
    private static readonly byte[] VERSION = [0, 0, 0, 0, 0, 0, 7, 209];
    private static readonly string VERSION_BASE64 = Convert.ToBase64String(VERSION);

    private static HttpRequest Solicitud(string nombre, params string[] valores)
    {
        var contexto = new DefaultHttpContext();
        foreach (var valor in valores)
        {
            contexto.Request.Headers.Append(nombre, valor);
        }

        return contexto.Request;
    }

    [Fact]
    public void Clave_idempotencia_valida_se_lee()
    {
        var clave = Guid.NewGuid();

        LectorEncabezados.ObtenerClaveIdempotencia(Solicitud("Idempotency-Key", clave.ToString())).ShouldBe(clave);
    }

    [Theory]
    [InlineData]
    [InlineData("no-es-guid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    [InlineData("")]
    public void Clave_idempotencia_invalida_lanza_con_su_clave(params string[] valores)
    {
        var excepcion = Should.Throw<ExcepcionValidacion>(() => LectorEncabezados.ObtenerClaveIdempotencia(Solicitud("Idempotency-Key", valores)));

        excepcion.Errores.Keys.ShouldBe(["Idempotency-Key"]);
    }

    [Fact]
    public void Clave_idempotencia_repetida_lanza()
    {
        var excepcion = Should.Throw<ExcepcionValidacion>(() =>
            LectorEncabezados.ObtenerClaveIdempotencia(Solicitud("Idempotency-Key", Guid.NewGuid().ToString(), Guid.NewGuid().ToString())));

        excepcion.Errores.ShouldContainKey("Idempotency-Key");
    }

    [Fact]
    public void Version_fuerte_se_lee()
    {
        LectorEncabezados.ObtenerVersion(Solicitud("If-Match", $"\"{VERSION_BASE64}\"")).ShouldBe(VERSION);
    }

    [Fact]
    public void Version_debil_se_lee()
    {
        LectorEncabezados.ObtenerVersion(Solicitud("If-Match", $"W/\"{VERSION_BASE64}\"")).ShouldBe(VERSION);
    }

    [Theory]
    [InlineData("\"\"")]
    [InlineData("\"no base64!\"")]
    [InlineData("W/")]
    [InlineData("W/\"\"")]
    [InlineData("AAAAAAAAB9E=")]
    [InlineData("\"AAAAAAAAB9E=\", \"AAAAAAAAB9I=\"")]
    [InlineData("*")]
    [InlineData("")]
    public void Version_mal_formada_lanza_con_clave_If_Match(string valor)
    {
        var excepcion = Should.Throw<ExcepcionValidacion>(() => LectorEncabezados.ObtenerVersion(Solicitud("If-Match", valor)));

        excepcion.Errores.Keys.ShouldBe(["If-Match"]);
    }

    [Fact]
    public void Version_ausente_lanza()
    {
        Should.Throw<ExcepcionValidacion>(() => LectorEncabezados.ObtenerVersion(Solicitud("If-Match"))).Errores.ShouldContainKey("If-Match");
    }

    [Fact]
    public void Version_repetida_lanza()
    {
        var excepcion = Should.Throw<ExcepcionValidacion>(() =>
            LectorEncabezados.ObtenerVersion(Solicitud("If-Match", $"\"{VERSION_BASE64}\"", $"\"{VERSION_BASE64}\"")));

        excepcion.Errores.ShouldContainKey("If-Match");
    }
}
