## Why

El Email Dispatch Engine requiere un repositorio oficial y un servicio que registre durablemente un correo y su clave de idempotencia. La ampliacion de SCRUM-241 debe impedir registros parciales y devolver el envio original ante reintentos concurrentes.

## What Changes

- Implementar RepositorioCorreo mediante DapperCrudEngine y QueryOptions sobre los modelos base de SCRUMCORE-EMAIL-240.
- Incluir ServicioCorreo.RegistrarEnvioAsync y registro atomico de outbox/idempotencia con rollback, recuperacion del envio original y verificacion InnoDB/UNIQUE.
- Registrar servicio y repositorio mediante DI modular y validar contratos, concurrencia y fallos con la suite focal.
- Mantener fuera de alcance endpoints HTTP, workers, proveedores de envio y migraciones de bases desplegadas. El DDL de tests se ejecuta exclusivamente en una base desechable.

## Capabilities

### New Capabilities
- jira-scrum-241: Persistencia Email Dispatch y servicio de registro atomico e idempotente.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-241
- OpenSpec change path: openspec/changes/scrum-241-dapper-repositorio-email-service/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Repos afectados: MiApp.Models, MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api y DocuArchiCore. Dependencias y alcance final en design.md y sync.md.
