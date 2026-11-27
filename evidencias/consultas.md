# Consultas de listado de autorizaciones (keyset)

Estado: medido con `SET STATISTICS IO ON` sobre la base de escala 1 (2,000,000 autorizaciones + las creadas por la prueba de carga) en la Tarea 24.
Lo que si esta verificado: el recorrido completo por cursor (sin repetidos ni saltos) y cada filtro
contra la base de escala 0.001 (2000 autorizaciones) en `ConsultasAutorizacionesPruebas`.

## Indices esperados por filtro (migracion Inicial)

| Filtro | Indice esperado |
|---|---|
| Sin filtro, orden y cursor | `IX_Autorizaciones_FechaAutorizacion` (FechaAutorizacion DESC, Id DESC, con INCLUDE de montos, Activo y claves) |
| `IdAfiliado` | `IX_Autorizaciones_IdAfiliado_FechaAutorizacion` (IdAfiliado, FechaAutorizacion DESC, Id DESC) |
| `NumeroAfiliado` | `UQ_Afiliados_NumeroAfiliado` y luego `IX_Autorizaciones_IdAfiliado_FechaAutorizacion` |
| `NumeroDocumentoAfiliado` | `UQ_Personas_NumeroDocumento` (parametro `char(11)` para evitar conversion implicita) y luego el indice por afiliado |
| `IdPrestador` | `IX_Autorizaciones_IdPrestador_FechaAutorizacion` |
| `IdIntermediario` | `IX_Autorizaciones_IdIntermediario_FechaAutorizacion` |
| `IdContratante` | `IX_Autorizaciones_IdContratante_FechaAutorizacion` |
| `IdTipoServicio` | `IX_Servicios_IdTipoServicio` y `IX_AutorizacionesDetalle_Servicio_Autorizacion` (IdServicio, IdAutorizacion) en el EXISTS |
| `NumeroAutorizacion` | `UQ_Autorizaciones_NumeroAutorizacion` |
| Rango de fechas / Activo | rango sobre `IX_Autorizaciones_FechaAutorizacion`; `Activo` va en INCLUDE y se filtra sin lookup |

Las fechas viajan como `datetime2` para conservar la precision del cursor.

## Consultas a medir (escala 1)

```sql
SET STATISTICS IO ON;

SELECT TOP (51) a.Id, a.NumeroAutorizacion, a.FechaAutorizacion, af.NumeroAfiliado,
       CONCAT(p.Nombre, ' ', p.Apellido) AS NombreAfiliado, pr.NumeroPrestador,
       COALESCE(pp.Nombre + ' ' + pp.Apellido, ep.Nombre) AS NombrePrestador,
       a.MontoReclamadoTotal, a.MontoArsTotal, a.MontoAfiliadoTotal, a.Activo
FROM ARS.Autorizaciones a
JOIN ARS.Afiliados af ON af.Id = a.IdAfiliado
JOIN Relaciones.Personas p ON p.Id = af.IdPersona
JOIN ARS.Prestadores pr ON pr.Id = a.IdPrestador
JOIN Relaciones.Contactos c ON c.Id = pr.IdContacto
LEFT JOIN Relaciones.Personas pp ON pp.Id = c.IdPersona
LEFT JOIN Relaciones.Empresas ep ON ep.Id = c.IdEmpresa
WHERE 1 = 1
  AND a.IdAfiliado = @IdAfiliado
ORDER BY a.FechaAutorizacion DESC, a.Id DESC;
```

Para la pagina 50 con cursor se reemplaza el filtro por afiliado por:

```sql
  AND (a.FechaAutorizacion < @CursorFecha OR (a.FechaAutorizacion = @CursorFecha AND a.Id < @CursorId))
```

con el cursor obtenido recorriendo 49 paginas de 50. Criterio de aceptacion: lecturas logicas del orden
de decenas por pagina y plan con Index Seek / Index Scan acotado por TOP sobre los indices de la tabla
anterior, sin Table Scan ni Clustered Index Scan completo de `ARS.Autorizaciones`.

### Como reproducir

Con la base de escala 1 arriba (ver `evidencias/carga.md`) y desde la raiz del repo (en Git Bash anteponer `export MSYS_NO_PATHCONV=1`):

```
docker compose cp io.sql sqlserver:/tmp/io.sql
docker compose exec -T sqlserver /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$SA_PASSWORD" -d GestorAutorizaciones -W -i /tmp/io.sql
```

Contenido de `io.sql` (el texto de la consulta es el de `ConsultasAutorizaciones.SELECCION`; cada caso lo ejecuta con `sp_executesql` y parametros tipados como hace Dapper):

```sql
SET NOCOUNT ON;
DECLARE @af uniqueidentifier = (SELECT TOP 1 IdAfiliado FROM ARS.Autorizaciones GROUP BY IdAfiliado ORDER BY COUNT(*) DESC, IdAfiliado);
DECLARE @pr uniqueidentifier = (SELECT TOP 1 IdPrestador FROM ARS.Autorizaciones GROUP BY IdPrestador ORDER BY COUNT(*) DESC, IdPrestador);
DECLARE @cf datetime2, @ci uniqueidentifier;
SELECT @cf = FechaAutorizacion, @ci = Id FROM ARS.Autorizaciones ORDER BY FechaAutorizacion DESC, Id DESC OFFSET 2449 ROWS FETCH NEXT 1 ROWS ONLY;
DECLARE @base nvarchar(max) = N'<SELECCION de ConsultasAutorizaciones, con TOP (51)>';
DECLARE @ord nvarchar(100) = N' ORDER BY a.FechaAutorizacion DESC, a.Id DESC';
DECLARE @sql nvarchar(max); DECLARE @d0 datetime2 = DATEADD(day,-30,@cf);
SET STATISTICS IO ON;
SET @sql = @base + @ord; EXEC sp_executesql @sql;
SET @sql = @base + N' AND a.IdAfiliado = @IdAfiliado' + @ord; EXEC sp_executesql @sql, N'@IdAfiliado uniqueidentifier', @IdAfiliado=@af;
SET @sql = @base + N' AND (a.FechaAutorizacion < @CursorFecha OR (a.FechaAutorizacion = @CursorFecha AND a.Id < @CursorId))' + @ord;
EXEC sp_executesql @sql, N'@CursorFecha datetime2, @CursorId uniqueidentifier', @CursorFecha=@cf, @CursorId=@ci;
SET @sql = @base + N' AND a.IdPrestador = @IdPrestador' + @ord; EXEC sp_executesql @sql, N'@IdPrestador uniqueidentifier', @IdPrestador=@pr;
SET @sql = @base + N' AND a.FechaAutorizacion >= @d AND a.FechaAutorizacion <= @h' + @ord; EXEC sp_executesql @sql, N'@d datetime2, @h datetime2', @d=@d0, @h=@cf;
SET @sql = @base + N' AND a.Activo = @Activo' + @ord; EXEC sp_executesql @sql, N'@Activo bit', @Activo=0;
```

Valores de parametros: `@af` es el afiliado con mas autorizaciones y `@pr` el prestador con mas autorizaciones (peor caso de cada filtro);
el cursor (`@cf`, `@ci`) es la fila 2450 del orden descendente, es decir el fin de la pagina 49 de 50 filas, de modo que la consulta 3 devuelve la pagina 50.
`Activo = 0` selecciona el 5 % de filas inactivas.

Como se verifico el uso de indices: por inferencia a partir de las lecturas logicas. No se capturo `SET STATISTICS PROFILE` / showplan
ni el conteo de paginas de la tabla (`sys.dm_db_partition_stats`) en esta medicion, y la base ya no esta disponible para repetirlo
sin volver a sembrar (unos 40 min). Un scan completo de 2 M de filas costaria decenas de miles de lecturas; las 4 a 65 lecturas
observadas sobre `ARS.Autorizaciones` solo son compatibles con seek o scan acotado por TOP. Para confirmarlo explicitamente,
anteponer `SET STATISTICS PROFILE ON;` al lote y revisar la columna `Argument` (nombre del indice) del operador sobre `ARS.Autorizaciones`.
Los nombres de indice de la tabla siguiente son los esperados (migracion Inicial), no leidos del plan.

Resultados (lecturas logicas):

| Caso | Autorizaciones | Otras tablas (Personas / Afiliados / Contactos / Prestadores / Empresas) | Indice esperado |
|---|---|---|---|
| Sin filtro, primera pagina | 5 | 330 / 165 / 165 / 114 / 0 | IX_Autorizaciones_FechaAutorizacion |
| Filtro por afiliado | 4 | 34 / 3 / 61 / 43 / 32 | IX_Autorizaciones_IdAfiliado_FechaAutorizacion |
| Pagina 50 con cursor | 9 | 232 / 165 / 165 / 114 / 101 | IX_Autorizaciones_FechaAutorizacion |
| Filtro por prestador | 7 | 165 / 165 / 3 / 2 / 165 | IX_Autorizaciones_IdPrestador_FechaAutorizacion |
| Rango de fechas (30 dias) | 5 | 232 / 165 / 165 / 114 / 101 | IX_Autorizaciones_FechaAutorizacion |
| Activo = 0 (5 % de filas) | 65 | 246 / 165 / 165 / 114 / 85 | IX_Autorizaciones_FechaAutorizacion (Activo en INCLUDE) |

Las lecturas sobre `ARS.Autorizaciones` son de 4 a 65, del orden de decenas, como pide el criterio. Las del resto de tablas
(hasta 330 en `Personas`, que se toca dos veces por fila: afiliado y contacto) son los lookups por fila de los joins de las 51 filas
devueltas. La pagina 50 con cursor (9 lecturas en `Autorizaciones`) cuesta del mismo orden que la primera sin filtro (5); la
independencia respecto de la profundidad es lo esperable por el keyset pero solo se midio la pagina 1 y la 50, no otras profundidades.
No se requirio cambiar indices.
