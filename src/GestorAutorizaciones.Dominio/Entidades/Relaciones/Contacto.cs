using GestorAutorizaciones.Dominio.Entidades.Comun;

namespace GestorAutorizaciones.Dominio.Entidades.Relaciones;

public class Contacto : EntidadBase<Guid>
{
    public Guid? IdPersona { get; set; }
    public Guid? IdEmpresa { get; set; }
    public bool EsPersona { get; set; }
    public Persona? Persona { get; set; }
    public Empresa? Empresa { get; set; }
}
