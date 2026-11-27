/* =============================================================================
   Seeder: Seguridad.Empleados
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros que aun no existan.
   - Requiere: 04_Generados/03_Contactos.sql
   - 150 empleados tomados de las primeras personas adultas (secuencial impar) con contacto.
   ============================================================================= */

INSERT INTO [Seguridad].[Empleados] (Codigo, IdContacto, FechaIngreso, CreadoPor, FechaCreacion, Activo)
SELECT
    N'EMP-' + RIGHT(N'0000' + CAST(s.Orden AS NVARCHAR(10)), 4),
    s.IdContacto,
    DATEADD(DAY, -(s.Orden * 17 % 3650), CAST(SYSUTCDATETIME() AS DATE)),
    N'Sistema', SYSUTCDATETIME(), 1
FROM (
    SELECT TOP (150)
        Orden = ROW_NUMBER() OVER (ORDER BY CAST(SUBSTRING(p.NumeroDocumento, 4, 7) AS INT)),
        IdContacto = c.Id
    FROM [Relaciones].[Personas] AS p
    INNER JOIN [Relaciones].[Contactos] AS c ON c.IdPersona = p.Id AND c.EsPersona = 1
    WHERE CAST(SUBSTRING(p.NumeroDocumento, 4, 7) AS INT) % 2 = 1
    ORDER BY CAST(SUBSTRING(p.NumeroDocumento, 4, 7) AS INT)
) AS s
WHERE NOT EXISTS (SELECT 1 FROM [Seguridad].[Empleados] AS e WHERE e.Codigo = N'EMP-' + RIGHT(N'0000' + CAST(s.Orden AS NVARCHAR(10)), 4));
