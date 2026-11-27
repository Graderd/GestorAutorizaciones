using System.Text.Json;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Dominio.Entidades.Seguridad;
using GestorAutorizaciones.Dominio.Enumerables;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Infraestructura.Auditoria;

public sealed class ConstructorRegistrosAuditoriaPruebas : IDisposable
{
    private static readonly DateTime _fecha = new(2026, 11, 27, 10, 0, 0, DateTimeKind.Utc);

    private readonly ContextoAplicacion _contexto;

    public ConstructorRegistrosAuditoriaPruebas()
    {
        var opciones = new DbContextOptionsBuilder<ContextoAplicacion>()
            .UseSqlServer("Server=127.0.0.1,1;Database=NoSeConecta;TrustServerCertificate=True")
            .Options;
        _contexto = new ContextoAplicacion(opciones, Substitute.For<IServicioAutenticacion>(), TimeProvider.System);
    }

    public void Dispose()
    {
        _contexto.Dispose();
    }

    [Fact]
    public void Crear_genera_registro_sin_valores_viejos()
    {
        var entidad = new TipoTelefono { Id = Guid.NewGuid(), Codigo = "MOV", Descripcion = "Movil" };
        _contexto.TipoTelefonos.Add(entidad);

        var registros = ConstructorRegistrosAuditoria.Construir(_contexto.ChangeTracker.Entries(), "u-1", _fecha);

        var registro = registros.ShouldHaveSingleItem();
        registro.Tipo.ShouldBe(TipoAuditoria.Crear);
        registro.IdUsuario.ShouldBe("u-1");
        registro.NombreTabla.ShouldBe("TipoTelefonos");
        registro.FechaHora.ShouldBe(_fecha);
        registro.ValoresViejos.ShouldBeNull();
        registro.ColumnasAfectadas.ShouldBeNull();
        registro.PrimaryKey.ShouldBe(entidad.Id.ToString());
        JsonDocument.Parse(registro.ValoresNuevos!).RootElement.GetProperty("Codigo").GetString().ShouldBe("MOV");
    }

    [Fact]
    public void Actualizar_lista_solo_columnas_cambiadas()
    {
        var entidad = new TipoTelefono { Id = Guid.NewGuid(), Codigo = "MOV", Descripcion = "Movil" };
        _contexto.TipoTelefonos.Attach(entidad);
        entidad.Descripcion = "Celular";
        _contexto.ChangeTracker.DetectChanges();

        var registros = ConstructorRegistrosAuditoria.Construir(_contexto.ChangeTracker.Entries(), "u-1", _fecha);

        var registro = registros.ShouldHaveSingleItem();
        registro.Tipo.ShouldBe(TipoAuditoria.Actualizar);
        registro.ColumnasAfectadas.ShouldBe(["Descripcion"]);
        JsonDocument.Parse(registro.ValoresViejos!).RootElement.GetProperty("Descripcion").GetString().ShouldBe("Movil");
        JsonDocument.Parse(registro.ValoresNuevos!).RootElement.GetProperty("Descripcion").GetString().ShouldBe("Celular");
    }

    [Fact]
    public void Excluye_campos_sensibles()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            UserName = "demo",
            PasswordHash = "hash-secreto",
            SecurityStamp = "sello-secreto"
        };
        _contexto.Users.Add(usuario);

        var registros = ConstructorRegistrosAuditoria.Construir(_contexto.ChangeTracker.Entries(), "u-1", _fecha);

        var json = registros.ShouldHaveSingleItem().ValoresNuevos!;
        json.ShouldContain("UserName");
        json.ShouldNotContain("PasswordHash");
        json.ShouldNotContain("SecurityStamp");
        json.ShouldNotContain("hash-secreto");
        json.ShouldNotContain("sello-secreto");
    }

    [Fact]
    public void Excluye_version_fila_y_hash_solicitud_de_autorizacion()
    {
        _contexto.Autorizaciones.Add(new Autorizacion
        {
            Id = Guid.NewGuid(),
            NumeroAutorizacion = "A-1",
            HashSolicitud = "hash-secreto",
            VersionFila = [1, 2, 3]
        });

        var registros = ConstructorRegistrosAuditoria.Construir(_contexto.ChangeTracker.Entries(), "u-1", _fecha);

        var json = registros.ShouldHaveSingleItem().ValoresNuevos!;
        json.ShouldContain("NumeroAutorizacion");
        json.ShouldNotContain("VersionFila");
        json.ShouldNotContain("HashSolicitud");
        json.ShouldNotContain("hash-secreto");
    }

    [Fact]
    public void Eliminar_genera_registro_solo_con_valores_viejos()
    {
        var entidad = new TipoTelefono { Id = Guid.NewGuid(), Codigo = "MOV", Descripcion = "Movil" };
        _contexto.TipoTelefonos.Attach(entidad);
        _contexto.TipoTelefonos.Remove(entidad);

        var registros = ConstructorRegistrosAuditoria.Construir(_contexto.ChangeTracker.Entries(), "u-1", _fecha);

        var registro = registros.ShouldHaveSingleItem();
        registro.Tipo.ShouldBe(TipoAuditoria.Eliminar);
        registro.ValoresNuevos.ShouldBeNull();
        registro.ValoresViejos.ShouldNotBeNull();
    }
}
