/* =============================================================================
   Seeder: ARS.Servicios (imagenes)
   - Requiere haber ejecutado antes: 02_Tipos/05_TiposServicios.sql
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros cuyo Codigo aun no exista.
   ============================================================================= */

INSERT INTO [ARS].[Servicios] (Codigo, Descripcion, IdTipoServicio, CreadoPor, FechaCreacion, Activo)
SELECT v.Codigo, v.Descripcion, ts.Id, N'Sistema', SYSUTCDATETIME(), 1
FROM (VALUES
    (N'RADIOGRAFIA_TORAX', N'Radiografía de tórax'),
    (N'RADIOGRAFIA_OSEA', N'Radiografía ósea'),
    (N'SONOGRAFIA_ABDOMINAL', N'Sonografía abdominal'),
    (N'SONOGRAFIA_PELVICA', N'Sonografía pélvica'),
    (N'SONOGRAFIA_OBSTET', N'Sonografía obstétrica'),
    (N'SONOGRAFIA_TIROIDES', N'Sonografía de tiroides'),
    (N'TOMOGRAFIA_CEREBRAL', N'Tomografía cerebral'),
    (N'TOMOGRAFIA_ABDOMINAL', N'Tomografía abdominal'),
    (N'RESONANCIA_CEREBRAL', N'Resonancia magnética cerebral'),
    (N'RESONANCIA_COLUMNA', N'Resonancia magnética de columna'),
    (N'MAMOGRAFIA', N'Mamografía'),
    (N'DENSITOMETRIA_OSEA', N'Densitometría ósea'),
    (N'ECOCARDIOGRAMA', N'Ecocardiograma'),
    (N'ELECTROCARDIOGRAMA', N'Electrocardiograma')
) AS v (Codigo, Descripcion)
INNER JOIN [ARS].[TiposServicios] AS ts ON ts.Codigo = N'IMAGENES'
WHERE NOT EXISTS (SELECT 1 FROM [ARS].[Servicios] AS s WHERE s.Codigo = v.Codigo);
