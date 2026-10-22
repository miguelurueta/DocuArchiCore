# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-429`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-429`
- Summary: `EXPEDIENTE-ACTUALIZAR-DETALLE`
- Coordinator change: `openspec/changes/scrum-429-expediente-actualizar-detalle/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | contrato OpenAPI del GET, sin cambiar resolucion HTTP | done | https://github.com/miguelurueta/DocuArchi.Api/pull/248 | pending | ci_pending |
| DocuArchiCore | yes | implementation_required | coordinacion, pruebas reales y documentacion propia SCRUM-429 | done | https://github.com/miguelurueta/DocuArchiCore/pull/723 | pending | waiting_dependencies |
| DocuArchiCore.Abstractions | no | no_code_change | sin modelo de tabla, abstraccion o frontend nuevo en este FIX | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | sin modelo de tabla, abstraccion o frontend nuevo en este FIX | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | DTO existente de 31 propiedades; contrato verificado sin diff ni PR vacio | n/a | n/a | n/a | tracked |
| MiApp.Services | yes | implementation_required | fachada de codec compatible y diagnostico seguro del GET | done | https://github.com/miguelurueta/MiApp.Services/pull/321 | pending | merged |
| MiApp.Repository | yes | implementation_required | proyeccion completa, causa y utilidades puras compartidas de lectura | done | https://github.com/miguelurueta/MiApp.Repository/pull/210 | pending | merged |
| MiApp.Models | no | no_code_change | sin modelo de tabla, abstraccion o frontend nuevo en este FIX | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-429` only in rows with `Impacta? = yes`.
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
| DocuArchi.Api | development_dependency | merged_base | https://github.com/miguelurueta/DocuArchi.Api.git | 8cfe902254a8242d11966d5be8b9ee995d4274ea | n/a | merged | MERGED_BASELINE |
| MiApp.Repository | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.Repository.git | b769be99ece7464ad0b4808617105a463889b847 | n/a | merged | MERGED_BASELINE |
| MiApp.Services | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.Services.git | 015df7be048e598e0bf64f0509079a31d17e7a00 | n/a | merged | MERGED_BASELINE |
