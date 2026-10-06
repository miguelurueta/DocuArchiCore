## Why

SCRUM-375 definio documentalmente el preview de transiciones Workflow, pero no creo una API ejecutable. El frontend necesita consultar, sin efectos de escritura, las transiciones autorizadas de una tarea activa a partir del usuario autenticado y de la configuracion persistida.

## What Changes

- Exponer `GET /api/workflow/tareas/{idTarea}/transiciones` en el host `DocuArchiCore`.
- Resolver usuario Workflow, grupo, alias, tarea activa, ruta, actividad y conectores exclusivamente desde claims normalizados y datos del servidor.
- Incorporar DTOs publicos, modelos internos, repositorios Dapper de solo lectura, caso de uso, autorizacion, errores seguros, DI modular, Swagger y observabilidad.
- Reutilizar la configuracion Ruta/Flujo comprobada en el legado sin portar WebForms, Session, SQL concatenado ni ejecucion de transiciones.
- Cubrir contrato, autorizacion, filtros, errores, cancelacion y ausencia de escrituras mediante pruebas automatizadas y evidencia E2E aplicable.

## Capabilities

### New Capabilities
- jira-scrum-390: Preview autenticado y estrictamente de solo lectura de transiciones Workflow.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-390
- OpenSpec change path: openspec/changes/scrum-390-implementacion-preview/
- Documentacion tecnica: Docs/Workflow/Terminar/Core/SCRUM-390-preview-transiciones-workflow/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
