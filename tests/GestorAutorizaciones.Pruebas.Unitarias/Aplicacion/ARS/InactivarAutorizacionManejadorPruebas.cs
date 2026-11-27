using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;
using GestorAutorizaciones.Aplicacion.Eventos.ARS;
using GestorAutorizaciones.Aplicacion.Interfaces.Repositorios.ARS;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Aplicacion.Interfaces.UnidadDeTrabajo;
using GestorAutorizaciones.Aplicacion.Utilidades;
using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Dominio.Excepciones;
using MapsterMapper;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Aplicacion.ARS;

public class InactivarAutorizacionManejadorPruebas
{
    private static readonly DateTime AHORA = new(2026, 11, 26, 15, 30, 0, DateTimeKind.Utc);
    private const string USUARIO = "operador1";
    private const string MOTIVO = "Solicitud duplicada";

    private readonly IRepositorioAutorizaciones _repositorioAutorizaciones = Substitute.For<IRepositorioAutorizaciones>();
    private readonly IUnidadDeTrabajo _unidadDeTrabajo = Substitute.For<IUnidadDeTrabajo>();
    private readonly IPublicadorEventos _publicador = Substitute.For<IPublicadorEventos>();
    private readonly IServicioAutenticacion _servicioAutenticacion = Substitute.For<IServicioAutenticacion>();
    private readonly FakeTimeProvider _proveedorTiempo = new(new DateTimeOffset(AHORA));
    private readonly Autorizacion _autorizacion;
    private readonly byte[] _version = [8, 7, 6, 5, 4, 3, 2, 1];

    public InactivarAutorizacionManejadorPruebas()
    {
        var tipo = new TipoServicio { Id = Guid.NewGuid(), Codigo = CodigosTiposServicios.CONSULTA, Descripcion = "Consulta" };
        var servicio = new Servicio { Id = Guid.NewGuid(), Codigo = "CON-001", Descripcion = "Consulta", IdTipoServicio = tipo.Id, TipoServicio = tipo };
        var afiliado = new Afiliado { Id = Guid.NewGuid(), NumeroAfiliado = "AF-1", Persona = new Persona { Nombre = "Juan", Apellido = "Perez" } };
        var prestador = new Prestador
        {
            Id = Guid.NewGuid(),
            Contacto = new Contacto { EsPersona = true, Persona = new Persona { Nombre = "Maria", Apellido = "Diaz" } }
        };
        _autorizacion = new Autorizacion
        {
            Id = Guid.NewGuid(),
            NumeroAutorizacion = "AUT-0000000042",
            IdAfiliado = afiliado.Id,
            IdPrestador = prestador.Id,
            IdContratante = Guid.NewGuid(),
            VersionFila = _version,
            Afiliado = afiliado,
            Prestador = prestador
        };
        _autorizacion.ReemplazarDetalles([(servicio.Id, new ReglaDistribucion { PorcentajeArs = 70m }.Calcular(1000m))]);
        foreach (var detalle in _autorizacion.Detalles)
        {
            detalle.Servicio = servicio;
        }

        _servicioAutenticacion.NombreUsuario.Returns(USUARIO);
        _repositorioAutorizaciones.ObtenerConDetallesAsync(_autorizacion.Id, Arg.Any<CancellationToken>()).Returns(_autorizacion);
    }

    private InactivarAutorizacionManejador CrearManejador() => new(
        _repositorioAutorizaciones,
        _unidadDeTrabajo,
        _publicador,
        _servicioAutenticacion,
        _proveedorTiempo,
        new Mapper(ConfiguracionMapeos.Crear()));

    [Fact]
    public async Task Inactiva_y_guarda_con_version_original()
    {
        var dto = await CrearManejador().Handle(new InactivarAutorizacionComando(_autorizacion.Id, MOTIVO, _version), CancellationToken.None);

        _autorizacion.Activo.ShouldBeFalse();
        _autorizacion.MotivoInactivacion.ShouldBe(MOTIVO);
        _autorizacion.FechaInactivacion.ShouldBe(AHORA);
        dto.Activo.ShouldBeFalse();
        Received.InOrder(() =>
        {
            _repositorioAutorizaciones.EstablecerVersionOriginal(_autorizacion, _version);
            _repositorioAutorizaciones.MarcarModificada(_autorizacion);
            _unidadDeTrabajo.GuardarCambiosAsync(Arg.Any<CancellationToken>(), Arg.Any<bool>());
        });
    }

    [Fact]
    public async Task Inactivar_ya_inactiva_lanza_conflicto()
    {
        _autorizacion.Activo = false;

        var excepcion = await Should.ThrowAsync<ExcepcionConflicto>(
            () => CrearManejador().Handle(new InactivarAutorizacionComando(_autorizacion.Id, MOTIVO, _version), CancellationToken.None));

        excepcion.Message.ShouldBe(MensajesValidacion.AUTORIZACION_YA_INACTIVA);
        await _unidadDeTrabajo.DidNotReceive().GuardarCambiosAsync(Arg.Any<CancellationToken>(), Arg.Any<bool>());
    }

    [Fact]
    public async Task Inactivar_inexistente_lanza_no_encontrado()
    {
        await Should.ThrowAsync<ExcepcionNoEncontrado>(
            () => CrearManejador().Handle(new InactivarAutorizacionComando(Guid.NewGuid(), MOTIVO, _version), CancellationToken.None));
    }

    [Fact]
    public async Task Inactivar_publica_evento_con_motivo()
    {
        AutorizacionInactivada? evento = null;
        _publicador.PublicarAsync(Arg.Do<AutorizacionInactivada>(e => evento = e), Arg.Any<CancellationToken>()).Returns(Task.CompletedTask);

        await CrearManejador().Handle(new InactivarAutorizacionComando(_autorizacion.Id, MOTIVO, _version), CancellationToken.None);

        evento.ShouldNotBeNull();
        evento.IdAutorizacion.ShouldBe(_autorizacion.Id);
        evento.NumeroAutorizacion.ShouldBe("AUT-0000000042");
        evento.Motivo.ShouldBe(MOTIVO);
        evento.Activo.ShouldBeFalse();
        evento.FechaUtc.ShouldBe(AHORA);
        evento.Usuario.ShouldBe(USUARIO);
        evento.MontoReclamadoTotal.ShouldBe(1000m);
    }
}
