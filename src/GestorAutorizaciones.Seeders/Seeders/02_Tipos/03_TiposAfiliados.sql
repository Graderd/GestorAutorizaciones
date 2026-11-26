/* =============================================================================
   Seeder: ARS.TipoAfiliados
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros cuyo Codigo aun no exista.
   ============================================================================= */

INSERT INTO [ARS].[TipoAfiliados] (Codigo, Descripcion, CreadoPor, FechaCreacion, Activo)
SELECT v.Codigo, v.Descripcion, N'Sistema', SYSUTCDATETIME(), 1
FROM (VALUES
    (N'TITULAR', N'Titular'),
    (N'DEPENDIENTE', N'Dependiente')
) AS v (Codigo, Descripcion)
WHERE NOT EXISTS (SELECT 1 FROM [ARS].[TipoAfiliados] AS t WHERE t.Codigo = v.Codigo);
