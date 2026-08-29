# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-391`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-391`
- Summary: `CORRECION-CONSULTA-PREVIA`
- Coordinator change: `openspec/changes/scrum-391-correcion-consulta-previa/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| DocuArchiCore | yes | implementation_required | integración, pruebas y trazabilidad central | pending | n/a | pending | todo |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.DTOs/pull/150 | pending | in_review |
| MiApp.Services | yes | implementation_required | lista blanca y validación de referencias | pending | n/a | pending | todo |
| MiApp.Repository | yes | implementation_required | lecturas técnicas parametrizadas | pending | n/a | pending | todo |
| MiApp.Models | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Models/pull/116 | pending | in_review |

## Operating Rule

Run `opsxj:new SCRUM-391` only in rows with `Impacta? = yes`.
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
| MiApp.Models | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Models/pull/116 | pending | in_review |
| MiApp.DTOs | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.DTOs/pull/150 | pending | in_review |
| MiApp.Repository | persistencia | MiApp.Models | pendiente | `10eeb8a` | pendiente | pendiente | requiere el modelo interno |
| MiApp.Services | caso de uso | MiApp.Models, MiApp.DTOs, MiApp.Repository | pendiente | `8573597` | pendiente | pendiente | requiere contratos, modelos y repositorio |
| DocuArchiCore | integración final | satélites 1 a 4 | pendiente | `1a3ac9e3` | pendiente | pendiente | documentación, E2E y reconstrucción completa |