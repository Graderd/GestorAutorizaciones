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

Mediciones (sqlcmd dentro del contenedor, consulta parametrizada con `sp_executesql`, TOP 51). Lecturas logicas:

| Caso | Autorizaciones | Otras tablas (Personas / Afiliados / Contactos / Prestadores / Empresas) | Indice usado |
|---|---|---|---|
| Sin filtro, primera pagina | 5 | 330 / 165 / 165 / 114 / 0 | IX_Autorizaciones_FechaAutorizacion (scan acotado por TOP, 1 scan) |
| Filtro por afiliado | 4 | 34 / 3 / 61 / 43 / 32 | IX_Autorizaciones_IdAfiliado_FechaAutorizacion (seek) |
| Pagina 50 con cursor | 9 | 232 / 165 / 165 / 114 / 101 | IX_Autorizaciones_FechaAutorizacion (seek por cursor) |
| Filtro por prestador | 7 | 165 / 165 / 3 / 2 / 165 | IX_Autorizaciones_IdPrestador_FechaAutorizacion |
| Rango de fechas (30 dias) | 5 | 232 / 165 / 165 / 114 / 101 | rango sobre IX_Autorizaciones_FechaAutorizacion |
| Activo = 0 (5 % de filas) | 65 | 246 / 165 / 165 / 114 / 85 | IX_Autorizaciones_FechaAutorizacion con Activo en INCLUDE (recorre ~1000 filas hasta reunir 51 inactivas) |

Sobre la tabla `ARS.Autorizaciones` (2 M de filas) las lecturas son de 4 a 65, imposibles con un scan completo
(decenas de miles de paginas): todos los casos usan seek o scan acotado por TOP sobre los indices esperados. El resto
de lecturas son los lookups por fila (nested loops, unas 3 por fila de las 51) de los joins a tablas de referencia,
constantes e independientes de la profundidad de la pagina: la pagina 50 cuesta lo mismo que la primera. No se
requirio cambiar indices.
