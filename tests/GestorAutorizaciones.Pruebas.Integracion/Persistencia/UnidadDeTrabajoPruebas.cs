using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Entidades.Localidades;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Dominio.Excepciones;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using GestorAutorizaciones.Infraestructura.Persistencia.Repositorios;
using GestorAutorizaciones.Infraestructura.Persistencia.Repositorios.ARS;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using GestorAutorizaciones.Infraestructura.Persistencia.UnidadDeTrabajo;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.Persistencia;

[Collection("Sql")]
public class UnidadDeTrabajoPruebas(ContenedorSqlFixture fixture)
{
    [Fact]
    public async Task Transaccion_deshecha_no_persiste()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();
        var unidad = new UnidadDeTrabajo(contexto);
        var repositorio = new RepositorioBase<Pais>(contexto);

        await unidad.IniciarTransaccionAsync();
        unidad.ExisteTransaccionActiva().ShouldBeTrue();
        await repositorio.AgregarAsync(new Pais { Codigo = "1", Descripcion = "Uno" });
        await unidad.GuardarCambiosAsync();
        await unidad.DeshacerTransaccionAsync();
        unidad.DescartarCambios();

        unidad.ExisteTransaccionActiva().ShouldBeFalse();
        (await repositorio.ExisteAsync(x => x.Codigo == "1", CancellationToken.None)).ShouldBeFalse();
    }

    [Fact]
    public async Task EjecutarEnTransaccionAsync_confirma()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();
        var unidad = new UnidadDeTrabajo(contexto);
        var repositorio = new RepositorioBase<Pais>(contexto);

        var resultado = await unidad.EjecutarEnTransaccionAsync(async () =>
        {
            await repositorio.AgregarAsync(new Pais { Codigo = "2", Descripcion = "Dos" });
            await unidad.GuardarCambiosAsync();
            return 7;
        }, CancellationToken.None);

        resultado.ShouldBe(7);
        unidad.ExisteTransaccionActiva().ShouldBeFalse();
        unidad.DescartarCambios();
        (await repositorio.ExisteAsync(x => x.Codigo == "2", CancellationToken.None)).ShouldBeTrue();
    }

    [Fact]
    public async Task Falla_transitoria_en_transaccion_no_reejecuta_y_lanza_ExcepcionTransitoria()
    {
        await using var migrado = await fixture.CrearContextoMigradoAsync();
        var opciones = new DbContextOptionsBuilder<ContextoAplicacion>()
            .UseSqlServer(migrado.Database.GetConnectionString(), sql => sql.EnableRetryOnFailure(5, TimeSpan.FromMilliseconds(10), null))
            .Options;
        await using var contexto = new ContextoAplicacion(opciones, new ServicioAutenticacionSistema(), TimeProvider.System);
        var unidad = new UnidadDeTrabajo(contexto);
        var repositorio = new RepositorioBase<Pais>(contexto);
        var invocaciones = 0;

        var excepcion = await Should.ThrowAsync<ExcepcionTransitoria>(() => unidad.EjecutarEnTransaccionAsync<int>(async () =>
        {
            invocaciones++;
            await repositorio.AgregarAsync(new Pais { Codigo = "9", Descripcion = "Nueve" });
            await unidad.GuardarCambiosAsync();
            throw new TimeoutException("deadlock simulado");
        }, CancellationToken.None));

        invocaciones.ShouldBe(1);
        excepcion.Message.ShouldBe(MensajesValidacion.FALLA_TRANSITORIA_REINTENTE);
        excepcion.InnerException.ShouldBeOfType<TimeoutException>();
        unidad.ExisteTransaccionActiva().ShouldBeFalse();
        contexto.ChangeTracker.Entries().ShouldBeEmpty();
        (await repositorio.ExisteAsync(x => x.Codigo == "9", CancellationToken.None)).ShouldBeFalse();
    }

    [Fact]
    public async Task Duplicado_unico_lanza_ExcepcionConflicto_con_interna()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();
        var unidad = new UnidadDeTrabajo(contexto);
        var repositorio = new RepositorioBase<Pais>(contexto);
        await repositorio.AgregarAsync(new Pais { Codigo = "3", Descripcion = "Tres" });
        await unidad.GuardarCambiosAsync();
        await repositorio.AgregarAsync(new Pais { Codigo = "3", Descripcion = "Tres bis" });

        var excepcion = await Should.ThrowAsync<ExcepcionRegistroDuplicado>(() => unidad.GuardarCambiosAsync());

        excepcion.Message.ShouldBe(MensajesValidacion.REGISTRO_DUPLICADO);
        excepcion.InnerException.ShouldNotBeNull();
    }

    [Fact]
    public async Task Version_vieja_lanza_ExcepcionConflicto()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();
        var idAutorizacion = await CrearAutorizacionAsync(contexto);
        await using var contextoA = AbrirMismaBase(contexto);
        await using var contextoB = AbrirMismaBase(contexto);
        var repositorioA = new RepositorioAutorizaciones(contextoA);
        var copiaA = (await repositorioA.ObtenerConDetallesAsync(idAutorizacion, CancellationToken.None))!;
        var versionVieja = copiaA.VersionFila.ToArray();
        copiaA.MotivoInactivacion = "cambio A";
        await new UnidadDeTrabajo(contextoA).GuardarCambiosAsync();
        copiaA.VersionFila.ShouldNotBe(versionVieja);

        var repositorioB = new RepositorioAutorizaciones(contextoB);
        var copiaB = (await repositorioB.ObtenerConDetallesAsync(idAutorizacion, CancellationToken.None))!;
        copiaB.VersionFila.ShouldBe(copiaA.VersionFila);
        copiaB.MotivoInactivacion = "cambio B";
        repositorioB.EstablecerVersionOriginal(copiaB, versionVieja);
        var excepcion = await Should.ThrowAsync<ExcepcionConflicto>(() => new UnidadDeTrabajo(contextoB).GuardarCambiosAsync());

        excepcion.Message.ShouldBe(MensajesValidacion.AUTORIZACION_MODIFICADA_POR_OTRO);
    }

    private static ContextoAplicacion AbrirMismaBase(ContextoAplicacion origen)
    {
        var opciones = new DbContextOptionsBuilder<ContextoAplicacion>()
            .UseSqlServer(origen.Database.GetConnectionString())
            .Options;
        return new ContextoAplicacion(opciones, new ServicioAutenticacionSistema(), TimeProvider.System);
    }

    private static async Task<Guid> CrearAutorizacionAsync(ContextoAplicacion contexto)
    {
        var tipoAfiliado = new TipoAfiliado { Codigo = "TITULAR", Descripcion = "Titular" };
        var tipoPrestador = new TipoPrestador { Codigo = "MEDICO", Descripcion = "Medico" };
        var contratante = new Contratante
        {
            NumeroContratante = "C-1",
            Contacto = new Contacto { EsPersona = false, Empresa = new Empresa { Nombre = "E1", RNC = "100000001", FechaConstitucion = new DateOnly(2000, 1, 1) } }
        };
        var afiliado = new Afiliado
        {
            NumeroAfiliado = "A-1",
            TipoAfiliado = tipoAfiliado,
            Contratante = contratante,
            Persona = new Persona { Nombre = "N", Apellido = "A", NumeroDocumento = "00100000001", FechaNacimiento = new DateOnly(1985, 5, 5) }
        };
        var prestador = new Prestador
        {
            NumeroPrestador = "P-1",
            TipoPrestador = tipoPrestador,
            Contacto = new Contacto { EsPersona = true, Persona = new Persona { Nombre = "M", Apellido = "D", NumeroDocumento = "00100000002", FechaNacimiento = new DateOnly(1990, 1, 1) } }
        };
        var intermediario = new Intermediario
        {
            NumeroIntermediario = "I-1",
            Contacto = new Contacto { EsPersona = false, Empresa = new Empresa { Nombre = "E2", RNC = "100000002", FechaConstitucion = new DateOnly(2000, 1, 1) } }
        };
        contexto.AddRange(afiliado, prestador, intermediario);
        await contexto.SaveChangesAsync();

        var autorizacion = new Autorizacion
        {
            NumeroAutorizacion = "AUT-0000000001",
            IdAfiliado = afiliado.Id,
            IdPrestador = prestador.Id,
            IdIntermediario = intermediario.Id,
            IdContratante = contratante.Id,
            FechaAutorizacion = DateTime.UtcNow,
            ClaveIdempotencia = Guid.NewGuid(),
            HashSolicitud = new string('a', 64)
        };
        contexto.Autorizaciones.Add(autorizacion);
        await contexto.SaveChangesAsync();
        return autorizacion.Id;
    }
}
