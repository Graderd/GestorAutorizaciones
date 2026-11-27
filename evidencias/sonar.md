# Evidencia SonarQube

Ejecutado con `scripts/sonar.sh` contra `sonarqube:community` local (contenedor `gestor-sonarqube`, retirado al terminar).

Resultado del analisis (proyecto `gestor-autorizaciones`):

| Metrica | Valor |
|---|---|
| Quality Gate | OK |
| Cobertura (OpenCover importado) | 83.6 % (lineas 84.5 %) |
| Duplicacion | 0.0 % |
| Security hotspots | 0 |
| Issues bloqueantes/criticos iniciales | 1 blocker (contrasenia embebida en `FabricaContextoDisenio`), 0 critical |

Hallazgos corregidos tras el analisis:
- `FabricaContextoDisenio`: se elimino la cadena de conexion con contrasenia embebida; ahora exige la variable `ConnectionStrings__BaseDatos` (cubierto por pruebas unitarias).
- `InterceptorExcepciones`: se pasa `CancellationToken.None` explicito a `WriteAsJsonAsync` (S8949).

Pendiente aceptado: 5 code smells S6964 (propiedades `Guid` de los modelos de solicitud, `Modelos/*Solicitud.cs`); la validacion de Guid vacio ya la hacen los validadores.

Nota: tras las correcciones no se repitio el analisis por falta de memoria (el proceso fue detenido por presion de memoria). Para repetirlo:

```
export SONAR_TOKEN=<token>   # admin/admin la primera vez; Mi cuenta > Seguridad > generar token
bash scripts/cobertura.sh && bash scripts/sonar.sh
```
