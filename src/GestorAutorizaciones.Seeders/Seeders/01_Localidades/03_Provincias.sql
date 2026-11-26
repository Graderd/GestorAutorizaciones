/* =============================================================================
   Seeder: Localidades.Provincias (catálogo de provincias de RD)
   Estructura según DOCS/estructura_base_datos.md
   - Requiere haber ejecutado antes: paises.sql, regiones.sql
   - Script para SQL Server, ejecutable por ADO.NET (sin GO).
   - Idempotente: solo inserta los registros cuyo Codigo aún no exista.
   ============================================================================= */

INSERT INTO [Localidades].[Provincias] (Codigo, Descripcion, IdPais, IdRegion, CreadoPor, FechaCreacion, Activo)
SELECT v.Codigo, v.Descripcion, p.Id, r.Id, N'Sistema', SYSUTCDATETIME(), 1
FROM (VALUES
    (N'01', N'Distrito Nacional', N'157', N'10'),
    (N'02', N'azua', N'157', N'05'),
    (N'03', N'Baoruco', N'157', N'06'),
    (N'04', N'Barahona', N'157', N'06'),
    (N'05', N'Dajabón', N'157', N'04'),
    (N'06', N'Duarte', N'157', N'03'),
    (N'07', N'Elías Piña', N'157', N'07'),
    (N'08', N'El Seibo', N'157', N'08'),
    (N'09', N'Espaillat', N'157', N'01'),
    (N'10', N'Independencia', N'157', N'06'),
    (N'11', N'La Altagracia', N'157', N'08'),
    (N'12', N'La Romana', N'157', N'08'),
    (N'13', N'La Vega', N'157', N'02'),
    (N'14', N'María Trinidad Sánchez', N'157', N'03'),
    (N'15', N'Monte Cristi', N'157', N'04'),
    (N'16', N'Pedernales', N'157', N'06'),
    (N'17', N'Peravia', N'157', N'05'),
    (N'18', N'Puerto Plata', N'157', N'01'),
    (N'19', N'Hermanas Mirabal', N'157', N'03'),
    (N'20', N'Samaná', N'157', N'03'),
    (N'21', N'San Cristóbal', N'157', N'05'),
    (N'22', N'San Juan', N'157', N'07'),
    (N'23', N'San Pedro de Macorís', N'157', N'09'),
    (N'24', N'Sanchez Ramírez', N'157', N'02'),
    (N'25', N'Santiago', N'157', N'01'),
    (N'26', N'Santiago Rodríguez', N'157', N'04'),
    (N'27', N'Valverde', N'157', N'04'),
    (N'28', N'Monseñor Nouel', N'157', N'02'),
    (N'29', N'Monte Plata', N'157', N'09'),
    (N'30', N'Hato Mayor', N'157', N'09'),
    (N'31', N'San José de Ocoa', N'157', N'05'),
    (N'32', N'Santo Domingo', N'157', N'10')
) AS v (Codigo, Descripcion, CodigoPais, CodigoRegion)
INNER JOIN [Localidades].[Paises] AS p ON p.Codigo = v.CodigoPais
LEFT JOIN [Localidades].[Regiones] AS r ON r.Codigo = v.CodigoRegion
WHERE NOT EXISTS (SELECT 1 FROM [Localidades].[Provincias] AS x WHERE x.Codigo = v.Codigo);
