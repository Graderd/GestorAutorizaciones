using GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using GestorAutorizaciones.Aplicacion.Eventos.ARS;
using GestorAutorizaciones.Aplicacion.Interfaces.Repositorios;
using GestorAutorizaciones.Aplicacion.Interfaces.Repositorios.ARS;
using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.ARS;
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

public class ActualizarAutorizacionManejadorPruebas
{
    private static readonly DateTime AHORA = new(2026, 11, 26, 15, 30, 0, DateTimeKind.Utc);
    private static readonly DateTime FECHA_ORIGINAL = new(2026, 10, 1, 9, 0, 0, DateTimeKind.Utc);
    private const string USUARIO = "operador1";

    private readonly IRepositorioAutorizaciones _repositorioAutorizaciones = Substitute.For<IRepositorioAutorizaciones>();
    private readonly IRepositorioBase<Afiliado> _repositorioAfiliados = Substitute.For<IRepositorioBase<Afiliado>>();
    private readonly IRepositorioBase<Prestador> _repositorioPrestadores = Substitute.For<IRepositorioBase<Prestador>>();
    private readonly IRepositorioBase<Intermediario> _repositorioIntermediarios = Substitute.For<IRepositorioBase<Intermediario>>();
    private readonly IRepositorioBase<Servicio> _repositorioServicios = Substitute.For<IRepositorioBase<Servicio>>();
    private readonly IRepositorioBase<TipoPrestadorTipoServicio> _repositorioCompatibilidades = Substitute.For<IRepositorioBase<TipoPrestadorTipoServicio>>();
    private readonly IUnidadDeTrabajo _unidadDeTrabajo = Substitute.For<IUnidadDeTrabajo>();
    private readonly ICalculadoraDistribucionMontos _calculadora = Substitute.For<ICalculadoraDistribucionMontos>();
    private readonly IPublicadorEventos _publicador = Substitute.For<IPublicadorEventos>();
    private readonly IServicioAutenticacion _servicioAutenticacion = Substitute.For<IServicioAutenticacion>();
    private readonly FakeTimeProvider _proveedorTiempo = new(new DateTimeOffset(AHORA));

    private readonly TipoServicio _tipoConsulta = new() { Id = Guid.NewGuid(), Codigo = CodigosTiposServicios.CONSULTA, Descripcion = "Consulta" };
    private readonly TipoPrestador _tipoMedico = new() { Id = Guid.NewGuid(), Codigo = CodigosTiposPrestadores.MEDICO, Descripcion = "Medico" };
    private readonly Contratante _contratante = new() { Id = Guid.NewGuid(), NumeroContratante = "C-1" };
    private readonly Intermediario _intermediario = new() { Id = Guid.NewGuid(), NumeroIntermediario = "I-1" };
    private readonly Afiliado _afiliado;
    private readonly Prestador _medico;
    private readonly Prestador _otroMedico;
    private readonly Servicio _consulta;
    private readonly Autorizacion _autorizacion;
    private readonly byte[] _version = [1, 2, 3, 4, 5, 6, 7, 8];

    public ActualizarAutorizacionManejadorPruebas()
    {
        _afiliado = new Afiliado
        {
            Id = Guid.NewGuid(),
            NumeroAfiliado = "AF-0001",
            IdContratante = _contratante.Id,
            Contratante = _contratante,
            Persona = new Persona { Nombre = "Juan", Apellido = "Perez" }
        };
        _medico = CrearMedico("P-1", "Maria");
        _otroMedico = CrearMedico("P-2", "Pedro");
        _consulta = new Servicio { Id = Guid.NewGuid(), Codigo = "CON-001", Descripcion = "Consulta general", IdTipoServicio = _tipoConsulta.Id, TipoServicio = _tipoConsulta };
        _autorizacion = new Autorizacion
        {
            Id = Guid.NewGuid(),
            NumeroAutorizacion = "AUT-0000000042",
            IdAfiliado = _afiliado.Id,
            IdPrestador = _medico.Id,
            IdIntermediario = _intermediario.Id,
            IdContratante = _contratante.Id,
            FechaAutorizacion = FECHA_ORIGINAL,
            VersionFila = _version,
            Afiliado = _afiliado,
            Prestador = _medico,
            Intermediario = _intermediario,
            Contratante = _contratante
        };
        _autorizacion.ReemplazarDetalles([(_consulta.Id, new ReglaDistribucion { PorcentajeArs = 70m }.Calcular(1000m))]);
        foreach (var detalle in _autorizacion.Detalles)
        {
            detalle.Servicio = _consulta;
        }

        _servicioAutenticacion.NombreUsuario.Returns(USUARIO);
        _repositorioAutorizaciones.ObtenerConDetallesAsync(_autorizacion.Id, Arg.Any<CancellationToken>()).Returns(_autorizacion);
        _repositorioPrestadores.ObtenerPorIdAsync(_medico.Id, Arg.Any<RepositorioFiltroBase<Prestador>?>()).Returns(_medico);
        _repositorioPrestadores.ObtenerPorIdAsync(_otroMedico.Id, Arg.Any<RepositorioFiltroBase<Prestador>?>()).Returns(_otroMedico);
        _repositorioIntermediarios.ObtenerPorIdAsync(_intermediario.Id, Arg.Any<RepositorioFiltroBase<Intermediario>?>()).Returns(_intermediario);
        _repositorioServicios.ObtenerListado(Arg.Any<RepositorioFiltroBase<Servicio>>()).Returns([_consulta]);
        _repositorioCompatibilidades.ObtenerListado(Arg.Any<RepositorioFiltroBase<TipoPrestadorTipoServicio>>()).Returns(
        [
            new TipoPrestadorTipoServicio { IdTipoPrestador = _tipoMedico.Id, IdTipoServicio = _tipoConsulta.Id }
        ]);
        var regla = new ReglaDistribucion { PorcentajeArs = 50m };
        _calculadora.CalcularAsync(Arg.Any<Guid>(), Arg.Any<decimal>(), Arg.Any<DateTime>(), Arg.Any<CancellationToken>())
            .Returns(ci => regla.Calcular(ci.ArgAt<decimal>(1)));
    }

    private Prestador CrearMedico(string numero, string nombre) => new()
    {
        Id = Guid.NewGuid(),
        NumeroPrestador = numero,
        IdTipoPrestador = _tipoMedico.Id,
        TipoPrestador = _tipoMedico,
        Contacto = new Contacto { EsPersona = true, Persona = new Persona { Nombre = nombre, Apellido = "Diaz" } }
    };

    private ActualizarAutorizacionManejador CrearManejador() => new(
        _repositorioAutorizaciones,
        new ValidadorReferenciasAutorizacion(
            _repositorioAfiliados,
            _repositorioPrestadores,
            _repositorioIntermediarios,
            _repositorioServicios,
            _repositorioCompatibilidades),
        _unidadDeTrabajo,
        _calculadora,
        _publicador,
        _servicioAutenticacion,
        _proveedorTiempo,
        new Mapper(ConfiguracionMapeos.Crear()));

    private ActualizarAutorizacionComando Comando(Guid? id = null, Guid? idPrestador = null, decimal monto = 200m) =>
        new(id ?? _autorizacion.Id, idPrestador ?? _otroMedico.Id, _intermediario.Id, [new DetalleSolicitudDto(_consulta.Id, monto)], _version);

    [Fact]
    public async Task Actualiza_y_establece_la_version_original_antes_de_guardar()
    {
        var dto = await CrearManejador().Handle(Comando(monto: 200m), CancellationToken.None);

        _autorizacion.IdPrestador.ShouldBe(_otroMedico.Id);
        _autorizacion.MontoReclamadoTotal.ShouldBe(200m);
        _autorizacion.MontoArsTotal.ShouldBe(100m);
        dto.NombrePrestador.ShouldBe("Pedro Diaz");
        dto.Detalles.Single().CodigoServicio.ShouldBe("CON-001");
        Received.InOrder(() =>
        {
            _repositorioAutorizaciones.EstablecerVersionOriginal(_autorizacion, _version);
            _repositorioAutorizaciones.MarcarModificada(_autorizacion);
            _unidadDeTrabajo.GuardarCambiosAsync(Arg.Any<CancellationToken>(), Arg.Any<bool>());
        });
    }

    [Fact]
    public async Task Actualizar_recalcula_con_regla_de_la_fecha_original()
    {
        await CrearManejador().Handle(Comando(), CancellationToken.None);

        await _calculadora.Received(1).CalcularAsync(_tipoConsulta.Id, 200m, FECHA_ORIGINAL, Arg.Any<CancellationToken>());
        await _calculadora.DidNotReceive().CalcularAsync(Arg.Any<Guid>(), Arg.Any<decimal>(), AHORA, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Actualizar_inactiva_lanza_conflicto()
    {
        _autorizacion.Activo = false;

        var excepcion = await Should.ThrowAsync<ExcepcionConflicto>(() => CrearManejador().Handle(Comando(), CancellationToken.None));

        excepcion.Message.ShouldBe(MensajesValidacion.AUTORIZACION_INACTIVA_NO_EDITABLE);
        await _unidadDeTrabajo.DidNotReceive().GuardarCambiosAsync(Arg.Any<CancellationToken>(), Arg.Any<bool>());
    }

    [Fact]
    public async Task Actualizar_inexistente_lanza_no_encontrado()
    {
        var excepcion = await Should.ThrowAsync<ExcepcionNoEncontrado>(() => CrearManejador().Handle(Comando(id: Guid.NewGuid()), CancellationToken.None));

        excepcion.Message.ShouldBe(MensajesValidacion.AUTORIZACION_NO_EXISTE);
        await _unidadDeTrabajo.DidNotReceive().GuardarCambiosAsync(Arg.Any<CancellationToken>(), Arg.Any<bool>());
    }

    [Fact]
    public async Task Actualizar_publica_evento()
    {
        AutorizacionActualizada? evento = null;
        _publicador.PublicarAsync(Arg.Do<AutorizacionActualizada>(e => evento = e), Arg.Any<CancellationToken>()).Returns(Task.CompletedTask);

        await CrearManejador().Handle(Comando(), CancellationToken.None);

        evento.ShouldNotBeNull();
        evento.IdAutorizacion.ShouldBe(_autorizacion.Id);
        evento.NumeroAutorizacion.ShouldBe("AUT-0000000042");
        evento.IdPrestador.ShouldBe(_otroMedico.Id);
        evento.MontoReclamadoTotal.ShouldBe(200m);
        evento.MontoArsTotal.ShouldBe(100m);
        evento.MontoAfiliadoTotal.ShouldBe(100m);
        evento.Activo.ShouldBeTrue();
        evento.FechaUtc.ShouldBe(AHORA);
        evento.Usuario.ShouldBe(USUARIO);
        Received.InOrder(() =>
        {
            _publicador.PublicarAsync(Arg.Any<AutorizacionActualizada>(), Arg.Any<CancellationToken>());
            _unidadDeTrabajo.GuardarCambiosAsync(Arg.Any<CancellationToken>(), Arg.Any<bool>());
        });
    }

    [Fact]
    public async Task Actualizar_no_cambia_afiliado_ni_numero()
    {
        await CrearManejador().Handle(Comando(), CancellationToken.None);

        _autorizacion.IdAfiliado.ShouldBe(_afiliado.Id);
        _autorizacion.IdContratante.ShouldBe(_contratante.Id);
        _autorizacion.NumeroAutorizacion.ShouldBe("AUT-0000000042");
        _autorizacion.FechaAutorizacion.ShouldBe(FECHA_ORIGINAL);
        await _repositorioAfiliados.DidNotReceive().ObtenerPorIdAsync(Arg.Any<Guid>(), Arg.Any<RepositorioFiltroBase<Afiliado>?>());
        await _repositorioAutorizaciones.DidNotReceive().GenerarNumeroAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Actualizar_con_prestador_inexistente_lanza_validacion()
    {
        var excepcion = await Should.ThrowAsync<ExcepcionValidacion>(() => CrearManejador().Handle(Comando(idPrestador: Guid.NewGuid()), CancellationToken.None));

        excepcion.Errores["IdPrestador"].ShouldBe([MensajesValidacion.PRESTADOR_NO_EXISTE]);
        excepcion.Errores.ContainsKey("IdAfiliado").ShouldBeFalse();
    }
}
