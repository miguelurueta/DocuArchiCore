## Context

- Jira issue key: SCRUM-274
- Jira summary: OPTIMISAR-WORKFLOW-GIT
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-274

## Problem

The backend CI currently pays the full multi-repo reconstruct cost for every build-relevant PR. This is correct for final integration and `main`, but inefficient for controlled intermediate PRs such as bridge, consumer and cleanup PRs.

SCRUM-273 added `PR Composition Strategy` to OPSXJ artifacts. SCRUM-274 consumes the resulting metadata in GitHub Actions. The CI must use explicit OPSXJ intent, not fragile file-path heuristics, to select validation depth.

## Goals

- Preserve current behavior when `.opsxj/pr-validation.json` is absent.
- Preserve full reconstruct on `push` to `main`.
- Preserve full reconstruct for final integration PRs.
- Reduce cost for docs-only, fast-check, repo-build and architecture-guard PRs.
- Fail clearly when metadata exists but is invalid.
- Keep validation modes auditable and documented.

## Non-Goals

- No E2E execution in this SCRUM.
- No branch protection automation.
- No arbitrary command execution from metadata.
- No companion branch strategy.
- No weakening of `MSB9008` handling.

## PR Composition Strategy

Strategy: single_repo

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | workflow decision tests and OpenSpec validation pass |

## Metadata Contract

GitHub Actions must read this file when present:

```text
.opsxj/pr-validation.json
```

Minimum shape:

```json
{
  "strategy": "multi_repo_compatible_sequence",
  "repo": "MiApp.Services",
  "prType": "consumer",
  "validationMode": "repo_build",
  "finalIntegration": false,
  "fullReconstructRequired": false
}
```

Optional allowlisted guards:

```json
{
  "guards": ["models_no_storage_dtos"]
}
```

Invalid JSON or invalid values must fail the workflow with:

```text
Invalid .opsxj/pr-validation.json
```

## Allowed Values

### validationMode

- `docs_only`
- `fast_check`
- `repo_build`
- `architecture_guard`
- `full_reconstruct`

### strategy

- `docs_only`
- `single_repo`
- `multi_repo_independent`
- `multi_repo_compatible_sequence`
- `multi_repo_breaking_sequence`

### prType

- `coordinator`
- `bridge`
- `consumer`
- `cleanup`
- `implementation`
- `final_integration`
- `documentation`

## Decision Matrix

| Event | Metadata | Condition | Effective Validation |
|---|---|---|---|
| `push` to `main` | any | always | `full_reconstruct` |
| PR | missing | n/a | current behavior |
| PR | exists | `validationMode=docs_only` | `docs_only` |
| PR | exists | `validationMode=fast_check` | `fast_check` |
| PR | exists | `validationMode=repo_build` | `repo_build` |
| PR | exists | `validationMode=architecture_guard` | `architecture_guard` |
| PR | exists | `validationMode=full_reconstruct` | `full_reconstruct` |
| PR | exists | `finalIntegration=true` | `full_reconstruct` |
| PR | exists | `fullReconstructRequired=true` | `full_reconstruct` |

## Validation Modes

### docs_only

Must run checkout and metadata validation. It may run `openspec validate` when the change is present. It must not run `workspace:reconstruct`, `dotnet restore`, or `dotnet build`.

### fast_check

Must run checkout, metadata validation and lightweight file/guard checks. It must not run full reconstruct.

### repo_build

Must build the affected project when possible:

| Repo | Build target |
|---|---|
| `DocuArchiCore` | `DocuArchiCore.sln` or `DocuArchiCore.csproj` |
| `DocuArchi.Api` | `DocuArchi.Api.csproj` |
| `DocuArchiCore.Abstractions` | `DocuArchiCore.Abstractions.csproj` |
| `MiApp.DTOs` | `MiApp.DTOs.csproj` |
| `MiApp.Models` | `MiApp.Models.csproj` |
| `MiApp.Repository` | `MiApp.Repository.csproj` |
| `MiApp.Services` | `MiApp.Services.csproj` |

If focal build cannot compile because the project requires sibling repos, the implementation must either use a minimal reconstruct path or document the repo as requiring `full_reconstruct`. It must not hardcode local machine paths.

### architecture_guard

Must run predefined guard checks and a focal build when applicable. It must not execute arbitrary commands from JSON metadata.

Initial allowlisted guards:

- `models_no_storage_dtos`
- `program_no_storage_di`
- `no_project_reference_missing`

### full_reconstruct

Must preserve current behavior:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- `
  -WorkspaceRoot "${{ github.workspace }}" `
  -SyncMode fetch `
  -SkipApiValidation `
  -NonInteractive

dotnet restore DocuArchiCore.sln
dotnet build DocuArchiCore.sln --configuration Release --no-restore -warnaserror:MSB9008
```

## GitHub Workflow Design

The workflow should split validation into explicit decision and execution phases:

1. Checkout coordinator repo.
2. Read `.opsxj/pr-validation.json` if present.
3. Validate JSON schema and allowed values.
4. Compute effective validation mode.
5. Execute only the selected validation path.
6. Upload diagnostics for every path.

The reusable workflow should expose outputs or logs:

- `metadata_found`
- `strategy`
- `repo`
- `pr_type`
- `validation_mode`
- `final_integration`
- `full_reconstruct_required`
- `effective_validation_mode`

## Backward Compatibility

If `.opsxj/pr-validation.json` is absent, the workflow must run the current build behavior for PRs. This prevents old branches or manual PRs from silently skipping reconstruct.

## Examples

### SCRUM-269 cleanup PR

```json
{
  "strategy": "multi_repo_compatible_sequence",
  "repo": "MiApp.Models",
  "prType": "cleanup",
  "validationMode": "architecture_guard",
  "finalIntegration": false,
  "fullReconstructRequired": false,
  "guards": ["models_no_storage_dtos"]
}
```

### SCRUM-269 final integration PR

```json
{
  "strategy": "multi_repo_compatible_sequence",
  "repo": "DocuArchiCore",
  "prType": "final_integration",
  "validationMode": "full_reconstruct",
  "finalIntegration": true,
  "fullReconstructRequired": true
}
```

## Risks

- Focal builds can be misleading if project references require sibling repos.
- YAML branching can become difficult to audit if conditions are scattered.
- Metadata creation must remain governed by OPSXJ; manual metadata should still be validated strictly.

## Validation

- Workflow decision tests for metadata missing, invalid JSON, docs-only, repo-build, architecture-guard, final integration and push-main behavior.
- `openspec.cmd validate scrum-274-optimisar-workflow-git --strict`
- Targeted YAML/static validation where feasible.
- No `dotnet build` is required for the OpenSpec refinement itself; implementation may require workflow/harness tests instead.
