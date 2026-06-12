# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-271`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-271`
- Summary: `CI-MULTI-REPO-GITHUB`
- Coordinator change: `openspec/changes/scrum-271-ci-multi-repo-github/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | workflow satelite autocontenido instalado en `.github/workflows/multirepo-backend-build.yml` | n/a | direct_main_commit | pending | secret_pending |
| DocuArchiCore | yes | implementation_required | orquestador openspec central y reusable/local workflow | done | https://github.com/miguelurueta/DocuArchiCore/pull/344 | pending | merged |
| DocuArchiCore.Abstractions | yes | implementation_required | workflow satelite autocontenido instalado en `.github/workflows/multirepo-backend-build.yml` | n/a | direct_main_commit | pending | secret_pending |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | workflow satelite autocontenido instalado en `.github/workflows/multirepo-backend-build.yml` | n/a | direct_main_commit | pending | secret_pending |
| MiApp.Services | yes | implementation_required | workflow satelite autocontenido instalado en `.github/workflows/multirepo-backend-build.yml` | n/a | direct_main_commit | pending | secret_pending |
| MiApp.Repository | yes | implementation_required | workflow satelite autocontenido instalado en `.github/workflows/multirepo-backend-build.yml` | n/a | direct_main_commit | pending | secret_pending |
| MiApp.Models | yes | implementation_required | workflow satelite autocontenido instalado en `.github/workflows/multirepo-backend-build.yml` | n/a | direct_main_commit | pending | secret_pending |

## Operating Rule

Run `opsxj:new SCRUM-271` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR unless the required change is an infrastructure bootstrap committed directly before branch protection exists.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Current Residual Configuration

- Satellite workflows were installed directly on `main` because branch protection was not yet available.
- Satellite runs currently fail at `Validate multi-repo read token` until `MULTIREPO_READ_TOKEN` exists in each satellite repo.
- Branch protection API returned `403` for private repositories: `Upgrade to GitHub Pro or make this repository public to enable this feature`.
- Once the plan/configuration supports branch protection, require check `multirepo-build / Multi Repo Backend Build` on every backend repo.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope
