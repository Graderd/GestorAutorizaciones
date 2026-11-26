/* =============================================================================
   Seeder: ARS.TiposPrestadoresTiposServicios (compatibilidad prestador-servicio)
   - Requiere haber ejecutado antes: 04_TiposPrestadores.sql y 05_TiposServicios.sql
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros cuyo Codigo aun no exista.
   ============================================================================= */

INSERT INTO [ARS].[TiposPrestadoresTiposServicios] (IdTipoPrestador, IdTipoServicio, CreadoPor, FechaCreacion, Activo)
SELECT tp.Id, ts.Id, N'Sistema', SYSUTCDATETIME(), 1
FROM (VALUES
    (N'MEDICO', N'CONSULTA'),
    (N'FARMACIA', N'MEDICAMENTO'),
    (N'CLINICA', N'CONSULTA'),
    (N'CLINICA', N'EMERGENCIA'),
    (N'CLINICA', N'HOSPITALIZACION'),
    (N'CLINICA', N'ANALISIS'),
    (N'CLINICA', N'IMAGENES'),
    (N'CLINICA', N'MEDICAMENTO'),
    (N'LABORATORIO', N'ANALISIS'),
    (N'LABORATORIO', N'IMAGENES')
) AS v (CodigoTipoPrestador, CodigoTipoServicio)
INNER JOIN [ARS].[TiposPrestadores] AS tp ON tp.Codigo = v.CodigoTipoPrestador
INNER JOIN [ARS].[TiposServicios] AS ts ON ts.Codigo = v.CodigoTipoServicio
WHERE NOT EXISTS (
    SELECT 1 FROM [ARS].[TiposPrestadoresTiposServicios] AS t
    WHERE t.IdTipoPrestador = tp.Id AND t.IdTipoServicio = ts.Id);
