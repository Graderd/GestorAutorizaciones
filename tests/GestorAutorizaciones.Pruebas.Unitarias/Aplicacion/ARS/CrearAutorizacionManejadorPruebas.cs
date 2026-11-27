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
using NSubstitute.ExceptionExtensions;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Unitarias.Aplicacion.ARS;

public class CrearAutorizacionManejadorPruebas
{
    private static readonly DateTime AHORA = new(2026, 11, 26, 15, 30, 0, DateTimeKind.Utc);
    private const string NUMERO = "AUT-0000000001";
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
    private readonly TipoServicio _tipoMedicamento = new() { Id = Guid.NewGuid(), Codigo = CodigosTiposServicios.MEDICAMENTO, Descripcion = "Medicamento" };
    private readonly TipoPrestador _tipoMedico = new() { Id = Guid.NewGuid(), Codigo = CodigosTiposPrestadores.MEDICO, Descripcion = "Medico" };
    private readonly TipoPrestador _tipoFarmacia = new() { Id = Guid.NewGuid(), Codigo = CodigosTiposPrestadores.FARMACIA, Descripcion = "Farmacia" };
    private readonly Contratante _contratante = new() { Id = Guid.NewGuid(), NumeroContratante = "C-1" };
    private readonly Intermediario _intermediario = new() { Id = Guid.NewGuid(), NumeroIntermediario = "I-1" };
    private readonly Afiliado _afiliado;
    private readonly Prestador _medico;
    private readonly Prestador _farmacia;
    private readonly Servicio _consulta;
    private readonly Servicio _medicamento;

    public CrearAutorizacionManejadorPruebas()
    {
        _afiliado = new Afiliado
        {
            Id = Guid.NewGuid(),
            NumeroAfiliado = "AF-0001",
            IdContratante = _contratante.Id,
            Contratante = _contratante,
            Persona = new Persona { Nombre = "Juan", Apellido = "Perez" }
        };
        _medico = new Prestador
        {
            Id = Guid.NewGuid(),
            NumeroPrestador = "P-1",
            IdTipoPrestador = _tipoMedico.Id,
            TipoPrestador = _tipoMedico,
            Contacto = new Contacto { EsPersona = true, Persona = new Persona { Nombre = "Maria", Apellido = "Diaz" } }
        };
        _farmacia = new Prestador
        {
            Id = Guid.NewGuid(),
            NumeroPrestador = "P-2",
            IdTipoPrestador = _tipoFarmacia.Id,
            TipoPrestador = _tipoFarmacia,
            Contacto = new Contacto { EsPersona = false, Empresa = new Empresa { Nombre = "Farmacia Central" } }
        };
        _consulta = new Servicio { Id = Guid.NewGuid(), Codigo = "CON-001", Descripcion = "Consulta general", IdTipoServicio = _tipoConsulta.Id, TipoServicio = _tipoConsulta };
        _medicamento = new Servicio { Id = Guid.NewGuid(), Codigo = "MED-001", Descripcion = "Acetaminofen", IdTipoServicio = _tipoMedicamento.Id, TipoServicio = _tipoMedicamento };

        _servicioAutenticacion.NombreUsuario.Returns(USUARIO);
        _repositorioAutorizaciones.GenerarNumeroAsync(Arg.Any<CancellationToken>()).Returns(NUMERO);
        _repositorioAutorizaciones.AgregarAsync(Arg.Any<Autorizacion>()).Returns(ci => ci.Arg<Autorizacion>());
        _repositorioAfiliados.ObtenerPorIdAsync(_afiliado.Id, Arg.Any<RepositorioFiltroBase<Afiliado>?>()).Returns(_afiliado);
        _repositorioPrestadores.ObtenerPorIdAsync(_medico.Id, Arg.Any<RepositorioFiltroBase<Prestador>?>()).Returns(_medico);
        _repositorioPrestadores.ObtenerPorIdAsync(_farmacia.Id, Arg.Any<RepositorioFiltroBase<Prestador>?>()).Returns(_farmacia);
        _repositorioIntermediarios.ObtenerPorIdAsync(_intermediario.Id, Arg.Any<RepositorioFiltroBase<Intermediario>?>()).Returns(_intermediario);
        _repositorioServicios.ObtenerListado(Arg.Any<RepositorioFiltroBase<Servicio>>()).Returns([_consulta, _medicamento]);
        _repositorioCompatibilidades.ObtenerListado(Arg.Any<RepositorioFiltroBase<TipoPrestadorTipoServicio>>()).Returns(
        [
            new TipoPrestadorTipoServicio { IdTipoPrestador = _tipoMedico.Id, IdTipoServicio = _tipoConsulta.Id },
            new TipoPrestadorTipoServicio { IdTipoPrestador = _tipoFarmacia.Id, IdTipoServicio = _tipoMedicamento.Id }
        ]);
        var regla = new ReglaDistribucion { PorcentajeArs = 70m };
        _calculadora.CalcularAsync(Arg.Any<Guid>(), Arg.Any<decimal>(), Arg.Any<DateTime>(), Arg.Any<CancellationToken>())
            .Returns(ci => regla.Calcular(ci.ArgAt<decimal>(1)));
    }

    private CrearAutorizacionManejador CrearManejador() => new(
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

    private CrearAutorizacionComando Comando(Guid idPrestador, params DetalleSolicitudDto[] detalles) =>
        new(_afiliado.Id, idPrestador, _intermediario.Id, detalles.ToList(), Guid.NewGuid());

    private CrearAutorizacionComando ComandoConsulta(decimal monto = 1000m) =>
        Comando(_medico.Id, new DetalleSolicitudDto(_consulta.Id, monto));

    private Autorizacion AutorizacionExistente(CrearAutorizacionComando comando, string hash)
    {
        var autorizacion = new Autorizacion
        {
            Id = Guid.NewGuid(),
            NumeroAutorizacion = "AUT-0000000099",
            IdAfiliado = _afiliado.Id,
            IdPrestador = _medico.Id,
            IdIntermediario = _intermediario.Id,
            IdContratante = _contratante.Id,
            FechaAutorizacion = AHORA.AddMinutes(-5),
            ClaveIdempotencia = comando.ClaveIdempotencia,
            HashSolicitud = hash,
            VersionFila = [1, 2, 3, 4, 5, 6, 7, 8],
            Afiliado = _afiliado,
            Prestador = _medico,
            Intermediario = _intermediario,
            Contratante = _contratante
        };
        autorizacion.ReemplazarDetalles([(_consulta.Id, new ReglaDistribucion { PorcentajeArs = 70m }.Calcular(1000m))]);
        foreach (var detalle in autorizacion.Detalles)
        {
            detalle.Servicio = _consulta;
        }

        return autorizacion;
    }

    [Fact]
    public async Task Crea_con_totales_y_contratante_del_afiliado()
    {
        var comando = ComandoConsulta(1000.55m);
        Autorizacion? agregada = null;
        _repositorioAutorizaciones.AgregarAsync(Arg.Do<Autorizacion>(a => agregada = a)).Returns(ci => ci.Arg<Autorizacion>());

        var resultado = await CrearManejador().Handle(comando, CancellationToken.None);

        resultado.EsRepetida.ShouldBeFalse();
        agregada.ShouldNotBeNull();
        agregada.Id.ShouldNotBe(Guid.Empty);
        agregada.IdContratante.ShouldBe(_contratante.Id);
        agregada.NumeroAutorizacion.ShouldBe(NUMERO);
        agregada.FechaAutorizacion.ShouldBe(AHORA);
        agregada.ClaveIdempotencia.ShouldBe(comando.ClaveIdempotencia);
        agregada.HashSolicitud.ShouldBe(GeneradorHashSolicitud.Calcular(comando));
        agregada.MontoReclamadoTotal.ShouldBe(1000.55m);
        agregada.MontoArsTotal.ShouldBe(700.39m);
        agregada.MontoAfiliadoTotal.ShouldBe(300.16m);
        await _unidadDeTrabajo.Received(1).GuardarCambiosAsync(Arg.Any<CancellationToken>(), Arg.Any<bool>());
        await _calculadora.Received(1).CalcularAsync(_tipoConsulta.Id, 1000.55m, AHORA, Arg.Any<CancellationToken>());

        var dto = resultado.Autorizacion;
        dto.Id.ShouldBe(agregada.Id);
        dto.NumeroAutorizacion.ShouldBe(NUMERO);
        dto.IdContratante.ShouldBe(_contratante.Id);
        dto.NumeroAfiliado.ShouldBe("AF-0001");
        dto.NombreAfiliado.ShouldBe("Juan Perez");
        dto.NombrePrestador.ShouldBe("Maria Diaz");
        dto.MontoArsTotal.ShouldBe(700.39m);
        dto.Activo.ShouldBeTrue();
        dto.Detalles.Count.ShouldBe(1);
        dto.Detalles[0].IdServicio.ShouldBe(_consulta.Id);
        dto.Detalles[0].CodigoServicio.ShouldBe("CON-001");
        dto.Detalles[0].DescripcionServicio.ShouldBe("Consulta general");
        dto.Detalles[0].CodigoTipoServicio.ShouldBe(CodigosTiposServicios.CONSULTA);
        dto.Detalles[0].PorcentajeCobertura.ShouldBe(70m);
        dto.Detalles[0].MontoAfiliado.ShouldBe(300.16m);
    }

    [Fact]
    public async Task Prestador_empresa_usa_nombre_de_empresa()
    {
        var comando = Comando(_farmacia.Id, new DetalleSolicitudDto(_medicamento.Id, 50m));

        var resultado = await CrearManejador().Handle(comando, CancellationToken.None);

        resultado.Autorizacion.NombrePrestador.ShouldBe("Farmacia Central");
        resultado.Autorizacion.Detalles.Single().CodigoTipoServicio.ShouldBe(CodigosTiposServicios.MEDICAMENTO);
    }

    [Fact]
    public async Task Publica_AutorizacionCreada()
    {
        var comando = ComandoConsulta();
        AutorizacionCreada? evento = null;
        _publicador.PublicarAsync(Arg.Do<AutorizacionCreada>(e => evento = e), Arg.Any<CancellationToken>()).Returns(Task.CompletedTask);

        var resultado = await CrearManejador().Handle(comando, CancellationToken.None);

        evento.ShouldNotBeNull();
        evento.IdAutorizacion.ShouldBe(resultado.Autorizacion.Id);
        evento.NumeroAutorizacion.ShouldBe(NUMERO);
        evento.IdAfiliado.ShouldBe(_afiliado.Id);
        evento.IdPrestador.ShouldBe(_medico.Id);
        evento.IdContratante.ShouldBe(_contratante.Id);
        evento.MontoReclamadoTotal.ShouldBe(1000m);
        evento.MontoArsTotal.ShouldBe(700m);
        evento.MontoAfiliadoTotal.ShouldBe(300m);
        evento.Activo.ShouldBeTrue();
        evento.FechaUtc.ShouldBe(AHORA);
        evento.Usuario.ShouldBe(USUARIO);
        Received.InOrder(() =>
        {
            _publicador.PublicarAsync(Arg.Any<AutorizacionCreada>(), Arg.Any<CancellationToken>());
            _unidadDeTrabajo.GuardarCambiosAsync(Arg.Any<CancellationToken>(), Arg.Any<bool>());
        });
    }

    [Fact]
    public async Task Afiliado_inexistente_lanza_validacion()
    {
        var comando = new CrearAutorizacionComando(Guid.NewGuid(), _medico.Id, _intermediario.Id, [new DetalleSolicitudDto(_consulta.Id, 10m)], Guid.NewGuid());

        var excepcion = await Should.ThrowAsync<ExcepcionValidacion>(() => CrearManejador().Handle(comando, CancellationToken.None));

        excepcion.Errores.Keys.ShouldBe(["IdAfiliado"]);
        excepcion.Errores["IdAfiliado"].ShouldBe([MensajesValidacion.AFILIADO_NO_EXISTE]);
        await _unidadDeTrabajo.DidNotReceive().GuardarCambiosAsync(Arg.Any<CancellationToken>(), Arg.Any<bool>());
    }

    [Fact]
    public async Task Afiliado_inactivo_lanza_validacion()
    {
        _afiliado.Activo = false;

        var excepcion = await Should.ThrowAsync<ExcepcionValidacion>(() => CrearManejador().Handle(ComandoConsulta(), CancellationToken.None));

        excepcion.Errores["IdAfiliado"].ShouldBe([MensajesValidacion.AFILIADO_NO_EXISTE]);
    }

    [Fact]
    public async Task Contratante_inactivo_lanza_validacion()
    {
        _contratante.Activo = false;

        var excepcion = await Should.ThrowAsync<ExcepcionValidacion>(() => CrearManejador().Handle(ComandoConsulta(), CancellationToken.None));

        excepcion.Errores["IdAfiliado"].ShouldBe([MensajesValidacion.CONTRATANTE_INACTIVO]);
    }

    [Fact]
    public async Task Servicio_incompatible_lanza_validacion()
    {
        var comando = Comando(_farmacia.Id, new DetalleSolicitudDto(_medicamento.Id, 10m), new DetalleSolicitudDto(_consulta.Id, 10m));

        var excepcion = await Should.ThrowAsync<ExcepcionValidacion>(() => CrearManejador().Handle(comando, CancellationToken.None));

        excepcion.Errores.Keys.ShouldBe(["Detalles[1].IdServicio"]);
        excepcion.Errores["Detalles[1].IdServicio"].ShouldBe([MensajesValidacion.SERVICIO_NO_COMPATIBLE_CON_PRESTADOR]);
        await _calculadora.DidNotReceive().CalcularAsync(Arg.Any<Guid>(), Arg.Any<decimal>(), Arg.Any<DateTime>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Varios_errores_se_reportan_juntos()
    {
        _consulta.Activo = false;
        var comando = new CrearAutorizacionComando(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            [new DetalleSolicitudDto(Guid.NewGuid(), 10m), new DetalleSolicitudDto(_consulta.Id, 10m)],
            Guid.NewGuid());

        var excepcion = await Should.ThrowAsync<ExcepcionValidacion>(() => CrearManejador().Handle(comando, CancellationToken.None));

        excepcion.Errores["IdAfiliado"].ShouldBe([MensajesValidacion.AFILIADO_NO_EXISTE]);
        excepcion.Errores["IdPrestador"].ShouldBe([MensajesValidacion.PRESTADOR_NO_EXISTE]);
        excepcion.Errores["IdIntermediario"].ShouldBe([MensajesValidacion.INTERMEDIARIO_NO_EXISTE]);
        excepcion.Errores["Detalles[0].IdServicio"].ShouldBe([MensajesValidacion.SERVICIO_NO_EXISTE]);
        excepcion.Errores["Detalles[1].IdServicio"].ShouldBe([MensajesValidacion.SERVICIO_NO_EXISTE]);
    }

    [Fact]
    public async Task Misma_clave_mismo_cuerpo_devuelve_existente_sin_guardar()
    {
        var comando = ComandoConsulta();
        var existente = AutorizacionExistente(comando, GeneradorHashSolicitud.Calcular(comando));
        _repositorioAutorizaciones.ObtenerPorClaveIdempotenciaAsync(comando.ClaveIdempotencia, Arg.Any<CancellationToken>()).Returns(existente);

        var resultado = await CrearManejador().Handle(comando, CancellationToken.None);

        resultado.EsRepetida.ShouldBeTrue();
        resultado.Autorizacion.Id.ShouldBe(existente.Id);
        resultado.Autorizacion.NumeroAutorizacion.ShouldBe("AUT-0000000099");
        resultado.Autorizacion.Version.ShouldBe(Convert.ToBase64String(existente.VersionFila));
        await _repositorioAutorizaciones.DidNotReceive().AgregarAsync(Arg.Any<Autorizacion>());
        await _unidadDeTrabajo.DidNotReceive().GuardarCambiosAsync(Arg.Any<CancellationToken>(), Arg.Any<bool>());
        await _publicador.DidNotReceive().PublicarAsync(Arg.Any<AutorizacionCreada>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Misma_clave_otro_cuerpo_lanza_conflicto()
    {
        var comando = ComandoConsulta();
        var existente = AutorizacionExistente(comando, new string('f', 64));
        _repositorioAutorizaciones.ObtenerPorClaveIdempotenciaAsync(comando.ClaveIdempotencia, Arg.Any<CancellationToken>()).Returns(existente);

        var excepcion = await Should.ThrowAsync<ExcepcionConflicto>(() => CrearManejador().Handle(comando, CancellationToken.None));

        excepcion.Message.ShouldBe(MensajesValidacion.CLAVE_IDEMPOTENCIA_REUTILIZADA);
        await _unidadDeTrabajo.DidNotReceive().GuardarCambiosAsync(Arg.Any<CancellationToken>(), Arg.Any<bool>());
    }

    [Fact]
    public async Task Carrera_por_clave_relee_y_devuelve_existente()
    {
        var comando = ComandoConsulta();
        var ganadora = AutorizacionExistente(comando, GeneradorHashSolicitud.Calcular(comando));
        _repositorioAutorizaciones.ObtenerPorClaveIdempotenciaAsync(comando.ClaveIdempotencia, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<Autorizacion?>(null), Task.FromResult<Autorizacion?>(ganadora));
        _unidadDeTrabajo.GuardarCambiosAsync(Arg.Any<CancellationToken>(), Arg.Any<bool>())
            .ThrowsAsync(new ExcepcionRegistroDuplicado());

        var resultado = await CrearManejador().Handle(comando, CancellationToken.None);

        resultado.EsRepetida.ShouldBeTrue();
        resultado.Autorizacion.Id.ShouldBe(ganadora.Id);
        _unidadDeTrabajo.Received(1).DescartarCambios();
        await _repositorioAutorizaciones.Received(2).ObtenerPorClaveIdempotenciaAsync(comando.ClaveIdempotencia, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Carrera_con_otro_cuerpo_lanza_conflicto()
    {
        var comando = ComandoConsulta();
        var ganadora = AutorizacionExistente(comando, new string('f', 64));
        _repositorioAutorizaciones.ObtenerPorClaveIdempotenciaAsync(comando.ClaveIdempotencia, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<Autorizacion?>(null), Task.FromResult<Autorizacion?>(ganadora));
        _unidadDeTrabajo.GuardarCambiosAsync(Arg.Any<CancellationToken>(), Arg.Any<bool>())
            .ThrowsAsync(new ExcepcionRegistroDuplicado());

        var excepcion = await Should.ThrowAsync<ExcepcionConflicto>(() => CrearManejador().Handle(comando, CancellationToken.None));

        excepcion.Message.ShouldBe(MensajesValidacion.CLAVE_IDEMPOTENCIA_REUTILIZADA);
    }

    [Fact]
    public async Task Conflicto_que_no_es_por_clave_se_propaga()
    {
        _unidadDeTrabajo.GuardarCambiosAsync(Arg.Any<CancellationToken>(), Arg.Any<bool>())
            .ThrowsAsync(new ExcepcionRegistroDuplicado());

        var excepcion = await Should.ThrowAsync<ExcepcionConflicto>(() => CrearManejador().Handle(ComandoConsulta(), CancellationToken.None));

        excepcion.Message.ShouldBe(MensajesValidacion.REGISTRO_DUPLICADO);
    }

    [Fact]
    public async Task Conflicto_generico_con_el_mismo_mensaje_no_se_trata_como_carrera()
    {
        _unidadDeTrabajo.GuardarCambiosAsync(Arg.Any<CancellationToken>(), Arg.Any<bool>())
            .ThrowsAsync(new ExcepcionConflicto(MensajesValidacion.REGISTRO_DUPLICADO));

        await Should.ThrowAsync<ExcepcionConflicto>(() => CrearManejador().Handle(ComandoConsulta(), CancellationToken.None));

        _unidadDeTrabajo.DidNotReceive().DescartarCambios();
    }
}
