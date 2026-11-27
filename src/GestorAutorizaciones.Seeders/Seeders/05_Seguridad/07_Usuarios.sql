/* =============================================================================
   Seeder: Seguridad.Usuarios
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros que aun no existan.
   - Contrasenia de todos: Demo#2026 (hash PasswordHasher<Usuario>, generado con: seeders generar-hash Demo#2026).
   - bloqueado1: bloqueado hasta el anio 2100. inactivo1: Activo = 0.
   ============================================================================= */

INSERT INTO [Seguridad].[Usuarios] (
    Id, NombreUsuario, NombreUsuarioNormalizado, CorreoElectronico, CorreoElectronicoNormalizado, CorreoConfirmado,
    HashContrasenia, SelloSeguridad, SelloConcurrencia, NumeroTelefono, TelefonoConfirmado, DobleFactorHabilitado,
    FinBloqueo, BloqueoHabilitado, IntentosFallidos, CreadoPor, FechaCreacion, Activo)
SELECT
    NEWID(), v.NombreUsuario, UPPER(v.NombreUsuario), NULL, NULL, 1,
    N'AQAAAAIAAYagAAAAEP0rR8Lyo1IF+HPvNGPru8YpGiQVrczGiDiR4tFD2IFb4WEB53ebJZOKjli5V+WG/w==',
    CONVERT(NVARCHAR(36), NEWID()), CONVERT(NVARCHAR(36), NEWID()), NULL, 0, 0,
    CASE WHEN v.NombreUsuario = N'bloqueado1' THEN CAST('2100-01-01T00:00:00+00:00' AS DATETIMEOFFSET) ELSE NULL END,
    1, 0, N'Sistema', SYSUTCDATETIME(),
    CASE WHEN v.NombreUsuario = N'inactivo1' THEN 0 ELSE 1 END
FROM (VALUES
    (1, N'admin'),
    (2, N'supervisor1'),
    (3, N'autorizador1'),
    (4, N'autorizador2'),
    (5, N'autorizador3'),
    (6, N'autorizador4'),
    (7, N'digitador1'),
    (8, N'digitador2'),
    (9, N'digitador3'),
    (10, N'digitador4'),
    (11, N'consultor1'),
    (12, N'consultor2'),
    (13, N'auditor1'),
    (14, N'analista1'),
    (15, N'integrador1'),
    (16, N'soporte1'),
    (17, N'sinpermisos1'),
    (18, N'bloqueado1'),
    (19, N'inactivo1'),
    (20, N'supervisor2')
) AS v (Orden, NombreUsuario)
WHERE NOT EXISTS (SELECT 1 FROM [Seguridad].[Usuarios] AS u WHERE u.NombreUsuarioNormalizado = UPPER(v.NombreUsuario));
