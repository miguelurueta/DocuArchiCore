# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-271`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-271`
- Summary: `CI-MULTI-REPO-GITHUB`
- Coordinator change: `openspec/changes/scrum-271-ci-multi-repo-github/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | workflow satelite autocontenido instalado y validado en `.github/workflows/multirepo-backend-build.yml`; `MSB9008` endurecido como error | n/a | direct_main_commit | pending | ci_passed |
| DocuArchiCore | yes | implementation_required | orquestador openspec central y reusable/local workflow | done | https://github.com/miguelurueta/DocuArchiCore/pull/344 | pending | merged |
| DocuArchiCore.Abstractions | yes | implementation_required | workflow satelite autocontenido instalado y validado en `.github/workflows/multirepo-backend-build.yml`; `MSB9008` endurecido como error | n/a | direct_main_commit | pending | ci_passed |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | workflow satelite autocontenido instalado y validado en `.github/workflows/multirepo-backend-build.yml`; `MSB9008` endurecido como error | n/a | direct_main_commit | pending | ci_passed |
| MiApp.Services | yes | implementation_required | workflow satelite autocontenido instalado y validado en `.github/workflows/multirepo-backend-build.yml`; PR satelite real validado; fallo controlado validado | n/a | https://github.com/miguelurueta/MiApp.Services/pull/177 | pending | merged |
| MiApp.Repository | yes | implementation_required | workflow satelite autocontenido instalado y validado en `.github/workflows/multirepo-backend-build.yml`; `MSB9008` endurecido como error | n/a | direct_main_commit | pending | ci_passed |
| MiApp.Models | yes | implementation_required | workflow satelite autocontenido instalado y validado en `.github/workflows/multirepo-backend-build.yml`; `MSB9008` endurecido como error | n/a | direct_main_commit | pending | ci_passed |

## Operating Rule

Run `opsxj:new SCRUM-271` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR unless the required change is an infrastructure bootstrap committed directly before branch protection exists.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Current Residual Configuration

- Satellite workflows were installed directly on `main` because branch protection was not yet available.
- Satellite secrets were configured and workflow_dispatch runs passed in all satellite repos.
- Satellite workflows were hardened with `dotnet build ... -warnaserror:MSB9008` so missing `ProjectReference` warnings fail CI.
- Branch protection API returned `403` for private repositories: `Upgrade to GitHub Pro or make this repository public to enable this feature`.
- Once the plan/configuration supports branch protection, require check `multirepo-build / Multi Repo Backend Build` on every backend repo.

## Real Run Evidence

| Repo | Run |
|---|---|
| DocuArchiCore PR evidence | https://github.com/miguelurueta/DocuArchiCore/pull/346 |
| DocuArchi.Api | https://github.com/miguelurueta/DocuArchi.Api/actions/runs/27481830461 |
| DocuArchiCore.Abstractions | https://github.com/miguelurueta/DocuArchiCore.Abstractions/actions/runs/27481831399 |
| MiApp.DTOs | https://github.com/miguelurueta/MiApp.DTOs/actions/runs/27481830941 |
| MiApp.Models | https://github.com/miguelurueta/MiApp.Models/actions/runs/27481830812 |
| MiApp.Repository | https://github.com/miguelurueta/MiApp.Repository/actions/runs/27481831119 |
| MiApp.Services | https://github.com/miguelurueta/MiApp.Services/actions/runs/27481830649 |
| MiApp.Services PR evidence | https://github.com/miguelurueta/MiApp.Services/pull/177 |
| MiApp.Services PR run | https://github.com/miguelurueta/MiApp.Services/actions/runs/27482258494 |
| MiApp.Services post-merge main run | https://github.com/miguelurueta/MiApp.Services/actions/runs/27482352039 |
| DocuArchi.Api MSB9008 hardening run | https://github.com/miguelurueta/DocuArchi.Api/actions/runs/27483443654 |
| DocuArchiCore.Abstractions MSB9008 hardening run | https://github.com/miguelurueta/DocuArchiCore.Abstractions/actions/runs/27483444131 |
| MiApp.DTOs MSB9008 hardening run | https://github.com/miguelurueta/MiApp.DTOs/actions/runs/27483444594 |
| MiApp.Models MSB9008 hardening run | https://github.com/miguelurueta/MiApp.Models/actions/runs/27483445081 |
| MiApp.Repository MSB9008 hardening run | https://github.com/miguelurueta/MiApp.Repository/actions/runs/27483445671 |
| MiApp.Services MSB9008 hardening run | https://github.com/miguelurueta/MiApp.Services/actions/runs/27483435948 |
| MiApp.Services controlled failure PR v1 | https://github.com/miguelurueta/MiApp.Services/pull/178 |
| MiApp.Services controlled failure v1 run | https://github.com/miguelurueta/MiApp.Services/actions/runs/27483169743 |
| MiApp.Services controlled failure PR v2 | https://github.com/miguelurueta/MiApp.Services/pull/179 |
| MiApp.Services controlled failure v2 run | https://github.com/miguelurueta/MiApp.Services/actions/runs/27483491582 |

## Residual Risks

- Branch protection cannot be enabled in the current private repository plan. GitHub returned `403`: `Upgrade to GitHub Pro or make this repository public to enable this feature`.
- Controlled failure v1 showed that missing `ProjectReference` was only `warning MSB9008`; workflows were hardened with `-warnaserror:MSB9008`.
- Controlled failure v2 confirmed CI failure on `error MSB9008` for `SCRUM271.IntentionalMissingProject.csproj`; PR was closed without merge and temporary branches were deleted.
- `dotnet test` remains available through `workflow_dispatch` with `run_tests=true`, but it is not required for the reconstruction gate.
- GitHub Actions emits Node.js 20 deprecation warnings for current official actions; monitor action version updates before September 16, 2026.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope
