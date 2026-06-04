# SCRUM-250 Metadata

| Campo | Valor |
|---|---|
| Jira | SCRUM-250 |
| Cambio OpenSpec | `scrum-250-implementacion-anexo-respuesta-almacenam` |
| Modulo | Gestor Documental / Almacenamiento Documental |
| Capacidad | Anexos de respuesta en StorageEngineV2 |
| Endpoint | `POST /api/gestor-documental/almacenamiento` |
| Tabla principal | `ra_anexos_respuesta` |
| Tabla padre | `ra_respuesta_radicado` |
| Fecha de documentacion | 2026-06-03 |

## Repos impactados

| Repo | Impacto |
|---|---|
| `DocuArchiCore` | OpenSpec, documentacion, pruebas. |
| `DocuArchi.Api` | DI en `Program.cs`. |
| `MiApp.DTOs` | DTO `AnexoRespuestaStorageDto` y extension de request. |
| `MiApp.Models` | Modelos de tabla, validacion y reporte. |
| `MiApp.Repository` | Repositorio de escritura con `DapperCrudEngine`. |
| `MiApp.Services` | Validacion, errores, coordinador, limpieza temporal. |

## Politicas aplicadas

- `AnexoRespuesta` opcional.
- Sin anexo, comportamiento previo.
- Con anexo, relacion transaccional atomica.
- `NombreArchivo` viene del frontend.
- `NombreArchivo` se recorta a 120.
- No se persisten campos inexistentes.
- No se usa SQL manual en el repositorio nuevo.
- E2E real requiere API local disponible.
