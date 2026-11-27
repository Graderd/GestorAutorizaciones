#!/usr/bin/env bash
set -euo pipefail
export MSYS_NO_PATHCONV=1 MSYS2_ARG_CONV_EXCL="*"
raiz="$(cd "$(dirname "$0")/.." && pwd)"
cd "$raiz"
url="${SONAR_URL:-http://localhost:9000}"
clave="${SONAR_PROJECT_KEY:-gestor-autorizaciones}"
contenedor="gestor-sonarqube"

if ! curl -fs "$url/api/system/status" | grep -q '"status":"UP"'; then
  if ! docker ps --format '{{.Names}}' | grep -qx "$contenedor"; then
    docker rm -f "$contenedor" >/dev/null 2>&1 || true
    docker run -d --name "$contenedor" -p 9000:9000 sonarqube:community
  fi
  for _ in $(seq 1 90); do
    curl -fs "$url/api/system/status" | grep -q '"status":"UP"' && break
    sleep 5
  done
  curl -fs "$url/api/system/status" | grep -q '"status":"UP"'
fi

if [ -z "${SONAR_TOKEN:-}" ]; then
  echo "Defina SONAR_TOKEN (Mi cuenta > Seguridad > Generar token; credenciales iniciales admin/admin)." >&2
  exit 1
fi

[ -d evidencias/coverage-bruto ] || bash scripts/cobertura.sh

dotnet tool restore >/dev/null
dotnet tool run dotnet-sonarscanner begin \
  "/k:$clave" "/d:sonar.host.url=$url" "/d:sonar.token=$SONAR_TOKEN" \
  "/d:sonar.cs.opencover.reportsPaths=evidencias/coverage-bruto/**/coverage.opencover.xml" \
  "/d:sonar.exclusions=evidencias/**,scripts/**,**/Migraciones/**,**/Program.cs,**/*.sql" \
  "/d:sonar.coverage.exclusions=**/Migraciones/**,**/Program.cs,tests/**"
dotnet build GestorAutorizaciones.slnx -c Release --no-incremental
dotnet tool run dotnet-sonarscanner end "/d:sonar.token=$SONAR_TOKEN"
