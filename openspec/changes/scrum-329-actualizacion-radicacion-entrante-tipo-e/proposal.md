## Why

Se requiere acelerar la creacion de cambios OpenSpec basados en Jira para reducir trabajo manual y mantener consistencia.

## What Changes

- Crear artefactos base del cambio a partir del issue SCRUM-329.
- Usar summary y description de Jira como contexto inicial de propuesta.
- Dejar el cambio listo para refinamiento en design.md, tasks.md y specs/.
- Ampliar la correccion para paridad legacy del flujo de radicacion con workflow: estado activo del modulo,
  creacion de tarea workflow real y relacion `id_tarea_workflow` cuando el backend resuelve tipo envio 2.
- Corregir el mapeo de la columna dinamica workflow usada para relacionar `DAT_ADIC_TAR{ruta}` con
  `INICIO_TAREAS_WORKFLOW`.

## Capabilities

### New Capabilities
- jira-scrum-329: Inicio de cambio OpenSpec originado en Jira issue SCRUM-329.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-329
- OpenSpec change path: openspec/changes/scrum-329-actualizacion-radicacion-entrante-tipo-e/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Repos impactados adicionales por ampliacion: MiApp.Services y MiApp.Repository.
- Tablas verificadas por paridad legacy: `ra_rad_estados_modulo_radicacion`,
  `INICIO_TAREAS_WORKFLOW`, `DAT_ADIC_TAR{NombreRuta}` y `ESTADOS_TAREA_WORKFLOW`.
