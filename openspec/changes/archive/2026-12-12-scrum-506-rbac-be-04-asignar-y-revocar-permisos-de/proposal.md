## Why

Faltan las operaciones R10/R11 para asignar/reactivar y revocar una relacion permiso-perfil sin conceder autoridad reservada, perder autoria ni duplicar comandos ante reintentos. SCRUM-504/505 ya entregan contexto, autorizacion viva, unidad transaccional, registro durable y catalogo de errores.

## What Changes

- Agregar dos POST bajo /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/permisos/{permisoCodigo}: asignar y revocar.
- Usar capacidades especificas ADM_RBAC_ASIGNAR/REVOCAR, comprobacion viva y guardas de delegacion dentro de la unidad compartida.
- Mantener estado esperado, idempotencia por UUID, auditoria de cambios/no-op, autoria de asignacion y diagnostico Production sanitizado.
- Agregar contratos cerrados, repositorio/caso de uso especificos, DI modular, pruebas y documentacion propia de SCRUM-506.

## Capabilities

### New Capabilities
- jira-scrum-506: Gestion auditada e idempotente de permisos de perfiles administrativos (R10/R11).

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-506
- OpenSpec change path: openspec/changes/scrum-506-rbac-be-04-asignar-y-revocar-permisos-de/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Legibilidad de metodos: Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08).
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Contexto multi-repo regenerado: openspec/context/multi-repo-context.md. API/DTOs/Models/Repository/Services implementan; Core coordina. Se preservan los archivos locales ajenos identificados en evidencias/contexto-repos-inicial.json.
- Documentacion propia: Docs/Architecture/Administracion/Core/SCRUM-506-api-permisos-perfil; antecedentes SCRUM-504 y SCRUM-505 permanecen separados.
