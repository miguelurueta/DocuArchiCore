## Why

The current multi-repo GitHub Actions workflow is intentionally conservative: it reconstructs the backend workspace and builds `DocuArchiCore.sln` for build-relevant PRs. That protects `main`, but it is expensive for intermediate PRs in a controlled multi-repo sequence.

SCRUM-273 introduced the OPSXJ PR Composition Strategy contract. SCRUM-274 uses that contract as the explicit source of CI intent so GitHub Actions can run proportional validation for PRs while preserving the full reconstruct guarantee for `main` and final integration PRs.

## What Changes

- Teach GitHub Actions to read `.opsxj/pr-validation.json` when present.
- Preserve current full reconstruct behavior when metadata is absent.
- Force `full_reconstruct` on `push` to `main`.
- Force `full_reconstruct` when metadata declares `finalIntegration=true` or `fullReconstructRequired=true`.
- Add validation modes: `docs_only`, `fast_check`, `repo_build`, `architecture_guard`, and `full_reconstruct`.
- Add a safe, allowlisted architecture guard model.
- Document the metadata contract, decision matrix, fallback behavior and SCRUM-269 examples.
- Add tests or harness coverage for metadata parsing and workflow decision logic without requiring real GitHub execution.

## Capabilities

### New Capabilities

- jira-scrum-274: GitHub Actions validation mode selection from OPSXJ PR metadata.

### Modified Capabilities

- opsxj-orchestrated-flow: generated PR composition metadata becomes a CI input contract.
- multirepo-backend-ci: PR validation can become proportional while `main` remains fully reconstructed.

## Non-Goals

- Do not remove full reconstruct.
- Do not weaken `push main` validation.
- Do not change branch protection automatically.
- Do not execute arbitrary commands from metadata.
- Do not depend on companion branches.
- Do not modify GitHub secrets.
- Do not introduce E2E into this workflow.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-274
- OpenSpec change path: `openspec/changes/scrum-274-optimisar-workflow-git/`
- Primary repo: `DocuArchiCore`
- Expected code/doc paths:
  - `.github/workflows/multirepo-backend-build.yml`
  - `.github/workflows/reusable-multirepo-backend-build.yml`
  - Optional reusable workflows only if they reduce duplication without changing the contract
  - `Docs/Architecture/Core/CI/MultiRepo-GitHub-Actions.md`
  - `Docs/Architecture/MultiRepo/*`
  - `Tools/jira-open/README.md`
  - `Tools/jira-open/test-*.ps1` or equivalent workflow decision harness
