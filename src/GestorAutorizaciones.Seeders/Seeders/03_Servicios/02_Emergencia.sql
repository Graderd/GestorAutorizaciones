/* =============================================================================
   Seeder: ARS.Servicios (emergencia)
   - Requiere haber ejecutado antes: 02_Tipos/05_TiposServicios.sql
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros cuyo Codigo aun no exista.
   ============================================================================= */

INSERT INTO [ARS].[Servicios] (Codigo, Descripcion, IdTipoServicio, CreadoPor, FechaCreacion, Activo)
SELECT v.Codigo, v.Descripcion, ts.Id, N'Sistema', SYSUTCDATETIME(), 1
FROM (VALUES
    (N'EMERGENCIA_GENERAL', N'Emergencia general')
) AS v (Codigo, Descripcion)
INNER JOIN [ARS].[TiposServicios] AS ts ON ts.Codigo = N'EMERGENCIA'
WHERE NOT EXISTS (SELECT 1 FROM [ARS].[Servicios] AS s WHERE s.Codigo = v.Codigo);
