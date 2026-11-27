# Seeders: medición a escala 1

Fecha: 2026-11-26. SQL Server 2022 (`mcr.microsoft.com/mssql/server:2022-latest`) en Docker Desktop
(8 CPU, 7.7 GiB de RAM para la VM), base nueva, con este comando:

```
ConnectionStrings__BaseDatos="Server=localhost,14333;Database=escala_1;..." \
  dotnet GestorAutorizaciones.Seeders.dll ejecutar --escala 1
```

Cada script corre en su propia transacción (`CommandTimeout = 0`). El tiempo de cada uno se calcula
con la marca de tiempo del log "Ejecutando seeder" del script y la del siguiente.

| Script | Filas generadas | Duración |
|---|---|---|
| 01_Localidades (8 scripts) | catálogo | 5 s |
| 02_Tipos (7 scripts) | catálogo | < 1 s |
| 03_Servicios (6 scripts, incluye ~33k medicamentos) | catálogo | 6 s |
| 04_Generados/01_Personas.sql | 1,000,000 | 2 min 26 s |
| 04_Generados/02_Empresas.sql | 500,000 | 23 s |
| 04_Generados/03_Contactos.sql | 1,500,000 | 11 s |
| 04_Generados/04_Telefonos.sql | 1,500,000 | 1 min 23 s |
| 04_Generados/05_Direcciones.sql | 1,500,000 | 2 min 00 s |
| 04_Generados/06_Contratantes.sql | 14,000 | 1 s |
| 04_Generados/07_Intermediarios.sql | 20,000 | 2 s |
| 04_Generados/08_Prestadores.sql | 10,000 | 1 s |
| 04_Generados/09_Afiliados.sql | 500,000 | 30 s |
| 04_Generados/10_TelefonosDireccionesAfiliados.sql | 500,000 + 500,000 | 1 min 04 s |
| 04_Generados/11_Autorizaciones.sql | 2,000,000 autorizaciones + 5,000,097 detalles | 18 min 26 s |
| **Total** | | **26 min 38 s** (20:19:00 a 20:45:38) |

Resultado verificado al final:

- Personas 1,000,000; Empresas 500,000; Contactos 1,500,000; Teléfonos 2,000,000; Direcciones 2,000,000.
- Contratantes 14,000; Intermediarios 20,000; Prestadores 10,000; Afiliados 500,000.
- Autorizaciones 2,000,000 (100,413 inactivas, 5.0 %); detalles 5,000,097 (2.5 por autorización en promedio).
- 0 detalles con un servicio incompatible con el tipo de prestador.
- Tamaño final: datos 7.6 GB, log 13 GB. El log crece así porque cada script es una sola transacción.

Notas:

- La mayor parte del tiempo se va en `11_Autorizaciones.sql`: siete índices no agrupados en
  `ARS.Autorizaciones` y tres en el detalle se mantienen fila a fila durante la carga.
- La escala por defecto de Compose (`0.01`) genera el 1 % de estos volúmenes en pocos segundos.
