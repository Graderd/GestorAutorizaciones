#!/usr/bin/env bash
set -uo pipefail
raiz="$(cd "$(dirname "$0")/.." && pwd)"
cd "$raiz"
mkdir -p evidencias
salida="evidencias/vulnerabilidades.txt"
dotnet restore --nologo -v q
dotnet list GestorAutorizaciones.slnx package --vulnerable --include-transitive 2>&1 | tee "$salida"
if grep -Eq "\b(Critical|High)\b" "$salida"; then
  echo "Se encontraron vulnerabilidades Critical/High" | tee -a "$salida"
  exit 1
fi
echo "Sin vulnerabilidades Critical/High" | tee -a "$salida"
