using System.Diagnostics.CodeAnalysis;
using GestorAutorizaciones.Dominio.Constantes;
using GestorAutorizaciones.Dominio.Constantes.Permisos.ARS;
using GestorAutorizaciones.Dominio.Constantes.Permisos.Maestro;
using GestorAutorizaciones.Dominio.Entidades.Seguridad;
using GestorAutorizaciones.Pruebas.Integracion.Infraestructura;
using GestorAutorizaciones.Seeders;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;

namespace GestorAutorizaciones.Pruebas.Integracion.Seeders;

[Collection("Sql")]
public sealed class SeedersSeguridadPruebas(ContenedorSqlFixture fixture)
{
    private static readonly string _carpetaSeeders = Path.Combine(AppContext.BaseDirectory, "Seeders");

    private static readonly string[] _catalogos =
    [
        PermisosAfiliados.VER, PermisosPrestadores.VER, PermisosIntermediarios.VER, PermisosContratantes.VER, PermisosServicios.VER
    ];

    private static readonly string[] _todosVer = [PermisosAutorizaciones.VER, .. _catalogos];

    private static readonly string[] _todos =
    [
        PermisosAutorizaciones.VER, PermisosAutorizaciones.CREAR, PermisosAutorizaciones.EDITAR, PermisosAutorizaciones.INACTIVAR,
        .. _catalogos, PermisosMaestro.VER
    ];

    private static Dictionary<string, string[]> PermisosEsperados() => new()
    {
        ["Administrador"] = _todos,
        ["SupervisorAutorizaciones"] =
        [
            PermisosAutorizaciones.VER, PermisosAutorizaciones.CREAR, PermisosAutorizaciones.EDITAR, PermisosAutorizaciones.INACTIVAR, .. _catalogos
        ],
        ["Autorizador"] = [PermisosAutorizaciones.VER, PermisosAutorizaciones.CREAR, PermisosAutorizaciones.EDITAR, .. _catalogos],
        ["Digitador"] = [PermisosAutorizaciones.VER, PermisosAutorizaciones.CREAR, .. _catalogos],
        ["Consultor"] = [PermisosAutorizaciones.VER],
        ["Auditor"] = _todosVer,
        ["AnalistaCatalogos"] = _catalogos,
        ["Integrador"] = [PermisosAutorizaciones.VER, PermisosServicios.VER],
        ["SoporteTecnico"] = [],
        ["SinPermisos"] = []
    };

    [Fact]
    public async Task Diez_roles_con_permisos_esperados()
    {
        var cadena = await Ejecutar();

        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Seguridad.Roles")).ShouldBe(10);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Seguridad.Permisos")).ShouldBe(10);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Seguridad.Funciones")).ShouldBe(7);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Seguridad.Opciones")).ShouldBe(2);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Seguridad.Permisos WHERE Codigo = N'010101' AND Descripcion = N'Autorizaciones.Ver'")).ShouldBe(1);

        foreach (var (rol, esperados) in PermisosEsperados())
        {
            var reales = await Listar(cadena, $"""
                SELECT c.ValorClaim FROM Seguridad.RolesClaims c
                INNER JOIN Seguridad.Roles r ON r.Id = c.IdRol
                WHERE r.Nombre = N'{rol}' AND c.TipoClaim = N'{TiposClaims.PERMISO}'
                """);
            reales.Order().ToArray().ShouldBe(esperados.Order().ToArray(), rol);
        }
    }

    [Fact]
    public async Task Veinte_usuarios_vinculados_a_empleados()
    {
        var cadena = await Ejecutar();

        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Seguridad.Empleados")).ShouldBe(150);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Seguridad.Usuarios")).ShouldBe(20);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Seguridad.EmpleadosUsuarios")).ShouldBe(20);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Seguridad.UsuariosRoles")).ShouldBe(20);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Seguridad.Empleados WHERE Codigo = N'EMP-0001' OR Codigo = N'EMP-0150'")).ShouldBe(2);
        (await Escalar<int>(cadena, """
            SELECT COUNT(*) FROM Seguridad.Empleados e
            INNER JOIN Relaciones.Contactos c ON c.Id = e.IdContacto
            INNER JOIN Relaciones.Personas p ON p.Id = c.IdPersona
            WHERE c.EsPersona = 1 AND p.FechaNacimiento <= DATEADD(YEAR, -18, CAST(SYSUTCDATETIME() AS date))
            """)).ShouldBe(150);
        (await Escalar<int>(cadena, """
            SELECT COUNT(*) FROM Seguridad.Usuarios u
            INNER JOIN Seguridad.EmpleadosUsuarios x ON x.IdUsuario = u.Id
            INNER JOIN Seguridad.Empleados e ON e.Id = x.IdEmpleado
            WHERE u.NombreUsuario = N'admin' AND e.Codigo = N'EMP-0001'
            """)).ShouldBe(1);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Seguridad.Usuarios WHERE Activo = 0")).ShouldBe(1);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Seguridad.Usuarios WHERE Activo = 0 AND NombreUsuario = N'inactivo1'")).ShouldBe(1);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Seguridad.Usuarios WHERE FinBloqueo IS NOT NULL AND YEAR(FinBloqueo) = 2100 AND NombreUsuario = N'bloqueado1'")).ShouldBe(1);
        (await Escalar<int>(cadena, "SELECT COUNT(*) FROM Seguridad.Usuarios WHERE NombreUsuarioNormalizado <> UPPER(NombreUsuario) OR SelloSeguridad IS NULL OR SelloConcurrencia IS NULL OR BloqueoHabilitado = 0")).ShouldBe(0);
        (await Escalar<int>(cadena, """
            SELECT COUNT(*) FROM Seguridad.UsuariosRoles ur
            INNER JOIN Seguridad.Usuarios u ON u.Id = ur.IdUsuario
            INNER JOIN Seguridad.Roles r ON r.Id = ur.IdRol
            WHERE (u.NombreUsuario = N'admin' AND r.Nombre = N'Administrador') OR (u.NombreUsuario = N'soporte1' AND r.Nombre = N'SoporteTecnico')
            """)).ShouldBe(2);
    }

    [Fact]
    public async Task Hash_de_demo_verifica()
    {
        var cadena = await Ejecutar();

        var hash = await Escalar<string>(cadena, "SELECT HashContrasenia FROM Seguridad.Usuarios WHERE NombreUsuario = N'admin'");

        new PasswordHasher<Usuario>().VerifyHashedPassword(new Usuario(), hash, "Demo#2026").ShouldBe(PasswordVerificationResult.Success);
        new PasswordHasher<Usuario>().VerifyHashedPassword(new Usuario(), hash, "otra").ShouldBe(PasswordVerificationResult.Failed);
        GeneradorHashContrasenia.Generar("Demo#2026").ShouldNotBe(hash);
    }

    [Fact]
    public async Task Es_idempotente()
    {
        const string CONTEO = "SELECT (SELECT COUNT(*) FROM Seguridad.RolesClaims) + (SELECT COUNT(*) FROM Seguridad.Usuarios) + (SELECT COUNT(*) FROM Seguridad.Empleados) + (SELECT COUNT(*) FROM Seguridad.UsuariosRoles) + (SELECT COUNT(*) FROM Seguridad.EmpleadosUsuarios)";
        var cadena = await Ejecutar();
        var antes = await Escalar<int>(cadena, CONTEO);
        await EjecutarComando(cadena, "DELETE FROM Seguridad.HistorialSeeders WHERE NombreArchivo LIKE N'05_Seguridad/%'");

        await Crear(cadena).EjecutarAsync();

        (await Escalar<int>(cadena, CONTEO)).ShouldBe(antes);
    }

    private async Task<string> Ejecutar()
    {
        Directory.Exists(_carpetaSeeders).ShouldBeTrue();
        var cadena = fixture.CrearCadenaConexionBaseNueva();
        await Crear(cadena).EjecutarAsync();
        return cadena;
    }

    private static EjecutorSeeders Crear(string cadena)
    {
        return new EjecutorSeeders(cadena, _carpetaSeeders, 0.001m, NullLogger.Instance);
    }

    [SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "Consultas literales de prueba")]
    private static async Task EjecutarComando(string cadena, string comandoSql)
    {
        await using var conexion = new SqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(comandoSql, conexion);
        await comando.ExecuteNonQueryAsync();
    }

    [SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "Consultas literales de prueba")]
    private static async Task<T> Escalar<T>(string cadena, string consulta)
    {
        await using var conexion = new SqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(consulta, conexion);
        return (T)(await comando.ExecuteScalarAsync())!;
    }

    [SuppressMessage("Security", "CA2100:Review SQL queries for security vulnerabilities", Justification = "Consultas literales de prueba")]
    private static async Task<List<string>> Listar(string cadena, string consulta)
    {
        await using var conexion = new SqlConnection(cadena);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(consulta, conexion);
        await using var lector = await comando.ExecuteReaderAsync();
        var valores = new List<string>();
        while (await lector.ReadAsync())
        {
            valores.Add(lector.GetString(0));
        }

        return valores;
    }
}
