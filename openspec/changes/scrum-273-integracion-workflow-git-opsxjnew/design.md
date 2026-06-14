## Context

- Jira issue key: SCRUM-273
- Jira summary: INTEGRACION-WORKFLOW-GIT-OPSXJNEW
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-273

## Problem

The multi-repo CI workflow is intentionally conservative: every relevant backend PR can reconstruct the workspace and build the full solution. That protects `main`, but it also makes multi-repo refactors expensive when the PR sequence is not defined up front.

In SCRUM-269, `MiApp.Models` and `MiApp.Services` had to be merged in a compatible sequence. The workflow was correct to validate each PR against the other repositories on `main`, but the sequence had to be discovered during implementation.

OPSXJ needs to declare the PR composition strategy before `orchestrate:publish` opens satellite PRs.

## Goals

- Make PR composition strategy explicit in every orchestrated change.
- Gate publish/archive on completed strategy metadata.
- Keep `orchestrate:new` non-blocking so initial OpenSpec setup still works.
- Preserve current full reconstruct behavior as the default.
- Prepare a metadata contract that a future GitHub Actions optimization can consume.

## Non-Goals

- Do not change GitHub workflow execution in SCRUM-273.
- Do not add fast-check behavior to GitHub Actions yet.
- Do not weaken required build/reconstruct validation.
- Do not automatically configure branch protection.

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
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | OPSXJ orchestrated suite passes |

## PR Composition Strategy Contract

`opsxj:orchestrate:new` must generate this section in `design.md` and/or `sync.md`:

```markdown
## PR Composition Strategy

Strategy: pending

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |
```

## Allowed Values

### Strategy

- `docs_only`
- `single_repo`
- `multi_repo_independent`
- `multi_repo_compatible_sequence`
- `multi_repo_breaking_sequence`

### PR Type

- `coordinator`
- `bridge`
- `consumer`
- `cleanup`
- `implementation`
- `final_integration`
- `documentation`

### Validation Mode

- `docs_only`
- `fast_check`
- `repo_build`
- `architecture_guard`
- `full_reconstruct`

### Full Reconstruct Policy

- `not_required`
- `final_pr_only`
- `every_backend_pr`
- `manual_dispatch_only`

## Strategy Rules

### docs_only

- Must use `Validation Mode = docs_only`.
- Must use `Full reconstruct policy = not_required`.
- Must not open satellite PRs.

### single_repo

- Must have exactly one implementation repository unless an exception is documented.
- Must use at least `repo_build` for backend code.
- Must require `final_pr_only` if backend runtime behavior is touched.

### multi_repo_independent

- Must list multiple implementation repositories.
- Must not require merge ordering between satellite PRs.
- The coordinator or final integration PR must use `full_reconstruct`.

### multi_repo_compatible_sequence

- Must declare ordered PRs.
- Every intermediate PR must compile against current `main` of all other repos.
- Companion branches are not allowed as a merge requirement.
- Typical PR types: `bridge`, `consumer`, `cleanup`, `final_integration`.

### multi_repo_breaking_sequence

- Must declare a bridge PR, cleanup PR and final integration PR.
- Must not merge any PR that leaves `main` broken.
- Must not rely on cross-repo branches to compile `main`.

## OPSXJ Changes

### orchestrate:new

- Generate the `PR Composition Strategy` section with `pending` values.
- Keep the command successful while the strategy is pending.
- Include guidance in generated artifacts so the architect/agent completes the strategy before implementation publish.

### orchestrate:publish

Block publish when any of the following remains unresolved:

- `Strategy: pending`
- `Final integration PR: pending`
- `Full reconstruct policy: pending`
- empty or placeholder-only PR plan
- invalid strategy
- invalid PR type
- invalid validation mode
- invalid full reconstruct policy
- sequence strategy without coherent `Order`

Expected message:

```text
Policy enforced: PR Composition Strategy must be completed before opsxj:orchestrate:publish.
```

### orchestrate:archive

Validate:

- `sync.md` and `PR Composition Strategy` do not contradict each other.
- PRs declared in the PR plan are merged or explicitly traceability-only.
- The final integration PR has full reconstruct evidence.

## GitHub Actions Metadata Contract

This SCRUM only documents and optionally emits metadata. GitHub Actions optimization is a separate phase.

Suggested future file:

```text
.opsxj/pr-validation.json
```

Suggested shape:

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

Backward compatibility rule:

- If metadata is absent, GitHub Actions keeps current full reconstruct behavior.
- If metadata is invalid, future workflow phases must fail clearly.

## Example: SCRUM-269

```text
Strategy: multi_repo_compatible_sequence
Final integration PR: DocuArchiCore coordinator PR
Full reconstruct policy: final_pr_only
```

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | bridge | repo_build | none | compiles against main |
| 2 | MiApp.Services | consumer | repo_build | MiApp.Models bridge merged | compiles against main |
| 3 | MiApp.Models | cleanup | architecture_guard | MiApp.Services consumer merged | 0 storage DTO references |
| 4 | DocuArchiCore | final_integration | full_reconstruct | all satellite PRs merged | multi-repo build success |

## Risks

- Overly strict publish gates can block legitimate documentation-only changes if `docs_only` is not easy to complete.
- The strategy table must stay human-editable; fragile parsing would create operational debt.
- Archive validation must tolerate traceability-only repos and deleted merged branches.

## Validation

- `openspec.cmd validate scrum-273-integracion-workflow-git-opsxjnew --strict`
- `npm.cmd --prefix Tools/jira-open test`
- Targeted OPSXJ tests for:
  - strategy generation
  - publish blocking on pending strategy
  - publish success with complete strategy
  - archive consistency validation
