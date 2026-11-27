# GestorAutorizaciones

API REST (.NET 10, Clean Architecture) para crear, actualizar, listar, consultar e inactivar autorizaciones de servicios de salud, con reparto de montos entre la ARS y el afiliado. Soporta millones de registros (listado con paginación por cursor), idempotencia, concurrencia optimista, eventos de integración con Outbox + RabbitMQ, auditoría en MongoDB y trazas en Jaeger.

Las justificaciones de cada decisión están en [DECISIONES_TECNICAS.md](DECISIONES_TECNICAS.md).

## Requisitos

- Docker Desktop (o Docker Engine) con Compose v2. Recomendado: al menos 6 GiB de RAM asignados a Docker (SQL Server toma hasta 3 GiB).
- Git y un shell compatible con bash (Git Bash en Windows) para los scripts de `scripts/`.
- Solo para desarrollo, pruebas y cobertura fuera de Docker: .NET SDK 10 (ver `global.json`). Las pruebas de integración usan Testcontainers, por lo que también necesitan Docker en ejecución.

## Ejecución con Docker Compose

```bash
git clone <url-del-repositorio> gestor-autorizaciones
cd gestor-autorizaciones
cp .env.ejemplo .env
docker compose up -d --build
```

1. `.env.ejemplo` trae valores de desarrollo listos para usar (contraseña de SQL Server, clave JWT, clave de cifrado). Cámbielos fuera de un entorno local. Los secretos nunca van en el repositorio: `.env` está en `.gitignore`.
2. `docker compose up` levanta SQL Server, MongoDB, RabbitMQ, Redis y Jaeger; el servicio `seeders` aplica las migraciones y siembra los datos; la API arranca cuando los seeders terminan con éxito. La primera vez la construcción de imágenes tarda varios minutos.
3. Con la escala por defecto (`0.01`) los seeders terminan en pocos minutos. Para seguirlos: `docker compose logs -f seeders`. La API queda lista cuando `docker compose ps api` muestra `healthy`.
4. Verificación rápida: `bash scripts/humo.sh` (login, creación con `Idempotency-Key`, listado, health checks, traza en Jaeger, mensajes en RabbitMQ y auditoría en Mongo).
5. Para apagar: `docker compose down` (conserva los datos) o `docker compose down -v` (borra los volúmenes y obliga a sembrar de nuevo).

Si el puerto 1433 ya está ocupado en su máquina, defina `SQL_PUERTO=14330` (o el que prefiera) en `.env`; solo cambia el puerto publicado en el host, dentro de Compose los servicios siguen usando `sqlserver:1433`. Todos los puertos se publican únicamente en `127.0.0.1`.

### Ejecutar la API fuera de Compose (`dotnet run`)

Con la infraestructura de Compose en marcha y la base sembrada (`docker compose up -d`; opcionalmente `docker compose stop api`), `dotnet run --project src/GestorAutorizaciones.API` usa el entorno `Development` y `appsettings.Development.json`, cuya cadena apunta a `localhost,1433` con usuario `sa` y la contraseña de desarrollo de `.env.ejemplo` (`Gestor_Dev_Passw0rd!`). Si cambió `SA_PASSWORD` o `SQL_PUERTO` en `.env`, ajuste la cadena con `ConnectionStrings__BaseDatos` en lugar de editar el archivo.

La API se conecta como `sa` solo por comodidad de desarrollo; en producción use un login de SQL Server con privilegios mínimos (lectura/escritura sobre los esquemas de la aplicación, sin permisos de administración del servidor).

### Escala de datos

La variable `ESCALA_DATOS` de `.env` controla el volumen de datos generados:

| Escala | Personas | Autorizaciones | Duración aproximada de los seeders |
|---|---|---|---|
| `0.01` (por defecto) | 10,000 | 20,000 | pocos minutos |
| `1` | 1,000,000 | 2,000,000 (≈ 5,000,000 detalles) | ≈ 27 min en la medición de `evidencias/seeders.md` (≈ 40 min en la de `evidencias/carga.md`) |

Para usar la escala 1:

```bash
sed -i 's/^ESCALA_DATOS=.*/ESCALA_DATOS=1/' .env
docker compose down -v          # los seeders no repiten lo ya sembrado; parta de una base vacía
docker compose up -d --build
docker compose wait seeders     # bloquea hasta que terminan
docker compose ps api           # debe quedar (healthy)
```

Con escala 1 la base ocupa unos 8 GB de datos y 13 GB de log durante la carga (cada script corre en una transacción). `SEEDERS_RECUPERACION_SIMPLE=true` (por defecto) pone la base en recuperación SIMPLE para que el log no crezca sin límite; es válido para desarrollo, no para producción.

### URLs

| Servicio | URL | Notas |
|---|---|---|
| API | http://localhost:8080 | rutas bajo `/api/v1` |
| Documentación (Scalar) | http://localhost:8080/scalar/v1 | solo si `Documentacion:Habilitada` es `true` (Compose la activa; por defecto está desactivada) |
| OpenAPI (JSON) | http://localhost:8080/openapi/v1.json | misma condición |
| Salud | http://localhost:8080/salud/vivo y `/salud/listo` | `listo` revisa SQL, Mongo, RabbitMQ y Redis |
| Jaeger | http://localhost:16686 | servicio `gestor-autorizaciones` |
| RabbitMQ | http://localhost:15672 | usuario/contraseña de `.env` (`guest`/`guest`) |
| SonarQube | http://localhost:9000 | solo con el perfil `calidad` (ver más abajo) |
| SignalR | `/hubs/autorizaciones` | requiere JWT |

## Usuarios de demostración

La contraseña de todos es `Demo#2026`. Hay 20 usuarios; esta tabla muestra uno por rol y los casos especiales (existen además `autorizador2-4`, `digitador2-4`, `consultor2` y `supervisor2`, con los mismos roles que sus pares).

| Usuario | Rol | Qué puede hacer |
|---|---|---|
| `admin` | Administrador | Todo: ver, crear, editar e inactivar autorizaciones; ver todos los catálogos; permiso `Maestro.Ver` |
| `supervisor1` | SupervisorAutorizaciones | Ver, crear, editar e inactivar autorizaciones; ver catálogos |
| `autorizador1` | Autorizador | Ver, crear y editar autorizaciones (no inactivar); ver catálogos |
| `digitador1` | Digitador | Ver y crear autorizaciones (no editar ni inactivar); ver catálogos |
| `consultor1` | Consultor | Solo ver autorizaciones |
| `auditor1` | Auditor | Solo lectura: autorizaciones y catálogos |
| `analista1` | AnalistaCatalogos | Solo catálogos (afiliados, prestadores, intermediarios, contratantes, servicios); 403 en autorizaciones |
| `integrador1` | Integrador | Ver autorizaciones y servicios |
| `soporte1` | SoporteTecnico | Inicia sesión pero no tiene permisos ARS (403) |
| `sinpermisos1` | SinPermisos | Inicia sesión; todo devuelve 403 (demuestra la autorización por permisos) |
| `bloqueado1` | Consultor | Cuenta bloqueada: el login devuelve 401 |
| `inactivo1` | Digitador | Usuario inactivo: el login devuelve 401 |

El login tiene límite de 10 solicitudes por minuto por IP (429 al superarlo) y bloqueo de cuenta tras 5 intentos fallidos.

## Ejemplos de peticiones

Los ejemplos usan `curl` y `jq` opcional. Funcionan igual en Git Bash.

### 1. Iniciar sesión

```bash
API=http://localhost:8080/api/v1
TOKEN=$(curl -s -X POST $API/autenticacion/iniciar-sesion \
  -H 'Content-Type: application/json' \
  -d '{"nombreUsuario":"admin","contrasenia":"Demo#2026"}' | grep -o '"token":"[^"]*"' | cut -d'"' -f4)
echo $TOKEN
```

Respuesta (envuelta en `RespuestaApiBase`): `{"datos":{"token":"...","expiraEn":"..."},"codigoStatus":200,"mensaje":...,"errores":null,"traceId":"..."}`. El JWT dura 60 minutos.

### 2. Obtener identificadores de referencia

Una autorización necesita un afiliado, un prestador, un intermediario y servicios compatibles con el tipo de prestador (MEDICO → CONSULTA, FARMACIA → MEDICAMENTO, CLINICA → todos, LABORATORIO → ANALISIS e IMAGENES).

```bash
curl -s -H "Authorization: Bearer $TOKEN" "$API/afiliados?indicePagina=1&tamanioPagina=1"
curl -s -H "Authorization: Bearer $TOKEN" "$API/prestadores?indicePagina=1&tamanioPagina=1"
curl -s -H "Authorization: Bearer $TOKEN" "$API/intermediarios?indicePagina=1&tamanioPagina=1"
curl -s -H "Authorization: Bearer $TOKEN" "$API/servicios?indicePagina=1&tamanioPagina=5"
```

`scripts/humo.sh` muestra cómo obtener un conjunto consistente directamente desde SQL Server.

### 3. Crear (idempotente)

```bash
curl -i -X POST $API/autorizaciones \
  -H "Authorization: Bearer $TOKEN" \
  -H "Idempotency-Key: $(uuidgen)" \
  -H 'Content-Type: application/json' \
  -d '{
    "idAfiliado": "<guid>",
    "idPrestador": "<guid>",
    "idIntermediario": "<guid>",
    "detalles": [ { "idServicio": "<guid>", "montoReclamado": 1500.25 } ]
  }'
```

Responde `201` con `Location` y `ETag`. Repetir la misma petición con la misma `Idempotency-Key` y el mismo cuerpo devuelve `200` con la autorización original; la misma clave con otro cuerpo devuelve `409`. El header `Idempotency-Key` es obligatorio y debe ser un GUID.

### 4. Actualizar con `If-Match`

```bash
ETAG=$(curl -si -H "Authorization: Bearer $TOKEN" $API/autorizaciones/<id> | grep -i '^etag:' | cut -d' ' -f2 | tr -d '\r')
curl -i -X PUT $API/autorizaciones/<id> \
  -H "Authorization: Bearer $TOKEN" \
  -H "If-Match: $ETAG" \
  -H 'Content-Type: application/json' \
  -d '{
    "idPrestador": "<guid>",
    "idIntermediario": "<guid>",
    "detalles": [ { "idServicio": "<guid>", "montoReclamado": 2000.00 } ]
  }'
```

Sin `If-Match` responde `400`; si otro usuario modificó el registro (ETag distinto) responde `409`; una autorización inactiva no se puede actualizar (`409`). Los montos se recalculan con la regla vigente a la fecha original de la autorización.

### 5. Listar con cursor

```bash
curl -s -H "Authorization: Bearer $TOKEN" "$API/autorizaciones?tamanioPagina=50&activo=true&fechaDesde=2026-01-01"
# la respuesta incluye "cursorSiguiente"; para la página siguiente:
curl -s -H "Authorization: Bearer $TOKEN" "$API/autorizaciones?tamanioPagina=50&activo=true&fechaDesde=2026-01-01&cursor=<cursorSiguiente>"
```

Filtros: `numeroAutorizacion`, `idAfiliado`, `numeroAfiliado`, `numeroDocumentoAfiliado`, `idPrestador`, `idIntermediario`, `idContratante`, `idTipoServicio`, `fechaDesde`, `fechaHasta`, `activo`, `cursor`, `tamanioPagina` (50 por defecto, máximo 200). El orden es fijo (`FechaAutorizacion DESC, Id DESC`) y no se devuelve el total de registros. Use el mismo conjunto de filtros al continuar con un cursor.

### 6. Consultar el detalle e inactivar

```bash
curl -i -H "Authorization: Bearer $TOKEN" $API/autorizaciones/<id>      # devuelve ETag
curl -i -X POST $API/autorizaciones/<id>/inactivacion \
  -H "Authorization: Bearer $TOKEN" \
  -H "If-Match: $ETAG" \
  -H 'Content-Type: application/json' \
  -d '{"motivo":"Solicitud duplicada"}'
```

La inactivación no borra: pone `Activo=0` y guarda motivo y fecha. Inactivar una ya inactiva devuelve `409`.

### Códigos de respuesta comunes

`400` validación (con `errores` por campo), `401` sin token o credenciales inválidas, `403` sin el permiso requerido, `404` no existe, `409` conflicto (concurrencia, idempotencia, estado), `429` límite de inicio de sesión (con `Retry-After`), `503` falla transitoria de la base de datos (deadlock, timeout) con `Retry-After`: la operación se deshizo completa y se puede reintentar; en creaciones conviene reenviar la misma `Idempotency-Key`.

Toda ruta exige un token válido salvo las marcadas como anónimas: login, health checks y Scalar/OpenAPI cuando están habilitados (política de autorización por defecto `RequireAuthenticatedUser`).

## Pruebas y cobertura

```bash
dotnet build                                              # 0 advertencias
dotnet test tests/GestorAutorizaciones.Pruebas.Unitarias
dotnet test tests/GestorAutorizaciones.Pruebas.Integracion   # requiere Docker (Testcontainers con SQL Server)
bash scripts/cobertura.sh                                 # corre todo con coverlet y genera evidencias/cobertura/ (HTML + Summary.txt)
```

Si Windows bloquea las DLL de depuración (error 0x800711C7 por Smart App Control), agregue `-c Release`. Las pruebas de integración consumen memoria (contenedores SQL Server); si hay presión, ejecútelas por partes con `--filter "FullyQualifiedName~GestorAutorizaciones.Pruebas.Integracion.ARS"`.

Otros scripts de calidad:

| Script | Qué hace |
|---|---|
| `scripts/humo.sh` | prueba de humo de extremo a extremo contra el Compose en ejecución |
| `scripts/cobertura.sh` | cobertura unificada (unitarias + integración) |
| `scripts/sonar.sh` | levanta SonarQube (perfil `calidad`) y analiza; requiere `SONAR_TOKEN` (generarlo en http://localhost:9000, credenciales iniciales `admin`/`admin`) |
| `scripts/vulnerabilidades.sh` | `dotnet list package --vulnerable --include-transitive`; falla si hay Critical o High |
| `scripts/exportar-migraciones.sh` | regenera `scripts/migraciones.sql` |

Prueba de carga con k6 (perfil `carga`, requiere la API en ejecución):

```bash
export MSYS_NO_PATHCONV=1    # solo Git Bash
docker compose --profile carga run --rm k6 run /scripts/autorizaciones.js
# opciones: -e DURACION=30s -e VUS_LISTADO=50 -e VUS_CREACION=10
```

## Migraciones y base de datos

El esquema pertenece a EF Core Migrations (`src/GestorAutorizaciones.Infraestructura/Persistencia/Migraciones`); los seeders solo insertan datos. El contenedor `seeders` aplica las migraciones antes de sembrar.

- Script SQL idempotente con todas las migraciones, para aplicar a mano o revisar: [`scripts/migraciones.sql`](scripts/migraciones.sql). Se regenera con `bash scripts/exportar-migraciones.sh`.
- Las herramientas de diseño de `dotnet ef` exigen la variable de entorno `ConnectionStrings__BaseDatos` (no hay cadena de conexión embebida en el código). Para generar scripts no se necesita una base viva: `exportar-migraciones.sh` usa un valor ficticio si no la define. Para crear una migración nueva:

```bash
export ConnectionStrings__BaseDatos="Server=localhost,1433;Database=GestorAutorizaciones;User Id=sa;Password=<SA_PASSWORD>;TrustServerCertificate=True"
dotnet tool restore
dotnet tool run dotnet-ef migrations add NombreMigracion \
  --project src/GestorAutorizaciones.Infraestructura \
  --startup-project src/GestorAutorizaciones.Infraestructura \
  --output-dir Persistencia/Migraciones
```

- Datos de demostración (`src/GestorAutorizaciones.Seeders/Seeders/`): localidades, tipos, servicios (incluidos ≈ 33 mil medicamentos), datos generados en T-SQL por conjuntos (personas, empresas, contactos, afiliados, prestadores, autorizaciones) y seguridad (10 roles, 20 usuarios). Cada archivo corre en su propia transacción y se registra en `Seguridad.HistorialSeeders`, por lo que repetir la ejecución es seguro.
- Los seeders también se pueden ejecutar fuera de Compose: `dotnet run --project src/GestorAutorizaciones.Seeders -- ejecutar --escala 0.01` con `ConnectionStrings__BaseDatos` definida.

## Evidencias de calidad

| Evidencia | Resultado | Archivo |
|---|---|---|
| Cobertura (unitarias + integración, sin migraciones ni `Program`) | 92.5 % de líneas (1718 de 1856), 78.4 % de ramas | `evidencias/cobertura/Summary.txt` (+ HTML) |
| SonarQube Community | Quality Gate **aprobado**; duplicación 0.0 %; 0 security hotspots; 0 issues críticos tras corregir el único blocker | `evidencias/sonar.md` |
| Vulnerabilidades NuGet | 0 (sin Critical/High, incluidas dependencias transitivas) | `evidencias/vulnerabilidades.txt` |
| Prueba de carga k6, escala 1 (2 M de autorizaciones) | Listado p95 = **14.26 ms** (umbral 300 ms), 0 % de fallos, 100 % de checks | `evidencias/carga.md` |
| Consultas del listado (lecturas lógicas) | 4 a 65 lecturas sobre `ARS.Autorizaciones` por página, sin importar el filtro | `evidencias/consultas.md` |
| Seeders a escala 1 | 2 M de autorizaciones y 5 M de detalles en ≈ 27 min | `evidencias/seeders.md` |

Notas de honestidad sobre las cifras: el análisis de Sonar se midió antes de dos correcciones menores posteriores (la cadena de conexión embebida y un `CancellationToken` explícito) y no se repitió; en esa medición la cobertura reportada por Sonar fue 83.6 %, y el 92.5 % es de la medición posterior con ReportGenerator. Los pools de la prueba de carga son estrechos, así que el p95 es optimista; los detalles están en `evidencias/carga.md`.

SonarQube se levanta con `docker compose --profile calidad up -d sonarqube` (o con `scripts/sonar.sh`); necesita unos 3 GiB de RAM.

## Estructura del repositorio

```
src/
  GestorAutorizaciones.Dominio          entidades, reglas puras (cálculo de montos), constantes, excepciones
  GestorAutorizaciones.Aplicacion       casos de uso CQRS (MediatR), validadores, DTOs, eventos, interfaces
  GestorAutorizaciones.Infraestructura  EF Core, Dapper, Identity/JWT, permisos, caché, Mongo, MassTransit, SignalR, observabilidad
  GestorAutorizaciones.API              controladores, middleware, Program.cs, Dockerfile
  GestorAutorizaciones.Seeders          consola que aplica migraciones y ejecuta los .sql de datos, Dockerfile
tests/
  GestorAutorizaciones.Pruebas.Unitarias
  GestorAutorizaciones.Pruebas.Integracion   Testcontainers (SQL Server) y WebApplicationFactory
pruebas-carga/    escenario k6
scripts/          humo, cobertura, sonar, vulnerabilidades, exportar-migraciones y migraciones.sql
evidencias/       cobertura, Sonar, vulnerabilidades, carga, seeders, consultas
docker-compose.yml, .env.ejemplo, DECISIONES_TECNICAS.md
```

Dependencias entre proyectos: `Dominio` ← `Aplicacion` ← `Infraestructura` ← `API`; `Seeders` → `Infraestructura`.

## Configuración

Todo se configura por variables de entorno (ver `docker-compose.yml`). Las más relevantes:

| Variable | Descripción |
|---|---|
| `ConnectionStrings__BaseDatos` | cadena de SQL Server |
| `Jwt__Clave` | secreto del JWT (HS256); obligatorio en todo entorno (mínimo 32 bytes) |
| `Cifrado__Clave` | clave AES-GCM (base64 de 32 bytes) con que se cifran los cuerpos sensibles del tráfico auditado; obligatoria fuera de `Development` y `Pruebas` mientras `TraficoHttp__Habilitado` sea `true` (la API no arranca sin ella). En desarrollo, si falta, el cuerpo se guarda como `[cifrado-no-disponible]` |
| `Mongo__CadenaConexion`, `Redis__CadenaConexion`, `Otlp__Endpoint` | MongoDB, Redis y exportador OTLP (Jaeger) |
| `RabbitMq__Host`, `__Usuario`, `__Contrasenia` | obligatorio fuera de `Development` (la API no arranca sin RabbitMQ configurado) |
| `Documentacion__Habilitada` | publica Scalar y OpenAPI |
| `ProxiesConfiables__Proxies` / `__Redes` | proxies cuyos `X-Forwarded-For` se aceptan (para el límite por IP del login) |
