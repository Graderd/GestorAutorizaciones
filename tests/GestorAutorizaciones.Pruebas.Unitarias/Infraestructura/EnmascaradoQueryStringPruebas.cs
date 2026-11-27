using GestorAutorizaciones.Infraestructura.Interceptores;
using Microsoft.AspNetCore.Http;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Infraestructura;

public class EnmascaradoQueryStringPruebas
{
    [Theory]
    [InlineData("?numeroDocumentoAfiliado=00100000001", "?numeroDocumentoAfiliado=***")]
    [InlineData("?tamanioPagina=5&NumeroDocumentoAfiliado=00100000001&cursor=abc", "?tamanioPagina=5&NumeroDocumentoAfiliado=***&cursor=abc")]
    [InlineData("?numeroDocumentoAfiliado=001%2D0000000%2D1&numeroDocumentoAfiliado=2", "?numeroDocumentoAfiliado=***&numeroDocumentoAfiliado=***")]
    [InlineData("?numero%44ocumentoAfiliado=00100000001", "?numero%44ocumentoAfiliado=***")]
    [InlineData("?tamanioPagina=5", "?tamanioPagina=5")]
    [InlineData("?numeroDocumentoAfiliado", "?numeroDocumentoAfiliado")]
    public void Enmascara_solo_el_documento_del_afiliado(string original, string esperado)
    {
        InterceptorTraficoHttp.EnmascararQueryString(new QueryString(original)).ShouldBe(esperado);
    }

    [Fact]
    public void Query_vacia_devuelve_null()
    {
        InterceptorTraficoHttp.EnmascararQueryString(QueryString.Empty).ShouldBeNull();
    }
}
