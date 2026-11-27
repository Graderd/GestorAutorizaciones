using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;

namespace GestorAutorizaciones.Aplicacion.Utilidades;

public static class GeneradorHashSolicitud
{
    public static string Calcular(CrearAutorizacionComando comando)
    {
        var canonico = new
        {
            comando.IdAfiliado,
            comando.IdPrestador,
            comando.IdIntermediario,
            Detalles = comando.Detalles
                .OrderBy(d => d.IdServicio)
                .ThenBy(d => d.MontoReclamado)
                .Select(d => new
                {
                    d.IdServicio,
                    MontoReclamado = d.MontoReclamado.ToString("F2", CultureInfo.InvariantCulture)
                })
        };
        var bytes = JsonSerializer.SerializeToUtf8Bytes(canonico);
        return Convert.ToHexStringLower(SHA256.HashData(bytes));
    }
}
