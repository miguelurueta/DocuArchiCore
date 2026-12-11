# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-505`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-505`
- Summary: `RBAC-02 — Gestionar perfiles y asignaciones de usuarios (6 APIs)`
- Coordinator change: `openspec/changes/scrum-505-rbac-02-gestionar-perfiles-y-asignacione/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | Seis comandos y dos GET ampliados probados por HTTP Production | done | https://github.com/miguelurueta/DocuArchi.Api/pull/273 | pending | ready_to_merge |
| DocuArchiCore | yes | implementation_required | Cinco PR backend mergeadas, manifiesto de SHA, reconstrucción integrada, pruebas y API/Swagger correctos; ERR/LEG/DOC vigentes y entrega local final verificada | done | https://github.com/miguelurueta/DocuArchiCore/pull/807 | pending | waiting_dependencies |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | Contratos aditivos cerrados y compilación correctos | done | https://github.com/miguelurueta/MiApp.DTOs/pull/212 | pending | merged |
| MiApp.Services | yes | implementation_required | Impacto efectivo, validación, mapping y errores correctos | done | https://github.com/miguelurueta/MiApp.Services/pull/347 | pending | merged |
| MiApp.Repository | yes | implementation_required | Transacciones, guardas, expectativas y fixture MySQL correctos | done | https://github.com/miguelurueta/MiApp.Repository/pull/237 | pending | merged |
| MiApp.Models | yes | implementation_required | Modelos internos compatibles y huellas anteriores preservadas | done | https://github.com/miguelurueta/MiApp.Models/pull/153 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-505` only in rows with `Impacta? = yes`.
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


## Legibilidad en traspasos

- Incluir AGENTS.md y Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08) en cada traspaso a repos hermanos; no se heredan automaticamente. Exigir nombres descriptivos en espanol, XML util, validacion del codigo y codeReadabilityReview vigente por miembro.

- Para documentacion aplicar Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08); el coordinador valida localmente las fuentes del alcance al cierre, sin tareas nuevas en CI.

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |
