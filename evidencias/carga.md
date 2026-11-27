# Prueba de carga (k6)

Escenario: `pruebas-carga/autorizaciones.js`. Comando:

```
docker compose --profile carga run --rm k6 run /scripts/autorizaciones.js
```

## Como reproducir

Desde la raiz del repo, con `.env` copiado de `.env.ejemplo`:

```
# 1. fijar la escala 1 en .env (ESCALA_DATOS=1; SQL_PUERTO=14330 si 1433 esta ocupado)
sed -i 's/^ESCALA_DATOS=.*/ESCALA_DATOS=1/' .env
# 2. levantar todo; la api espera a que los seeders terminen con exito
docker compose up -d --build
# 3. saber que los seeders terminaron (unos 40 min en esta maquina; bloquea hasta salir)
docker compose wait seeders        # o: docker compose logs -f seeders, hasta 05_Seguridad/09_EmpleadosUsuarios.sql
docker compose ps api              # debe quedar (healthy)
# 4. prueba (2 min por defecto)
docker compose --profile carga run --rm k6 run /scripts/autorizaciones.js
# opciones: -e DURACION=30s  -e URL_BASE=http://api:8080  (BASE_URL es alias)  -e VUS_LISTADO=50 -e VUS_CREACION=10
# 5. limpiar
docker compose down -v
```

En Git Bash anteponer `export MSYS_NO_PATHCONV=1` para los comandos con rutas de contenedor.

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

Los thresholds de la corrida de 2 min quedaron verdes en la primera corrida valida; no hizo falta analisis adicional con Jaeger ni cambiar
indices (sin migracion nueva). El maximo de 1.78 s en listado (una peticion aislada) probablemente se debe al arranque
(calentamiento de la api y de la cache de SQL Server), pero no se investigo.

Una corrida previa aborto en `setup()` porque el pool buscaba prestadores FARMACIA en las primeras 10 paginas del catalogo
(ordenado por numero, los primeros son MEDICO); se cambio a MEDICO + servicios CONSULTA. No llego a generar carga.

Las lecturas logicas de las consultas de listado contra esta misma base estan en `evidencias/consultas.md`.

## Limitaciones y lectura de los numeros

- Los pools de `setup()` son estrechos: 600 afiliados (las 3 primeras paginas del catalogo), prestadores MEDICO de las primeras
  paginas, un solo tipo de servicio. Los filtros por `idAfiliado`/`idPrestador` tocan pocas filas calientes en cache, por lo que
  el p(95) de 14.26 ms es **optimista** respecto de una distribucion real de consultas.
- Hay tiempos de espera (0.2 s entre paginas, 0.5 s entre listados, 1 s entre creaciones), asi que el escenario genera unos
  146 req/s en total y no es una prueba de saturacion.
- Creaciones: el escenario original no mostraba metricas por grupo de creacion. La base paso de 2,000,000 a 2,001,140 autorizaciones
  tras la corrida, o sea unas 1,140 creaciones (todas con 201: 100 % de checks). No se guardo el p(95) de creacion de la corrida de
  2 min; el script ahora lo reporta (`http_req_duration{grupo:creacion}`). Referencia de la corrida corta de validacion (30 s,
  escala 0.01, no la de escala 1): creacion p(95) = 111.56 ms, listado p(95) = 24.23 ms, 100 % de checks.
- La corrida de 2 min sobre escala 1 se hizo con la version anterior del script (checks solo de estado HTTP); la version actual
  agrega checks de contenido y se valido solo en la corrida corta.
