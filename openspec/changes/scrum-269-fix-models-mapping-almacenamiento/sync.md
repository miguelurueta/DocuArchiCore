# Repo Impact Plan

Use this plan for Jira ticket `SCRUM-269` to decide where code changes, PRs and archive steps are required.

## Ticket

- Jira key: `SCRUM-269`
- Summary: `FIX-MODELS-MAPPING-ALMACENAMIENTO`
- Coordinator change: `openspec/changes/scrum-269-fix-models-mapping-almacenamiento/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | `AddStorageEngine(...)`, DI de Storage y Program.cs | pending | pending | pending | local_changes_ready |
| DocuArchiCore | yes | implementation_required | OpenSpec coordinador, documentacion y validacion multi-repo | done | https://github.com/miguelurueta/DocuArchiCore/pull/351 | pending | local_changes_ready |
| DocuArchiCore.Abstractions | no | no_code_change | no se espera cambio; solo tocar si una necesidad real aparece | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | UI fuera de alcance | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | contract_validation_only | contratos publicos deben preservarse; no modificar salvo necesidad justificada | pending | pending_if_changed | pending | planned |
| MiApp.Services | yes | implementation_required | mapping oficial y migracion de flujo interno de almacenamiento | pending | pending | pending | local_changes_ready |
| MiApp.Repository | yes | conditional_implementation | ajustes internos si firmas cambian; SQL intacto; repository split condicionado | pending | pending_if_changed | pending | planned |
| MiApp.Models | yes | implementation_required | eliminar dependencia a DTOs en almacenamiento y crear modelos internos; `ProjectReference` completo bloqueado por deuda no-storage documentada | pending | pending | pending | local_changes_ready |

## Current Implementation Notes

- Storage-specific `MiApp.Models -> MiApp.DTOs` usage was removed under `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental`.
- Full removal of `MiApp.Models.csproj` reference to `MiApp.DTOs.csproj` is blocked by authentication/radicacion model debt outside Storage.
- `DocuArchi.Api` now delegates Storage DI through `AddStorageEngine(...)`.
- `MiApp.Repository` has no local diff so far; repository split remains conditional/fase 2 unless a concrete compile or architecture blocker appears.

## Operating Rule

Run `opsxj:new SCRUM-269` in repos with `Impacta? = yes` when code or documentation changes are required there.

Only open PRs for repos that receive real diffs. Repos marked `pending_if_changed` must remain without PR if contract validation confirms no file changes are needed.

Rows with `Impacta? = no` must stay `n/a` unless a concrete implementation need appears and is documented before changing scope.

## Required Closeout

- Update this matrix with real PR URLs before `opsxj:orchestrate:publish`.
- Mark each impacted repo as merged/archived before `opsxj:orchestrate:archive`.
- After merge, synchronize every local repo to `main` with `git pull --ff-only`.
