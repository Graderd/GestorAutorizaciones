/* =============================================================================
   Seeder: Relaciones.TipoDirecciones
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros cuyo Codigo aun no exista.
   ============================================================================= */

INSERT INTO [Relaciones].[TipoDirecciones] (Codigo, Descripcion, CreadoPor, FechaCreacion, Activo)
SELECT v.Codigo, v.Descripcion, N'Sistema', SYSUTCDATETIME(), 1
FROM (VALUES
    (N'CASA', N'Casa'),
    (N'TRABAJO', N'Trabajo'),
    (N'OTRO', N'Otro')
) AS v (Codigo, Descripcion)
WHERE NOT EXISTS (SELECT 1 FROM [Relaciones].[TipoDirecciones] AS t WHERE t.Codigo = v.Codigo);
