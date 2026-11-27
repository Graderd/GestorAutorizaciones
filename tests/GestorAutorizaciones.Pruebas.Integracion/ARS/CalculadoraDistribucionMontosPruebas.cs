using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Excepciones;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.ARS;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.ARS;

[Collection("Sql")]
public sealed class CalculadoraDistribucionMontosPruebas(ContenedorSqlFixture fixture) : IDisposable
{
    private static readonly DateTime FECHA = new(2026, 11, 26, 12, 0, 0, DateTimeKind.Utc);

    private readonly ServiceProvider _proveedor = new ServiceCollection().AddHybridCache().Services.BuildServiceProvider();

    private readonly List<ContextoAplicacion> _contextos = [];

    public void Dispose()
    {
        foreach (var contexto in _contextos)
        {
            contexto.Dispose();
        }

        _proveedor.Dispose();
    }

    private async Task<(ContextoAplicacion Contexto, TipoServicio Consulta, TipoServicio Analisis)> PrepararAsync(params ReglaDistribucion[] reglas)
    {
        var contexto = await fixture.CrearContextoMigradoAsync();
        _contextos.Add(contexto);
        var consulta = new TipoServicio { Codigo = CodigosTiposServicios.CONSULTA, Descripcion = "Consulta" };
        var analisis = new TipoServicio { Codigo = CodigosTiposServicios.ANALISIS, Descripcion = "Analisis" };
        contexto.TiposServicios.AddRange(consulta, analisis);
        await contexto.SaveChangesAsync();
        foreach (var regla in reglas)
        {
            if (regla.IdTipoServicio == Guid.Empty)
            {
                regla.IdTipoServicio = consulta.Id;
            }
        }

        contexto.ReglasDistribucion.AddRange(reglas);
        await contexto.SaveChangesAsync();
        return (contexto, consulta, analisis);
    }

    private CalculadoraDistribucionMontos Crear(ContextoAplicacion contexto) =>
        new(new FabricaContextoPruebas(contexto.Database.GetConnectionString()!), _proveedor.GetRequiredService<HybridCache>());

    private static ReglaDistribucion General(decimal porcentaje, DateTime desde, DateTime? hasta = null) =>
        new() { PorcentajeArs = porcentaje, IdTipoServicio = null, VigenteDesde = desde, VigenteHasta = hasta };

    private static ReglaDistribucion DeConsulta(decimal porcentaje, DateTime desde, DateTime? hasta = null) =>
        new() { PorcentajeArs = porcentaje, IdTipoServicio = Guid.Empty, VigenteDesde = desde, VigenteHasta = hasta };

    [Fact]
    public async Task Usa_regla_general_70()
    {
        var (contexto, consulta, _) = await PrepararAsync(General(70m, new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc)));

        var distribucion = await Crear(contexto).CalcularAsync(consulta.Id, 1000m, FECHA, CancellationToken.None);

        distribucion.ShouldBe(new DistribucionMonto(1000m, 70m, 700m, 300m));
    }

    [Fact]
    public async Task Regla_por_tipo_gana_a_la_general()
    {
        var (contexto, consulta, analisis) = await PrepararAsync(
            General(70m, new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)),
            DeConsulta(90m, new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc)));
        var calculadora = Crear(contexto);

        var deConsulta = await calculadora.CalcularAsync(consulta.Id, 100m, FECHA, CancellationToken.None);
        var deAnalisis = await calculadora.CalcularAsync(analisis.Id, 100m, FECHA, CancellationToken.None);

        deConsulta.PorcentajeArs.ShouldBe(90m);
        deAnalisis.PorcentajeArs.ShouldBe(70m);
    }

    [Fact]
    public async Task Empate_gana_VigenteDesde_mas_reciente()
    {
        var (contexto, consulta, _) = await PrepararAsync(
            DeConsulta(80m, new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)),
            DeConsulta(85m, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)),
            DeConsulta(99m, new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc)),
            DeConsulta(50m, new DateTime(2010, 1, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc)));

        var distribucion = await Crear(contexto).CalcularAsync(consulta.Id, 100m, FECHA, CancellationToken.None);

        distribucion.PorcentajeArs.ShouldBe(85m);
    }

    [Fact]
    public async Task Regla_inactiva_se_ignora()
    {
        var inactiva = DeConsulta(95m, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        inactiva.Activo = false;
        var (contexto, consulta, _) = await PrepararAsync(General(70m, new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc)), inactiva);

        var distribucion = await Crear(contexto).CalcularAsync(consulta.Id, 100m, FECHA, CancellationToken.None);

        distribucion.PorcentajeArs.ShouldBe(70m);
    }

    [Fact]
    public async Task Sin_regla_lanza_ExcepcionSistema()
    {
        var (contexto, consulta, analisis) = await PrepararAsync(
            DeConsulta(80m, new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc)));
        var calculadora = Crear(contexto);

        var futura = await Should.ThrowAsync<ExcepcionSistema>(() => calculadora.CalcularAsync(consulta.Id, 100m, FECHA, CancellationToken.None));
        var otroTipo = await Should.ThrowAsync<ExcepcionSistema>(() => calculadora.CalcularAsync(analisis.Id, 100m, FECHA, CancellationToken.None));

        futura.Message.ShouldBe(MensajesValidacion.SIN_REGLA_DISTRIBUCION);
        otroTipo.Message.ShouldBe(MensajesValidacion.SIN_REGLA_DISTRIBUCION);
    }
}
