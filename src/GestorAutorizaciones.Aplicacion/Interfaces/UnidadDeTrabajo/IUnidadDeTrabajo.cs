using System.Diagnostics.CodeAnalysis;

namespace GestorAutorizaciones.Aplicacion.Interfaces.UnidadDeTrabajo;

public interface IUnidadDeTrabajo
{
    void IniciarTransaccion();
    void Confirmar();
    void DeshacerTransaccion();
    int GuardarCambios();
    [SuppressMessage("Design", "CA1068:CancellationToken parameters must come last", Justification = "Firma definida por la arquitectura del proyecto")]
    Task<int> GuardarCambiosAsync(CancellationToken cancelacion = default, bool guardarLogsAuditorias = true);
    Task IniciarTransaccionAsync();
    bool ExisteTransaccionActiva();
    Task ConfirmarTransaccionAsync();
    Task DeshacerTransaccionAsync();
    Task EjecutarSqlDirectoAsync(string sql);
    Task<T> EjecutarEnTransaccionAsync<T>(Func<Task<T>> operacion, CancellationToken cancelacion);
    void DescartarCambios();
}
