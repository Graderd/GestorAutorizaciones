/* =============================================================================
   Seeder: ARS.ReglasDistribucion (regla general 70 % ARS)
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros cuyo Codigo aun no exista.
   ============================================================================= */

INSERT INTO [ARS].[ReglasDistribucion] (PorcentajeArs, IdTipoServicio, VigenteDesde, VigenteHasta, CreadoPor, FechaCreacion, Activo)
SELECT 70.00, NULL, '2000-01-01', NULL, N'Sistema', SYSUTCDATETIME(), 1
WHERE NOT EXISTS (
    SELECT 1 FROM [ARS].[ReglasDistribucion] AS r
    WHERE r.IdTipoServicio IS NULL AND r.VigenteDesde = '2000-01-01');
