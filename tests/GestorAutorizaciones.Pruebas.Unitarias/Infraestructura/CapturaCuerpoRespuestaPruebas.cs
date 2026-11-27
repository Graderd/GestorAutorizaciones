using System.Diagnostics.CodeAnalysis;
using GestorAutorizaciones.Infraestructura.Interceptores;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Infraestructura;

public class CapturaCuerpoRespuestaPruebas
{
    private const int LIMITE = 10;

    private sealed class DestinoConFlush : MemoryStream
    {
        public int Vaciados { get; private set; }

        public override Task FlushAsync(CancellationToken cancelacion)
        {
            Vaciados++;
            return base.FlushAsync(cancelacion);
        }
    }

    private static byte[] Datos(int cantidad) => Enumerable.Range(0, cantidad).Select(i => (byte)(i % 251)).ToArray();

    [Fact]
    [SuppressMessage("Performance", "CA1835:Prefer the memory-based overloads of ReadAsync/WriteAsync", Justification = "La prueba ejercita a proposito la sobrecarga con arreglo de bytes")]
    public async Task Reenvia_todo_intacto_y_captura_solo_el_limite_con_escrituras_mixtas()
    {
        var destino = new MemoryStream();
        using var captura = new CapturaCuerpoRespuesta(destino, LIMITE);
        var datos = Datos(100);

        captura.Write(datos, 0, 4);
        captura.Write(datos.AsSpan(4, 4));
        await captura.WriteAsync(datos.AsMemory(8, 30));
        await captura.WriteAsync(datos, 38, 62, CancellationToken.None);

        destino.ToArray().ShouldBe(datos);
        captura.Capturado().ShouldBe(datos[..LIMITE]);
    }

    [Fact]
    public async Task Cuerpo_menor_al_limite_se_captura_completo()
    {
        var destino = new MemoryStream();
        using var captura = new CapturaCuerpoRespuesta(destino, LIMITE);

        await captura.WriteAsync(Datos(3));

        captura.Capturado().ShouldBe(Datos(3));
        destino.ToArray().ShouldBe(Datos(3));
    }

    [Fact]
    public async Task FlushAsync_se_reenvia_al_destino()
    {
        var destino = new DestinoConFlush();
        using var captura = new CapturaCuerpoRespuesta(destino, LIMITE);

        await captura.FlushAsync();

        destino.Vaciados.ShouldBe(1);
    }
}
