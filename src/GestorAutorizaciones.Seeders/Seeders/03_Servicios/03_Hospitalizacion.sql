/* =============================================================================
   Seeder: ARS.Servicios (hospitalizacion)
   - Requiere haber ejecutado antes: 02_Tipos/05_TiposServicios.sql
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros cuyo Codigo aun no exista.
   ============================================================================= */

INSERT INTO [ARS].[Servicios] (Codigo, Descripcion, IdTipoServicio, CreadoPor, FechaCreacion, Activo)
SELECT v.Codigo, v.Descripcion, ts.Id, N'Sistema', SYSUTCDATETIME(), 1
FROM (VALUES
    (N'HAB_PRIVADA', N'Habitación privada'),
    (N'HAB_SEMIPRIVADA', N'Habitación semiprivada'),
    (N'HAB_COMPARTIDA', N'Habitación compartida'),
    (N'UCI_ADULTOS', N'Unidad de cuidados intensivos adultos'),
    (N'UCI_PEDIATRICA', N'Unidad de cuidados intensivos pediátricos'),
    (N'UCI_NEONATAL', N'Unidad de cuidados intensivos neonatales'),
    (N'CIRUGIA_AMBULATORIA', N'Cirugía ambulatoria'),
    (N'CIRUGIA_MAYOR', N'Cirugía mayor'),
    (N'SALA_PARTOS', N'Sala de partos'),
    (N'CESAREA', N'Cesárea'),
    (N'OBSERVACION', N'Observación hospitalaria')
) AS v (Codigo, Descripcion)
INNER JOIN [ARS].[TiposServicios] AS ts ON ts.Codigo = N'HOSPITALIZACION'
WHERE NOT EXISTS (SELECT 1 FROM [ARS].[Servicios] AS s WHERE s.Codigo = v.Codigo);
