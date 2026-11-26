using GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;
using GestorAutorizaciones.Dominio.Entidades.ARS;
using GestorAutorizaciones.Dominio.Entidades.Localidades;
using GestorAutorizaciones.Dominio.Entidades.Relaciones;
using GestorAutorizaciones.Infraestructura.Persistencia.Contextos;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.Persistencia;

[Collection("Sql")]
public class EsquemaPruebas(ContenedorSqlFixture fixture)
{
    private sealed record Escenario(Guid IdAfiliado, Guid IdPrestador, Guid IdIntermediario, Guid IdContratante, Guid IdServicioA, Guid IdServicioB);

    private static Contacto NuevoContactoEmpresa(string rnc)
    {
        return new Contacto
        {
            EsPersona = false,
            Empresa = new Empresa { Nombre = "Empresa " + rnc, RNC = rnc, FechaConstitucion = new DateOnly(2000, 1, 1) }
        };
    }

    private static Contacto NuevoContactoPersona(string documento)
    {
        return new Contacto
        {
            EsPersona = true,
            Persona = new Persona
            {
                Nombre = "Nombre",
                Apellido = "Apellido",
                NumeroDocumento = documento,
                FechaNacimiento = new DateOnly(1990, 1, 1)
            }
        };
    }

    private static async Task<Escenario> CrearEscenarioAsync(ContextoAplicacion contexto)
    {
        var tipoAfiliado = new TipoAfiliado { Codigo = "TITULAR", Descripcion = "Titular" };
        var tipoPrestador = new TipoPrestador { Codigo = "MEDICO", Descripcion = "Medico" };
        var tipoServicio = new TipoServicio { Codigo = "CONSULTA", Descripcion = "Consulta" };
        var servicioA = new Servicio { Codigo = "PEDIATRIA", Descripcion = "Pediatria", TipoServicio = tipoServicio };
        var servicioB = new Servicio { Codigo = "NEFROLOGIA", Descripcion = "Nefrologia", TipoServicio = tipoServicio };
        var contratante = new Contratante { NumeroContratante = "C-1", Contacto = NuevoContactoEmpresa("100000001") };
        var afiliado = new Afiliado
        {
            NumeroAfiliado = "A-1",
            TipoAfiliado = tipoAfiliado,
            Contratante = contratante,
            Persona = new Persona
            {
                Nombre = "Afiliado",
                Apellido = "Prueba",
                NumeroDocumento = "00100000001",
                FechaNacimiento = new DateOnly(1985, 5, 5)
            }
        };
        var prestador = new Prestador { NumeroPrestador = "P-1", TipoPrestador = tipoPrestador, Contacto = NuevoContactoPersona("00100000002") };
        var intermediario = new Intermediario { NumeroIntermediario = "I-1", Contacto = NuevoContactoEmpresa("100000002") };

        contexto.AddRange(afiliado, prestador, intermediario, servicioA, servicioB);
        await contexto.SaveChangesAsync();

        return new Escenario(afiliado.Id, prestador.Id, intermediario.Id, contratante.Id, servicioA.Id, servicioB.Id);
    }

    private static Autorizacion NuevaAutorizacion(Escenario escenario, string numero, Guid? clave = null)
    {
        return new Autorizacion
        {
            NumeroAutorizacion = numero,
            IdAfiliado = escenario.IdAfiliado,
            IdPrestador = escenario.IdPrestador,
            IdIntermediario = escenario.IdIntermediario,
            IdContratante = escenario.IdContratante,
            FechaAutorizacion = DateTime.UtcNow,
            ClaveIdempotencia = clave ?? Guid.NewGuid(),
            HashSolicitud = new string('a', 64)
        };
    }

    private static AutorizacionDetalle NuevoDetalle(Guid idServicio)
    {
        return new AutorizacionDetalle
        {
            IdServicio = idServicio,
            MontoReclamado = 100m,
            PorcentajeCobertura = 70m,
            MontoArs = 70m,
            MontoAfiliado = 30m
        };
    }

    [Fact]
    public async Task Contacto_con_persona_y_empresa_viola_check()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();
        var contacto = NuevoContactoPersona("00100000003");
        contacto.Empresa = new Empresa { Nombre = "Empresa", RNC = "100000003", FechaConstitucion = new DateOnly(2000, 1, 1) };
        contexto.Contactos.Add(contacto);

        await Should.ThrowAsync<DbUpdateException>(() => contexto.SaveChangesAsync());
    }

    [Fact]
    public async Task Telefono_sin_contacto_ni_afiliado_viola_check()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();
        contexto.Telefonos.Add(new Telefono
        {
            NumeroTelefono = "8095550001",
            TipoTelefono = new TipoTelefono { Codigo = "CASA", Descripcion = "Casa" }
        });

        await Should.ThrowAsync<DbUpdateException>(() => contexto.SaveChangesAsync());
    }

    [Fact]
    public async Task Detalle_con_suma_inconsistente_viola_check()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();
        var escenario = await CrearEscenarioAsync(contexto);
        var autorizacion = NuevaAutorizacion(escenario, "AUT-0000000001");
        autorizacion.Detalles.Add(new AutorizacionDetalle
        {
            IdServicio = escenario.IdServicioA,
            MontoReclamado = 100m,
            PorcentajeCobertura = 70m,
            MontoArs = 70m,
            MontoAfiliado = 20m
        });
        contexto.Autorizaciones.Add(autorizacion);

        await Should.ThrowAsync<DbUpdateException>(() => contexto.SaveChangesAsync());
    }

    [Fact]
    public async Task Autorizacion_con_ClaveIdempotencia_repetida_viola_unico()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();
        var escenario = await CrearEscenarioAsync(contexto);
        var clave = Guid.NewGuid();
        contexto.Autorizaciones.Add(NuevaAutorizacion(escenario, "AUT-0000000001", clave));
        await contexto.SaveChangesAsync();
        contexto.Autorizaciones.Add(NuevaAutorizacion(escenario, "AUT-0000000002", clave));

        await Should.ThrowAsync<DbUpdateException>(() => contexto.SaveChangesAsync());
    }

    [Fact]
    public async Task Detalle_con_servicio_repetido_viola_unico()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();
        var escenario = await CrearEscenarioAsync(contexto);
        var autorizacion = NuevaAutorizacion(escenario, "AUT-0000000001");
        autorizacion.Detalles.Add(NuevoDetalle(escenario.IdServicioA));
        contexto.Autorizaciones.Add(autorizacion);
        await contexto.SaveChangesAsync();
        autorizacion.Detalles.Add(NuevoDetalle(escenario.IdServicioA));

        await Should.ThrowAsync<DbUpdateException>(() => contexto.SaveChangesAsync());
    }

    [Fact]
    public async Task Al_guardar_completa_CreadoPor_y_FechaCreacion()
    {
        var autenticacion = Substitute.For<IServicioAutenticacion>();
        autenticacion.NombreUsuario.Returns("prueba");
        var proveedorTiempo = Substitute.For<TimeProvider>();
        var fecha = new DateTimeOffset(2026, 11, 26, 12, 0, 0, TimeSpan.Zero);
        proveedorTiempo.GetUtcNow().Returns(fecha);
        await using var contexto = await fixture.CrearContextoMigradoAsync(autenticacion, proveedorTiempo);
        var pais = new Pais { Codigo = "157", Descripcion = "Republica Dominicana" };
        contexto.Paises.Add(pais);

        await contexto.SaveChangesAsync();

        pais.CreadoPor.ShouldBe("prueba");
        pais.FechaCreacion.ShouldBe(fecha.UtcDateTime);
        pais.UltimaActualizacionPor.ShouldBeNull();

        pais.Descripcion = "Rep. Dominicana";
        await contexto.SaveChangesAsync();

        pais.UltimaActualizacionPor.ShouldBe("prueba");
        pais.UltimaFechaActualizacion.ShouldBe(fecha.UtcDateTime);
        pais.CreadoPor.ShouldBe("prueba");
    }

    [Fact]
    public async Task Tablas_identity_renombradas()
    {
        await using var contexto = await fixture.CrearContextoMigradoAsync();

        foreach (var tabla in new[] { "Usuarios", "Roles", "RolesClaims" })
        {
            var cantidad = await contexto.Database
                .SqlQuery<int>($"SELECT COUNT(*) AS Value FROM sys.tables t INNER JOIN sys.schemas s ON s.schema_id = t.schema_id WHERE s.name = N'Seguridad' AND t.name = {tabla}")
                .SingleAsync();

            cantidad.ShouldBe(1);
        }
    }
}
