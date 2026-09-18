# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-401`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-401`
- Summary: `CREAR-EXPEDIENTE`
- Coordinator change: `openspec/changes/scrum-401-crear-expediente/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | endpoint POST y composición DI | done | https://github.com/miguelurueta/DocuArchi.Api/pull/224 | success (run 35369312831) | merged |
| DocuArchiCore | yes | implementation_required | OpenSpec, documentación, pruebas y E2E | done | planned | pending | implemented |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.DTOs/pull/168 | success (run 35365281837) | merged |
| MiApp.Services | yes | implementation_required | caso de uso, errores e inicializador XML | done | https://github.com/miguelurueta/MiApp.Services/pull/285 | success (run 35368783158) | merged |
| MiApp.Repository | yes | implementation_required | validaciones y escritura transaccional | done | https://github.com/miguelurueta/MiApp.Repository/pull/181 | success (run 35368302256) | merged |
| MiApp.Models | no | no_code_change | no se requiere modelo persistente nuevo | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-401` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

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
| MiApp.DTOs | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.DTOs/pull/168 | success (run 35365281837) | merged |
| MiApp.Repository | persistencia | implementation_required | origin/main + branch SCRUM-401 | a35d0f550126784189593d151f3a341d2eb21e51 | https://github.com/miguelurueta/MiApp.Repository/pull/181 | merged | depende de MiApp.DTOs |
| MiApp.Services | aplicación | implementation_required | origin/main + branch SCRUM-401 | 0837ec06acd2fb8d8d85e375c168fb51eb84d439 | https://github.com/miguelurueta/MiApp.Services/pull/285 | merged | depende de MiApp.DTOs y MiApp.Repository |
| DocuArchi.Api | host HTTP | implementation_required | origin/main + branch SCRUM-401 | 5d1f532c3e73f06aa51c2d14af66dfb1e2b05b79 | https://github.com/miguelurueta/DocuArchi.Api/pull/224 | merged | depende de DTOs, Repository y Services |
| DocuArchiCore | integración | implementation_required | origin/main + branch SCRUM-401 | pending final SHA | planned | implemented | valida el conjunto multi-repositorio |
