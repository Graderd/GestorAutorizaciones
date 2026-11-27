/* =============================================================================
   Seeder: Seguridad.Roles
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros que aun no existan.
   ============================================================================= */

INSERT INTO [Seguridad].[Roles] (Id, Nombre, NombreNormalizado, SelloConcurrencia, CreadoPor, FechaCreacion, Activo)
SELECT NEWID(), v.Nombre, UPPER(v.Nombre), CONVERT(NVARCHAR(36), NEWID()), N'Sistema', SYSUTCDATETIME(), 1
FROM (VALUES
    (N'Administrador'),
    (N'SupervisorAutorizaciones'),
    (N'Autorizador'),
    (N'Digitador'),
    (N'Consultor'),
    (N'Auditor'),
    (N'AnalistaCatalogos'),
    (N'Integrador'),
    (N'SoporteTecnico'),
    (N'SinPermisos')
) AS v (Nombre)
WHERE NOT EXISTS (SELECT 1 FROM [Seguridad].[Roles] AS r WHERE r.NombreNormalizado = UPPER(v.Nombre));
