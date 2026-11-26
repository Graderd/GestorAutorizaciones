using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestorAutorizaciones.Infraestructura.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ARS");

            migrationBuilder.EnsureSchema(
                name: "Localidades");

            migrationBuilder.EnsureSchema(
                name: "Relaciones");

            migrationBuilder.EnsureSchema(
                name: "Seguridad");

            migrationBuilder.CreateSequence(
                name: "SecuenciaAutorizaciones",
                schema: "ARS");

            migrationBuilder.CreateTable(
                name: "Empresas",
                schema: "Relaciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Empresas_Id"),
                    Nombre = table.Column<string>(type: "nvarchar(200)", nullable: false),
                    RNC = table.Column<string>(type: "char(9)", nullable: false),
                    FechaConstitucion = table.Column<DateOnly>(type: "date", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Empresas_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Empresas_Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empresas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HistorialSeeders",
                schema: "Seguridad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_HistorialSeeders_Id"),
                    NombreArchivo = table.Column<string>(type: "nvarchar(260)", nullable: false),
                    FechaEjecucion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_HistorialSeeders_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_HistorialSeeders_Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialSeeders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Opciones",
                schema: "Seguridad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Opciones_Id"),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Opciones_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Opciones_Activo"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Opciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Paises",
                schema: "Localidades",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Paises_Id"),
                    Acronimo = table.Column<string>(type: "nvarchar(10)", nullable: true),
                    Denonimo = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Paises_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Paises_Activo"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paises", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Personas",
                schema: "Relaciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Personas_Id"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    NumeroDocumento = table.Column<string>(type: "char(11)", nullable: false),
                    FechaNacimiento = table.Column<DateOnly>(type: "date", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Personas_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Personas_Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                schema: "Seguridad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Roles_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Roles_Activo"),
                    Nombre = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NombreNormalizado = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    SelloConcurrencia = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoAfiliados",
                schema: "ARS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_TipoAfiliados_Id"),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_TipoAfiliados_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_TipoAfiliados_Activo"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoAfiliados", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoDirecciones",
                schema: "Relaciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_TipoDirecciones_Id"),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_TipoDirecciones_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_TipoDirecciones_Activo"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoDirecciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposPrestadores",
                schema: "ARS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_TiposPrestadores_Id"),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_TiposPrestadores_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_TiposPrestadores_Activo"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposPrestadores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposServicios",
                schema: "ARS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_TiposServicios_Id"),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_TiposServicios_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_TiposServicios_Activo"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposServicios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoTelefonos",
                schema: "Relaciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_TipoTelefonos_Id"),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_TipoTelefonos_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_TipoTelefonos_Activo"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoTelefonos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                schema: "Seguridad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Usuarios_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Usuarios_Activo"),
                    NombreUsuario = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NombreUsuarioNormalizado = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CorreoElectronico = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CorreoElectronicoNormalizado = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CorreoConfirmado = table.Column<bool>(type: "bit", nullable: false),
                    HashContrasenia = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SelloSeguridad = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SelloConcurrencia = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumeroTelefono = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TelefonoConfirmado = table.Column<bool>(type: "bit", nullable: false),
                    DobleFactorHabilitado = table.Column<bool>(type: "bit", nullable: false),
                    FinBloqueo = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    BloqueoHabilitado = table.Column<bool>(type: "bit", nullable: false),
                    IntentosFallidos = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Funciones",
                schema: "Seguridad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Funciones_Id"),
                    IdOpcion = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Funciones_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Funciones_Activo"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Funciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Funciones_Opciones_IdOpcion",
                        column: x => x.IdOpcion,
                        principalSchema: "Seguridad",
                        principalTable: "Opciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Regiones",
                schema: "Localidades",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Regiones_Id"),
                    IdPais = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Regiones_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Regiones_Activo"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Regiones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Regiones_Paises_IdPais",
                        column: x => x.IdPais,
                        principalSchema: "Localidades",
                        principalTable: "Paises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Contactos",
                schema: "Relaciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Contactos_Id"),
                    IdPersona = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdEmpresa = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EsPersona = table.Column<bool>(type: "bit", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Contactos_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Contactos_Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contactos", x => x.Id);
                    table.CheckConstraint("CK_Contactos_Tipo", "([EsPersona] = 1 AND [IdPersona] IS NOT NULL AND [IdEmpresa] IS NULL) OR ([EsPersona] = 0 AND [IdEmpresa] IS NOT NULL AND [IdPersona] IS NULL)");
                    table.ForeignKey(
                        name: "FK_Contactos_Empresas_IdEmpresa",
                        column: x => x.IdEmpresa,
                        principalSchema: "Relaciones",
                        principalTable: "Empresas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Contactos_Personas_IdPersona",
                        column: x => x.IdPersona,
                        principalSchema: "Relaciones",
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RolesClaims",
                schema: "Seguridad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRol = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipoClaim = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ValorClaim = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolesClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolesClaims_Roles_IdRol",
                        column: x => x.IdRol,
                        principalSchema: "Seguridad",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReglasDistribucion",
                schema: "ARS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_ReglasDistribucion_Id"),
                    PorcentajeArs = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    IdTipoServicio = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    VigenteDesde = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VigenteHasta = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_ReglasDistribucion_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_ReglasDistribucion_Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReglasDistribucion", x => x.Id);
                    table.CheckConstraint("CK_ReglasDistribucion_Porcentaje", "[PorcentajeArs] >= 0 AND [PorcentajeArs] <= 100");
                    table.ForeignKey(
                        name: "FK_ReglasDistribucion_TiposServicios_IdTipoServicio",
                        column: x => x.IdTipoServicio,
                        principalSchema: "ARS",
                        principalTable: "TiposServicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Servicios",
                schema: "ARS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Servicios_Id"),
                    IdTipoServicio = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Servicios_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Servicios_Activo"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servicios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Servicios_TiposServicios_IdTipoServicio",
                        column: x => x.IdTipoServicio,
                        principalSchema: "ARS",
                        principalTable: "TiposServicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TiposPrestadoresTiposServicios",
                schema: "ARS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_TiposPrestadoresTiposServicios_Id"),
                    IdTipoPrestador = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdTipoServicio = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_TiposPrestadoresTiposServicios_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_TiposPrestadoresTiposServicios_Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposPrestadoresTiposServicios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TiposPrestadoresTiposServicios_TiposPrestadores_IdTipoPrestador",
                        column: x => x.IdTipoPrestador,
                        principalSchema: "ARS",
                        principalTable: "TiposPrestadores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TiposPrestadoresTiposServicios_TiposServicios_IdTipoServicio",
                        column: x => x.IdTipoServicio,
                        principalSchema: "ARS",
                        principalTable: "TiposServicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UsuariosClaims",
                schema: "Seguridad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipoClaim = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ValorClaim = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuariosClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsuariosClaims_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalSchema: "Seguridad",
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UsuariosLogins",
                schema: "Seguridad",
                columns: table => new
                {
                    ProveedorLogin = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LlaveProveedor = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NombreProveedor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuariosLogins", x => new { x.ProveedorLogin, x.LlaveProveedor });
                    table.ForeignKey(
                        name: "FK_UsuariosLogins_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalSchema: "Seguridad",
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UsuariosRoles",
                schema: "Seguridad",
                columns: table => new
                {
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdRol = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuariosRoles", x => new { x.IdUsuario, x.IdRol });
                    table.ForeignKey(
                        name: "FK_UsuariosRoles_Roles_IdRol",
                        column: x => x.IdRol,
                        principalSchema: "Seguridad",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UsuariosRoles_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalSchema: "Seguridad",
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UsuariosTokens",
                schema: "Seguridad",
                columns: table => new
                {
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProveedorLogin = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Valor = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuariosTokens", x => new { x.IdUsuario, x.ProveedorLogin, x.Nombre });
                    table.ForeignKey(
                        name: "FK_UsuariosTokens_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalSchema: "Seguridad",
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Permisos",
                schema: "Seguridad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Permisos_Id"),
                    IdFuncion = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Permisos_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Permisos_Activo"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permisos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Permisos_Funciones_IdFuncion",
                        column: x => x.IdFuncion,
                        principalSchema: "Seguridad",
                        principalTable: "Funciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Provincias",
                schema: "Localidades",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Provincias_Id"),
                    IdPais = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdRegion = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Provincias_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Provincias_Activo"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Provincias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Provincias_Paises_IdPais",
                        column: x => x.IdPais,
                        principalSchema: "Localidades",
                        principalTable: "Paises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Provincias_Regiones_IdRegion",
                        column: x => x.IdRegion,
                        principalSchema: "Localidades",
                        principalTable: "Regiones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Contratantes",
                schema: "ARS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Contratantes_Id"),
                    IdContacto = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroContratante = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Contratantes_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Contratantes_Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contratantes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contratantes_Contactos_IdContacto",
                        column: x => x.IdContacto,
                        principalSchema: "Relaciones",
                        principalTable: "Contactos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Empleados",
                schema: "Seguridad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Empleados_Id"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    IdContacto = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FechaIngreso = table.Column<DateOnly>(type: "date", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Empleados_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Empleados_Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empleados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Empleados_Contactos_IdContacto",
                        column: x => x.IdContacto,
                        principalSchema: "Relaciones",
                        principalTable: "Contactos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Intermediarios",
                schema: "ARS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Intermediarios_Id"),
                    IdContacto = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroIntermediario = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Intermediarios_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Intermediarios_Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Intermediarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Intermediarios_Contactos_IdContacto",
                        column: x => x.IdContacto,
                        principalSchema: "Relaciones",
                        principalTable: "Contactos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Prestadores",
                schema: "ARS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Prestadores_Id"),
                    IdContacto = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroPrestador = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    IdTipoPrestador = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Prestadores_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Prestadores_Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prestadores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Prestadores_Contactos_IdContacto",
                        column: x => x.IdContacto,
                        principalSchema: "Relaciones",
                        principalTable: "Contactos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prestadores_TiposPrestadores_IdTipoPrestador",
                        column: x => x.IdTipoPrestador,
                        principalSchema: "ARS",
                        principalTable: "TiposPrestadores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Municipios",
                schema: "Localidades",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Municipios_Id"),
                    IdProvincia = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Municipios_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Municipios_Activo"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Municipios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Municipios_Provincias_IdProvincia",
                        column: x => x.IdProvincia,
                        principalSchema: "Localidades",
                        principalTable: "Provincias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Afiliados",
                schema: "ARS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Afiliados_Id"),
                    IdTipoAfiliado = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdPersona = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdTitular = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdContratante = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroAfiliado = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Afiliados_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Afiliados_Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Afiliados", x => x.Id);
                    table.CheckConstraint("CK_Afiliados_TitularDistinto", "[IdTitular] IS NULL OR [IdTitular] <> [Id]");
                    table.ForeignKey(
                        name: "FK_Afiliados_Afiliados_IdTitular",
                        column: x => x.IdTitular,
                        principalSchema: "ARS",
                        principalTable: "Afiliados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Afiliados_Contratantes_IdContratante",
                        column: x => x.IdContratante,
                        principalSchema: "ARS",
                        principalTable: "Contratantes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Afiliados_Personas_IdPersona",
                        column: x => x.IdPersona,
                        principalSchema: "Relaciones",
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Afiliados_TipoAfiliados_IdTipoAfiliado",
                        column: x => x.IdTipoAfiliado,
                        principalSchema: "ARS",
                        principalTable: "TipoAfiliados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EmpleadosUsuarios",
                schema: "Seguridad",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_EmpleadosUsuarios_Id"),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdEmpleado = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_EmpleadosUsuarios_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_EmpleadosUsuarios_Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmpleadosUsuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmpleadosUsuarios_Empleados_IdEmpleado",
                        column: x => x.IdEmpleado,
                        principalSchema: "Seguridad",
                        principalTable: "Empleados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmpleadosUsuarios_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalSchema: "Seguridad",
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Distritos",
                schema: "Localidades",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Distritos_Id"),
                    IdMunicipio = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Distritos_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Distritos_Activo"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Distritos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Distritos_Municipios_IdMunicipio",
                        column: x => x.IdMunicipio,
                        principalSchema: "Localidades",
                        principalTable: "Municipios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Autorizaciones",
                schema: "ARS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Autorizaciones_Id"),
                    NumeroAutorizacion = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    IdAfiliado = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdPrestador = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdIntermediario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdContratante = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FechaAutorizacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MontoReclamadoTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MontoArsTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MontoAfiliadoTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ClaveIdempotencia = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HashSolicitud = table.Column<string>(type: "char(64)", nullable: false),
                    VersionFila = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    MotivoInactivacion = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    FechaInactivacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Autorizaciones_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Autorizaciones_Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Autorizaciones", x => x.Id);
                    table.CheckConstraint("CK_Autorizaciones_Totales", "[MontoReclamadoTotal] >= 0 AND [MontoArsTotal] >= 0 AND [MontoAfiliadoTotal] >= 0 AND [MontoArsTotal] + [MontoAfiliadoTotal] = [MontoReclamadoTotal]");
                    table.ForeignKey(
                        name: "FK_Autorizaciones_Afiliados_IdAfiliado",
                        column: x => x.IdAfiliado,
                        principalSchema: "ARS",
                        principalTable: "Afiliados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Autorizaciones_Contratantes_IdContratante",
                        column: x => x.IdContratante,
                        principalSchema: "ARS",
                        principalTable: "Contratantes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Autorizaciones_Intermediarios_IdIntermediario",
                        column: x => x.IdIntermediario,
                        principalSchema: "ARS",
                        principalTable: "Intermediarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Autorizaciones_Prestadores_IdPrestador",
                        column: x => x.IdPrestador,
                        principalSchema: "ARS",
                        principalTable: "Prestadores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Telefonos",
                schema: "Relaciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Telefonos_Id"),
                    IdTipoTelefono = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdContacto = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdAfiliado = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NumeroTelefono = table.Column<string>(type: "varchar(10)", nullable: false),
                    Predeterminado = table.Column<bool>(type: "bit", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Telefonos_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Telefonos_Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Telefonos", x => x.Id);
                    table.CheckConstraint("CK_Telefonos_Propietario", "([IdContacto] IS NOT NULL AND [IdAfiliado] IS NULL) OR ([IdContacto] IS NULL AND [IdAfiliado] IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_Telefonos_Afiliados_IdAfiliado",
                        column: x => x.IdAfiliado,
                        principalSchema: "ARS",
                        principalTable: "Afiliados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Telefonos_Contactos_IdContacto",
                        column: x => x.IdContacto,
                        principalSchema: "Relaciones",
                        principalTable: "Contactos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Telefonos_TipoTelefonos_IdTipoTelefono",
                        column: x => x.IdTipoTelefono,
                        principalSchema: "Relaciones",
                        principalTable: "TipoTelefonos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Secciones",
                schema: "Localidades",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Secciones_Id"),
                    IdDistrito = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Secciones_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Secciones_Activo"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Secciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Secciones_Distritos_IdDistrito",
                        column: x => x.IdDistrito,
                        principalSchema: "Localidades",
                        principalTable: "Distritos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AutorizacionesDetalle",
                schema: "ARS",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_AutorizacionesDetalle_Id"),
                    IdAutorizacion = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdServicio = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MontoReclamado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PorcentajeCobertura = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    MontoArs = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MontoAfiliado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_AutorizacionesDetalle_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_AutorizacionesDetalle_Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AutorizacionesDetalle", x => x.Id);
                    table.CheckConstraint("CK_AutorizacionesDetalle_Montos", "[MontoReclamado] > 0 AND [MontoArs] >= 0 AND [MontoAfiliado] >= 0 AND [PorcentajeCobertura] >= 0 AND [PorcentajeCobertura] <= 100 AND [MontoArs] + [MontoAfiliado] = [MontoReclamado]");
                    table.ForeignKey(
                        name: "FK_AutorizacionesDetalle_Autorizaciones_IdAutorizacion",
                        column: x => x.IdAutorizacion,
                        principalSchema: "ARS",
                        principalTable: "Autorizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AutorizacionesDetalle_Servicios_IdServicio",
                        column: x => x.IdServicio,
                        principalSchema: "ARS",
                        principalTable: "Servicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Barrios",
                schema: "Localidades",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Barrios_Id"),
                    IdSeccion = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Barrios_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Barrios_Activo"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Barrios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Barrios_Secciones_IdSeccion",
                        column: x => x.IdSeccion,
                        principalSchema: "Localidades",
                        principalTable: "Secciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SubBarrios",
                schema: "Localidades",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_SubBarrios_Id"),
                    IdBarrio = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_SubBarrios_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_SubBarrios_Activo"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubBarrios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubBarrios_Barrios_IdBarrio",
                        column: x => x.IdBarrio,
                        principalSchema: "Localidades",
                        principalTable: "Barrios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Direcciones",
                schema: "Relaciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Direcciones_Id"),
                    IdTipoDireccion = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdContacto = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdAfiliado = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Calle = table.Column<string>(type: "nvarchar(200)", nullable: false),
                    NumeroCalle = table.Column<string>(type: "nvarchar(20)", nullable: false, defaultValue: "1"),
                    NumeroCasaApartamento = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    Referencia = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    IdSubBarrio = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdBarrio = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Predeterminada = table.Column<bool>(type: "bit", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(256)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2(7)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                        .Annotation("Relational:DefaultConstraintName", "DF_Direcciones_FechaCreacion"),
                    UltimaActualizacionPor = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2(7)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Direcciones_Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Direcciones", x => x.Id);
                    table.CheckConstraint("CK_Direcciones_Propietario", "([IdContacto] IS NOT NULL AND [IdAfiliado] IS NULL) OR ([IdContacto] IS NULL AND [IdAfiliado] IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_Direcciones_Afiliados_IdAfiliado",
                        column: x => x.IdAfiliado,
                        principalSchema: "ARS",
                        principalTable: "Afiliados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Direcciones_Barrios_IdBarrio",
                        column: x => x.IdBarrio,
                        principalSchema: "Localidades",
                        principalTable: "Barrios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Direcciones_Contactos_IdContacto",
                        column: x => x.IdContacto,
                        principalSchema: "Relaciones",
                        principalTable: "Contactos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Direcciones_SubBarrios_IdSubBarrio",
                        column: x => x.IdSubBarrio,
                        principalSchema: "Localidades",
                        principalTable: "SubBarrios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Direcciones_TipoDirecciones_IdTipoDireccion",
                        column: x => x.IdTipoDireccion,
                        principalSchema: "Relaciones",
                        principalTable: "TipoDirecciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Afiliados_IdContratante",
                schema: "ARS",
                table: "Afiliados",
                column: "IdContratante");

            migrationBuilder.CreateIndex(
                name: "IX_Afiliados_IdTipoAfiliado",
                schema: "ARS",
                table: "Afiliados",
                column: "IdTipoAfiliado");

            migrationBuilder.CreateIndex(
                name: "IX_Afiliados_IdTitular",
                schema: "ARS",
                table: "Afiliados",
                column: "IdTitular");

            migrationBuilder.CreateIndex(
                name: "UQ_Afiliados_IdPersona",
                schema: "ARS",
                table: "Afiliados",
                column: "IdPersona",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Afiliados_NumeroAfiliado",
                schema: "ARS",
                table: "Afiliados",
                column: "NumeroAfiliado",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Autorizaciones_FechaAutorizacion",
                schema: "ARS",
                table: "Autorizaciones",
                columns: new[] { "FechaAutorizacion", "Id" },
                descending: new bool[0])
                .Annotation("SqlServer:Include", new[] { "NumeroAutorizacion", "IdAfiliado", "IdPrestador", "IdIntermediario", "IdContratante", "MontoReclamadoTotal", "MontoArsTotal", "MontoAfiliadoTotal", "Activo" });

            migrationBuilder.CreateIndex(
                name: "IX_Autorizaciones_IdAfiliado_FechaAutorizacion",
                schema: "ARS",
                table: "Autorizaciones",
                columns: new[] { "IdAfiliado", "FechaAutorizacion", "Id" },
                descending: new[] { false, true, true })
                .Annotation("SqlServer:Include", new[] { "NumeroAutorizacion", "IdPrestador", "IdIntermediario", "IdContratante", "MontoReclamadoTotal", "MontoArsTotal", "MontoAfiliadoTotal", "Activo" });

            migrationBuilder.CreateIndex(
                name: "IX_Autorizaciones_IdContratante_FechaAutorizacion",
                schema: "ARS",
                table: "Autorizaciones",
                columns: new[] { "IdContratante", "FechaAutorizacion", "Id" },
                descending: new[] { false, true, true })
                .Annotation("SqlServer:Include", new[] { "NumeroAutorizacion", "IdAfiliado", "IdPrestador", "IdIntermediario", "MontoReclamadoTotal", "MontoArsTotal", "MontoAfiliadoTotal", "Activo" });

            migrationBuilder.CreateIndex(
                name: "IX_Autorizaciones_IdIntermediario_FechaAutorizacion",
                schema: "ARS",
                table: "Autorizaciones",
                columns: new[] { "IdIntermediario", "FechaAutorizacion", "Id" },
                descending: new[] { false, true, true })
                .Annotation("SqlServer:Include", new[] { "NumeroAutorizacion", "IdAfiliado", "IdPrestador", "IdContratante", "MontoReclamadoTotal", "MontoArsTotal", "MontoAfiliadoTotal", "Activo" });

            migrationBuilder.CreateIndex(
                name: "IX_Autorizaciones_IdPrestador_FechaAutorizacion",
                schema: "ARS",
                table: "Autorizaciones",
                columns: new[] { "IdPrestador", "FechaAutorizacion", "Id" },
                descending: new[] { false, true, true })
                .Annotation("SqlServer:Include", new[] { "NumeroAutorizacion", "IdAfiliado", "IdIntermediario", "IdContratante", "MontoReclamadoTotal", "MontoArsTotal", "MontoAfiliadoTotal", "Activo" });

            migrationBuilder.CreateIndex(
                name: "UQ_Autorizaciones_ClaveIdempotencia",
                schema: "ARS",
                table: "Autorizaciones",
                column: "ClaveIdempotencia",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Autorizaciones_NumeroAutorizacion",
                schema: "ARS",
                table: "Autorizaciones",
                column: "NumeroAutorizacion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AutorizacionesDetalle_Servicio_Autorizacion",
                schema: "ARS",
                table: "AutorizacionesDetalle",
                columns: new[] { "IdServicio", "IdAutorizacion" })
                .Annotation("SqlServer:Include", new[] { "MontoReclamado", "PorcentajeCobertura", "MontoArs", "MontoAfiliado" });

            migrationBuilder.CreateIndex(
                name: "UQ_AutorizacionesDetalle_Autorizacion_Servicio",
                schema: "ARS",
                table: "AutorizacionesDetalle",
                columns: new[] { "IdAutorizacion", "IdServicio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Barrios_IdSeccion",
                schema: "Localidades",
                table: "Barrios",
                column: "IdSeccion");

            migrationBuilder.CreateIndex(
                name: "UQ_Barrios_Codigo",
                schema: "Localidades",
                table: "Barrios",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Contactos_IdEmpresa",
                schema: "Relaciones",
                table: "Contactos",
                column: "IdEmpresa",
                unique: true,
                filter: "[IdEmpresa] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UQ_Contactos_IdPersona",
                schema: "Relaciones",
                table: "Contactos",
                column: "IdPersona",
                unique: true,
                filter: "[IdPersona] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UQ_Contratantes_IdContacto",
                schema: "ARS",
                table: "Contratantes",
                column: "IdContacto",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Contratantes_NumeroContratante",
                schema: "ARS",
                table: "Contratantes",
                column: "NumeroContratante",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Direcciones_IdAfiliado",
                schema: "Relaciones",
                table: "Direcciones",
                column: "IdAfiliado");

            migrationBuilder.CreateIndex(
                name: "IX_Direcciones_IdBarrio",
                schema: "Relaciones",
                table: "Direcciones",
                column: "IdBarrio");

            migrationBuilder.CreateIndex(
                name: "IX_Direcciones_IdContacto",
                schema: "Relaciones",
                table: "Direcciones",
                column: "IdContacto");

            migrationBuilder.CreateIndex(
                name: "IX_Direcciones_IdSubBarrio",
                schema: "Relaciones",
                table: "Direcciones",
                column: "IdSubBarrio");

            migrationBuilder.CreateIndex(
                name: "IX_Direcciones_IdTipoDireccion",
                schema: "Relaciones",
                table: "Direcciones",
                column: "IdTipoDireccion");

            migrationBuilder.CreateIndex(
                name: "IX_Distritos_IdMunicipio",
                schema: "Localidades",
                table: "Distritos",
                column: "IdMunicipio");

            migrationBuilder.CreateIndex(
                name: "UQ_Distritos_Codigo",
                schema: "Localidades",
                table: "Distritos",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Empleados_IdContacto",
                schema: "Seguridad",
                table: "Empleados",
                column: "IdContacto");

            migrationBuilder.CreateIndex(
                name: "UQ_Empleados_Codigo",
                schema: "Seguridad",
                table: "Empleados",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_EmpleadosUsuarios_IdEmpleado",
                schema: "Seguridad",
                table: "EmpleadosUsuarios",
                column: "IdEmpleado",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_EmpleadosUsuarios_IdUsuario",
                schema: "Seguridad",
                table: "EmpleadosUsuarios",
                column: "IdUsuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Empresas_RNC",
                schema: "Relaciones",
                table: "Empresas",
                column: "RNC",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Funciones_IdOpcion",
                schema: "Seguridad",
                table: "Funciones",
                column: "IdOpcion");

            migrationBuilder.CreateIndex(
                name: "UQ_Funciones_Codigo",
                schema: "Seguridad",
                table: "Funciones",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_HistorialSeeders_NombreArchivo",
                schema: "Seguridad",
                table: "HistorialSeeders",
                column: "NombreArchivo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Intermediarios_IdContacto",
                schema: "ARS",
                table: "Intermediarios",
                column: "IdContacto",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Intermediarios_NumeroIntermediario",
                schema: "ARS",
                table: "Intermediarios",
                column: "NumeroIntermediario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Municipios_IdProvincia",
                schema: "Localidades",
                table: "Municipios",
                column: "IdProvincia");

            migrationBuilder.CreateIndex(
                name: "UQ_Municipios_Codigo",
                schema: "Localidades",
                table: "Municipios",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Opciones_Codigo",
                schema: "Seguridad",
                table: "Opciones",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Paises_Codigo",
                schema: "Localidades",
                table: "Paises",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Permisos_IdFuncion",
                schema: "Seguridad",
                table: "Permisos",
                column: "IdFuncion");

            migrationBuilder.CreateIndex(
                name: "UQ_Permisos_Codigo",
                schema: "Seguridad",
                table: "Permisos",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Personas_NumeroDocumento",
                schema: "Relaciones",
                table: "Personas",
                column: "NumeroDocumento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prestadores_IdTipoPrestador",
                schema: "ARS",
                table: "Prestadores",
                column: "IdTipoPrestador");

            migrationBuilder.CreateIndex(
                name: "UQ_Prestadores_IdContacto",
                schema: "ARS",
                table: "Prestadores",
                column: "IdContacto",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Prestadores_NumeroPrestador",
                schema: "ARS",
                table: "Prestadores",
                column: "NumeroPrestador",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Provincias_IdPais",
                schema: "Localidades",
                table: "Provincias",
                column: "IdPais");

            migrationBuilder.CreateIndex(
                name: "IX_Provincias_IdRegion",
                schema: "Localidades",
                table: "Provincias",
                column: "IdRegion");

            migrationBuilder.CreateIndex(
                name: "UQ_Provincias_Codigo",
                schema: "Localidades",
                table: "Provincias",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Regiones_IdPais",
                schema: "Localidades",
                table: "Regiones",
                column: "IdPais");

            migrationBuilder.CreateIndex(
                name: "UQ_Regiones_Codigo",
                schema: "Localidades",
                table: "Regiones",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReglasDistribucion_IdTipoServicio",
                schema: "ARS",
                table: "ReglasDistribucion",
                column: "IdTipoServicio");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "Seguridad",
                table: "Roles",
                column: "NombreNormalizado",
                unique: true,
                filter: "[NombreNormalizado] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RolesClaims_IdRol",
                schema: "Seguridad",
                table: "RolesClaims",
                column: "IdRol");

            migrationBuilder.CreateIndex(
                name: "IX_Secciones_IdDistrito",
                schema: "Localidades",
                table: "Secciones",
                column: "IdDistrito");

            migrationBuilder.CreateIndex(
                name: "UQ_Secciones_Codigo",
                schema: "Localidades",
                table: "Secciones",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Servicios_IdTipoServicio",
                schema: "ARS",
                table: "Servicios",
                column: "IdTipoServicio");

            migrationBuilder.CreateIndex(
                name: "UQ_Servicios_Codigo",
                schema: "ARS",
                table: "Servicios",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubBarrios_IdBarrio",
                schema: "Localidades",
                table: "SubBarrios",
                column: "IdBarrio");

            migrationBuilder.CreateIndex(
                name: "UQ_SubBarrios_Codigo",
                schema: "Localidades",
                table: "SubBarrios",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Telefonos_IdAfiliado",
                schema: "Relaciones",
                table: "Telefonos",
                column: "IdAfiliado");

            migrationBuilder.CreateIndex(
                name: "IX_Telefonos_IdContacto",
                schema: "Relaciones",
                table: "Telefonos",
                column: "IdContacto");

            migrationBuilder.CreateIndex(
                name: "IX_Telefonos_IdTipoTelefono",
                schema: "Relaciones",
                table: "Telefonos",
                column: "IdTipoTelefono");

            migrationBuilder.CreateIndex(
                name: "UQ_Telefonos_NumeroTelefono",
                schema: "Relaciones",
                table: "Telefonos",
                column: "NumeroTelefono",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_TipoAfiliados_Codigo",
                schema: "ARS",
                table: "TipoAfiliados",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_TipoDirecciones_Codigo",
                schema: "Relaciones",
                table: "TipoDirecciones",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_TiposPrestadores_Codigo",
                schema: "ARS",
                table: "TiposPrestadores",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TiposPrestadoresTiposServicios_IdTipoServicio",
                schema: "ARS",
                table: "TiposPrestadoresTiposServicios",
                column: "IdTipoServicio");

            migrationBuilder.CreateIndex(
                name: "UQ_TiposPrestadoresTiposServicios_Par",
                schema: "ARS",
                table: "TiposPrestadoresTiposServicios",
                columns: new[] { "IdTipoPrestador", "IdTipoServicio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_TiposServicios_Codigo",
                schema: "ARS",
                table: "TiposServicios",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_TipoTelefonos_Codigo",
                schema: "Relaciones",
                table: "TipoTelefonos",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                schema: "Seguridad",
                table: "Usuarios",
                column: "CorreoElectronicoNormalizado");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                schema: "Seguridad",
                table: "Usuarios",
                column: "NombreUsuarioNormalizado",
                unique: true,
                filter: "[NombreUsuarioNormalizado] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UsuariosClaims_IdUsuario",
                schema: "Seguridad",
                table: "UsuariosClaims",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_UsuariosLogins_IdUsuario",
                schema: "Seguridad",
                table: "UsuariosLogins",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_UsuariosRoles_IdRol",
                schema: "Seguridad",
                table: "UsuariosRoles",
                column: "IdRol");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AutorizacionesDetalle",
                schema: "ARS");

            migrationBuilder.DropTable(
                name: "Direcciones",
                schema: "Relaciones");

            migrationBuilder.DropTable(
                name: "EmpleadosUsuarios",
                schema: "Seguridad");

            migrationBuilder.DropTable(
                name: "HistorialSeeders",
                schema: "Seguridad");

            migrationBuilder.DropTable(
                name: "Permisos",
                schema: "Seguridad");

            migrationBuilder.DropTable(
                name: "ReglasDistribucion",
                schema: "ARS");

            migrationBuilder.DropTable(
                name: "RolesClaims",
                schema: "Seguridad");

            migrationBuilder.DropTable(
                name: "Telefonos",
                schema: "Relaciones");

            migrationBuilder.DropTable(
                name: "TiposPrestadoresTiposServicios",
                schema: "ARS");

            migrationBuilder.DropTable(
                name: "UsuariosClaims",
                schema: "Seguridad");

            migrationBuilder.DropTable(
                name: "UsuariosLogins",
                schema: "Seguridad");

            migrationBuilder.DropTable(
                name: "UsuariosRoles",
                schema: "Seguridad");

            migrationBuilder.DropTable(
                name: "UsuariosTokens",
                schema: "Seguridad");

            migrationBuilder.DropTable(
                name: "Autorizaciones",
                schema: "ARS");

            migrationBuilder.DropTable(
                name: "Servicios",
                schema: "ARS");

            migrationBuilder.DropTable(
                name: "SubBarrios",
                schema: "Localidades");

            migrationBuilder.DropTable(
                name: "TipoDirecciones",
                schema: "Relaciones");

            migrationBuilder.DropTable(
                name: "Empleados",
                schema: "Seguridad");

            migrationBuilder.DropTable(
                name: "Funciones",
                schema: "Seguridad");

            migrationBuilder.DropTable(
                name: "TipoTelefonos",
                schema: "Relaciones");

            migrationBuilder.DropTable(
                name: "Roles",
                schema: "Seguridad");

            migrationBuilder.DropTable(
                name: "Usuarios",
                schema: "Seguridad");

            migrationBuilder.DropTable(
                name: "Afiliados",
                schema: "ARS");

            migrationBuilder.DropTable(
                name: "Intermediarios",
                schema: "ARS");

            migrationBuilder.DropTable(
                name: "Prestadores",
                schema: "ARS");

            migrationBuilder.DropTable(
                name: "TiposServicios",
                schema: "ARS");

            migrationBuilder.DropTable(
                name: "Barrios",
                schema: "Localidades");

            migrationBuilder.DropTable(
                name: "Opciones",
                schema: "Seguridad");

            migrationBuilder.DropTable(
                name: "Contratantes",
                schema: "ARS");

            migrationBuilder.DropTable(
                name: "TipoAfiliados",
                schema: "ARS");

            migrationBuilder.DropTable(
                name: "TiposPrestadores",
                schema: "ARS");

            migrationBuilder.DropTable(
                name: "Secciones",
                schema: "Localidades");

            migrationBuilder.DropTable(
                name: "Contactos",
                schema: "Relaciones");

            migrationBuilder.DropTable(
                name: "Distritos",
                schema: "Localidades");

            migrationBuilder.DropTable(
                name: "Empresas",
                schema: "Relaciones");

            migrationBuilder.DropTable(
                name: "Personas",
                schema: "Relaciones");

            migrationBuilder.DropTable(
                name: "Municipios",
                schema: "Localidades");

            migrationBuilder.DropTable(
                name: "Provincias",
                schema: "Localidades");

            migrationBuilder.DropTable(
                name: "Regiones",
                schema: "Localidades");

            migrationBuilder.DropTable(
                name: "Paises",
                schema: "Localidades");

            migrationBuilder.DropSequence(
                name: "SecuenciaAutorizaciones",
                schema: "ARS");
        }
    }
}
