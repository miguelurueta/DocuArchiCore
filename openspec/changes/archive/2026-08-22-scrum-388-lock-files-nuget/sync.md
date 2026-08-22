# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-388`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-388`
- Summary: `LOCK-FILES-NUGET`
- Coordinator change: `openspec/changes/scrum-388-lock-files-nuget/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | proyecto con `PackageReference`; requiere política y lock file | done | https://github.com/miguelurueta/DocuArchi.Api/pull/206 | pending | merged (`6fa01c21`) |
| DocuArchiCore | yes | implementation_required | coordinador, solución, configuración NuGet, dos locks, perfil, CI, pruebas y documentación | done | https://github.com/miguelurueta/DocuArchiCore/pull/544 | pending | merged (`f6fd9f3f`); publicación OPSXJ bloqueada por token GitHub 401 y verificada directamente con GitHub CLI |
| DocuArchiCore.Abstractions | no | no_code_change | sin `PackageReference`; no se crean lock files vacíos | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | sin `PackageReference`; no se crean lock files vacíos | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | proyecto con `PackageReference`; requiere política y lock file | done | https://github.com/miguelurueta/MiApp.Services/pull/265 | pending | merged (`f7deb97a`) |
| MiApp.Repository | yes | implementation_required | proyecto con `PackageReference`; requiere política y lock file | done | https://github.com/miguelurueta/MiApp.Repository/pull/160 | pending | merged (`7afcffb3`) |
| MiApp.Models | no | no_code_change | sin `PackageReference`; no se crean lock files vacíos | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-388` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos with `no_code_change` stay in `sync.md` without empty PRs.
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
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |
