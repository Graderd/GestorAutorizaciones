IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    IF SCHEMA_ID(N'ARS') IS NULL EXEC(N'CREATE SCHEMA [ARS];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    IF SCHEMA_ID(N'Localidades') IS NULL EXEC(N'CREATE SCHEMA [Localidades];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    IF SCHEMA_ID(N'Relaciones') IS NULL EXEC(N'CREATE SCHEMA [Relaciones];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    IF SCHEMA_ID(N'Seguridad') IS NULL EXEC(N'CREATE SCHEMA [Seguridad];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE SEQUENCE [ARS].[SecuenciaAutorizaciones] START WITH 1 INCREMENT BY 1 NO CYCLE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Relaciones].[Empresas] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Empresas_Id] DEFAULT (NEWSEQUENTIALID()),
        [Nombre] nvarchar(200) NOT NULL,
        [RNC] char(9) NOT NULL,
        [FechaConstitucion] date NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Empresas_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Empresas_Activo] DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_Empresas] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Seguridad].[HistorialSeeders] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_HistorialSeeders_Id] DEFAULT (NEWSEQUENTIALID()),
        [NombreArchivo] nvarchar(260) NOT NULL,
        [FechaEjecucion] datetime2 NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_HistorialSeeders_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_HistorialSeeders_Activo] DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_HistorialSeeders] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Seguridad].[Opciones] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Opciones_Id] DEFAULT (NEWSEQUENTIALID()),
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Opciones_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Opciones_Activo] DEFAULT CAST(1 AS bit),
        [Codigo] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_Opciones] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Localidades].[Paises] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Paises_Id] DEFAULT (NEWSEQUENTIALID()),
        [Acronimo] nvarchar(10) NULL,
        [Denonimo] nvarchar(100) NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Paises_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Paises_Activo] DEFAULT CAST(1 AS bit),
        [Codigo] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_Paises] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Relaciones].[Personas] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Personas_Id] DEFAULT (NEWSEQUENTIALID()),
        [Nombre] nvarchar(100) NOT NULL,
        [Apellido] nvarchar(100) NOT NULL,
        [NumeroDocumento] char(11) NOT NULL,
        [FechaNacimiento] date NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Personas_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Personas_Activo] DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_Personas] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Seguridad].[Roles] (
        [Id] uniqueidentifier NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Roles_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Roles_Activo] DEFAULT CAST(1 AS bit),
        [Nombre] nvarchar(256) NULL,
        [NombreNormalizado] nvarchar(256) NULL,
        [SelloConcurrencia] nvarchar(max) NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [ARS].[TipoAfiliados] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_TipoAfiliados_Id] DEFAULT (NEWSEQUENTIALID()),
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_TipoAfiliados_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_TipoAfiliados_Activo] DEFAULT CAST(1 AS bit),
        [Codigo] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_TipoAfiliados] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Relaciones].[TipoDirecciones] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_TipoDirecciones_Id] DEFAULT (NEWSEQUENTIALID()),
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_TipoDirecciones_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_TipoDirecciones_Activo] DEFAULT CAST(1 AS bit),
        [Codigo] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_TipoDirecciones] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [ARS].[TiposPrestadores] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_TiposPrestadores_Id] DEFAULT (NEWSEQUENTIALID()),
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_TiposPrestadores_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_TiposPrestadores_Activo] DEFAULT CAST(1 AS bit),
        [Codigo] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_TiposPrestadores] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [ARS].[TiposServicios] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_TiposServicios_Id] DEFAULT (NEWSEQUENTIALID()),
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_TiposServicios_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_TiposServicios_Activo] DEFAULT CAST(1 AS bit),
        [Codigo] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_TiposServicios] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Relaciones].[TipoTelefonos] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_TipoTelefonos_Id] DEFAULT (NEWSEQUENTIALID()),
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_TipoTelefonos_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_TipoTelefonos_Activo] DEFAULT CAST(1 AS bit),
        [Codigo] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_TipoTelefonos] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Seguridad].[Usuarios] (
        [Id] uniqueidentifier NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Usuarios_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Usuarios_Activo] DEFAULT CAST(1 AS bit),
        [NombreUsuario] nvarchar(256) NULL,
        [NombreUsuarioNormalizado] nvarchar(256) NULL,
        [CorreoElectronico] nvarchar(256) NULL,
        [CorreoElectronicoNormalizado] nvarchar(256) NULL,
        [CorreoConfirmado] bit NOT NULL,
        [HashContrasenia] nvarchar(max) NULL,
        [SelloSeguridad] nvarchar(max) NULL,
        [SelloConcurrencia] nvarchar(max) NULL,
        [NumeroTelefono] nvarchar(max) NULL,
        [TelefonoConfirmado] bit NOT NULL,
        [DobleFactorHabilitado] bit NOT NULL,
        [FinBloqueo] datetimeoffset NULL,
        [BloqueoHabilitado] bit NOT NULL,
        [IntentosFallidos] int NOT NULL,
        CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Seguridad].[Funciones] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Funciones_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdOpcion] uniqueidentifier NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Funciones_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Funciones_Activo] DEFAULT CAST(1 AS bit),
        [Codigo] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_Funciones] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Funciones_Opciones_IdOpcion] FOREIGN KEY ([IdOpcion]) REFERENCES [Seguridad].[Opciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Localidades].[Regiones] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Regiones_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdPais] uniqueidentifier NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Regiones_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Regiones_Activo] DEFAULT CAST(1 AS bit),
        [Codigo] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_Regiones] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Regiones_Paises_IdPais] FOREIGN KEY ([IdPais]) REFERENCES [Localidades].[Paises] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Relaciones].[Contactos] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Contactos_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdPersona] uniqueidentifier NULL,
        [IdEmpresa] uniqueidentifier NULL,
        [EsPersona] bit NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Contactos_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Contactos_Activo] DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_Contactos] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Contactos_Tipo] CHECK (([EsPersona] = 1 AND [IdPersona] IS NOT NULL AND [IdEmpresa] IS NULL) OR ([EsPersona] = 0 AND [IdEmpresa] IS NOT NULL AND [IdPersona] IS NULL)),
        CONSTRAINT [FK_Contactos_Empresas_IdEmpresa] FOREIGN KEY ([IdEmpresa]) REFERENCES [Relaciones].[Empresas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Contactos_Personas_IdPersona] FOREIGN KEY ([IdPersona]) REFERENCES [Relaciones].[Personas] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Seguridad].[RolesClaims] (
        [Id] int NOT NULL IDENTITY,
        [IdRol] uniqueidentifier NOT NULL,
        [TipoClaim] nvarchar(max) NULL,
        [ValorClaim] nvarchar(max) NULL,
        CONSTRAINT [PK_RolesClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RolesClaims_Roles_IdRol] FOREIGN KEY ([IdRol]) REFERENCES [Seguridad].[Roles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [ARS].[ReglasDistribucion] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_ReglasDistribucion_Id] DEFAULT (NEWSEQUENTIALID()),
        [PorcentajeArs] decimal(5,2) NOT NULL,
        [IdTipoServicio] uniqueidentifier NULL,
        [VigenteDesde] datetime2 NOT NULL,
        [VigenteHasta] datetime2 NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_ReglasDistribucion_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_ReglasDistribucion_Activo] DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_ReglasDistribucion] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ReglasDistribucion_Porcentaje] CHECK ([PorcentajeArs] >= 0 AND [PorcentajeArs] <= 100),
        CONSTRAINT [FK_ReglasDistribucion_TiposServicios_IdTipoServicio] FOREIGN KEY ([IdTipoServicio]) REFERENCES [ARS].[TiposServicios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [ARS].[Servicios] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Servicios_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdTipoServicio] uniqueidentifier NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Servicios_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Servicios_Activo] DEFAULT CAST(1 AS bit),
        [Codigo] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_Servicios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Servicios_TiposServicios_IdTipoServicio] FOREIGN KEY ([IdTipoServicio]) REFERENCES [ARS].[TiposServicios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [ARS].[TiposPrestadoresTiposServicios] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_TiposPrestadoresTiposServicios_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdTipoPrestador] uniqueidentifier NOT NULL,
        [IdTipoServicio] uniqueidentifier NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_TiposPrestadoresTiposServicios_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_TiposPrestadoresTiposServicios_Activo] DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_TiposPrestadoresTiposServicios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TiposPrestadoresTiposServicios_TiposPrestadores_IdTipoPrestador] FOREIGN KEY ([IdTipoPrestador]) REFERENCES [ARS].[TiposPrestadores] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TiposPrestadoresTiposServicios_TiposServicios_IdTipoServicio] FOREIGN KEY ([IdTipoServicio]) REFERENCES [ARS].[TiposServicios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Seguridad].[UsuariosClaims] (
        [Id] int NOT NULL IDENTITY,
        [IdUsuario] uniqueidentifier NOT NULL,
        [TipoClaim] nvarchar(max) NULL,
        [ValorClaim] nvarchar(max) NULL,
        CONSTRAINT [PK_UsuariosClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UsuariosClaims_Usuarios_IdUsuario] FOREIGN KEY ([IdUsuario]) REFERENCES [Seguridad].[Usuarios] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Seguridad].[UsuariosLogins] (
        [ProveedorLogin] nvarchar(450) NOT NULL,
        [LlaveProveedor] nvarchar(450) NOT NULL,
        [NombreProveedor] nvarchar(max) NULL,
        [IdUsuario] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_UsuariosLogins] PRIMARY KEY ([ProveedorLogin], [LlaveProveedor]),
        CONSTRAINT [FK_UsuariosLogins_Usuarios_IdUsuario] FOREIGN KEY ([IdUsuario]) REFERENCES [Seguridad].[Usuarios] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Seguridad].[UsuariosRoles] (
        [IdUsuario] uniqueidentifier NOT NULL,
        [IdRol] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_UsuariosRoles] PRIMARY KEY ([IdUsuario], [IdRol]),
        CONSTRAINT [FK_UsuariosRoles_Roles_IdRol] FOREIGN KEY ([IdRol]) REFERENCES [Seguridad].[Roles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UsuariosRoles_Usuarios_IdUsuario] FOREIGN KEY ([IdUsuario]) REFERENCES [Seguridad].[Usuarios] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Seguridad].[UsuariosTokens] (
        [IdUsuario] uniqueidentifier NOT NULL,
        [ProveedorLogin] nvarchar(450) NOT NULL,
        [Nombre] nvarchar(450) NOT NULL,
        [Valor] nvarchar(max) NULL,
        CONSTRAINT [PK_UsuariosTokens] PRIMARY KEY ([IdUsuario], [ProveedorLogin], [Nombre]),
        CONSTRAINT [FK_UsuariosTokens_Usuarios_IdUsuario] FOREIGN KEY ([IdUsuario]) REFERENCES [Seguridad].[Usuarios] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Seguridad].[Permisos] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Permisos_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdFuncion] uniqueidentifier NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Permisos_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Permisos_Activo] DEFAULT CAST(1 AS bit),
        [Codigo] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_Permisos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Permisos_Funciones_IdFuncion] FOREIGN KEY ([IdFuncion]) REFERENCES [Seguridad].[Funciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Localidades].[Provincias] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Provincias_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdPais] uniqueidentifier NOT NULL,
        [IdRegion] uniqueidentifier NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Provincias_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Provincias_Activo] DEFAULT CAST(1 AS bit),
        [Codigo] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_Provincias] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Provincias_Paises_IdPais] FOREIGN KEY ([IdPais]) REFERENCES [Localidades].[Paises] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Provincias_Regiones_IdRegion] FOREIGN KEY ([IdRegion]) REFERENCES [Localidades].[Regiones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [ARS].[Contratantes] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Contratantes_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdContacto] uniqueidentifier NOT NULL,
        [NumeroContratante] nvarchar(20) NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Contratantes_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Contratantes_Activo] DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_Contratantes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Contratantes_Contactos_IdContacto] FOREIGN KEY ([IdContacto]) REFERENCES [Relaciones].[Contactos] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Seguridad].[Empleados] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Empleados_Id] DEFAULT (NEWSEQUENTIALID()),
        [Codigo] nvarchar(20) NOT NULL,
        [IdContacto] uniqueidentifier NOT NULL,
        [FechaIngreso] date NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Empleados_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Empleados_Activo] DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_Empleados] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Empleados_Contactos_IdContacto] FOREIGN KEY ([IdContacto]) REFERENCES [Relaciones].[Contactos] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [ARS].[Intermediarios] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Intermediarios_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdContacto] uniqueidentifier NOT NULL,
        [NumeroIntermediario] nvarchar(20) NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Intermediarios_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Intermediarios_Activo] DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_Intermediarios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Intermediarios_Contactos_IdContacto] FOREIGN KEY ([IdContacto]) REFERENCES [Relaciones].[Contactos] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [ARS].[Prestadores] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Prestadores_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdContacto] uniqueidentifier NOT NULL,
        [NumeroPrestador] nvarchar(20) NOT NULL,
        [IdTipoPrestador] uniqueidentifier NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Prestadores_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Prestadores_Activo] DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_Prestadores] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Prestadores_Contactos_IdContacto] FOREIGN KEY ([IdContacto]) REFERENCES [Relaciones].[Contactos] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Prestadores_TiposPrestadores_IdTipoPrestador] FOREIGN KEY ([IdTipoPrestador]) REFERENCES [ARS].[TiposPrestadores] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Localidades].[Municipios] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Municipios_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdProvincia] uniqueidentifier NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Municipios_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Municipios_Activo] DEFAULT CAST(1 AS bit),
        [Codigo] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_Municipios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Municipios_Provincias_IdProvincia] FOREIGN KEY ([IdProvincia]) REFERENCES [Localidades].[Provincias] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [ARS].[Afiliados] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Afiliados_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdTipoAfiliado] uniqueidentifier NOT NULL,
        [IdPersona] uniqueidentifier NOT NULL,
        [IdTitular] uniqueidentifier NULL,
        [IdContratante] uniqueidentifier NOT NULL,
        [NumeroAfiliado] nvarchar(20) NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Afiliados_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Afiliados_Activo] DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_Afiliados] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Afiliados_TitularDistinto] CHECK ([IdTitular] IS NULL OR [IdTitular] <> [Id]),
        CONSTRAINT [FK_Afiliados_Afiliados_IdTitular] FOREIGN KEY ([IdTitular]) REFERENCES [ARS].[Afiliados] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Afiliados_Contratantes_IdContratante] FOREIGN KEY ([IdContratante]) REFERENCES [ARS].[Contratantes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Afiliados_Personas_IdPersona] FOREIGN KEY ([IdPersona]) REFERENCES [Relaciones].[Personas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Afiliados_TipoAfiliados_IdTipoAfiliado] FOREIGN KEY ([IdTipoAfiliado]) REFERENCES [ARS].[TipoAfiliados] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Seguridad].[EmpleadosUsuarios] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_EmpleadosUsuarios_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdUsuario] uniqueidentifier NOT NULL,
        [IdEmpleado] uniqueidentifier NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_EmpleadosUsuarios_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_EmpleadosUsuarios_Activo] DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_EmpleadosUsuarios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EmpleadosUsuarios_Empleados_IdEmpleado] FOREIGN KEY ([IdEmpleado]) REFERENCES [Seguridad].[Empleados] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_EmpleadosUsuarios_Usuarios_IdUsuario] FOREIGN KEY ([IdUsuario]) REFERENCES [Seguridad].[Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Localidades].[Distritos] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Distritos_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdMunicipio] uniqueidentifier NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Distritos_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Distritos_Activo] DEFAULT CAST(1 AS bit),
        [Codigo] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_Distritos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Distritos_Municipios_IdMunicipio] FOREIGN KEY ([IdMunicipio]) REFERENCES [Localidades].[Municipios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [ARS].[Autorizaciones] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Autorizaciones_Id] DEFAULT (NEWSEQUENTIALID()),
        [NumeroAutorizacion] nvarchar(20) NOT NULL,
        [IdAfiliado] uniqueidentifier NOT NULL,
        [IdPrestador] uniqueidentifier NOT NULL,
        [IdIntermediario] uniqueidentifier NOT NULL,
        [IdContratante] uniqueidentifier NOT NULL,
        [FechaAutorizacion] datetime2 NOT NULL,
        [MontoReclamadoTotal] decimal(18,2) NOT NULL,
        [MontoArsTotal] decimal(18,2) NOT NULL,
        [MontoAfiliadoTotal] decimal(18,2) NOT NULL,
        [ClaveIdempotencia] uniqueidentifier NOT NULL,
        [HashSolicitud] char(64) NOT NULL,
        [VersionFila] rowversion NOT NULL,
        [MotivoInactivacion] nvarchar(500) NULL,
        [FechaInactivacion] datetime2 NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Autorizaciones_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Autorizaciones_Activo] DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_Autorizaciones] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Autorizaciones_Totales] CHECK ([MontoReclamadoTotal] >= 0 AND [MontoArsTotal] >= 0 AND [MontoAfiliadoTotal] >= 0 AND [MontoArsTotal] + [MontoAfiliadoTotal] = [MontoReclamadoTotal]),
        CONSTRAINT [FK_Autorizaciones_Afiliados_IdAfiliado] FOREIGN KEY ([IdAfiliado]) REFERENCES [ARS].[Afiliados] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Autorizaciones_Contratantes_IdContratante] FOREIGN KEY ([IdContratante]) REFERENCES [ARS].[Contratantes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Autorizaciones_Intermediarios_IdIntermediario] FOREIGN KEY ([IdIntermediario]) REFERENCES [ARS].[Intermediarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Autorizaciones_Prestadores_IdPrestador] FOREIGN KEY ([IdPrestador]) REFERENCES [ARS].[Prestadores] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Relaciones].[Telefonos] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Telefonos_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdTipoTelefono] uniqueidentifier NOT NULL,
        [IdContacto] uniqueidentifier NULL,
        [IdAfiliado] uniqueidentifier NULL,
        [NumeroTelefono] varchar(10) NOT NULL,
        [Predeterminado] bit NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Telefonos_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Telefonos_Activo] DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_Telefonos] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Telefonos_Propietario] CHECK (([IdContacto] IS NOT NULL AND [IdAfiliado] IS NULL) OR ([IdContacto] IS NULL AND [IdAfiliado] IS NOT NULL)),
        CONSTRAINT [FK_Telefonos_Afiliados_IdAfiliado] FOREIGN KEY ([IdAfiliado]) REFERENCES [ARS].[Afiliados] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Telefonos_Contactos_IdContacto] FOREIGN KEY ([IdContacto]) REFERENCES [Relaciones].[Contactos] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Telefonos_TipoTelefonos_IdTipoTelefono] FOREIGN KEY ([IdTipoTelefono]) REFERENCES [Relaciones].[TipoTelefonos] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Localidades].[Secciones] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Secciones_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdDistrito] uniqueidentifier NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Secciones_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Secciones_Activo] DEFAULT CAST(1 AS bit),
        [Codigo] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_Secciones] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Secciones_Distritos_IdDistrito] FOREIGN KEY ([IdDistrito]) REFERENCES [Localidades].[Distritos] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [ARS].[AutorizacionesDetalle] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_AutorizacionesDetalle_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdAutorizacion] uniqueidentifier NOT NULL,
        [IdServicio] uniqueidentifier NOT NULL,
        [MontoReclamado] decimal(18,2) NOT NULL,
        [PorcentajeCobertura] decimal(5,2) NOT NULL,
        [MontoArs] decimal(18,2) NOT NULL,
        [MontoAfiliado] decimal(18,2) NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_AutorizacionesDetalle_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_AutorizacionesDetalle_Activo] DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_AutorizacionesDetalle] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_AutorizacionesDetalle_Montos] CHECK ([MontoReclamado] > 0 AND [MontoArs] >= 0 AND [MontoAfiliado] >= 0 AND [PorcentajeCobertura] >= 0 AND [PorcentajeCobertura] <= 100 AND [MontoArs] + [MontoAfiliado] = [MontoReclamado]),
        CONSTRAINT [FK_AutorizacionesDetalle_Autorizaciones_IdAutorizacion] FOREIGN KEY ([IdAutorizacion]) REFERENCES [ARS].[Autorizaciones] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AutorizacionesDetalle_Servicios_IdServicio] FOREIGN KEY ([IdServicio]) REFERENCES [ARS].[Servicios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Localidades].[Barrios] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Barrios_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdSeccion] uniqueidentifier NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Barrios_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Barrios_Activo] DEFAULT CAST(1 AS bit),
        [Codigo] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_Barrios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Barrios_Secciones_IdSeccion] FOREIGN KEY ([IdSeccion]) REFERENCES [Localidades].[Secciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Localidades].[SubBarrios] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_SubBarrios_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdBarrio] uniqueidentifier NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_SubBarrios_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_SubBarrios_Activo] DEFAULT CAST(1 AS bit),
        [Codigo] nvarchar(20) NOT NULL,
        [Descripcion] nvarchar(150) NOT NULL,
        CONSTRAINT [PK_SubBarrios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SubBarrios_Barrios_IdBarrio] FOREIGN KEY ([IdBarrio]) REFERENCES [Localidades].[Barrios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE TABLE [Relaciones].[Direcciones] (
        [Id] uniqueidentifier NOT NULL CONSTRAINT [DF_Direcciones_Id] DEFAULT (NEWSEQUENTIALID()),
        [IdTipoDireccion] uniqueidentifier NOT NULL,
        [IdContacto] uniqueidentifier NULL,
        [IdAfiliado] uniqueidentifier NULL,
        [Calle] nvarchar(200) NOT NULL,
        [NumeroCalle] nvarchar(20) NOT NULL DEFAULT N'1',
        [NumeroCasaApartamento] nvarchar(50) NULL,
        [Referencia] nvarchar(500) NULL,
        [IdSubBarrio] uniqueidentifier NULL,
        [IdBarrio] uniqueidentifier NOT NULL,
        [Predeterminada] bit NOT NULL,
        [CreadoPor] nvarchar(256) NOT NULL,
        [FechaCreacion] datetime2(7) NOT NULL CONSTRAINT [DF_Direcciones_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
        [UltimaActualizacionPor] nvarchar(256) NULL,
        [UltimaFechaActualizacion] datetime2(7) NULL,
        [Activo] bit NOT NULL CONSTRAINT [DF_Direcciones_Activo] DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_Direcciones] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Direcciones_Propietario] CHECK (([IdContacto] IS NOT NULL AND [IdAfiliado] IS NULL) OR ([IdContacto] IS NULL AND [IdAfiliado] IS NOT NULL)),
        CONSTRAINT [FK_Direcciones_Afiliados_IdAfiliado] FOREIGN KEY ([IdAfiliado]) REFERENCES [ARS].[Afiliados] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Direcciones_Barrios_IdBarrio] FOREIGN KEY ([IdBarrio]) REFERENCES [Localidades].[Barrios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Direcciones_Contactos_IdContacto] FOREIGN KEY ([IdContacto]) REFERENCES [Relaciones].[Contactos] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Direcciones_SubBarrios_IdSubBarrio] FOREIGN KEY ([IdSubBarrio]) REFERENCES [Localidades].[SubBarrios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Direcciones_TipoDirecciones_IdTipoDireccion] FOREIGN KEY ([IdTipoDireccion]) REFERENCES [Relaciones].[TipoDirecciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Afiliados_IdContratante] ON [ARS].[Afiliados] ([IdContratante]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Afiliados_IdTipoAfiliado] ON [ARS].[Afiliados] ([IdTipoAfiliado]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Afiliados_IdTitular] ON [ARS].[Afiliados] ([IdTitular]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Afiliados_IdPersona] ON [ARS].[Afiliados] ([IdPersona]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Afiliados_NumeroAfiliado] ON [ARS].[Afiliados] ([NumeroAfiliado]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Autorizaciones_FechaAutorizacion] ON [ARS].[Autorizaciones] ([FechaAutorizacion] DESC, [Id] DESC) INCLUDE ([NumeroAutorizacion], [IdAfiliado], [IdPrestador], [IdIntermediario], [IdContratante], [MontoReclamadoTotal], [MontoArsTotal], [MontoAfiliadoTotal], [Activo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Autorizaciones_IdAfiliado_FechaAutorizacion] ON [ARS].[Autorizaciones] ([IdAfiliado], [FechaAutorizacion] DESC, [Id] DESC) INCLUDE ([NumeroAutorizacion], [IdPrestador], [IdIntermediario], [IdContratante], [MontoReclamadoTotal], [MontoArsTotal], [MontoAfiliadoTotal], [Activo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Autorizaciones_IdContratante_FechaAutorizacion] ON [ARS].[Autorizaciones] ([IdContratante], [FechaAutorizacion] DESC, [Id] DESC) INCLUDE ([NumeroAutorizacion], [IdAfiliado], [IdPrestador], [IdIntermediario], [MontoReclamadoTotal], [MontoArsTotal], [MontoAfiliadoTotal], [Activo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Autorizaciones_IdIntermediario_FechaAutorizacion] ON [ARS].[Autorizaciones] ([IdIntermediario], [FechaAutorizacion] DESC, [Id] DESC) INCLUDE ([NumeroAutorizacion], [IdAfiliado], [IdPrestador], [IdContratante], [MontoReclamadoTotal], [MontoArsTotal], [MontoAfiliadoTotal], [Activo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Autorizaciones_IdPrestador_FechaAutorizacion] ON [ARS].[Autorizaciones] ([IdPrestador], [FechaAutorizacion] DESC, [Id] DESC) INCLUDE ([NumeroAutorizacion], [IdAfiliado], [IdIntermediario], [IdContratante], [MontoReclamadoTotal], [MontoArsTotal], [MontoAfiliadoTotal], [Activo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Autorizaciones_ClaveIdempotencia] ON [ARS].[Autorizaciones] ([ClaveIdempotencia]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Autorizaciones_NumeroAutorizacion] ON [ARS].[Autorizaciones] ([NumeroAutorizacion]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_AutorizacionesDetalle_Servicio_Autorizacion] ON [ARS].[AutorizacionesDetalle] ([IdServicio], [IdAutorizacion]) INCLUDE ([MontoReclamado], [PorcentajeCobertura], [MontoArs], [MontoAfiliado]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_AutorizacionesDetalle_Autorizacion_Servicio] ON [ARS].[AutorizacionesDetalle] ([IdAutorizacion], [IdServicio]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Barrios_IdSeccion] ON [Localidades].[Barrios] ([IdSeccion]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Barrios_Codigo] ON [Localidades].[Barrios] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UQ_Contactos_IdEmpresa] ON [Relaciones].[Contactos] ([IdEmpresa]) WHERE [IdEmpresa] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UQ_Contactos_IdPersona] ON [Relaciones].[Contactos] ([IdPersona]) WHERE [IdPersona] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Contratantes_IdContacto] ON [ARS].[Contratantes] ([IdContacto]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Contratantes_NumeroContratante] ON [ARS].[Contratantes] ([NumeroContratante]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Direcciones_IdAfiliado] ON [Relaciones].[Direcciones] ([IdAfiliado]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Direcciones_IdBarrio] ON [Relaciones].[Direcciones] ([IdBarrio]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Direcciones_IdContacto] ON [Relaciones].[Direcciones] ([IdContacto]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Direcciones_IdSubBarrio] ON [Relaciones].[Direcciones] ([IdSubBarrio]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Direcciones_IdTipoDireccion] ON [Relaciones].[Direcciones] ([IdTipoDireccion]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Distritos_IdMunicipio] ON [Localidades].[Distritos] ([IdMunicipio]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Distritos_Codigo] ON [Localidades].[Distritos] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Empleados_IdContacto] ON [Seguridad].[Empleados] ([IdContacto]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Empleados_Codigo] ON [Seguridad].[Empleados] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_EmpleadosUsuarios_IdEmpleado] ON [Seguridad].[EmpleadosUsuarios] ([IdEmpleado]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_EmpleadosUsuarios_IdUsuario] ON [Seguridad].[EmpleadosUsuarios] ([IdUsuario]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Empresas_RNC] ON [Relaciones].[Empresas] ([RNC]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Funciones_IdOpcion] ON [Seguridad].[Funciones] ([IdOpcion]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Funciones_Codigo] ON [Seguridad].[Funciones] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_HistorialSeeders_NombreArchivo] ON [Seguridad].[HistorialSeeders] ([NombreArchivo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Intermediarios_IdContacto] ON [ARS].[Intermediarios] ([IdContacto]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Intermediarios_NumeroIntermediario] ON [ARS].[Intermediarios] ([NumeroIntermediario]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Municipios_IdProvincia] ON [Localidades].[Municipios] ([IdProvincia]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Municipios_Codigo] ON [Localidades].[Municipios] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Opciones_Codigo] ON [Seguridad].[Opciones] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Paises_Codigo] ON [Localidades].[Paises] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Permisos_IdFuncion] ON [Seguridad].[Permisos] ([IdFuncion]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Permisos_Codigo] ON [Seguridad].[Permisos] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Personas_NumeroDocumento] ON [Relaciones].[Personas] ([NumeroDocumento]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Prestadores_IdTipoPrestador] ON [ARS].[Prestadores] ([IdTipoPrestador]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Prestadores_IdContacto] ON [ARS].[Prestadores] ([IdContacto]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Prestadores_NumeroPrestador] ON [ARS].[Prestadores] ([NumeroPrestador]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Provincias_IdPais] ON [Localidades].[Provincias] ([IdPais]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Provincias_IdRegion] ON [Localidades].[Provincias] ([IdRegion]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Provincias_Codigo] ON [Localidades].[Provincias] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Regiones_IdPais] ON [Localidades].[Regiones] ([IdPais]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Regiones_Codigo] ON [Localidades].[Regiones] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_ReglasDistribucion_IdTipoServicio] ON [ARS].[ReglasDistribucion] ([IdTipoServicio]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [Seguridad].[Roles] ([NombreNormalizado]) WHERE [NombreNormalizado] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_RolesClaims_IdRol] ON [Seguridad].[RolesClaims] ([IdRol]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Secciones_IdDistrito] ON [Localidades].[Secciones] ([IdDistrito]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Secciones_Codigo] ON [Localidades].[Secciones] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Servicios_IdTipoServicio] ON [ARS].[Servicios] ([IdTipoServicio]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Servicios_Codigo] ON [ARS].[Servicios] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_SubBarrios_IdBarrio] ON [Localidades].[SubBarrios] ([IdBarrio]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_SubBarrios_Codigo] ON [Localidades].[SubBarrios] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Telefonos_IdAfiliado] ON [Relaciones].[Telefonos] ([IdAfiliado]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Telefonos_IdContacto] ON [Relaciones].[Telefonos] ([IdContacto]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_Telefonos_IdTipoTelefono] ON [Relaciones].[Telefonos] ([IdTipoTelefono]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Telefonos_NumeroTelefono] ON [Relaciones].[Telefonos] ([NumeroTelefono]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_TipoAfiliados_Codigo] ON [ARS].[TipoAfiliados] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_TipoDirecciones_Codigo] ON [Relaciones].[TipoDirecciones] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_TiposPrestadores_Codigo] ON [ARS].[TiposPrestadores] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_TiposPrestadoresTiposServicios_IdTipoServicio] ON [ARS].[TiposPrestadoresTiposServicios] ([IdTipoServicio]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_TiposPrestadoresTiposServicios_Par] ON [ARS].[TiposPrestadoresTiposServicios] ([IdTipoPrestador], [IdTipoServicio]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_TiposServicios_Codigo] ON [ARS].[TiposServicios] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_TipoTelefonos_Codigo] ON [Relaciones].[TipoTelefonos] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [Seguridad].[Usuarios] ([CorreoElectronicoNormalizado]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [Seguridad].[Usuarios] ([NombreUsuarioNormalizado]) WHERE [NombreUsuarioNormalizado] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_UsuariosClaims_IdUsuario] ON [Seguridad].[UsuariosClaims] ([IdUsuario]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_UsuariosLogins_IdUsuario] ON [Seguridad].[UsuariosLogins] ([IdUsuario]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    CREATE INDEX [IX_UsuariosRoles_IdRol] ON [Seguridad].[UsuariosRoles] ([IdRol]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126233222_Inicial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261126233222_Inicial', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050343_Outbox'
)
BEGIN
    IF SCHEMA_ID(N'Mensajeria') IS NULL EXEC(N'CREATE SCHEMA [Mensajeria];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050343_Outbox'
)
BEGIN
    CREATE TABLE [Mensajeria].[InboxState] (
        [Id] bigint NOT NULL IDENTITY,
        [MessageId] uniqueidentifier NOT NULL,
        [ConsumerId] uniqueidentifier NOT NULL,
        [LockId] uniqueidentifier NOT NULL,
        [RowVersion] rowversion NULL,
        [Received] datetime2 NOT NULL,
        [ReceiveCount] int NOT NULL,
        [ExpirationTime] datetime2 NULL,
        [Consumed] datetime2 NULL,
        [Delivered] datetime2 NULL,
        [LastSequenceNumber] bigint NULL,
        CONSTRAINT [PK_InboxState] PRIMARY KEY ([Id]),
        CONSTRAINT [AK_InboxState_MessageId_ConsumerId] UNIQUE ([MessageId], [ConsumerId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050343_Outbox'
)
BEGIN
    CREATE TABLE [Mensajeria].[OutboxState] (
        [OutboxId] uniqueidentifier NOT NULL,
        [LockId] uniqueidentifier NOT NULL,
        [RowVersion] rowversion NULL,
        [Created] datetime2 NOT NULL,
        [Delivered] datetime2 NULL,
        [LastSequenceNumber] bigint NULL,
        CONSTRAINT [PK_OutboxState] PRIMARY KEY ([OutboxId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050343_Outbox'
)
BEGIN
    CREATE TABLE [Mensajeria].[OutboxMessage] (
        [SequenceNumber] bigint NOT NULL IDENTITY,
        [EnqueueTime] datetime2 NULL,
        [SentTime] datetime2 NOT NULL,
        [Headers] nvarchar(max) NULL,
        [Properties] nvarchar(max) NULL,
        [InboxMessageId] uniqueidentifier NULL,
        [InboxConsumerId] uniqueidentifier NULL,
        [OutboxId] uniqueidentifier NULL,
        [MessageId] uniqueidentifier NOT NULL,
        [ContentType] nvarchar(256) NOT NULL,
        [MessageType] nvarchar(max) NOT NULL,
        [Body] nvarchar(max) NOT NULL,
        [ConversationId] uniqueidentifier NULL,
        [CorrelationId] uniqueidentifier NULL,
        [InitiatorId] uniqueidentifier NULL,
        [RequestId] uniqueidentifier NULL,
        [SourceAddress] nvarchar(256) NULL,
        [DestinationAddress] nvarchar(256) NULL,
        [ResponseAddress] nvarchar(256) NULL,
        [FaultAddress] nvarchar(256) NULL,
        [ExpirationTime] datetime2 NULL,
        CONSTRAINT [PK_OutboxMessage] PRIMARY KEY ([SequenceNumber]),
        CONSTRAINT [FK_OutboxMessage_InboxState_InboxMessageId_InboxConsumerId] FOREIGN KEY ([InboxMessageId], [InboxConsumerId]) REFERENCES [Mensajeria].[InboxState] ([MessageId], [ConsumerId]),
        CONSTRAINT [FK_OutboxMessage_OutboxState_OutboxId] FOREIGN KEY ([OutboxId]) REFERENCES [Mensajeria].[OutboxState] ([OutboxId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050343_Outbox'
)
BEGIN
    CREATE INDEX [IX_InboxState_Delivered] ON [Mensajeria].[InboxState] ([Delivered]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050343_Outbox'
)
BEGIN
    CREATE INDEX [IX_OutboxMessage_EnqueueTime] ON [Mensajeria].[OutboxMessage] ([EnqueueTime]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050343_Outbox'
)
BEGIN
    CREATE INDEX [IX_OutboxMessage_ExpirationTime] ON [Mensajeria].[OutboxMessage] ([ExpirationTime]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050343_Outbox'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_OutboxMessage_InboxMessageId_InboxConsumerId_SequenceNumber] ON [Mensajeria].[OutboxMessage] ([InboxMessageId], [InboxConsumerId], [SequenceNumber]) WHERE [InboxMessageId] IS NOT NULL AND [InboxConsumerId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050343_Outbox'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_OutboxMessage_OutboxId_SequenceNumber] ON [Mensajeria].[OutboxMessage] ([OutboxId], [SequenceNumber]) WHERE [OutboxId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050343_Outbox'
)
BEGIN
    CREATE INDEX [IX_OutboxState_Created] ON [Mensajeria].[OutboxState] ([Created]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127050343_Outbox'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127050343_Outbox', N'10.0.15');
END;

COMMIT;
GO

