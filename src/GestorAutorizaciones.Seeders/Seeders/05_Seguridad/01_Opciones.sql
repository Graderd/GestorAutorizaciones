/* =============================================================================
   Seeder: Seguridad.Opciones
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros que aun no existan.
   ============================================================================= */

INSERT INTO [Seguridad].[Opciones] (Codigo, Descripcion, CreadoPor, FechaCreacion, Activo)
SELECT v.Codigo, v.Descripcion, N'Sistema', SYSUTCDATETIME(), 1
FROM (VALUES
    (N'01', N'ARS'),
    (N'02', N'Maestro')
) AS v (Codigo, Descripcion)
WHERE NOT EXISTS (SELECT 1 FROM [Seguridad].[Opciones] AS o WHERE o.Codigo = v.Codigo);
