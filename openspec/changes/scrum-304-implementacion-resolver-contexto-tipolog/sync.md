# Repo Impact Plan

## Ticket

- Jira key: `SCRUM-304`
- Summary: `IMPLEMENTACION-RESOLVER-CONTEXTO-TIPOLOGIA`
- Coordinator change: `openspec/changes/scrum-304-implementacion-resolver-contexto-tipolog/`
- Coordinator PR: https://github.com/miguelurueta/DocuArchiCore/pull/399

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | Controller boundary y DI modular del nuevo resolver | pending | pending | pending | pending |
| DocuArchiCore | yes | implementation_required | OpenSpec, documentacion tecnica, pruebas/E2E y coordinacion | done | https://github.com/miguelurueta/DocuArchiCore/pull/399 | pending | in_progress |
| DocuArchiCore.Abstractions | no | no_code_change | No hay contrato compartido identificado | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | No hay cambio frontend confirmado; solo contrato API compatible | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | Extender request publico sin cambiar response publico | pending | pending | pending | pending |
| MiApp.Services | yes | implementation_required | Resolver de contexto, errores funcionales y observabilidad | pending | pending | pending | pending |
| MiApp.Repository | yes | implementation_required | Repositories con `DapperCrudEngine + QueryOptions`, fuentes externas y tabla dinamica segura | pending | pending | pending | pending |
| MiApp.Models | conditional | no_code_change | Preferir modelos internos privados; impacta solo si se necesita modelo compartido | n/a | n/a | n/a | watch |

## Operating Rule

Run `opsxj:new SCRUM-304` only in repositories with `Tipo impacto = implementation_required` before opening functional branches there. Do not open empty PRs for traceability.

`DocuArchiCore` remains the coordinator for OpenSpec and documentation. Functional implementation is a multi-repo compatible sequence:

1. `MiApp.DTOs`: additive request fields only.
2. `MiApp.Repository`: data access and dynamic table helper under `DapperCrudEngine + QueryOptions`.
3. `MiApp.Services`: context resolver and dispatch integration.
4. `DocuArchi.Api`: DI wiring and controller contract verification.
5. `DocuArchiCore`: docs, OpenSpec, tests/E2E orchestration and evidence.

## Merge Rule

Merge order must preserve compatibility. `MiApp.DTOs` can merge first because fields are additive. `MiApp.Repository` and `MiApp.Services` must merge before API wiring is considered complete. Coordinator PR must not archive SCRUM-304 until implementation PRs, tests, E2E evidence and prompt-review are complete.

## Debt Guard

The current `SolicitaListaTipologiasDocumentalesRepository` uses direct Dapper through `IDbConnectionFactory`. If SCRUM-304 modifies it, the implementation must migrate touched paths to `DapperCrudEngine + QueryOptions`; leaving mixed Dapper access in the modified path is considered technical debt for this ticket.
