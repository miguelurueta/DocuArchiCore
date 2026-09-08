# Contratos API

`no_aplica` para API HTTP: SCRUM-369 no crea ni modifica controllers, rutas, Swagger, DTOs públicos ni `AppResponses`.

## Contrato CLI/JSON

La salida persistida es `openspec/changes/<change>/orchestration-state.json`.

Campos mínimos:

- `schemaVersion: "1.0"`.
- `issueKey`, `changeName`, `phase`, `updatedAtUtc`.
- `repos[]`: nombre, impacto, dependencias, rama, PR, validación y merge.
- `archive`: estado, URL del PR y SHA.

Errores funcionales: `OPSXJ_STATE_INVALID`, `OPSXJ_STATE_SCHEMA_UNSUPPORTED`, `OPSXJ_TOPOLOGY_PLAN_CONFLICT`, `OPSXJ_PR_PLAN_DEPENDENCY_INVALID` y `OPSXJ_PR_PLAN_REPO_INVALID`.

Autenticacion y Claims: `no_aplica` a HTTP; las credenciales Jira/GitHub se resuelven fuera del JSON y no se persisten.

Request y Response: `no_aplica` a endpoint; la entrada es `design.md` y la salida es el documento JSON validado.

Codigos HTTP: `no_aplica`. Codigos Funcionales: los códigos `OPSXJ_*` anteriores son el contrato de error del CLI.

Compatibilidad: `sync.md` conserva sus columnas. Sanitizacion: se prohíbe persistir secretos, SQL, rutas sensibles o payloads Jira.
