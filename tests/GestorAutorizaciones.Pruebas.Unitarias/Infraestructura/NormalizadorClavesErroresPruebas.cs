using GestorAutorizaciones.Infraestructura.Interceptores;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Infraestructura;

public class NormalizadorClavesErroresPruebas
{
    [Theory]
    [InlineData("Cursor", "cursor")]
    [InlineData("Detalles[0].MontoReclamado", "detalles[0].montoReclamado")]
    [InlineData("$.idAfiliado", "idAfiliado")]
    [InlineData("$.detalles[1].idServicio", "detalles[1].idServicio")]
    [InlineData("Idempotency-Key", "Idempotency-Key")]
    [InlineData("If-Match", "If-Match")]
    [InlineData("General", "general")]
    [InlineData("$", "general")]
    [InlineData("", "general")]
    public void Normaliza_a_camelCase_y_respeta_encabezados(string clave, string esperada)
    {
        NormalizadorClavesErrores.NormalizarClave(clave).ShouldBe(esperada);
    }

    [Fact]
    public void Fusiona_claves_que_coinciden_tras_normalizar()
    {
        var errores = new Dictionary<string, string[]>
        {
            ["$.idAfiliado"] = ["a"],
            ["IdAfiliado"] = ["b", "a"]
        };

        var normalizados = NormalizadorClavesErrores.Normalizar(errores);

        normalizados.Keys.ShouldBe(["idAfiliado"]);
        normalizados["idAfiliado"].ShouldBe(["a", "b"]);
    }
}
