using GestorAutorizaciones.Aplicacion.Interfaces.Repositorios;
using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Infraestructura.Persistencia.Repositorios;
using GestorAutorizaciones.Infraestructura.Persistencia.Repositorios.ARS;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using GestorAutorizaciones.Infraestructura.Persistencia.UnidadDeTrabajo;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.Persistencia;

[Collection("Sql")]
public class RepositorioBasePruebas(ContenedorSqlFixture fixture)
{
    [Fact]
    public async Task ObtenerListado_filtra_ordena_y_pagina()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();
        var repositorio = new RepositorioBase<TipoServicio>(contexto);
        await repositorio.AgregarMuchosAsync(
        [
            new TipoServicio { Codigo = "C5", Descripcion = "Cinco" },
            new TipoServicio { Codigo = "C1", Descripcion = "Uno" },
            new TipoServicio { Codigo = "C3", Descripcion = "Tres" },
            new TipoServicio { Codigo = "C2", Descripcion = "Dos" },
            new TipoServicio { Codigo = "C4", Descripcion = "Cuatro" }
        ]);
        await contexto.SaveChangesAsync();

        var resultado = await repositorio.ObtenerListado(new RepositorioFiltroBase<TipoServicio>
        {
            Filtro = x => x.Codigo.StartsWith('C'),
            Orden = q => q.OrderBy(x => x.Codigo),
            IndicePagina = 2,
            ElementosPorPagina = 2
        });

        resultado.Select(x => x.Codigo).ShouldBe(["C3", "C4"]);
    }

    [Fact]
    public async Task ObtenerPorIdAsync_aplica_inclusiones()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();
        var tipo = new TipoServicio { Codigo = "CONSULTA", Descripcion = "Consulta" };
        var servicio = new Servicio { Codigo = "PEDIATRIA", Descripcion = "Pediatria", TipoServicio = tipo };
        contexto.Servicios.Add(servicio);
        await contexto.SaveChangesAsync();
        contexto.ChangeTracker.Clear();
        var repositorio = new RepositorioBase<Servicio>(contexto);

        var sin = await repositorio.ObtenerPorIdAsync(servicio.Id);
        var con = await repositorio.ObtenerPorIdAsync(servicio.Id, new RepositorioFiltroBase<Servicio>
        {
            Inclusiones = [x => x.TipoServicio]
        });

        sin.ShouldNotBeNull();
        sin.TipoServicio.ShouldBeNull();
        con.ShouldNotBeNull();
        con.TipoServicio.ShouldNotBeNull();
        con.TipoServicio.Codigo.ShouldBe("CONSULTA");
    }

    [Fact]
    public async Task Actualizar_copia_valores()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();
        var repositorio = new RepositorioBase<TipoServicio>(contexto);
        var original = await repositorio.AgregarAsync(new TipoServicio { Codigo = "A", Descripcion = "Vieja" });
        await contexto.SaveChangesAsync();

        var resultado = repositorio.Actualizar(original, new TipoServicio { Codigo = "A", Descripcion = "Nueva" });
        await contexto.SaveChangesAsync();

        resultado.ShouldBeSameAs(original);
        resultado.Id.ShouldNotBe(Guid.Empty);
        contexto.ChangeTracker.Clear();
        (await repositorio.ObtenerPorIdAsync(original.Id))!.Descripcion.ShouldBe("Nueva");
    }

    [Fact]
    public async Task Actualizar_entidad_desconectada_persiste()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();
        var repositorio = new RepositorioBase<TipoServicio>(contexto);
        var agregado = await repositorio.AgregarAsync(new TipoServicio { Codigo = "A", Descripcion = "Vieja" });
        await contexto.SaveChangesAsync();
        contexto.ChangeTracker.Clear();
        var desconectada = (await repositorio.ObtenerPorIdAsync(agregado.Id))!;
        var creadoPor = desconectada.CreadoPor;
        var fechaCreacion = desconectada.FechaCreacion;

        repositorio.Actualizar(desconectada, new TipoServicio { Codigo = "A", Descripcion = "Nueva" });
        await new UnidadDeTrabajo(contexto).GuardarCambiosAsync();

        await using var otro = await AbrirMismaBaseAsync(contexto);
        var recargada = (await new RepositorioBase<TipoServicio>(otro).ObtenerPorIdAsync(agregado.Id))!;
        recargada.Descripcion.ShouldBe("Nueva");
        recargada.CreadoPor.ShouldBe(creadoPor);
        recargada.FechaCreacion.ShouldBe(fechaCreacion);
        recargada.UltimaFechaActualizacion.ShouldNotBeNull();
    }

    [Fact]
    public async Task ObtenerListado_paginado_sin_orden_usa_orden_por_Id()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();
        var repositorio = new RepositorioBase<TipoServicio>(contexto);
        await repositorio.AgregarMuchosAsync(Enumerable.Range(1, 5)
            .Select(i => new TipoServicio { Codigo = "P" + i, Descripcion = "D" }).ToArray());
        await contexto.SaveChangesAsync();

        var pagina1 = await repositorio.ObtenerListado(new RepositorioFiltroBase<TipoServicio> { IndicePagina = 1, ElementosPorPagina = 3 });
        var pagina2 = await repositorio.ObtenerListado(new RepositorioFiltroBase<TipoServicio> { IndicePagina = 2, ElementosPorPagina = 3 });

        pagina1.Count().ShouldBe(3);
        pagina2.Count().ShouldBe(2);
        pagina1.Concat(pagina2).Select(x => x.Id).Distinct().Count().ShouldBe(5);
    }

    private static Task<ContextoAplicacion> AbrirMismaBaseAsync(ContextoAplicacion origen)
    {
        var opciones = new DbContextOptionsBuilder<ContextoAplicacion>().UseSqlServer(origen.Database.GetConnectionString()).Options;
        return Task.FromResult(new ContextoAplicacion(opciones, new ServicioAutenticacionSistema(), TimeProvider.System));
    }

    [Fact]
    public async Task Eliminar_por_id_elimina()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();
        var repositorio = new RepositorioBase<TipoServicio>(contexto);
        var tipo = await repositorio.AgregarAsync(new TipoServicio { Codigo = "A", Descripcion = "X" });
        await contexto.SaveChangesAsync();
        contexto.ChangeTracker.Clear();

        repositorio.Eliminar(tipo.Id);
        await contexto.SaveChangesAsync();

        (await repositorio.ExisteAsync(x => x.Id == tipo.Id, CancellationToken.None)).ShouldBeFalse();
    }

    [Fact]
    public async Task GenerarNumeroAsync_es_secuencial_y_con_formato()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();
        var repositorio = new RepositorioAutorizaciones(contexto);

        var primero = await repositorio.GenerarNumeroAsync(CancellationToken.None);
        var segundo = await repositorio.GenerarNumeroAsync(CancellationToken.None);

        primero.ShouldMatch(@"^AUT-\d{10}$");
        segundo.ShouldMatch(@"^AUT-\d{10}$");
        string.CompareOrdinal(segundo, primero).ShouldBeGreaterThan(0);
    }
}
