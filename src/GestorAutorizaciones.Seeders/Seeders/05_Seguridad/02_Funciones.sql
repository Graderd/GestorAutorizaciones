/* =============================================================================
   Seeder: Seguridad.Funciones
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros que aun no existan.
   - Requiere: 01_Opciones.sql
   ============================================================================= */

INSERT INTO [Seguridad].[Funciones] (IdOpcion, Codigo, Descripcion, CreadoPor, FechaCreacion, Activo)
SELECT o.Id, v.Codigo, v.Descripcion, N'Sistema', SYSUTCDATETIME(), 1
FROM (VALUES
    (N'01', N'0101', N'Autorizaciones'),
    (N'01', N'0102', N'Afiliados'),
    (N'01', N'0103', N'Prestadores'),
    (N'01', N'0104', N'Intermediarios'),
    (N'01', N'0105', N'Contratantes'),
    (N'01', N'0106', N'Servicios'),
    (N'02', N'0201', N'Maestro')
) AS v (CodigoOpcion, Codigo, Descripcion)
INNER JOIN [Seguridad].[Opciones] AS o ON o.Codigo = v.CodigoOpcion
WHERE NOT EXISTS (SELECT 1 FROM [Seguridad].[Funciones] AS f WHERE f.Codigo = v.Codigo);
