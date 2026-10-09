# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-414`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-414`
- Summary: `ACTUALIZACION-PERMISOS-EXPEDEDIENTE-RADICACION`
- Coordinator change: `openspec/changes/scrum-414-actualizacion-permisos-expedediente-radi/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | implementación publicada y validada | done | https://github.com/miguelurueta/DocuArchi.Api/pull/238 | pending | merged |
| DocuArchiCore | yes | implementation_required | pruebas, E2E, CI, documentación y OpenSpec | done | https://github.com/miguelurueta/DocuArchiCore/pull/669 | pending | merged |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementación publicada y validada | done | https://github.com/miguelurueta/MiApp.DTOs/pull/184 | pending | merged |
| MiApp.Services | yes | implementation_required | implementación publicada y validada | done | https://github.com/miguelurueta/MiApp.Services/pull/304 | pending | merged |
| MiApp.Repository | no | no_code_change | política existente reutilizada; sin repository nuevo | n/a | n/a | n/a | reviewed |
| MiApp.Models | no | no_code_change | sin tablas ni modelos nuevos | n/a | n/a | n/a | reviewed |

## Operating Rule

Run `opsxj:new SCRUM-414` only in rows with `Impacta? = yes`.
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
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |
