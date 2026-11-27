#!/usr/bin/env bash
set -euo pipefail
export MSYS_NO_PATHCONV=1 MSYS2_ARG_CONV_EXCL="*"
raiz="$(cd "$(dirname "$0")/.." && pwd)"
cd "$raiz"
api="${API_URL:-http://localhost:8080}"
jaeger="${JAEGER_URL:-http://localhost:16686}"
rabbit="${RABBIT_URL:-http://localhost:15672}"
contrasenia="${CONTRASENIA_ADMIN:-Demo#2026}"
leer_env() { { [ -f .env ] && grep -E "^$1=" .env | head -1 | cut -d= -f2- | tr -d '\r'; } || true; }
SA_PASSWORD="${SA_PASSWORD:-$(leer_env SA_PASSWORD)}"
RABBITMQ_USUARIO="${RABBITMQ_USUARIO:-$(leer_env RABBITMQ_USUARIO)}"
RABBITMQ_CONTRASENIA="${RABBITMQ_CONTRASENIA:-$(leer_env RABBITMQ_CONTRASENIA)}"
fallos=0

paso() { printf '%-60s' "$1"; }
ok() { echo "OK"; }
falla() { echo "FALLA ($1)"; fallos=$((fallos + 1)); }
campo() { grep -o "\"$1\":\"[^\"]*\"" | head -1 | cut -d'"' -f4 || true; }

sql() {
  docker compose exec -T sqlserver /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$SA_PASSWORD" \
    -d GestorAutorizaciones -h -1 -W -b -Q "SET NOCOUNT ON; $1" | tr -d '\r' | head -1
}

paso "login admin -> 200"
respuesta=$(curl -sS -w '\n%{http_code}' -H 'Content-Type: application/json' \
  -d "{\"nombreUsuario\":\"admin\",\"contrasenia\":\"$contrasenia\"}" "$api/api/v1/autenticacion/iniciar-sesion")
codigo=${respuesta##*$'\n'}
token=$(echo "$respuesta" | campo token)
if [ "$codigo" = "200" ] && [ -n "$token" ]; then ok; else falla "HTTP $codigo, token vacio"; exit 1; fi

paso "referencias desde SQL Server"
afiliado=$(sql "SELECT TOP 1 af.Id FROM ARS.Afiliados af JOIN ARS.Contratantes c ON c.Id=af.IdContratante AND c.Activo=1 WHERE af.Activo=1 ORDER BY af.Id")
intermediario=$(sql "SELECT TOP 1 Id FROM ARS.Intermediarios WHERE Activo=1 ORDER BY Id")
prestador=$(sql "SELECT TOP 1 p.Id FROM ARS.Prestadores p JOIN ARS.TiposPrestadoresTiposServicios t ON t.IdTipoPrestador=p.IdTipoPrestador AND t.Activo=1 JOIN ARS.Servicios s ON s.IdTipoServicio=t.IdTipoServicio AND s.Activo=1 WHERE p.Activo=1 ORDER BY p.Id")
servicio=$(sql "SELECT TOP 1 s.Id FROM ARS.Prestadores p JOIN ARS.TiposPrestadoresTiposServicios t ON t.IdTipoPrestador=p.IdTipoPrestador AND t.Activo=1 JOIN ARS.Servicios s ON s.IdTipoServicio=t.IdTipoServicio AND s.Activo=1 WHERE p.Id='$prestador' ORDER BY s.Id")
if [ -n "$afiliado" ] && [ -n "$intermediario" ] && [ -n "$prestador" ] && [ -n "$servicio" ]; then ok; else falla "sin datos"; exit 1; fi
clave=$(cat /proc/sys/kernel/random/uuid 2>/dev/null || powershell.exe -NoProfile -Command '[guid]::NewGuid().ToString()' | tr -d '\r')
cuerpo="{\"idAfiliado\":\"$afiliado\",\"idPrestador\":\"$prestador\",\"idIntermediario\":\"$intermediario\",\"detalles\":[{\"idServicio\":\"$servicio\",\"montoReclamado\":1500.25}]}"
paso "POST autorizacion con Idempotency-Key -> 201"
creada=$(curl -sS -w '\n%{http_code}' -H "Authorization: Bearer $token" -H "Idempotency-Key: $clave" \
  -H 'Content-Type: application/json' -d "$cuerpo" "$api/api/v1/autorizaciones")
codigo=${creada##*$'\n'}
if [ "$codigo" = "201" ]; then ok; else falla "$codigo"; fi

paso "GET listado -> 200 con elementos"
listado=$(curl -sS -w '\n%{http_code}' -H "Authorization: Bearer $token" "$api/api/v1/autorizaciones")
codigo=${listado##*$'\n'}
if [ "$codigo" = "200" ] && echo "$listado" | grep -q '"id"'; then ok; else falla "$codigo"; fi

paso "/salud/listo -> todo Healthy"
salud=$(curl -sS -w '\n%{http_code}' "$api/salud/listo")
codigo=${salud##*$'\n'}
if [ "$codigo" = "200" ] && ! echo "$salud" | grep -Eq 'Degraded|Unhealthy'; then ok; else falla "$codigo"; echo "$salud"; fi

sleep 5

paso "traza en Jaeger"
trazas=$(curl -sS "$jaeger/api/traces?service=gestor-autorizaciones&limit=20")
if echo "$trazas" | grep -q '"traceID"'; then ok; else falla "sin trazas"; fi

paso "RabbitMQ: intercambios y mensajes"
rabbit_auth="${RABBITMQ_USUARIO:-guest}:${RABBITMQ_CONTRASENIA:-guest}"
intercambios=$(curl -sS -u "$rabbit_auth" "$rabbit/api/exchanges/%2F")
estadisticas=$(curl -sS -u "$rabbit_auth" "$rabbit/api/overview")
if echo "$intercambios" | grep -q 'GestorAutorizaciones' && echo "$estadisticas" | grep -q 'message_stats'; then ok; else falla "sin intercambio/mensajes"; fi

paso "Mongo: Auditoria.RegistrosAuditoria con documentos"
cantidad=$(docker compose exec -T mongodb mongosh --quiet --eval 'db.getSiblingDB("Auditoria").RegistrosAuditoria.countDocuments({})' | tr -d '\r' | tail -1)
if [ "${cantidad:-0}" -gt 0 ] 2>/dev/null; then echo "OK ($cantidad)"; else falla "${cantidad:-vacio}"; fi

paso "conexiones RabbitMQ tras 20 consultas de salud"
antes=$(docker compose exec -T rabbitmq rabbitmqctl list_connections 2>/dev/null | tail -n +4 | grep -c . || true)
for _ in $(seq 1 20); do curl -sS "$api/salud/listo" >/dev/null; done
despues=$(docker compose exec -T rabbitmq rabbitmqctl list_connections 2>/dev/null | tail -n +4 | grep -c . || true)
if [ "$despues" -le $((antes + 1)) ]; then echo "OK ($antes -> $despues)"; else falla "$antes -> $despues"; fi

if [ "$fallos" -gt 0 ]; then echo "$fallos verificacion(es) fallida(s)"; exit 1; fi
echo "Prueba de humo completa"
