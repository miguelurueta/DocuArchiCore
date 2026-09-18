## Context

- Jira: SCRUM-407 — FIX-LISTA-DOCUMENTOS-WORKFLOW.
- Endpoint existente: `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query`.
- Incidente: una tarea Workflow activa y propia puede responder 403 porque `wf_gestion_tarea_usuario` se usa incorrectamente como autoridad de asignación.
- Este cambio corrige la implementación y documentación existente de SCRUM-405; no crea una API paralela.

## Goals

- Autorizar `WORKFLOW` desde identidad y estado canónicos del Workflow.
- Mantener intacto el flujo `RADICACION`.
- Soportar las políticas `GESTION_RESPUESTA` y `WORKFLOW_INBOX`.
- Probar contra autenticación, API y MySQL reales sin escrituras de negocio.
- Actualizar transversalmente la documentación AS-BUILT de SCRUM-405.

## Non-Goals

- No cambiar `ListaDocumentosRadicados/query CONSULTA`.
- No asignar, seleccionar, reclamar ni cerrar tareas al listar documentos.
- No usar `wf_gestion_tarea_usuario` como requisito, fallback o prueba de propiedad.
- No aceptar identidad Workflow, grupo, actividad, alias o permisos del cliente.
- No introducir Entity Framework, SQL concatenado ni tablas nuevas.

## Decisions

### D-01 — El request selecciona contexto, no autoridad

`WorkflowAccessMode` se agrega al DTO público. En `RADICACION` debe ser vacío; en `WORKFLOW`, vacío se normaliza a `GESTION_RESPUESTA`; cualquier valor desconocido produce 400.

### D-02 — Identidad Workflow canónica y única

Se reutiliza o extrae `WorkflowInboxContextResolverService` para resolver `usuarioid -> remit_dest_interno.Relacion_Workflow -> usuario_workflow -> grupo -> actividad -> ruta`. No se duplica el algoritmo.

### D-03 — Fuente canónica de tarea vigente

La autorización consulta `estados_tarea_workflow` junto con `DAT_ADIC_TAR{ruta}`. El nombre dinámico se deriva solo de una ruta backend validada. La consulta usa `DapperCrudEngine`, `QueryOptions` y parámetros.

### D-04 — Cardinalidad explícita

Cero filas produce 404, una fila se evalúa y más de una produce 409. No se usa `LIMIT 1` para ocultar inconsistencias.

### D-05 — Política pura por modo

`GESTION_RESPUESTA` exige asignación directa, misma actividad, tarea activa y contexto operativo. `WORKFLOW_INBOX` permite asignación directa o tarea sin usuario de la actividad/grupo efectivo. Una tarea asignada a otro usuario siempre se deniega.

### D-06 — FechaSeleccion requiere evidencia

Antes de fijar la regla final se contrastan código, legacy y datos reales. No se presume que `FechaSeleccion IS NULL` aplique a ambos modos.

### D-07 — Errores públicos estables y sanitizados

Se conserva `AppResponses<T>` y los códigos existentes para 400, 403, 404, 409, 422 y 500. Propietario, grupo, actividad, SQL y detalles técnicos no se revelan al cliente.

### D-08 — Observabilidad sin datos sensibles

Se registran requestId/correlationId, identidad técnica, ruta, tarea, modo, regla, decisión, denialReason, duración y metaStatus. Nunca JWT, secretos, SQL ni contenido documental.

### D-09 — E2E live real, read-only e independiente

La prueba usa login/JWT reales, API ASP.NET Core real, claims reales y ambas bases MySQL reales. Descubre fixtures desde la fuente canónica. Cada escenario se ejecuta independientemente; la ausencia de fixture produce `blocked/not-run`, nunca PASS.

### D-10 — Evidencia E2E reproducible

JSON y HTML acumulan fixture sanitizado, modo, precondición, HTTP esperado/obtenido, código, requestId, duración y estado. La regresión principal demuestra tarea propia, ausencia de historial y HTTP 200.

### D-11 — Documentación sobre SCRUM-405

Se actualiza `Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-405-lista-documentos-radicado-operacional/` con “Corrección SCRUM-407 — Autorización canónica del contexto Workflow”. No se crea una carpeta técnica paralela.

## Technical Flow

`Controller.Query -> OperationalService.QueryAsync -> ContextoDocumentalService.ResolveAsync -> WorkflowInboxContextResolverService -> repositorio canónico -> política -> gabinete/ENLASE -> repositorio documental -> restricciones por fila -> Dynamic UI`.

`RADICACION` conserva su resolvedor actual. Solo `WORKFLOW` adopta D-01 a D-10.

## PR Composition Strategy

Strategy: pending

Topology template: dto-service-api-core

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | compatible | focused | none | contract tests |
| 2 | MiApp.Repository | compatible | focused | MiApp.DTOs | repository tests |
| 3 | MiApp.Services | compatible | focused | MiApp.DTOs, MiApp.Repository | service tests |
| 4 | DocuArchi.Api | compatible | focused | MiApp.DTOs, MiApp.Services | controller and DI tests |
| 5 | DocuArchiCore | integration | full_reconstruct | all previous | build, suites, docs and E2E evidence |

## Risks and Mitigations

- Datos legacy ambiguos: detectar cardinalidad y responder 409.
- Tabla dinámica: aceptar solo identificador derivado de configuración backend.
- Fixtures ausentes: reportar bloqueo, sin fabricar datos.
- Regresión RADICACION: ejecutar su escenario real independientemente.
- Fuga de datos: contrato público genérico y denialReason interno.

## Rollback

Revertir commits por repositorio en orden inverso. No hay migración ni escritura de datos que revertir.
