## Why

SCRUM-245 publica solicitudes de correo después de persistir el outbox. El remitente global anterior no representaba la configuración de cada empresa. Se integra ra_email_configuracion_empresa con campos en español y empresa autenticada.

## What Changes

- Resolver remitentes activos por empresa y selector opcional; persistir correo y nombre antes de encolar.
- Exigir empresa autenticada en el contrato de despacho y aislar idempotencia por empresa.
- Mantener EmailQueueMessageV1 y usar el outbox como fuente del remitente persistido.
- Actualizar modelo, repositorio, DTO, controlador, pruebas y contratos afectados de SCRUM-242/244.
- Conservar el DDL y el INSERT de empresa 2 en tests/EmailRepository.Tests/Database/schema.sql.

## Capabilities

### Modified Capabilities
- jira-scrum-245: Remitente institucional persistido antes de publicar en cola.

## Impact

- Jira: SCRUM-245. Se usa el contexto del issue ya versionado; no se modificó Jira.
- Repos: MiApp.Models, MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api, DocuArchiCore.
- Reglas: openspec/context/OPSXJ_BACKEND_RULES.md y Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- No se ejecutan migraciones sobre bases existentes ni se publica o despliega.
