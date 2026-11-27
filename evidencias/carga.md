# Prueba de carga (k6)

Escenario: `pruebas-carga/autorizaciones.js`. Comando:

```
docker compose --profile carga run --rm k6 run /scripts/autorizaciones.js
```

## Entorno

- Escala de datos usada: **1** (`ESCALA_DATOS=1`): 2,000,000 autorizaciones y 5,000,097 detalles sembrados por los seeders
  del compose (recuperacion SIMPLE, unos 40 min en esta maquina). No hubo caida por memoria; no se uso escala reducida.
- Stack completo en Docker Compose (api limitada a 768 MB, SQL Server a 3 GB), k6 en el mismo host contra `http://api:8080`
  (variable `URL_BASE`, con `BASE_URL` como alias).

## Escenario

- `setup()`: un solo login por usuario (`consultor1` y `digitador1`, por el limite de 10/min por IP). Con `digitador1` arma
  el pool de datos validos: 600 afiliados activos, intermediarios, prestadores y servicios del tipo CONSULTA compatibles
  con prestadores de tipo MEDICO (para que las creaciones devuelvan 201).
- Grupo `listado` (50 VUs, 2 min, usa el token de `consultor1`): filtro aleatorio (sin filtro, `idAfiliado`, rango de fechas
  de 30 dias, `activo`, `idPrestador`) y sigue `cursorSiguiente` por 2 a 5 paginas de 50.
- Grupo `creacion` (10 VUs, 2 min, `digitador1`): POST con `Idempotency-Key` nueva en cada iteracion.
- Thresholds: `http_req_duration{grupo:listado}: p(95)<300`, `http_req_failed: rate<0.01`.

## Resultado (corrida final)

| Metrica | Valor |
|---|---|
| Peticiones HTTP | 17,772 (146/s) |
| Fallos (`http_req_failed`) | 0.00 % |
| Checks (listado 200 / creacion 201) | 17,763 de 17,763 (100 %) |
| Listado: avg / med / p(90) / p(95) / max | 11.04 / 3.99 / 8.41 / **14.26 ms** / 1.78 s |
| Todas las peticiones: p(95) | 26.07 ms |
| Umbral listado p(95) < 300 ms | **cumple** (14.26 ms) |
| Umbral fallos < 1 % | **cumple** (0 %) |

Los dos thresholds quedaron verdes en la primera corrida valida; no hizo falta analisis adicional con Jaeger ni cambiar
indices (sin migracion nueva). El maximo de 1.78 s en listado corresponde al arranque en frio (primeras consultas con
cache de paginas vacia y JIT) y no afecta al p(95).

Una corrida previa aborto en `setup()` porque el pool buscaba prestadores FARMACIA en las primeras 10 paginas del catalogo
(ordenado por numero, los primeros son MEDICO); se cambio a MEDICO + servicios CONSULTA. No llego a generar carga.

Las lecturas logicas de las consultas de listado contra esta misma base estan en `evidencias/consultas.md`.
