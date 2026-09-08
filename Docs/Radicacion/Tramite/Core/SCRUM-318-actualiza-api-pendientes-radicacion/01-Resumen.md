# SCRUM-318 - Actualiza API pendientes radicacion

## Resumen

SCRUM-318 actualiza el listado moderno de pendientes de radicacion para conservar el endpoint existente y agregar consumo AppTable server-side basico sin crear un listado paralelo.

El cambio mantiene `GET /api/tramite/tramites/apListaRadicadosPendientes` para compatibilidad y agrega `POST /api/tramite/tramites/apListaRadicadosPendientes` con `DynamicUiTableQueryRequestDto`.

## Modulo

- Dominio: Radicacion
- Componente: Tramite
- Contrato principal: `AppResponses<DynamicUiTableDto>`
- Endpoint compatible: `GET /api/tramite/tramites/apListaRadicadosPendientes`
- Endpoint AppTable: `POST /api/tramite/tramites/apListaRadicadosPendientes`

## Repos Impactados

| Repo | Impacto |
|---|---|
| DocuArchi.Api | Controller, DI modular |
| MiApp.DTOs | DTO de fila de pendientes |
| MiApp.Models | Proyeccion read-only |
| MiApp.Services | Servicio, mapping, columnas, acciones, total |
| MiApp.Repository | Consulta parametrizada, join, count |
| DocuArchiCore | Tests, E2E, documentacion, OpenSpec |

## Resultado Funcional

- El listado incluye `id_tarea_workflow`.
- El listado incluye `tramite` desde `tipo_doc_entrante.Descripcion_Doc`.
- La accion `asignacion-tarea` transporta `id_estado_radicado`, `id_tarea_workflow` y `consecutivo_radicado`.
- `Pagination.Total` refleja el total real para POST paginado.
- POST sin resultados retorna tabla vacia funcional con columnas, acciones y `Total = 0`.
- No se cambia estado de radicados.
- No se consume `.asmx`, `Session` ni WebForms.

## Evidencia E2E Real

Archivo:

`Tools/e2e-agent/reports/scrum-318-pendientes-radicacion-live/summary.json`

Resultado real:

- Login real: HTTP 200.
- GET compatible: HTTP 200, `success = true`, `rowCount = 58`, `total = 58`.
- POST AppTable: HTTP 200, `success = true`, `rowCount = 5`, `total = 58`.
- Primer radicado real observado: `2600466700015`.
- `id_tarea_workflow` real observado: `941`.
- `tramite` real observado: `OFICIO`.
- Radicado de contexto `2200466700018`: busqueda POST real con `rowCount = 0`, `total = 0`, contrato AppTable valido.

## Documentacion Existente

Antes de crear esta carpeta se reviso `Docs/Radicacion/Tramite/Core`; no existia carpeta tecnica previa para SCRUM-318.

