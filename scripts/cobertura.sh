#!/usr/bin/env bash
set -euo pipefail
raiz="$(cd "$(dirname "$0")/.." && pwd)"
cd "$raiz"
config="${CONFIG:-Release}"
salida="$raiz/evidencias/cobertura"
bruto="$raiz/evidencias/coverage-bruto"
solo_fusionar="${SOLO_FUSIONAR:-0}"

dotnet tool restore >/dev/null

if [ "$solo_fusionar" != "1" ]; then
  rm -rf "$bruto"
  mkdir -p "$bruto"
  dotnet build -c "$config" --nologo -v q
  dotnet test tests/GestorAutorizaciones.Pruebas.Unitarias -c "$config" --no-build --nologo \
    --collect:"XPlat Code Coverage" --settings coverlet.runsettings \
    --results-directory "$bruto/unitarias"
  for lote in API Mensajeria ARS Persistencia Auditoria Seeders; do
    dotnet test tests/GestorAutorizaciones.Pruebas.Integracion -c "$config" --no-build --nologo \
      --filter "FullyQualifiedName~GestorAutorizaciones.Pruebas.Integracion.$lote" \
      --collect:"XPlat Code Coverage" --settings coverlet.runsettings \
      --results-directory "$bruto/integracion-$lote"
  done
fi

rm -rf "$salida"
dotnet tool run reportgenerator \
  "-reports:evidencias/coverage-bruto/**/coverage.cobertura.xml" \
  "-targetdir:evidencias/cobertura" \
  "-reporttypes:Html;TextSummary;MarkdownSummaryGithub;Badges" \
  "-assemblyfilters:-GestorAutorizaciones.Pruebas.*" \
  "-filefilters:-**/Migraciones/**;-**/Program.cs;-**/*.g.cs;-**/obj/**"
cat "$salida/Summary.txt"
