using System.Security.Cryptography;
using System.Text;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Dominio.Excepciones;
using GestorAutorizaciones.Infraestructura.Seguridad;
using Microsoft.Extensions.Options;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;

public sealed class ServicioCifrado : IServicioCifrado
{
    private const int LONGITUD_NONCE = 12;
    private const int LONGITUD_ETIQUETA = 16;

    private readonly byte[]? _clave;

    public ServicioCifrado(IOptions<OpcionesCifrado> opciones)
    {
        _clave = OpcionesCifrado.TryLeerClave(opciones.Value.Clave, out var bytes) ? bytes : null;
    }

    public bool Disponible => _clave is not null;

    public string Cifrar(string texto)
    {
        var clave = ObtenerClave();
        var plano = Encoding.UTF8.GetBytes(texto);
        var resultado = new byte[LONGITUD_NONCE + LONGITUD_ETIQUETA + plano.Length];
        var nonce = resultado.AsSpan(0, LONGITUD_NONCE);
        var etiqueta = resultado.AsSpan(LONGITUD_NONCE, LONGITUD_ETIQUETA);
        var cifrado = resultado.AsSpan(LONGITUD_NONCE + LONGITUD_ETIQUETA);
        RandomNumberGenerator.Fill(nonce);
        using var aes = new AesGcm(clave, LONGITUD_ETIQUETA);
        aes.Encrypt(nonce, plano, cifrado, etiqueta);
        return Convert.ToBase64String(resultado);
    }

    public string Descifrar(string cifrado)
    {
        var clave = ObtenerClave();
        var datos = Convert.FromBase64String(cifrado);
        if (datos.Length < LONGITUD_NONCE + LONGITUD_ETIQUETA)
        {
            throw new ExcepcionSistema("El texto cifrado no es valido.");
        }

        var nonce = datos.AsSpan(0, LONGITUD_NONCE);
        var etiqueta = datos.AsSpan(LONGITUD_NONCE, LONGITUD_ETIQUETA);
        var texto = datos.AsSpan(LONGITUD_NONCE + LONGITUD_ETIQUETA);
        var plano = new byte[texto.Length];
        using var aes = new AesGcm(clave, LONGITUD_ETIQUETA);
        aes.Decrypt(nonce, texto, etiqueta, plano);
        return Encoding.UTF8.GetString(plano);
    }

    private byte[] ObtenerClave()
    {
        return _clave ?? throw new ExcepcionSistema("La clave de cifrado no esta configurada.");
    }
}
