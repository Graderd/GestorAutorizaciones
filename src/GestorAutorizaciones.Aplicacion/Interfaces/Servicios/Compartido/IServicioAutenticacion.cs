namespace GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;

public interface IServicioAutenticacion
{
    bool EsSistema { get; set; }
    bool EsUsuarioMaestro { get; }
    string UsuarioSistema { get; }
    string NombreUsuario { get; }
    string IdUsuario { get; }
    bool TienePermiso(string permiso);
    bool TienePermiso(string[] permisos);
}
