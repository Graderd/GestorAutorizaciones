using GestorAutorizaciones.Dominio.Entidades.Seguridad;
using Microsoft.AspNetCore.Identity;

namespace GestorAutorizaciones.Seeders;

public static class GeneradorHashContrasenia
{
    public static string Generar(string contrasenia)
    {
        var hasher = new PasswordHasher<Usuario>();
        return hasher.HashPassword(new Usuario(), contrasenia);
    }
}
