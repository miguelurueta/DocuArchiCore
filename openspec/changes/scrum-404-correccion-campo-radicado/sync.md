# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-404`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-404`
- Summary: `CORRECCION-CAMPO-RADICADO`
- Coordinator change: `openspec/changes/scrum-404-correccion-campo-radicado/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | entrega aliases autenticados y requestId al resolver explícito del POST | done | pending | pending | committed |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | pending | n/a | pending | todo |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | hace explícita la fuente y mantiene campos legacy opcionales | done | pending | pending | committed |
| MiApp.Services | yes | implementation_required | aplica política ENLASE y cierre fail-closed en contexto/listado | done | pending | pending | committed |
| MiApp.Repository | yes | implementation_required | separa índice funcional de validación metadata ENLASE | done | pending | pending | committed |
| MiApp.Models | yes | implementation_required | define política canónica DocumentRelationField=ENLASE | done | pending | pending | committed |

## Operating Rule

Run `opsxj:new SCRUM-404` only in rows with `Impacta? = yes`.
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
| MiApp.Models | policy contract | branch | origin | 59bb3e3d5b903c076d08fa08b49443569acdb196 | pending | committed | Required by Repository and Services |
| MiApp.DTOs | public request compatibility | branch | origin | e45d6a9ec90d079f8ef666e087d3d9800f687b3 | pending | committed | Required by Services; explicit source and legacy optional fields |
| MiApp.Repository | persistence implementation | branch | origin | 618f2bfb9b3b874ad746cf05d3a459f0994a4805 | pending | committed | Depends on MiApp.Models |
| MiApp.Services | application implementation | branch | origin | 1d906688fdd05bc3fb2adb3c95af5f77b188c10b | pending | committed | Depends on MiApp.Models, MiApp.DTOs and MiApp.Repository |
| DocuArchi.Api | HTTP boundary | branch | origin | 777de40cccb8a0d6afcaabf20fbaa135db471cd9 | pending | committed | Depends on MiApp.DTOs and MiApp.Services |
