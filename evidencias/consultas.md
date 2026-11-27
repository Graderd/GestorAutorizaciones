# Consultas de listado de autorizaciones (keyset)

Estado: la medicion con `SET STATISTICS IO ON` sobre la base de escala 1 esta PENDIENTE. Sembrar la
escala 1 toma unos 27 minutos y no se hizo en esta tarea; la medicion bajo carga la hace la Tarea 24.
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

| Caso | Lecturas logicas | Indice usado |
|---|---|---|
| Filtro por afiliado | pendiente | pendiente |
| Pagina 50 con cursor | pendiente | pendiente |
