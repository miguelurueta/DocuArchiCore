## Why

La política moderna anuncia CloseRadication para el módulo 3, pero falta el comando que confirme el cierre. SCRUM-422 implementa el paso de estado 0 a 2 con autorización, idempotencia y auditoría atómicas, sin ejecutar terminación Workflow.

## What Changes

- Agregar POST `/api/radicacion/estados/{idEstadoRadicado}/cierre` en las capas satélite de Radicacion/Terminar.
- Publicar la CommandUri canónica en la política GET sin alterar sus códigos, mensajes o ramas Workflow.
- Validar topología transaccional, reautorizar y bloquear las filas relevantes, persistir cierre/auditoría/idempotencia en una transacción y resolver replay autorizado antes de exigir estado 0.
- Ejecutar pruebas aisladas y HTTP real autorizado; aplicar ERR-01..08 y documentar evidencia sin secretos.
- Conservar fuera de alcance React, terminación Workflow y cualquier modificación de datos productivos.

## Capabilities

### New Capabilities
- jira-scrum-422: Cierre transaccional e idempotente de radicaciones del módulo 3.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-422
- OpenSpec change path: openspec/changes/scrum-422-implementacion-cerrar-radicado/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Multi-repo context: openspec/context/multi-repo-context.md
- Aprobación funcional: g07-approval.md. La aprobación no sustituye la validación del esquema real ni autoriza pruebas destructivas productivas.
