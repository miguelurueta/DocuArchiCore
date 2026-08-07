# SCRUM-365 - Corrección de ruta Workflow en estado activo

## Objetivo

Extender `GET /api/radicacion/pendientes/estado-activo` para informar, sin ambigüedad,
la ruta efectiva de la tarea Workflow activa y la ruta configurada del tipo documental.

## Alcance

- Solo lectura; no crea tareas ni modifica estados.
- `data.IdRutaWorkflow` se obtiene de `INICIO_TAREAS_WORKFLOW` mediante la tarea activa y se expone junto a `IdTareaWorkflow`.
- `IdRutaWorkflowConfigurada` conserva la configuración de `tipo_doc_entrante.id_ruta`.
- `ContextoDocumental.IdRutaWorkflow` se conserva temporalmente como alias legado del valor raíz; los nuevos consumidores no deben usarlo.
- La documentación antecedente actualizada es [SCRUM-319](../SCRUM-319-api-estado-radicado-activo-contexto/01-Resumen.md).

## Endpoint

`GET /api/radicacion/pendientes/estado-activo`.

## Estado de entrega

**Corte: 2026-08-07.** La implementación, documentación y validaciones están completas
en los workspaces locales, pero la entrega **no está publicada**: no se ha creado commit,
PR, push ni merge para esta corrección.

| Repositorio | Rama / estado local | Estado remoto |
|---|---|---|
| `DocuArchiCore` | `main` con pruebas, OpenSpec y documentación sin commit | Sin publicación de esta corrección. |
| `MiApp.DTOs` | `correccion-contrato-estado-activo-ruta-raiz` con el DTO modificado | Sin publicación de esta corrección. |
| `MiApp.Services` | `correccion-contrato-estado-activo-ruta-raiz` con el mapeo modificado | Sin publicación de esta corrección. |

No debe interpretarse la evidencia local como despliegue. La publicación requiere commits
coordinados, PRs, validaciones CI y merge de los tres repositorios antes del orden de
despliegue documentado.

## Repos impactados

| Repo | Responsabilidad |
|---|---|
| DocuArchi.Api | Claim `defaulaliaswf`, controller existente y DI modular. |
| MiApp.DTOs | Campos opcionales del contrato público. |
| MiApp.Models | Proyección interna de ruta configurada. |
| MiApp.Repository | Consulta parametrizada de estado y búsqueda neutral de ruta Workflow. |
| MiApp.Services | Orquestación, separación semántica, sanitización y trazabilidad. |
| DocuArchiCore | Tests, OpenSpec y esta documentación. |

## Compatibilidad

`data.IdRutaWorkflow` es anulable y aditivo. Para no romper consumidores ya publicados,
el alias legado `ContextoDocumental.IdRutaWorkflow` no se retira en esta entrega y debe
tener el mismo valor; su retiro exige versión de contrato o aprobación explícita de
breaking change. `IdRutaWorkflowConfigurada` continúa dentro de `ContextoDocumental`
como metadato documental y no reemplaza la ruta efectiva.
