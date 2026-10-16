# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-424`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-424`
- Summary: `EXPEDIENTE-CORRECION-DEFAULT-DEPENDENCIA-CREACION`
- Coordinator change: `openspec/changes/scrum-424-expediente-correcion-default-dependencia/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | Controllers, DI, OpenAPI y mapeo HTTP de las ocho APIs, incluido autocomplete textual | done | https://github.com/miguelurueta/DocuArchi.Api/pull/245 | pending | merged (`31faa03`) |
| DocuArchiCore | yes | implementation_required | Coordinación OpenSpec, documentación técnica, pruebas contractuales/E2E y evidencia final | done | https://github.com/miguelurueta/DocuArchiCore/pull/698 | pending | in_progress |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | Contratos de defaults, responsable textual sin ID y autocomplete cerrado | done | https://github.com/miguelurueta/MiApp.DTOs/pull/195 | pending | merged (`75ab43c`) |
| MiApp.Services | yes | implementation_required | Contexto inicial, autorización, compatibilidad jerárquica, autocomplete seguro, errores y orquestación | done | https://github.com/miguelurueta/MiApp.Services/pull/314 | pending | merged (`57454fc`) |
| MiApp.Repository | yes | implementation_required | Consultas Dapper/MySQL para jerarquía, validación final y sugerencias textuales por alcance | done | https://github.com/miguelurueta/MiApp.Repository/pull/203 | pending | merged (`1a88f99`) |
| MiApp.Models | no | no_code_change | La exploración no exige cambios de esquema ni modelos físicos | n/a | n/a | n/a | n_a |

## Operating Rule

- Solo repos `implementation_required` autorizan ramas, commits y PRs funcionales.
- Secuencia obligatoria: `MiApp.DTOs` → `MiApp.Repository` → `MiApp.Services` → `DocuArchi.Api` → `DocuArchiCore`.
- `DocuArchiCore` conserva OpenSpec, documentación, tooling/E2E y evidencia coordinada; no aloja código funcional satélite.
- `MiApp.Models`, `DocuArchiCore.Abstractions`, `DocuArchiCore.Web` y el frontend quedan sin cambios.
- No usar clones auxiliares ni alterar repositorios dirty; implementar en workspaces limpios dedicados desde las rutas canónicas.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |
