using GestorAutorizaciones.Dominio.Entidades.Auditoria;

namespace GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;

public interface IColaAuditoria
{
    bool Encolar(RegistroAuditoria registro);
    bool Encolar(RegistroTraficoHttp registro);
}
