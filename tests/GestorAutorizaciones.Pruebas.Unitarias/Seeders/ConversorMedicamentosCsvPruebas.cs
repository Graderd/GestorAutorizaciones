using GestorAutorizaciones.Seeders;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Seeders;

public class ConversorMedicamentosCsvPruebas
{
    private const string ENCABEZADO = "Anio;Mes;Solicitud;Registro Sanitario;NombreProducto;Nombre Generico;Principio Activo;Fabricante;Distribuidora;Representante;Empaque;Forma Farmaceutica;Especificacion;Fecha Expiracion;Estatus;Tipo de producto;;";

    private static List<string> Leer(params string[] filas)
    {
        var texto = string.Join("\r\n", new[] { ENCABEZADO }.Concat(filas)) + "\r\n";
        return [.. ConversorMedicamentosCsv.LeerNombres(new StringReader(texto))];
    }

    private static string Fila(string nombre, string tipo = "MEDICAMENTOS")
    {
        return $"2018;OCTUBRE;S01;RM1;{nombre};N/D;X;F;D;R;N/D;TABLETAS;N/D;N/D;VIGENTE;{tipo};;";
    }

    [Fact]
    public void Filtra_solo_MEDICAMENTOS()
    {
        var nombres = Leer(Fila("AAA"), Fila("BBB", "COSMETICOS"), Fila("CCC", "MEDICAMENTOS"));

        nombres.ShouldBe(["AAA", "CCC"]);
    }

    [Fact]
    public void Quita_repetidos_sin_importar_mayusculas()
    {
        var nombres = Leer(Fila("Losartan 50"), Fila("LOSARTAN  50"), Fila("losartan 50 "));

        nombres.ShouldBe(["LOSARTAN 50"]);
    }

    [Fact]
    public void Respeta_campos_entre_comillas_con_punto_y_coma()
    {
        var nombres = Leer(Fila("\"ALFA; BETA\""), Fila("\"LINEA1\r\nLINEA2\""), Fila("ZETA"));

        nombres.ShouldBe(["ALFA; BETA", "LINEA1 LINEA2", "ZETA"]);
    }

    [Fact]
    public void Descarta_vacios_nd_y_largos()
    {
        var nombres = Leer(Fila(""), Fila("N/D"), Fila(new string('A', 151)), Fila("OK"));

        nombres.ShouldBe(["OK"]);
    }

    [Fact]
    public void Escapa_comillas_simples()
    {
        var script = ConversorMedicamentosCsv.GenerarScript(["O'NEIL"]);

        script.ShouldContain("N'O''NEIL'");
    }

    [Fact]
    public void Genera_codigos_secuenciales()
    {
        var script = ConversorMedicamentosCsv.GenerarScript(["A", "B"]);

        script.ShouldContain("(N'MED-000001', N'A')");
        script.ShouldContain("(N'MED-000002', N'B')");
        script.ShouldContain("N'MEDICAMENTO'");
        script.ShouldContain("WHERE NOT EXISTS");
    }

    [Fact]
    public void Divide_en_lotes_de_mil()
    {
        var nombres = Enumerable.Range(0, 2500).Select(i => $"N{i:D5}").ToList();

        var script = ConversorMedicamentosCsv.GenerarScript(nombres);

        script.Split("INSERT INTO").Length.ShouldBe(4);
    }
}
