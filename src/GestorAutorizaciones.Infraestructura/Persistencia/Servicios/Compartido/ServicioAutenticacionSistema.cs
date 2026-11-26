using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;

public class ServicioAutenticacionSistema : IServicioAutenticacion
{
    public bool EsSistema { get; set; } = true;
    public bool EsUsuarioMaestro => false;
    public string UsuarioSistema => "Sistema";
    public string NombreUsuario => "Sistema";
    public string IdUsuario => "0";

    public bool TienePermiso(string permiso)
    {
        return false;
    }

    public bool TienePermiso(string[] permisos)
    {
        return false;
    }
}
