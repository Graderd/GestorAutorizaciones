using System.Text;
using GestorAutorizaciones.Aplicacion.Utilidades;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Aplicacion.Utilidades;

public class CodificadorCursorPruebas
{
    [Fact]
    public void Ida_y_vuelta_conserva_fecha_e_id()
    {
        var fecha = new DateTime(2026, 3, 4, 5, 6, 7, DateTimeKind.Utc).AddTicks(1234567);
        var id = Guid.NewGuid();

        var cursor = CodificadorCursor.Codificar(fecha, id);
        var valido = CodificadorCursor.IntentarDecodificar(cursor, out var fechaDecodificada, out var idDecodificado);

        valido.ShouldBeTrue();
        fechaDecodificada.ShouldBe(fecha);
        idDecodificado.ShouldBe(id);
        cursor.ShouldNotContain("=");
        cursor.ShouldNotContain("+");
        cursor.ShouldNotContain("/");
    }

    [Fact]
    public void Cursor_con_caracteres_invalidos_es_falso()
    {
        CodificadorCursor.IntentarDecodificar("%%%", out _, out _).ShouldBeFalse();
    }

    [Fact]
    public void Base64_valido_sin_separador_es_falso()
    {
        var cursor = Convert.ToBase64String(Encoding.UTF8.GetBytes("sin separador")).TrimEnd('=');

        CodificadorCursor.IntentarDecodificar(cursor, out _, out _).ShouldBeFalse();
    }

    [Fact]
    public void Separador_con_partes_invalidas_es_falso()
    {
        var cursor = Convert.ToBase64String(Encoding.UTF8.GetBytes("hoy|no-es-guid")).TrimEnd('=');

        CodificadorCursor.IntentarDecodificar(cursor, out _, out _).ShouldBeFalse();
    }
}
