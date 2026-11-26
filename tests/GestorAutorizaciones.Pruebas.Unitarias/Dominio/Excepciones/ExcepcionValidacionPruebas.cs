using GestorAutorizaciones.Dominio.Excepciones;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Dominio.Excepciones;

public class ExcepcionValidacionPruebas
{
    [Fact]
    public void Con_mensaje_unico_lo_registra_en_General()
    {
        var excepcion = new ExcepcionValidacion("x");

        excepcion.Errores["General"].ShouldBe(["x"]);
        excepcion.Message.ShouldBe("x");
    }

    [Fact]
    public void Con_errores_por_campo_los_expone()
    {
        var errores = new Dictionary<string, string[]> { ["Monto"] = ["Negativo"], ["Motivo"] = ["Requerido", "Muy largo"] };

        var excepcion = new ExcepcionValidacion(errores);

        excepcion.Errores.Count.ShouldBe(2);
        excepcion.Errores["Monto"].ShouldBe(["Negativo"]);
        excepcion.Errores["Motivo"].ShouldBe(["Requerido", "Muy largo"]);
    }
}
