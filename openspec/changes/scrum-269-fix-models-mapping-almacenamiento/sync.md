# Repo Impact Plan

Use this plan for Jira ticket `SCRUM-269` to decide where code changes, PRs and archive steps are required.

## Ticket

- Jira key: `SCRUM-269`
- Summary: `FIX-MODELS-MAPPING-ALMACENAMIENTO`
- Coordinator change: `openspec/changes/scrum-269-fix-models-mapping-almacenamiento/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | `AddStorageEngine(...)`, DI de Storage y Program.cs | pending | https://github.com/miguelurueta/DocuArchi.Api/pull/139 | pending | merged |
| DocuArchiCore | yes | implementation_required | OpenSpec coordinador, documentacion y validacion multi-repo | done | https://github.com/miguelurueta/DocuArchiCore/pull/351 | pending | pr_open_checks_pending |
| DocuArchiCore.Abstractions | no | no_code_change | no se espera cambio; solo tocar si una necesidad real aparece | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | UI fuera de alcance | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | contract_validation_only | contratos publicos deben preservarse; no modificar salvo necesidad justificada | pending | n/a_no_diff | pending | validated_no_diff |
| MiApp.Services | yes | implementation_required | mapping oficial y migracion de flujo interno de almacenamiento | pending | https://github.com/miguelurueta/MiApp.Services/pull/181, https://github.com/miguelurueta/MiApp.Services/pull/182 | pending | merged |
| MiApp.Repository | yes | conditional_implementation | ajustes internos si firmas cambian; SQL intacto; repository split condicionado | pending | n/a_no_diff | pending | validated_no_diff |
| MiApp.Models | yes | implementation_required | crear modelos internos, puente temporal aciclico, compatibilidad de CI y cleanup final de propiedades DTO storage; `ProjectReference` completo bloqueado por deuda no-storage documentada | pending | https://github.com/miguelurueta/MiApp.Models/pull/70, https://github.com/miguelurueta/MiApp.Models/pull/71, https://github.com/miguelurueta/MiApp.Models/pull/72 | pending | merged |

## Current Implementation Notes

- Storage-specific internal `Storage*` models were added under `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental`.
- `MiApp.Models` used a temporary compatibility bridge so independent repo CI could merge in a linear order without changing workflows or introducing circular dependencies.
- `MiApp.Services` now consumes `Storage*` properties for the internal storage flow after the mapping boundary.
- Final cleanup was completed in `MiApp.Models`: legacy DTO properties were removed from `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental`.
- Full removal of `MiApp.Models.csproj` reference to `MiApp.DTOs.csproj` is blocked by authentication/radicacion model debt outside Storage.
- `DocuArchi.Api` now delegates Storage DI through `AddStorageEngine(...)`.
- `MiApp.Repository` has no local diff so far; repository split remains conditional/fase 2 unless a concrete compile or architecture blocker appears.
- Pull requests opened for implementation repos:
  - `DocuArchiCore`: https://github.com/miguelurueta/DocuArchiCore/pull/351
  - `DocuArchi.Api`: https://github.com/miguelurueta/DocuArchi.Api/pull/139
  - `MiApp.Services`: https://github.com/miguelurueta/MiApp.Services/pull/181, https://github.com/miguelurueta/MiApp.Services/pull/182
  - `MiApp.Models`: https://github.com/miguelurueta/MiApp.Models/pull/70, https://github.com/miguelurueta/MiApp.Models/pull/71, https://github.com/miguelurueta/MiApp.Models/pull/72
- `MiApp.DTOs` and `MiApp.Repository` did not require file changes for this scoped correction.

## Merge Order

To avoid circular PR dependencies:

1. Merge `MiApp.Models` bridge PR after checks pass.
2. Re-run and merge `MiApp.Services` PR, which consumes the new `Storage*` properties.
3. Merge `DocuArchi.Api` and `DocuArchiCore` PRs after checks pass.
4. Merge the final `MiApp.Models` cleanup PR to remove legacy DTO properties in storage.

## Operating Rule

Run `opsxj:new SCRUM-269` in repos with `Impacta? = yes` when code or documentation changes are required there.

Only open PRs for repos that receive real diffs. Repos marked `pending_if_changed` must remain without PR if contract validation confirms no file changes are needed.

Rows with `Impacta? = no` must stay `n/a` unless a concrete implementation need appears and is documented before changing scope.

## Required Closeout

- Update this matrix with real PR URLs before `opsxj:orchestrate:publish`.
- Mark each impacted repo as merged/archived before `opsxj:orchestrate:archive`.
- After merge, synchronize every local repo to `main` with `git pull --ff-only`.
