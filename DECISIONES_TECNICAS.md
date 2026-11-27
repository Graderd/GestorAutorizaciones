# Decisiones técnicas

Documento breve para la defensa. Cada decisión indica las alternativas consideradas y la razón. Las cifras provienen de las mediciones guardadas en `evidencias/`.

## 1. Objetivos que guiaron las decisiones

- Listado de autorizaciones rápido con millones de registros y varios criterios de búsqueda.
- Cumplir las reglas de negocio, incluidas idempotencia y concurrencia.
- No perder eventos de integración si RabbitMQ o la API caen; no duplicar autorizaciones por reintentos.
- Código fácil de modificar en vivo: cada tecnología con una razón defendible y sin complejidad sin propósito.
- Solo paquetes gratuitos y de código abierto.
- Anti-objetivos: offset profundo, materializar entidades completas en el listado, `COUNT(*)` por página, lógica de negocio en Infraestructura o en controladores.

## 2. Tabla de enfoques

| Decisión | Opciones | Elegida | Razón |
|---|---|---|---|
| Verificación de permisos | A) `IAuthorizationPolicyProvider` + `AuthorizationHandler` nativos. B) Middleware propio | **A** | Mismo comportamiento (roles en el JWT, permisos en `RolesClaims`, 401/403) sin reimplementar lo que trae el framework |
| Consultas pesadas | A) Dapper + SQL a mano + keyset. B) Solo EF Core con proyecciones | **A** | Control total del SQL y de los índices en el endpoint crítico; EF Core para comandos y consultas simples |
| Mensajería | A) MassTransit 8 + Outbox de EF Core. B) Cliente RabbitMQ + Outbox propio | **A** | El Outbox transaccional, los reintentos y la cola de errores ya vienen probados; menos código propio que defender |
| Notificación a otros sistemas | A) Solo SignalR. B) Outbox + RabbitMQ, con SignalR como un consumidor más | **B** | SignalR no garantiza entrega si el otro sistema está desconectado |
| Manejo de `ExcepcionValidacion` | A) try/catch en cada controlador. B) Middleware global | **B** | Evita duplicación; la excepción nace en el pipeline de MediatR |
| Lógica de negocio | A) En Infraestructura. B) En handlers de Aplicación y en Dominio | **B** | Es lo que define Clean Architecture |
| Datos masivos | A) Archivos `.sql` con millones de `INSERT`. B) T-SQL basado en conjuntos que genera los datos en el servidor | **B** | Archivos de pocos KB, ejecución rápida, compatible con el seeder ADO.NET |
| Dueño del esquema | A) Scripts SQL de seeders. B) EF Core Migrations | **B** | Una sola fuente de verdad; los seeders solo insertan |
| Casos de uso | A) Servicios de aplicación con métodos. B) MediatR + CQRS (comandos y consultas separados) | **B** | Un handler por caso de uso y comportamientos transversales (validación, transacción, registro) en el pipeline; evita servicios "dios" y repetir el try/transacción en cada método |
| Validación de entrada | A) Data Annotations / validación manual. B) FluentValidation | **B** | Reglas legibles y probables en aislamiento (cédula, montos, detalles repetidos), ejecutadas en el pipeline antes del handler; evita `if` dispersos en controladores y handlers |
| Mapeo entidad → DTO | A) Mapeo manual. B) AutoMapper. C) Mapster | **C** | Configuración explícita y rápida, licencia libre (AutoMapper pasó a comercial); evita código de copia repetitivo |
| Almacén de auditoría | A) Tablas de auditoría en SQL Server. B) MongoDB | **B** | Documentos flexibles (valores viejos/nuevos por tabla) sin inflar la base transaccional ni competir por sus índices y log; evita migraciones por cada entidad auditada |
| Observabilidad | A) Solo logs. B) OpenTelemetry + Jaeger | **B** | Trazas de extremo a extremo (HTTP, SQL, MassTransit) con `TraceId` en cada respuesta y estándar abierto (OTLP); evita depender de un proveedor y diagnosticar latencias a ciegas |

## 3. Licencias: MediatR 12.5 y MassTransit 8

- **MediatR 12.5.x** es la última versión con licencia Apache 2.0; de la 13 en adelante exige licencia comercial. Se fija con versión central (`Directory.Packages.props`) y no se actualiza a 13+.
- **MassTransit 8.x** es de código abierto; la versión 9 es comercial. Igual: se mantiene en 8.
- Por la misma razón no se usan FluentAssertions 8 (comercial; se usa Shouldly) ni AutoMapper (se usa Mapster).
- `dotnet list package --vulnerable --include-transitive` no reporta vulnerabilidades (`evidencias/vulnerabilidades.txt`).

## 4. Listado: keyset en lugar de offset, con Dapper

- `OFFSET n ROWS` obliga a SQL Server a recorrer y descartar `n` filas: el costo crece con la profundidad de página. Con 2 millones de autorizaciones sería inaceptable.
- Keyset: `WHERE (FechaAutorizacion < @f OR (FechaAutorizacion = @f AND Id < @id)) ORDER BY FechaAutorizacion DESC, Id DESC` con `TOP (n+1)`. El costo es el de un seek más `n` filas, sin importar la profundidad. El cursor es un string opaco (fecha + Id) y la respuesta indica `TieneMas` leyendo una fila de más.
- No se devuelve el total de registros: contarlos con millones de filas es costoso y casi nunca útil en una pantalla paginada.
- Índices que cubren la consulta, con `INCLUDE` de las columnas del DTO: `(FechaAutorizacion DESC, Id DESC)` y, para cada filtro frecuente, `(IdAfiliado | IdPrestador | IdIntermediario | IdContratante, FechaAutorizacion DESC, Id DESC)`; en el detalle, `(IdServicio, IdAutorizacion)` para el filtro por tipo de servicio con `EXISTS`. Los filtros por número de afiliado o documento se resuelven primero a Id con los índices únicos.
- Dapper construye el SQL según los filtros presentes y proyecta directo al DTO, con joins solo para los nombres. EF Core se mantiene para comandos y lecturas simples (`AsNoTracking`).
- Costo de la alternativa descartada (solo EF Core): menos control sobre el SQL generado, riesgo de materializar entidades o generar planes distintos en el endpoint crítico.
- **Medición**: lecturas lógicas sobre `ARS.Autorizaciones` de 4 a 65 por página con 2 M de filas, y la página 50 con cursor cuesta lo mismo que la primera (`evidencias/consultas.md`). k6 a escala 1: listado p95 = 14.26 ms frente a una meta de 300 ms, 0 % de fallos (`evidencias/carga.md`).

## 5. Outbox + RabbitMQ en lugar de solo SignalR

- Al crear, actualizar o inactivar se publica un evento (`AutorizacionCreada`, `AutorizacionActualizada`, `AutorizacionInactivada`). Con el **Outbox transaccional de MassTransit sobre EF Core**, el mensaje se guarda en la misma transacción SQL que la autorización: o se persisten ambos o ninguno. Un proceso de entrega lo publica a RabbitMQ después, con reintentos; los fallos van a la cola `_error`. Así, si RabbitMQ o la API caen entre el commit y la publicación, el evento no se pierde.
- SignalR (`/hubs/autorizaciones`) entrega a clientes conectados en ese momento y no ofrece garantía de entrega. Por eso es solo un consumidor más: un consumidor de MassTransit lo alimenta, no el handler directamente. Cada instancia de la API usa su propia cola (por instancia), de modo que todas reciben el evento y lo difunden a sus clientes conectados.
- Fuera de `Development` RabbitMQ es obligatorio: la API no arranca sin configurarlo, porque sin él los eventos no saldrían del proceso. Las conexiones se reutilizan (verificado en `scripts/humo.sh`: sin fuga de conexiones tras 20 consultas de salud).

## 6. Auditoría asíncrona en MongoDB

- `ContextoAplicacion.SaveChangesAsync` llena los campos de auditoría de `EntidadBase` y arma un registro por entidad cambiada (valores anteriores y nuevos, columnas afectadas, PK). También se audita el tráfico HTTP (`Auditoria.TraficoHttp`) con cuerpos truncados a 32 KB, sin el header `Authorization` y con el cuerpo cifrado (AES-GCM) en los endpoints sensibles.
- Los registros van a un **canal acotado** (`Channel<T>`) y un `BackgroundService` los escribe en Mongo por lotes con reintentos (Polly). Si el canal se llena se descartan los más antiguos con una advertencia: la auditoría nunca bloquea ni hace fallar una operación SQL, y una caída de Mongo no tumba la API.
- Los registros **se publican solo después del commit**: si la transacción se revierte no queda auditoría de cambios que nunca ocurrieron.
- Alternativa descartada: escribir en Mongo dentro de la transacción (acopla la disponibilidad de la API a la de Mongo y no es atómico de todos modos).
- Trade-off aceptado: ante una caída del proceso, los registros que estaban en el canal sin escribir se pierden. Es auditoría de mejor esfuerzo; los eventos de negocio (Outbox) sí son confiables.

## 7. Caché: HybridCache + Redis con circuit breaker

- `HybridCache` combina memoria local (rápida, por instancia) con Redis (compartida), con protección contra estampida. Se usa para catálogos y para los permisos por rol.
- Si Redis cae, un circuit breaker (Polly) evita esperar timeouts en cada petición y la caché degrada a memoria sin fallar. Redis se limita a 128 MB con política `allkeys-lru`.

## 8. Seguridad

- **Permisos por rol**: el JWT lleva los roles; `ManejadorPermisos` resuelve los permisos del usuario desde `RolesClaims` y los cachea 10 minutos (cambiar permisos de un rol se refleja a lo sumo en ese plazo). Un solo punto de verdad y JWT pequeños. 401 sin autenticación, 403 sin permiso.
- **Login endurecido**: no se puede enumerar usuarios por tiempo de respuesta (se hace una verificación de hash también cuando el usuario no existe, y todas las fallas devuelven el mismo mensaje); límite de 10 solicitudes por minuto por IP con el rate limiter nativo; bloqueo de cuenta tras 5 intentos; usuarios inactivos o bloqueados reciben 401. La IP real se toma de `X-Forwarded-For` solo si el proxy está en `ProxiesConfiables`; así un cliente no puede evadir el límite falsificando el header.
- **Política por defecto**: `FallbackPolicy = RequireAuthenticatedUser`. Un endpoint nuevo sin `[Authorize]` queda protegido por omisión; los anónimos se declaran explícitamente (login, health checks, Scalar/OpenAPI).
- Secretos (clave JWT, clave de cifrado, contraseñas) por variables de entorno; el código no embebe cadenas de conexión ni contraseñas (la herramienta `dotnet ef` también exige `ConnectionStrings__BaseDatos`). La clave de cifrado es obligatoria fuera de `Development`/`Pruebas` (validación de opciones al arrancar, igual que RabbitMQ). En el tráfico auditado también se enmascara la cédula del parámetro `numeroDocumentoAfiliado`.
- La API se conecta como `sa` solo en desarrollo; en producción debe usar un login con privilegios mínimos.
- Documentación (Scalar/OpenAPI) apagada por defecto y activable con `Documentacion:Habilitada`; Compose la enciende para la demostración.

## 9. Idempotencia y concurrencia

- **Idempotencia**: header obligatorio `Idempotency-Key` (GUID), guardado en `ClaveIdempotencia` con índice único, junto con el `HashSolicitud` (SHA-256 del cuerpo normalizado). Misma clave y mismo hash: se devuelve la autorización existente (200). Misma clave con otro cuerpo: 409. Dos solicitudes simultáneas que chocan en el índice único: la perdedora captura la violación, lee la ganadora y responde como un reintento. El índice único es el árbitro, no una verificación previa susceptible a condiciones de carrera.
- **Concurrencia optimista**: columna `rowversion` (`VersionFila`) expuesta como `ETag`; `PUT` e inactivación exigen `If-Match` (400 si falta, 409 si no coincide). Evita pérdidas de actualizaciones sin bloqueos. Alternativa descartada: bloqueo pesimista (mantiene transacciones abiertas durante la interacción del usuario).
- La concurrencia se verifica aunque solo cambien las líneas de detalle: el handler marca siempre la autorización como modificada, de modo que EF emite el `UPDATE ... WHERE VersionFila = @original` (y renueva `ETag`, `UltimaActualizacionPor` y `UltimaFechaActualizacion`) incluso si los totales no varían.
- Todo el comando (autorización, detalles y evento del Outbox) corre en una sola transacción que **se ejecuta una sola vez**. `EnableRetryOnFailure` queda para lecturas y sentencias sueltas fuera de una transacción; el comando se envuelve en `CreateExecutionStrategy()` solo porque EF lo exige con una estrategia de reintentos, pero si ocurre una falla transitoria (deadlock 1205, timeout, según el mismo detector de la estrategia) se hace rollback, se descartan el ChangeTracker (incluidos los mensajes del Outbox) y la auditoría pendiente, y se lanza `ExcepcionTransitoria`, que la API devuelve como **503 con `Retry-After`**. Así nunca se reejecuta un handler con un ChangeTracker sucio ni con el Outbox de la ejecución anterior; el cliente reintenta, y la idempotencia (`Idempotency-Key`) y el `If-Match` hacen seguro ese reintento.

## 10. Otras decisiones

- **Inactivar con `POST .../inactivacion`** y no `DELETE`: el registro no se borra y el motivo viaja en el cuerpo.
- **Reglas de distribución guiadas por datos** (`ReglasDistribucion`): se aplica la regla vigente más específica (por tipo de servicio, luego la general); el cálculo puro vive en la entidad de Dominio con redondeo `AwayFromZero` a 2 decimales y la suma de partes siempre iguala el total (`MontoAfiliado = MontoReclamado - MontoArs`), reforzado con CHECK en la base.
- **Compatibilidad prestador-servicio guiada por datos** (`TiposPrestadoresTiposServicios`), no por código.
- **OpenTelemetry** (ASP.NET Core, HttpClient, SqlClient/EF Core, MassTransit) exportado por OTLP a Jaeger; logs estructurados con `TraceId`; toda respuesta de la API lleva `TraceId`.
- **Health checks** de SQL, Mongo, RabbitMQ y Redis en `/salud/listo`; `/salud/vivo` para liveness.
- **Excepciones**: controladores sin try/catch; un middleware global mapea validación a 400, no encontrado a 404, conflicto a 409 y errores de sistema a 500 sin filtrar detalles.
- **Contenedores**: Dockerfiles multi-stage con usuario no root; Compose con healthchecks, límites de memoria, puertos solo en `127.0.0.1`; perfiles `calidad` (SonarQube) y `carga` (k6). Los seeders corren como paso de inicialización y la API espera a que terminen con éxito.

## 11. Seeders y escala de datos

- Los datos masivos se generan **en el servidor con T-SQL basado en conjuntos**: archivos de pocos KB en el repositorio en lugar de millones de `INSERT`. Cédulas con dígito verificador (módulo 10) y RNC (módulo 11) válidos, nombres dominicanos, reglas de afiliados (titular mayor de edad, dependientes con el contratante del titular) y servicios compatibles con el tipo de prestador.
- El volumen se controla con la variable **`ESCALA_DATOS`** (marcador `@@ESCALA@@` en los scripts). `0.01` es el valor por defecto de Compose (10 mil personas, 20 mil autorizaciones, listo en minutos, suficiente para demostrar); `1` produce el volumen completo (1 M de personas, 500 mil afiliados, 2 M de autorizaciones, 5 M de detalles) y las pruebas de integración usan `0.001`. Los mismos scripts sirven para demostración, prueba de estrés y pruebas.
- Medición a escala 1: **26 min 38 s**, con `11_Autorizaciones.sql` ocupando 18 min 26 s por mantener siete índices no agrupados fila a fila (`evidencias/seeders.md`). Para acotar el log, la base pasa a **recuperación SIMPLE** durante la siembra (`SEEDERS_RECUPERACION_SIMPLE`, activo en Compose; no apto para producción). Cada archivo corre en su propia transacción y queda registrado en `Seguridad.HistorialSeeders` para no repetirse.
- El esquema solo lo crea EF Core Migrations; además se versiona un script idempotente (`scripts/migraciones.sql`) para quien prefiera aplicar el esquema a mano.

## 12. Mediciones y calidad

| Indicador | Meta | Resultado | Fuente |
|---|---|---|---|
| Cobertura de líneas | > 80 % | **92.5 %** (1718 de 1856; ramas 78.4 %) | `evidencias/cobertura/Summary.txt` |
| Duplicación (Sonar) | < 3 % | **0.0 %** | `evidencias/sonar.md` |
| Quality Gate de Sonar | aprobado | **aprobado**, 0 security hotspots | `evidencias/sonar.md` |
| Vulnerabilidades NuGet Critical/High | 0 | **0** | `evidencias/vulnerabilidades.txt` |
| Listado p95 con 2 M de autorizaciones | < 300 ms | **14.26 ms** | `evidencias/carga.md` |
| Creación (corrida corta, escala 0.01) | n/d | p95 = 111.56 ms | `evidencias/carga.md` |

Matices que conviene declarar:

- El análisis de Sonar se hizo antes de dos correcciones pequeñas (se eliminó una cadena de conexión con contraseña embebida y se pasó un `CancellationToken` explícito a una respuesta JSON) y no se repitió por falta de memoria al momento. En esa medición Sonar reportó 83.6 % de cobertura; el 92.5 % es de la medición posterior con ReportGenerator, con migraciones y `Program` excluidos.
- Queda aceptado un grupo de 5 code smells S6964 (propiedades `Guid` de los modelos de solicitud); la validación de GUID vacío ya la hacen los validadores.
- El p95 de 14.26 ms es optimista: los pools de datos de la prueba de carga son estrechos y el escenario incluye pausas (≈ 146 req/s). No es una prueba de saturación. La cifra de creación a escala 1 no se guardó; la de la tabla es de una corrida corta a escala 0.01.
- El nombre de los índices usados por cada filtro se infiere de las lecturas lógicas (no se capturó el plan de ejecución), como se aclara en `evidencias/consultas.md`.

## 13. Qué no se hizo, a propósito

- No hay registro de usuarios (los usuarios vienen del seeder), ni refresh tokens, ni CRUD de catálogos (solo lectura), ni flujo de aprobación (el estado es Activa/Inactiva).
- No hay pipeline de despliegue ni manifiestos de Kubernetes: se entrega una aplicación lista para contenerizar (Dockerfiles, configuración por variables de entorno, health checks, migraciones y seeders como paso de inicialización).
