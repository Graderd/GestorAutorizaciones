using GestorAutorizaciones.Dominio.Constantes.Permisos.ARS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace GestorAutorizaciones.Infraestructura.Hubs;

[Authorize(Policy = PermisosAutorizaciones.VER)]
public sealed class HubAutorizaciones : Hub
{
    public const string RUTA = "/hubs/autorizaciones";
    public const string AUTORIZACION_CREADA = "AutorizacionCreada";
    public const string AUTORIZACION_ACTUALIZADA = "AutorizacionActualizada";
    public const string AUTORIZACION_INACTIVADA = "AutorizacionInactivada";
}
