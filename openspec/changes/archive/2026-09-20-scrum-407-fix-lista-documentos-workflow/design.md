## Context

- Jira: SCRUM-407 — FIX-LISTA-DOCUMENTOS-WORKFLOW.
- Endpoint existente: `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query`.
- Incidente: una tarea Workflow activa y propia puede responder 403 porque `wf_gestion_tarea_usuario` se usa incorrectamente como autoridad de asignación.
- Este cambio corrige la implementación y documentación existente de SCRUM-405; no crea una API paralela.

## Context Reference

- Topología y estado de repositorios: `openspec/context/multi-repo-context.md`.
- Reglas backend: `openspec/context/OPSXJ_BACKEND_RULES.md`.

## Goals

- Autorizar `WORKFLOW` desde identidad y estado canónicos del Workflow.
- Corregir el contrato público de `RADICACION` sin debilitar su política efectiva de eliminación.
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

Ambos modos exigen asignación directa para acceder a documentos. `GESTION_RESPUESTA` exige `DAT.estado_modulo_radicado = 1`. `WORKFLOW_INBOX` exige `DAT.estado_modulo_radicado = 0` para actividades ordinarias y omite ese filtro para actividades `ENLASE`, como el legacy. Una tarea grupal puede aparecer en la bandeja, pero debe asignarse antes del acceso documental.

### D-06 — FechaSeleccion requiere evidencia

Antes de fijar la regla final se contrastan código, legacy y datos reales. No se presume que `FechaSeleccion IS NULL` aplique a ambos modos.

### D-07 — Errores públicos estables y sanitizados

Se conserva `AppResponses<T>` y los códigos existentes para 400, 403, 404, 409, 422 y 500. Propietario, grupo, actividad, SQL y detalles técnicos no se revelan al cliente.

### D-08 — Observabilidad sin datos sensibles

Se registran requestId/correlationId, identidad técnica, ruta, tarea, modo, regla, decisión, denialReason, duración y metaStatus. Nunca JWT, secretos, SQL ni contenido documental.

### D-09 — E2E live real, read-only e independiente

La prueba usa login/JWT reales, API ASP.NET Core real, claims reales y ambas bases MySQL reales. Descubre fixtures desde la fuente canónica. Cada escenario se ejecuta independientemente; la ausencia de fixture produce `blocked/not-run`, nunca PASS.

Excepción aceptada el 2026-09-20: `gestion-historial-no-concede-403` se omite del criterio de cierre por ausencia de contexto y fixture real. Su evidencia continúa como `blocked/not-run`; la excepción no demuestra el escenario ni cambia la política implementada que impide que el historial conceda autoridad.

### D-10 — Evidencia E2E reproducible

JSON y HTML acumulan fixture sanitizado, modo, precondición, HTTP esperado/obtenido, código, requestId, duración y estado. La regresión principal demuestra tarea propia, ausencia de historial y HTTP 200.

### D-11 — Documentación sobre SCRUM-405

Se actualiza `Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-405-lista-documentos-radicado-operacional/` con “Corrección SCRUM-407 — Autorización canónica del contexto Workflow”. No se crea una carpeta técnica paralela.

### D-12 — Fuente pública y política efectiva son conceptos distintos

Para `ResolutionSource=RADICACION`, el request y la respuesta usan
`SourceModule=RADICACION`. El backend conserva dos valores: fuente pública solicitada
`RADICACION` y política efectiva `PRODUCCION`. El repositorio documental y la Dynamic
UI reciben la fuente pública; `StorageDeleteRestrictionPipeline` y el endpoint de
eliminación reciben la política efectiva normalizada. La traducción se centraliza en
`DeleteSourceModuleCatalog` para que propiedad, inventario, estado y override no
interpreten accidentalmente `RADICACION` como una política nueva o permisiva.

### D-13 — Compatibilidad aditiva durante la secuencia multi-repo

`MiApp.Repository` conserva temporalmente `ResolveWorkflowAsync(...)`, marcado
`Obsolete`, para que el build aislado contra `MiApp.Services/main` siga compilando
mientras se publica la nueva separación `ResolveWorkflowTaskAsync(...)` +
`ResolveWorkflowCabinetAsync(...)`. La lógica funcional nueva no consume el puente.
Después del merge de `MiApp.Services`, el puente fue retirado mediante
`MiApp.Repository` PR #186 (merge `8b86446f15f7f87a2f8bba238169055c55107c5c`).
El run `35545856628` reconstruyó y compiló el workspace completo sin el símbolo
legado. La secuencia conservó compatibilidad durante la publicación y dejó el
contrato final sin deuda temporal.

## Technical Flow

`Controller.Query -> OperationalService.QueryAsync -> ContextoDocumentalService.ResolveAsync -> WorkflowInboxContextResolverService -> repositorio canónico -> política -> gabinete/ENLASE -> repositorio documental -> restricciones por fila -> Dynamic UI`.

`RADICACION` conserva su resolvedor actual y adopta únicamente D-12. Las decisiones
de identidad y asignación D-02 a D-06 continúan siendo exclusivas de `WORKFLOW`.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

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

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | contract tests |
| 2 | MiApp.Repository | implementation | repo_build | none | repository tests y compilación de Services/main mediante puente aditivo temporal |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | service tests |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services | controller and DI tests |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | build, suites, docs and E2E evidence |

## Risks and Mitigations

- Datos legacy ambiguos: detectar cardinalidad y responder 409.
- Tabla dinámica: aceptar solo identificador derivado de configuración backend.
- Fixtures ausentes: reportar bloqueo, sin fabricar datos.
- Regresión RADICACION: ejecutar su escenario real independientemente.
- Omisión accidental de controles al introducir RADICACION: traducir a PRODUCCION
  antes del pipeline y probar inventario, propiedad, override y eliminación real/focal.
- Fuga de datos: contrato público genérico y denialReason interno.

## Rollback

Revertir commits por repositorio en orden inverso. No hay migración ni escritura de datos que revertir.
