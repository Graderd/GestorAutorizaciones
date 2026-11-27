using System.Diagnostics.CodeAnalysis;

namespace GestorAutorizaciones.Infraestructura.Interceptores;

public sealed class CapturaCuerpoRespuesta(Stream destino, int limite) : Stream
{
    private readonly MemoryStream _captura = new();

    public override bool CanRead => false;

    public override bool CanSeek => false;

    public override bool CanWrite => true;

    public override long Length => throw new NotSupportedException();

    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public byte[] Capturado() => _captura.ToArray();

    public override void Flush() => destino.Flush();

    [SuppressMessage("Naming", "CA1725:Parameter names should match base declaration", Justification = "Identificadores en espanol por convencion del proyecto")]
    public override Task FlushAsync(CancellationToken cancelacion) => destino.FlushAsync(cancelacion);

    [SuppressMessage("Naming", "CA1725:Parameter names should match base declaration", Justification = "Identificadores en espanol por convencion del proyecto")]
    public override int Read(byte[] buffer, int desplazamiento, int cantidad) => throw new NotSupportedException();

    [SuppressMessage("Naming", "CA1725:Parameter names should match base declaration", Justification = "Identificadores en espanol por convencion del proyecto")]
    public override long Seek(long desplazamiento, SeekOrigin origen) => throw new NotSupportedException();

    [SuppressMessage("Naming", "CA1725:Parameter names should match base declaration", Justification = "Identificadores en espanol por convencion del proyecto")]
    public override void SetLength(long valor) => throw new NotSupportedException();

    [SuppressMessage("Naming", "CA1725:Parameter names should match base declaration", Justification = "Identificadores en espanol por convencion del proyecto")]
    public override void Write(byte[] buffer, int desplazamiento, int cantidad) => Write(buffer.AsSpan(desplazamiento, cantidad));

    public override void Write(ReadOnlySpan<byte> buffer)
    {
        Copiar(buffer);
        destino.Write(buffer);
    }

    [SuppressMessage("Naming", "CA1725:Parameter names should match base declaration", Justification = "Identificadores en espanol por convencion del proyecto")]
    public override Task WriteAsync(byte[] buffer, int desplazamiento, int cantidad, CancellationToken cancelacion) =>
        WriteAsync(buffer.AsMemory(desplazamiento, cantidad), cancelacion).AsTask();

    [SuppressMessage("Naming", "CA1725:Parameter names should match base declaration", Justification = "Identificadores en espanol por convencion del proyecto")]
    public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancelacion = default)
    {
        Copiar(buffer.Span);
        await destino.WriteAsync(buffer, cancelacion);
    }

    [SuppressMessage("Naming", "CA1725:Parameter names should match base declaration", Justification = "Identificadores en espanol por convencion del proyecto")]
    protected override void Dispose(bool eliminando)
    {
        if (eliminando)
        {
            _captura.Dispose();
        }

        base.Dispose(eliminando);
    }

    private void Copiar(ReadOnlySpan<byte> buffer)
    {
        var restante = limite - (int)_captura.Length;
        if (restante > 0)
        {
            _captura.Write(buffer[..Math.Min(restante, buffer.Length)]);
        }
    }
}
