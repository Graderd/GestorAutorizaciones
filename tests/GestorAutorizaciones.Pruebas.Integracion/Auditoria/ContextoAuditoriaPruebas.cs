using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Dominio.Entidades.Auditoria;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Dominio.Enumerables;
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
}
