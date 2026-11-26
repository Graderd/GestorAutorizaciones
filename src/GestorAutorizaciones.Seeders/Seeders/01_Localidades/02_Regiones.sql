/* =============================================================================
   Seeder: Localidades.Regiones (catálogo de regiones de RD)
   Estructura según DOCS/estructura_base_datos.md
   - Requiere haber ejecutado antes: paises.sql
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros cuyo Codigo aún no exista.
   ============================================================================= */

INSERT INTO [Localidades].[Regiones] (Codigo, Descripcion, IdPais, CreadoPor, FechaCreacion, Activo)
SELECT v.Codigo, v.Descripcion, p.Id, N'Sistema', SYSUTCDATETIME(), 1
FROM (VALUES
    (N'01', N'Cibao Norte', N'157'),
    (N'02', N'Cibao Sur', N'157'),
    (N'03', N'Cibao Nordeste', N'157'),
    (N'04', N'Cibao Noroeste', N'157'),
    (N'05', N'Valdesia', N'157'),
    (N'06', N'Enriquillo', N'157'),
    (N'07', N'El Valle', N'157'),
    (N'08', N'Yuma', N'157'),
    (N'09', N'Higuamo', N'157'),
    (N'10', N'Ozama O Metropolitana', N'157')
) AS v (Codigo, Descripcion, CodigoPais)
INNER JOIN [Localidades].[Paises] AS p ON p.Codigo = v.CodigoPais
WHERE NOT EXISTS (SELECT 1 FROM [Localidades].[Regiones] AS x WHERE x.Codigo = v.Codigo);
