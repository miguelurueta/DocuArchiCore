## Why

`opsxj:orchestrate:new` puede crear artefactos genéricos, commits, ramas, PRs y transiciones Jira aunque el ticket no contenga un plan de ejecución coherente. La ejecución previa de SCRUM-376 evidenció que la clasificación léxica de repositorios y una estrategia PR pendiente permiten efectos externos antes de validar el alcance real.

## What Changes

- **BREAKING**: bloquear `opsxj:orchestrate:new` antes de cualquier escritura local o remota cuando el ticket no declare un plan de ejecución completo y consistente.
- Construir una sola representación validada del ticket para selección de repositorios, composición PR, dependencias, artefactos OpenSpec y estado de orquestación.
- Reutilizar las validaciones existentes de composición, dependencias, estado y workspace guard en la fase previa a efectos externos.
- Generar artefactos específicos a partir del plan validado, en lugar de material genérico que sólo incrusta la descripción Jira.
- Registrar checkpoints recuperables para que un reintento no duplique commit, push, PR, comentario o transición Jira.
- Alinear pruebas, CI y documentación de `opsxj` con el comportamiento efectivo.

## Capabilities

### New Capabilities

<!-- None. -->

### Modified Capabilities

- `opsxj-orchestrated-flow`: el inicio orquestado debe validar el plan completo antes de crear efectos y debe conservar recuperación idempotente entre Git, GitHub y Jira.

## Impact

- Repositorio afectado directamente: `DocuArchiCore` (`Tools/jira-open`, OpenSpec, pruebas y workflow CI).
- Repositorios satélite: sin cambios de código; sólo son consumidores de la matriz de impacto validada.
- Sistemas externos: Jira, Git remoto y GitHub PR API.
- Referencias obligatorias: `openspec/context/multi-repo-context.md` y `openspec/context/OPSXJ_BACKEND_RULES.md`.
- No code changes in executor repositories.
