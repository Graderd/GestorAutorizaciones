using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using GestorAutorizaciones.Dominio.Entidades.Auditoria;
using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Entidades.Comun;
using GestorAutorizaciones.Dominio.Entidades.Localidades;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Dominio.Entidades.Seguridad;
using MassTransit;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorAutorizaciones.Infraestructura.Persistencia.Contextos;

public partial class ContextoAplicacion(
    DbContextOptions<ContextoAplicacion> opciones,
    IServicioAutenticacion servicioAutenticacion,
    TimeProvider proveedorTiempo,
    IColaAuditoria? colaAuditoria = null,
    ILogger<ContextoAplicacion>? registrador = null) : IdentityDbContext<Usuario, Rol, Guid>(opciones)
{
    private const string ESQUEMA_MENSAJERIA = "Mensajeria";
    private const string ESPACIO_NOMBRES_MENSAJERIA = "MassTransit";

    private readonly List<RegistroAuditoria> _auditoriaPendiente = [];
    private readonly ILogger _registro = (ILogger?)registrador ?? NullLogger.Instance;

    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Contacto> Contactos => Set<Contacto>();
    public DbSet<TipoTelefono> TipoTelefonos => Set<TipoTelefono>();
    public DbSet<Telefono> Telefonos => Set<Telefono>();
    public DbSet<TipoDireccion> TipoDirecciones => Set<TipoDireccion>();
    public DbSet<Direccion> Direcciones => Set<Direccion>();
    public DbSet<Pais> Paises => Set<Pais>();
    public DbSet<Region> Regiones => Set<Region>();
    public DbSet<Provincia> Provincias => Set<Provincia>();
    public DbSet<Municipio> Municipios => Set<Municipio>();
    public DbSet<Distrito> Distritos => Set<Distrito>();
    public DbSet<Seccion> Secciones => Set<Seccion>();
    public DbSet<Barrio> Barrios => Set<Barrio>();
    public DbSet<SubBarrio> SubBarrios => Set<SubBarrio>();
    public DbSet<TipoAfiliado> TipoAfiliados => Set<TipoAfiliado>();
    public DbSet<Afiliado> Afiliados => Set<Afiliado>();
    public DbSet<Intermediario> Intermediarios => Set<Intermediario>();
    public DbSet<TipoPrestador> TiposPrestadores => Set<TipoPrestador>();
    public DbSet<Prestador> Prestadores => Set<Prestador>();
    public DbSet<Contratante> Contratantes => Set<Contratante>();
    public DbSet<TipoServicio> TiposServicios => Set<TipoServicio>();
    public DbSet<TipoPrestadorTipoServicio> TiposPrestadoresTiposServicios => Set<TipoPrestadorTipoServicio>();
    public DbSet<Servicio> Servicios => Set<Servicio>();
    public DbSet<ReglaDistribucion> ReglasDistribucion => Set<ReglaDistribucion>();
    public DbSet<Autorizacion> Autorizaciones => Set<Autorizacion>();
    public DbSet<AutorizacionDetalle> AutorizacionesDetalle => Set<AutorizacionDetalle>();
    public DbSet<Opcion> Opciones => Set<Opcion>();
    public DbSet<Funcion> Funciones => Set<Funcion>();
    public DbSet<Permiso> Permisos => Set<Permiso>();
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<EmpleadoUsuario> EmpleadosUsuarios => Set<EmpleadoUsuario>();
    public DbSet<HistorialSeeder> HistorialSeeders => Set<HistorialSeeder>();

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        AplicarAuditoria();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancelacion, bool guardarLogsAuditorias = true)
    {
        if (!guardarLogsAuditorias || colaAuditoria is null)
        {
            return await SaveChangesAsync(true, cancelacion);
        }

        ChangeTracker.DetectChanges();
        AplicarAuditoria();
        List<EntityEntry> entradas = [];
        List<RegistroAuditoria> registros = [];
        try
        {
            entradas = ChangeTracker.Entries()
                .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
                .Where(e => !EsEntidadMensajeria(e))
                .ToList();
            registros = ConstructorRegistrosAuditoria.Construir(
                entradas,
                servicioAutenticacion.IdUsuario,
                proveedorTiempo.GetUtcNow().UtcDateTime);
        }
        catch (Exception excepcion)
        {
            entradas = [];
            registros = [];
            RegistrarFallaAuditoria(excepcion);
        }

        var filas = await SaveChangesAsync(true, cancelacion);

        try
        {
            ConstructorRegistrosAuditoria.ActualizarPrimaryKeys(entradas, registros);
            _auditoriaPendiente.AddRange(registros);
        }
        catch (Exception excepcion)
        {
            RegistrarFallaAuditoria(excepcion);
        }

        if (Database.CurrentTransaction is null)
        {
            PublicarAuditoriaPendiente();
        }

        return filas;
    }

    public void PublicarAuditoriaPendiente()
    {
        var pendientes = _auditoriaPendiente.ToList();
        _auditoriaPendiente.Clear();
        foreach (var registro in pendientes)
        {
            try
            {
                colaAuditoria?.Encolar(registro);
            }
            catch (Exception excepcion)
            {
                RegistrarFallaAuditoria(excepcion);
            }
        }
    }

    public void DescartarAuditoriaPendiente()
    {
        _auditoriaPendiente.Clear();
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "No se pudo generar o encolar la auditoria; la operacion continua.")]
    private partial void RegistrarFallaAuditoria(Exception excepcion);

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        AplicarAuditoria();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ContextoAplicacion).Assembly);
        builder.HasSequence<long>("SecuenciaAutorizaciones", "ARS").StartsAt(1).IncrementsBy(1);
        builder.AddTransactionalOutboxEntities(entidad => entidad.ToTable(entidad.Metadata.ClrType.Name, ESQUEMA_MENSAJERIA));
        ConfigurarIdentity(builder);
        AplicarRestriccionDeBorrado(builder);
    }

    private static void ConfigurarColumnasAuditoria<T>(EntityTypeBuilder<T> entidad, string tabla)
        where T : class, IEntidadAuditable
    {
        entidad.Property(x => x.CreadoPor).HasColumnType("nvarchar(256)").IsRequired();
        entidad.Property(x => x.FechaCreacion)
            .HasColumnType("datetime2(7)")
            .HasDefaultValueSql("SYSUTCDATETIME()", $"DF_{tabla}_FechaCreacion");
        entidad.Property(x => x.UltimaActualizacionPor).HasColumnType("nvarchar(256)");
        entidad.Property(x => x.UltimaFechaActualizacion).HasColumnType("datetime2(7)");
        entidad.Property(x => x.Activo)
            .HasDefaultValue(true, $"DF_{tabla}_Activo")
            .HasSentinel(true);
    }

    private static void ConfigurarIdentity(ModelBuilder builder)
    {
        builder.Entity<Usuario>(e =>
        {
            e.ToTable("Usuarios", "Seguridad");
            ConfigurarColumnasAuditoria(e, "Usuarios");
            e.Property(x => x.UserName).HasColumnName("NombreUsuario");
            e.Property(x => x.NormalizedUserName).HasColumnName("NombreUsuarioNormalizado");
            e.Property(x => x.Email).HasColumnName("CorreoElectronico");
            e.Property(x => x.NormalizedEmail).HasColumnName("CorreoElectronicoNormalizado");
            e.Property(x => x.EmailConfirmed).HasColumnName("CorreoConfirmado");
            e.Property(x => x.PasswordHash).HasColumnName("HashContrasenia");
            e.Property(x => x.SecurityStamp).HasColumnName("SelloSeguridad");
            e.Property(x => x.ConcurrencyStamp).HasColumnName("SelloConcurrencia");
            e.Property(x => x.PhoneNumber).HasColumnName("NumeroTelefono");
            e.Property(x => x.PhoneNumberConfirmed).HasColumnName("TelefonoConfirmado");
            e.Property(x => x.TwoFactorEnabled).HasColumnName("DobleFactorHabilitado");
            e.Property(x => x.LockoutEnd).HasColumnName("FinBloqueo");
            e.Property(x => x.LockoutEnabled).HasColumnName("BloqueoHabilitado");
            e.Property(x => x.AccessFailedCount).HasColumnName("IntentosFallidos");
        });
        builder.Entity<Rol>(e =>
        {
            e.ToTable("Roles", "Seguridad");
            ConfigurarColumnasAuditoria(e, "Roles");
            e.Property(x => x.Name).HasColumnName("Nombre");
            e.Property(x => x.NormalizedName).HasColumnName("NombreNormalizado");
            e.Property(x => x.ConcurrencyStamp).HasColumnName("SelloConcurrencia");
        });
        builder.Entity<IdentityUserRole<Guid>>(e =>
        {
            e.ToTable("UsuariosRoles", "Seguridad");
            e.Property(x => x.UserId).HasColumnName("IdUsuario");
            e.Property(x => x.RoleId).HasColumnName("IdRol");
        });
        builder.Entity<IdentityRoleClaim<Guid>>(e =>
        {
            e.ToTable("RolesClaims", "Seguridad");
            e.Property(x => x.RoleId).HasColumnName("IdRol");
            e.Property(x => x.ClaimType).HasColumnName("TipoClaim");
            e.Property(x => x.ClaimValue).HasColumnName("ValorClaim");
        });
        builder.Entity<IdentityUserClaim<Guid>>(e =>
        {
            e.ToTable("UsuariosClaims", "Seguridad");
            e.Property(x => x.UserId).HasColumnName("IdUsuario");
            e.Property(x => x.ClaimType).HasColumnName("TipoClaim");
            e.Property(x => x.ClaimValue).HasColumnName("ValorClaim");
        });
        builder.Entity<IdentityUserLogin<Guid>>(e =>
        {
            e.ToTable("UsuariosLogins", "Seguridad");
            e.Property(x => x.UserId).HasColumnName("IdUsuario");
            e.Property(x => x.LoginProvider).HasColumnName("ProveedorLogin");
            e.Property(x => x.ProviderKey).HasColumnName("LlaveProveedor");
            e.Property(x => x.ProviderDisplayName).HasColumnName("NombreProveedor");
        });
        builder.Entity<IdentityUserToken<Guid>>(e =>
        {
            e.ToTable("UsuariosTokens", "Seguridad");
            e.Property(x => x.UserId).HasColumnName("IdUsuario");
            e.Property(x => x.LoginProvider).HasColumnName("ProveedorLogin");
            e.Property(x => x.Name).HasColumnName("Nombre");
            e.Property(x => x.Value).HasColumnName("Valor");
        });
    }

    private static void AplicarRestriccionDeBorrado(ModelBuilder builder)
    {
        var relaciones = builder.Model.GetEntityTypes()
            .Where(t => t.ClrType.Namespace?.StartsWith("GestorAutorizaciones", StringComparison.Ordinal) == true)
            .SelectMany(t => t.GetForeignKeys());

        foreach (var relacion in relaciones)
        {
            var esDetalle = relacion.DeclaringEntityType.ClrType == typeof(AutorizacionDetalle)
                && relacion.PrincipalEntityType.ClrType == typeof(Autorizacion);
            relacion.DeleteBehavior = esDetalle ? DeleteBehavior.Cascade : DeleteBehavior.Restrict;
        }
    }

    private static bool EsEntidadMensajeria(EntityEntry entrada)
    {
        return entrada.Metadata.ClrType.Namespace?.StartsWith(ESPACIO_NOMBRES_MENSAJERIA, StringComparison.Ordinal) == true;
    }

    private void AplicarAuditoria()
    {
        var ahora = proveedorTiempo.GetUtcNow().UtcDateTime;
        var usuario = servicioAutenticacion.NombreUsuario;

        foreach (var entrada in ChangeTracker.Entries<IEntidadAuditable>())
        {
            if (entrada.State == EntityState.Added)
            {
                entrada.Entity.CreadoPor = usuario;
                entrada.Entity.FechaCreacion = ahora;
            }
            else if (entrada.State == EntityState.Modified)
            {
                entrada.Property(e => e.CreadoPor).IsModified = false;
                entrada.Property(e => e.FechaCreacion).IsModified = false;
                entrada.Entity.UltimaActualizacionPor = usuario;
                entrada.Entity.UltimaFechaActualizacion = ahora;
            }
        }
    }
}
