using Microsoft.AspNetCore.Authorization;

namespace GestorAutorizaciones.Infraestructura.Interceptores;

public class RequisitoPermiso(string permiso) : IAuthorizationRequirement
{
    public string Permiso { get; } = permiso;
}
