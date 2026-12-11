## Why

La base SCRUM-504 ya entrega consultas, autoridad vigente y soporte durable. Faltan seis comandos administrativos para gestionar perfiles y sus membresías con revisión de impacto, concurrencia, idempotencia y auditoría.

## What Changes

- Implementar R08/R09/R12/R13/R14/R15 reutilizando el soporte de SCRUM-504.
- Ampliar R06 con PerfilCodigo y R02 con revisión opcional del impacto.
- Acreditar contratos HTTP Production, MySQL aislado, documentación y reconstrucción final multi-repo.
- Preservar React, login, menú y esquema existente; R10/R11 pertenecen a SCRUM-506.

## Capabilities

### New Capabilities
- jira-scrum-505: Inicio de cambio OpenSpec originado en Jira issue SCRUM-505.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-505
- OpenSpec change path: openspec/changes/scrum-505-rbac-02-gestionar-perfiles-y-asignacione/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Legibilidad de metodos: Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08).
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Decision de alcance vigente: conservar desactivacion

El usuario retiro expresamente la eliminacion fisica. Se conserva el alcance de seis comandos y dieciseis APIs implementadas, con desactivacion de perfiles y preservacion de relaciones/auditoria. La propuesta de borrado, sus diez tareas, la capacidad adicional y la migracion asociada quedan retiradas; no se aplicaron al backend ni a docuarchi. No modificar claves foraneas ni crear un registro historico adicional para esa propuesta.
