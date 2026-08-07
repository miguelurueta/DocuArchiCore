# SCRUM-365 - Corrección de ruta Workflow en estado activo

## Objetivo

Extender `GET /api/radicacion/pendientes/estado-activo` para informar, sin ambigüedad,
la ruta efectiva de la tarea Workflow activa y la ruta configurada del tipo documental.

## Alcance

- Solo lectura; no crea tareas ni modifica estados.
- `idRutaWorkflow` se obtiene de `INICIO_TAREAS_WORKFLOW` mediante la tarea activa.
- `idRutaWorkflowConfigurada` conserva la configuración de `tipo_doc_entrante.id_ruta`.
- La documentación antecedente actualizada es [SCRUM-319](../SCRUM-319-api-estado-radicado-activo-contexto/01-Resumen.md).

## Endpoint

`GET /api/radicacion/pendientes/estado-activo`.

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

Los dos campos son anulables y se agregan dentro de `contextoDocumental`; no se retira
ningún campo existente ni se cambia la ruta HTTP.
