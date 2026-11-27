using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.Interfaces.Repositorios.ARS;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Aplicacion.Utilidades;
using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using GestorAutorizaciones.Infraestructura.Persistencia.Repositorios;
using GestorAutorizaciones.Infraestructura.Persistencia.Repositorios.ARS;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.ARS;
using GestorAutorizaciones.Infraestructura.Persistencia.Servicios.Compartido;
using GestorAutorizaciones.Infraestructura.Persistencia.UnidadDeTrabajo;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.ARS;

[Collection("Sql")]
public sealed class CrearAutorizacionIntegracionPruebas(ContenedorSqlFixture fixture) : IDisposable
{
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

    private ContextoAplicacion Abrir(string cadena)
    {
        var opciones = new DbContextOptionsBuilder<ContextoAplicacion>().UseSqlServer(cadena).Options;
        var contexto = new ContextoAplicacion(opciones, new ServicioAutenticacionSistema(), TimeProvider.System);
        _contextos.Add(contexto);
        return contexto;
    }

    private CrearAutorizacionManejador CrearManejador(ContextoAplicacion contexto) => new(
        new RepositorioAutorizaciones(contexto),
        new ValidadorReferenciasAutorizacion(
            new RepositorioBase<Afiliado>(contexto),
            new RepositorioBase<Prestador>(contexto),
            new RepositorioBase<Intermediario>(contexto),
            new RepositorioBase<Servicio>(contexto),
            new RepositorioBase<TipoPrestadorTipoServicio>(contexto)),
        new UnidadDeTrabajo(contexto),
        new CalculadoraDistribucionMontos(new FabricaContextoPruebas(contexto.Database.GetConnectionString()!), _proveedor.GetRequiredService<HybridCache>()),
        Substitute.For<IPublicadorEventos>(),
        new ServicioAutenticacionSistema(),
        TimeProvider.System,
        new Mapper(ConfiguracionMapeos.Crear()));

    [Fact]
    public async Task Crea_persiste_y_repite_con_la_misma_clave()
    {
        var contextoInicial = await fixture.CrearContextoMigradoAsync();
        _contextos.Add(contextoInicial);
        var (comando, idContratante) = await SembrarAsync(contextoInicial);
        var cadena = contextoInicial.Database.GetConnectionString()!;

        var contextoA = Abrir(cadena);
        var creada = await new UnidadDeTrabajo(contextoA).EjecutarEnTransaccionAsync(
            () => CrearManejador(contextoA).Handle(comando, CancellationToken.None),
            CancellationToken.None);

        creada.EsRepetida.ShouldBeFalse();
        creada.Autorizacion.IdContratante.ShouldBe(idContratante);
        creada.Autorizacion.NumeroAutorizacion.ShouldStartWith("AUT-");
        creada.Autorizacion.NombreAfiliado.ShouldBe("Juan Perez");
        creada.Autorizacion.NombrePrestador.ShouldBe("Maria Diaz");
        creada.Autorizacion.Version.ShouldNotBeNullOrEmpty();
        creada.Autorizacion.MontoArsTotal.ShouldBe(700.39m);
        creada.Autorizacion.Detalles.Single().CodigoTipoServicio.ShouldBe("CONSULTA");

        var contextoB = Abrir(cadena);
        var repetida = await CrearManejador(contextoB).Handle(comando, CancellationToken.None);

        repetida.EsRepetida.ShouldBeTrue();
        repetida.Autorizacion.ShouldBeEquivalentTo(creada.Autorizacion);
        var contextoC = Abrir(cadena);
        (await contextoC.Autorizaciones.CountAsync()).ShouldBe(1);
        (await contextoC.AutorizacionesDetalle.CountAsync()).ShouldBe(1);
        (await contextoC.Afiliados.CountAsync()).ShouldBe(1);
        (await contextoC.Servicios.CountAsync()).ShouldBe(1);
    }

    [Fact]
    public async Task Carrera_por_clave_devuelve_la_ganadora()
    {
        var contextoInicial = await fixture.CrearContextoMigradoAsync();
        _contextos.Add(contextoInicial);
        var (comando, _) = await SembrarAsync(contextoInicial);
        var cadena = contextoInicial.Database.GetConnectionString()!;
        var ganadora = await CrearManejador(Abrir(cadena)).Handle(comando, CancellationToken.None);
        var contextoPerdedor = Abrir(cadena);
        var manejador = new CrearAutorizacionManejador(
            new RepositorioAutorizacionesSinPrimeraLectura(contextoPerdedor),
            new ValidadorReferenciasAutorizacion(
                new RepositorioBase<Afiliado>(contextoPerdedor),
                new RepositorioBase<Prestador>(contextoPerdedor),
                new RepositorioBase<Intermediario>(contextoPerdedor),
                new RepositorioBase<Servicio>(contextoPerdedor),
                new RepositorioBase<TipoPrestadorTipoServicio>(contextoPerdedor)),
            new UnidadDeTrabajo(contextoPerdedor),
            new CalculadoraDistribucionMontos(new FabricaContextoPruebas(contextoPerdedor.Database.GetConnectionString()!), _proveedor.GetRequiredService<HybridCache>()),
            Substitute.For<IPublicadorEventos>(),
            new ServicioAutenticacionSistema(),
            TimeProvider.System,
            new Mapper(ConfiguracionMapeos.Crear()));

        var resultado = await new UnidadDeTrabajo(contextoPerdedor).EjecutarEnTransaccionAsync(
            () => manejador.Handle(comando, CancellationToken.None),
            CancellationToken.None);

        resultado.EsRepetida.ShouldBeTrue();
        resultado.Autorizacion.Id.ShouldBe(ganadora.Autorizacion.Id);
        (await Abrir(cadena).Autorizaciones.CountAsync()).ShouldBe(1);
    }

    private sealed class RepositorioAutorizacionesSinPrimeraLectura(ContextoAplicacion contexto)
        : RepositorioAutorizaciones(contexto), IRepositorioAutorizaciones
    {
        private int _lecturas;

        public new Task<Autorizacion?> ObtenerPorClaveIdempotenciaAsync(Guid claveIdempotencia, CancellationToken cancelacion)
        {
            return ++_lecturas == 1 ? Task.FromResult<Autorizacion?>(null) : base.ObtenerPorClaveIdempotenciaAsync(claveIdempotencia, cancelacion);
        }
    }

    private static async Task<(CrearAutorizacionComando Comando, Guid IdContratante)> SembrarAsync(ContextoAplicacion contexto)
    {
        var tipoConsulta = new TipoServicio { Codigo = "CONSULTA", Descripcion = "Consulta" };
        var tipoMedico = new TipoPrestador { Codigo = "MEDICO", Descripcion = "Medico" };
        var contratante = new Contratante
        {
            NumeroContratante = "C-1",
            Contacto = new Contacto { EsPersona = false, Empresa = new Empresa { Nombre = "E1", RNC = "100000001", FechaConstitucion = new DateOnly(2000, 1, 1) } }
        };
        var afiliado = new Afiliado
        {
            NumeroAfiliado = "A-1",
            TipoAfiliado = new TipoAfiliado { Codigo = "TITULAR", Descripcion = "Titular" },
            Contratante = contratante,
            Persona = new Persona { Nombre = "Juan", Apellido = "Perez", NumeroDocumento = "00100000001", FechaNacimiento = new DateOnly(1985, 5, 5) }
        };
        var prestador = new Prestador
        {
            NumeroPrestador = "P-1",
            TipoPrestador = tipoMedico,
            Contacto = new Contacto { EsPersona = true, Persona = new Persona { Nombre = "Maria", Apellido = "Diaz", NumeroDocumento = "00100000002", FechaNacimiento = new DateOnly(1990, 1, 1) } }
        };
        var intermediario = new Intermediario
        {
            NumeroIntermediario = "I-1",
            Contacto = new Contacto { EsPersona = false, Empresa = new Empresa { Nombre = "E2", RNC = "100000002", FechaConstitucion = new DateOnly(2000, 1, 1) } }
        };
        var servicio = new Servicio { Codigo = "CON-001", Descripcion = "Consulta general", TipoServicio = tipoConsulta };
        contexto.AddRange(afiliado, prestador, intermediario, servicio);
        contexto.Add(new TipoPrestadorTipoServicio { TipoPrestador = tipoMedico, TipoServicio = tipoConsulta });
        contexto.Add(new ReglaDistribucion { PorcentajeArs = 70m, VigenteDesde = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc) });
        await contexto.SaveChangesAsync();

        var comando = new CrearAutorizacionComando(
            afiliado.Id,
            prestador.Id,
            intermediario.Id,
            [new DetalleSolicitudDto(servicio.Id, 1000.55m)],
            Guid.NewGuid());
        return (comando, contratante.Id);
    }
}
