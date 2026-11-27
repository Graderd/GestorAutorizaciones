using GestorAutorizaciones.Aplicacion.Interfaces.UnidadDeTrabajo;
using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Excepciones;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace GestorAutorizaciones.Infraestructura.Persistencia.UnidadDeTrabajo;

public class UnidadDeTrabajo(ContextoAplicacion contexto) : IUnidadDeTrabajo
{
    private const int ERROR_INDICE_UNICO = 2601;
    private const int ERROR_RESTRICCION_UNICA = 2627;

    public void IniciarTransaccion()
    {
        if (!ExisteTransaccionActiva())
        {
            contexto.Database.BeginTransaction();
        }
    }

    public void Confirmar()
    {
        contexto.Database.CurrentTransaction?.Commit();
        contexto.PublicarAuditoriaPendiente();
    }

    public void DeshacerTransaccion()
    {
        contexto.Database.CurrentTransaction?.Rollback();
        contexto.DescartarAuditoriaPendiente();
    }

    public int GuardarCambios()
    {
        try
        {
            return contexto.SaveChanges();
        }
        catch (DbUpdateConcurrencyException excepcion)
        {
            throw new ExcepcionConflicto(MensajesValidacion.AUTORIZACION_MODIFICADA_POR_OTRO, excepcion);
        }
        catch (DbUpdateException excepcion) when (EsViolacionUnica(excepcion))
        {
            throw new ExcepcionConflicto(MensajesValidacion.REGISTRO_DUPLICADO, excepcion);
        }
    }

    public async Task<int> GuardarCambiosAsync(CancellationToken cancelacion = default, bool guardarLogsAuditorias = true)
    {
        try
        {
            return await contexto.SaveChangesAsync(cancelacion, guardarLogsAuditorias);
        }
        catch (DbUpdateConcurrencyException excepcion)
        {
            throw new ExcepcionConflicto(MensajesValidacion.AUTORIZACION_MODIFICADA_POR_OTRO, excepcion);
        }
        catch (DbUpdateException excepcion) when (EsViolacionUnica(excepcion))
        {
            throw new ExcepcionConflicto(MensajesValidacion.REGISTRO_DUPLICADO, excepcion);
        }
    }

    public async Task IniciarTransaccionAsync()
    {
        if (!ExisteTransaccionActiva())
        {
            await contexto.Database.BeginTransactionAsync();
        }
    }

    public bool ExisteTransaccionActiva()
    {
        return contexto.Database.CurrentTransaction is not null;
    }

    public async Task ConfirmarTransaccionAsync()
    {
        if (contexto.Database.CurrentTransaction is { } transaccion)
        {
            await transaccion.CommitAsync();
            contexto.PublicarAuditoriaPendiente();
        }
    }

    public async Task DeshacerTransaccionAsync()
    {
        if (contexto.Database.CurrentTransaction is { } transaccion)
        {
            await transaccion.RollbackAsync();
            contexto.DescartarAuditoriaPendiente();
        }
    }

    public async Task EjecutarSqlDirectoAsync(string sql)
    {
        await contexto.Database.ExecuteSqlRawAsync(sql);
    }

    public async Task<T> EjecutarEnTransaccionAsync<T>(Func<Task<T>> operacion, CancellationToken cancelacion)
    {
        if (ExisteTransaccionActiva())
        {
            return await operacion();
        }

        var estrategia = contexto.Database.CreateExecutionStrategy();
        return await estrategia.ExecuteAsync(() => EjecutarUnaVezAsync(operacion, cancelacion));
    }

    public void DescartarCambios()
    {
        contexto.ChangeTracker.Clear();
        contexto.DescartarAuditoriaPendiente();
    }

    private async Task<T> EjecutarUnaVezAsync<T>(Func<Task<T>> operacion, CancellationToken cancelacion)
    {
        contexto.DescartarAuditoriaPendiente();
        await using var transaccion = await contexto.Database.BeginTransactionAsync(cancelacion);
        try
        {
            var resultado = await operacion();
            await transaccion.CommitAsync(cancelacion);
            contexto.PublicarAuditoriaPendiente();
            return resultado;
        }
        catch (Exception excepcion) when (new DetectorFallosTransitorios(contexto).EsTransitorio(excepcion))
        {
            await DeshacerSinPropagarAsync(transaccion);
            DescartarCambios();
            throw new ExcepcionTransitoria(MensajesValidacion.FALLA_TRANSITORIA_REINTENTE, excepcion);
        }
        catch
        {
            contexto.DescartarAuditoriaPendiente();
            throw;
        }
    }

    private static async Task DeshacerSinPropagarAsync(IDbContextTransaction transaccion)
    {
        try
        {
            await transaccion.RollbackAsync(CancellationToken.None);
        }
        catch (Exception excepcion) when (excepcion is SqlException or InvalidOperationException or TimeoutException)
        {
            return;
        }
    }

    private static bool EsViolacionUnica(DbUpdateException excepcion)
    {
        return excepcion.InnerException is SqlException { Number: ERROR_INDICE_UNICO or ERROR_RESTRICCION_UNICA };
    }
}
