using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Dominio.Entidades.Auditoria;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Dominio.Enumerables;
using GestorAutorizaciones.Infraestructura.Persistencia.UnidadDeTrabajo;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using NSubstitute;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.Auditoria;

[Collection("Sql")]
public sealed class ContextoAuditoriaPruebas(ContenedorSqlFixture fixture)
{
    [Fact]
    public async Task Guardar_con_guardarLogsAuditorias_false_no_encola()
    {
        var cola = Substitute.For<IColaAuditoria>();
        await using var contexto = await fixture.CrearContextoMigradoAsync(colaAuditoria: cola);
        contexto.TipoTelefonos.Add(new TipoTelefono { Codigo = "AUD1", Descripcion = "Sin auditoria" });

        await contexto.SaveChangesAsync(CancellationToken.None, guardarLogsAuditorias: false);

        cola.DidNotReceive().Encolar(Arg.Any<RegistroAuditoria>());
    }

    [Fact]
    public async Task Guardar_con_guardarLogsAuditorias_true_encola_con_primary_key_generada()
    {
        var registros = new List<RegistroAuditoria>();
        var cola = Substitute.For<IColaAuditoria>();
        cola.Encolar(Arg.Do<RegistroAuditoria>(registros.Add)).Returns(true);
        await using var contexto = await fixture.CrearContextoMigradoAsync(colaAuditoria: cola);
        var entidad = new TipoTelefono { Codigo = "AUD2", Descripcion = "Con auditoria" };
        contexto.TipoTelefonos.Add(entidad);

        await contexto.SaveChangesAsync(CancellationToken.None);

        var registro = registros.ShouldHaveSingleItem();
        registro.Tipo.ShouldBe(TipoAuditoria.Crear);
        registro.PrimaryKey.ShouldBe(entidad.Id.ToString());
        registro.PrimaryKey.ShouldNotBe(Guid.Empty.ToString());
    }

    [Fact]
    public async Task Falla_al_construir_auditoria_no_rompe_el_guardado()
    {
        var cola = Substitute.For<IColaAuditoria>();
        var autenticacion = Substitute.For<IServicioAutenticacion>();
        autenticacion.IdUsuario.Returns(_ => throw new InvalidOperationException("falla"));
        autenticacion.NombreUsuario.Returns("prueba");
        await using var contexto = await fixture.CrearContextoMigradoAsync(autenticacion, colaAuditoria: cola);
        contexto.TipoTelefonos.Add(new TipoTelefono { Codigo = "AUD3", Descripcion = "Falla" });

        var filas = await contexto.SaveChangesAsync(CancellationToken.None);

        filas.ShouldBe(1);
        cola.DidNotReceive().Encolar(Arg.Any<RegistroAuditoria>());
    }

    [Fact]
    public async Task Transaccion_deshecha_no_encola_auditoria()
    {
        var cola = Substitute.For<IColaAuditoria>();
        await using var contexto = await fixture.CrearContextoMigradoAsync(colaAuditoria: cola);
        var unidad = new UnidadDeTrabajo(contexto);

        await unidad.IniciarTransaccionAsync();
        contexto.TipoTelefonos.Add(new TipoTelefono { Codigo = "AUD4", Descripcion = "Rollback" });
        await unidad.GuardarCambiosAsync();
        cola.DidNotReceive().Encolar(Arg.Any<RegistroAuditoria>());
        await unidad.DeshacerTransaccionAsync();
        unidad.DescartarCambios();

        cola.DidNotReceive().Encolar(Arg.Any<RegistroAuditoria>());
    }

    [Fact]
    public async Task Transaccion_confirmada_encola_auditoria_una_vez()
    {
        var cola = Substitute.For<IColaAuditoria>();
        await using var contexto = await fixture.CrearContextoMigradoAsync(colaAuditoria: cola);
        var unidad = new UnidadDeTrabajo(contexto);

        await unidad.IniciarTransaccionAsync();
        contexto.TipoTelefonos.Add(new TipoTelefono { Codigo = "AUD5", Descripcion = "Commit" });
        await unidad.GuardarCambiosAsync();
        cola.DidNotReceive().Encolar(Arg.Any<RegistroAuditoria>());
        await unidad.ConfirmarTransaccionAsync();

        cola.Received(1).Encolar(Arg.Any<RegistroAuditoria>());
    }

    [Fact]
    public async Task EjecutarEnTransaccion_encola_solo_tras_confirmar()
    {
        var cola = Substitute.For<IColaAuditoria>();
        await using var contexto = await fixture.CrearContextoMigradoAsync(colaAuditoria: cola);
        var unidad = new UnidadDeTrabajo(contexto);

        await unidad.EjecutarEnTransaccionAsync(async () =>
        {
            contexto.TipoTelefonos.Add(new TipoTelefono { Codigo = "AUD6", Descripcion = "Estrategia" });
            await unidad.GuardarCambiosAsync();
            cola.DidNotReceive().Encolar(Arg.Any<RegistroAuditoria>());
            return 1;
        }, CancellationToken.None);

        cola.Received(1).Encolar(Arg.Any<RegistroAuditoria>());
    }
}
