using System.Text.Json;
using GestorAutorizaciones.Dominio.Entidades.Auditoria;
using GestorAutorizaciones.Dominio.Enumerables;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;

public static class ConstructorRegistrosAuditoria
{
    private const string SEPARADOR_LLAVE = ",";

    private static readonly HashSet<string> _propiedadesExcluidas = new(StringComparer.Ordinal)
    {
        "VersionFila",
        "HashSolicitud",
        "PasswordHash",
        "SecurityStamp"
    };

    public static List<RegistroAuditoria> Construir(IEnumerable<EntityEntry> entradas, string idUsuario, DateTime fechaUtc)
    {
        return entradas.Select(entrada => ConstruirRegistro(entrada, idUsuario, fechaUtc)).ToList();
    }

    public static void ActualizarPrimaryKeys(IReadOnlyList<EntityEntry> entradas, IReadOnlyList<RegistroAuditoria> registros)
    {
        for (var i = 0; i < registros.Count; i++)
        {
            if (registros[i].Tipo == TipoAuditoria.Crear)
            {
                registros[i].PrimaryKey = LeerPrimaryKey(entradas[i]);
            }
        }
    }

    private static RegistroAuditoria ConstruirRegistro(EntityEntry entrada, string idUsuario, DateTime fechaUtc)
    {
        var registro = new RegistroAuditoria
        {
            IdUsuario = idUsuario,
            NombreTabla = entrada.Metadata.GetTableName() ?? entrada.Metadata.ClrType.Name,
            FechaHora = fechaUtc,
            PrimaryKey = LeerPrimaryKey(entrada)
        };

        switch (entrada.State)
        {
            case EntityState.Added:
                registro.Tipo = TipoAuditoria.Crear;
                registro.ValoresNuevos = Serializar(Valores(entrada, actuales: true));
                break;
            case EntityState.Deleted:
                registro.Tipo = TipoAuditoria.Eliminar;
                registro.ValoresViejos = Serializar(Valores(entrada, actuales: false));
                break;
            default:
                registro.Tipo = TipoAuditoria.Actualizar;
                registro.ValoresViejos = Serializar(Valores(entrada, actuales: false));
                registro.ValoresNuevos = Serializar(Valores(entrada, actuales: true));
                registro.ColumnasAfectadas = ColumnasCambiadas(entrada);
                break;
        }

        return registro;
    }

    private static IEnumerable<PropertyEntry> PropiedadesAuditables(EntityEntry entrada)
    {
        return entrada.Properties.Where(p => !EsExcluida(p.Metadata.Name));
    }

    private static bool EsExcluida(string nombre)
    {
        return _propiedadesExcluidas.Contains(nombre)
            || nombre.Contains("Contrasenia", StringComparison.OrdinalIgnoreCase);
    }

    private static Dictionary<string, object?> Valores(EntityEntry entrada, bool actuales)
    {
        return PropiedadesAuditables(entrada)
            .ToDictionary(p => p.Metadata.Name, p => actuales ? p.CurrentValue : p.OriginalValue);
    }

    private static List<string> ColumnasCambiadas(EntityEntry entrada)
    {
        return PropiedadesAuditables(entrada)
            .Where(p => !Equals(p.OriginalValue, p.CurrentValue))
            .Select(p => p.Metadata.Name)
            .ToList();
    }

    private static string LeerPrimaryKey(EntityEntry entrada)
    {
        var llave = entrada.Metadata.FindPrimaryKey();
        if (llave is null)
        {
            return string.Empty;
        }

        var valores = llave.Properties
            .Select(p => entrada.Property(p.Name))
            .Where(p => !p.IsTemporary)
            .Select(p => Convert.ToString(p.CurrentValue, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty);
        return string.Join(SEPARADOR_LLAVE, valores);
    }

    private static string Serializar(Dictionary<string, object?> valores)
    {
        return JsonSerializer.Serialize(valores);
    }
}
