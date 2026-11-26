/* =============================================================================
   Seeder: ARS.TiposPrestadores
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros cuyo Codigo aun no exista.
   ============================================================================= */

INSERT INTO [ARS].[TiposPrestadores] (Codigo, Descripcion, CreadoPor, FechaCreacion, Activo)
SELECT v.Codigo, v.Descripcion, N'Sistema', SYSUTCDATETIME(), 1
FROM (VALUES
    (N'MEDICO', N'Médico'),
    (N'FARMACIA', N'Farmacia'),
    (N'CLINICA', N'Clínica'),
    (N'LABORATORIO', N'Laboratorio')
) AS v (Codigo, Descripcion)
WHERE NOT EXISTS (SELECT 1 FROM [ARS].[TiposPrestadores] AS t WHERE t.Codigo = v.Codigo);
