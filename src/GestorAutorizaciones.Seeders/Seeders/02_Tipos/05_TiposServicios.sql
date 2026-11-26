/* =============================================================================
   Seeder: ARS.TiposServicios
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros cuyo Codigo aun no exista.
   ============================================================================= */

INSERT INTO [ARS].[TiposServicios] (Codigo, Descripcion, CreadoPor, FechaCreacion, Activo)
SELECT v.Codigo, v.Descripcion, N'Sistema', SYSUTCDATETIME(), 1
FROM (VALUES
    (N'CONSULTA', N'Consulta'),
    (N'EMERGENCIA', N'Emergencia'),
    (N'HOSPITALIZACION', N'Hospitalización'),
    (N'ANALISIS', N'Análisis de laboratorio'),
    (N'IMAGENES', N'Imágenes'),
    (N'MEDICAMENTO', N'Medicamento')
) AS v (Codigo, Descripcion)
WHERE NOT EXISTS (SELECT 1 FROM [ARS].[TiposServicios] AS t WHERE t.Codigo = v.Codigo);
