#!/usr/bin/env bash
set -euo pipefail
raiz="$(cd "$(dirname "$0")/.." && pwd)"
cd "$raiz"
export ConnectionStrings__BaseDatos="${ConnectionStrings__BaseDatos:-Server=localhost,1433;Database=GestorAutorizaciones;User Id=sa;Password=no-se-usa-para-generar-scripts;TrustServerCertificate=True}"
dotnet tool restore >/dev/null
dotnet tool run dotnet-ef migrations script --idempotent \
  --project src/GestorAutorizaciones.Infraestructura \
  --startup-project src/GestorAutorizaciones.Infraestructura \
  -o scripts/migraciones.sql
echo "Generado scripts/migraciones.sql"
