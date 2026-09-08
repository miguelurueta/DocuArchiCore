## Why

Se requiere acelerar la creacion de cambios OpenSpec basados en Jira para reducir trabajo manual y mantener consistencia.

## What Changes

- Crear artefactos base del cambio a partir del issue SCRUM-377.
- Usar summary y description de Jira como contexto inicial de propuesta.
- Dejar el cambio listo para refinamiento en design.md, tasks.md y specs/.
- Extender el alcance técnico desde la implementación base MySQL a una arquitectura
  multi-motor explícita. La lista de motores habilitados se decidirá en una matriz de
  soporte; ningún motor queda implícitamente soportado.

## Capabilities

### New Capabilities
- jira-scrum-377: Inicio de cambio OpenSpec originado en Jira issue SCRUM-377.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-377
- OpenSpec change path: openspec/changes/scrum-377-motor-transaccion-atomica/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Repositorios impactados por el subcambio: MiApp.Models, MiApp.Repository,
  MiApp.Services, DocuArchi.Api, pruebas y documentación coordinadora.
