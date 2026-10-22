# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-426`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-426`
- Summary: `EXPEDIENTE-CORREGIR-CONTROL-ERROR`
- Coordinator change: `openspec/changes/scrum-426-expediente-corregir-control-error/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | alcance de implementacion revisado SCRUM-426 | done | https://github.com/miguelurueta/DocuArchi.Api/pull/247 | pending | ci_pending |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | pending | https://github.com/miguelurueta/DocuArchiCore/pull/718 | pending | waiting_dependencies |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Services | yes | implementation_required | alcance de implementacion revisado SCRUM-426 | done | https://github.com/miguelurueta/MiApp.Services/pull/320 | pending | merged |
| MiApp.Repository | yes | implementation_required | alcance de implementacion revisado SCRUM-426 | done | https://github.com/miguelurueta/MiApp.Repository/pull/209 | pending | merged |
| MiApp.Models | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |

## Operating Rule

Run `opsxj:new SCRUM-426` only in rows with `Impacta? = yes`.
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
| DocuArchi.Api | development_dependency | merged_base | https://github.com/miguelurueta/DocuArchi.Api.git | 5562b04e55d19645d8d3e8415682023a2201c6ca | n/a | merged | MERGED_BASELINE |
| MiApp.Repository | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.Repository.git | 04286b33f26f200c4bc24457483e17a1a141e834 | n/a | merged | MERGED_BASELINE |
| MiApp.Services | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.Services.git | 25097a8fdcb182d774304420d61d977d3178c1e5 | n/a | merged | MERGED_BASELINE |
