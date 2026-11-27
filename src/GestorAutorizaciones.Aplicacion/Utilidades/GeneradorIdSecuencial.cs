namespace GestorAutorizaciones.Aplicacion.Utilidades;

public static class GeneradorIdSecuencial
{
    private static long _contador = DateTime.UtcNow.Ticks;

    public static Guid Generar()
    {
        Span<byte> bytes = stackalloc byte[16];
        Guid.NewGuid().TryWriteBytes(bytes);
        var contador = Interlocked.Increment(ref _contador);
        Span<byte> bytesContador = stackalloc byte[8];
        BitConverter.TryWriteBytes(bytesContador, contador);
        if (!BitConverter.IsLittleEndian)
        {
            bytesContador.Reverse();
        }

        bytes[8] = bytesContador[1];
        bytes[9] = bytesContador[0];
        bytes[10] = bytesContador[7];
        bytes[11] = bytesContador[6];
        bytes[12] = bytesContador[5];
        bytes[13] = bytesContador[4];
        bytes[14] = bytesContador[3];
        bytes[15] = bytesContador[2];
        return new Guid(bytes);
    }
}
