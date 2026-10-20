# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-427`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-427`
- Summary: `CORRECCION-SUBSERIE-EXPEDIENTE`
- Coordinator change: `openspec/changes/scrum-427-correccion-subserie-expediente/`

## Impact Matrix

Matriz reconciliada con la ampliación backend D-09. React es referencia de diagnóstico y tiene un prompt de traspaso; su implementación y sus pruebas de navegador están expresamente fuera de esta entrega.

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| DocuArchiCore | yes | implementation_required | Pruebas, E2E real y coordinación SCRUM-427 | done | https://github.com/miguelurueta/DocuArchiCore/pull/710 | pending | waiting_dependencies |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | Contrato de campos y presencia JSON; validaciones D-09 | done | https://github.com/miguelurueta/MiApp.DTOs/pull/198 | pending | merged |
| MiApp.Services | yes | implementation_required | Validaciones y conservación de campos omitidos | done | https://github.com/miguelurueta/MiApp.Services/pull/318 | pending | in_review |
| MiApp.Repository | yes | implementation_required | Lookup subserie y persistencia/lectura de campos | done | https://github.com/miguelurueta/MiApp.Repository/pull/207 | pending | merged |
| MiApp.Models | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |

## Operating Rule

Run `opsxj:new SCRUM-427` only in rows with `Impacta? = yes`.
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
