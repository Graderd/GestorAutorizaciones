/* =============================================================================
   Seeder: Seguridad.EmpleadosUsuarios
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros que aun no existan.
   - Requiere: 06_Empleados.sql y 07_Usuarios.sql
   - Los 20 usuarios se vinculan 1:1 con EMP-0001 a EMP-0020, en el orden de 07_Usuarios.sql.
   ============================================================================= */

INSERT INTO [Seguridad].[EmpleadosUsuarios] (IdUsuario, IdEmpleado, CreadoPor, FechaCreacion, Activo)
SELECT u.Id, e.Id, N'Sistema', SYSUTCDATETIME(), 1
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
INNER JOIN [Seguridad].[Usuarios] AS u ON u.NombreUsuarioNormalizado = UPPER(v.NombreUsuario)
INNER JOIN [Seguridad].[Empleados] AS e ON e.Codigo = N'EMP-' + RIGHT(N'0000' + CAST(v.Orden AS NVARCHAR(10)), 4)
WHERE NOT EXISTS (SELECT 1 FROM [Seguridad].[EmpleadosUsuarios] AS x WHERE x.IdUsuario = u.Id OR x.IdEmpleado = e.Id);
