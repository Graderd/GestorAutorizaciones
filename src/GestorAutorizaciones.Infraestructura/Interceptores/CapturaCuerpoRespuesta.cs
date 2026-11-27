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

    public override Task FlushAsync(CancellationToken cancelacion) => destino.FlushAsync(cancelacion);

    public override int Read(byte[] buffer, int desplazamiento, int cantidad) => throw new NotSupportedException();

    public override long Seek(long desplazamiento, SeekOrigin origen) => throw new NotSupportedException();

    public override void SetLength(long valor) => throw new NotSupportedException();

    public override void Write(byte[] buffer, int desplazamiento, int cantidad) => Write(buffer.AsSpan(desplazamiento, cantidad));

    public override void Write(ReadOnlySpan<byte> buffer)
    {
        Copiar(buffer);
        destino.Write(buffer);
    }

    public override Task WriteAsync(byte[] buffer, int desplazamiento, int cantidad, CancellationToken cancelacion) =>
        WriteAsync(buffer.AsMemory(desplazamiento, cantidad), cancelacion).AsTask();

    public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancelacion = default)
    {
        Copiar(buffer.Span);
        await destino.WriteAsync(buffer, cancelacion);
    }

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
