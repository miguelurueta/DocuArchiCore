## 1. Discovery and Design

- [x] 1.1 Review Jira SCRUM-388 and confirm the reproducible NuGet restore scope.
- [x] 1.2 Regenerate `openspec/context/multi-repo-context.md` and inspect the seven required backend projects, `global.json`, the package inventory, Prompt 13 and Prompt 14.
- [x] 1.3 Confirm no table, controller, DTO, model, business-service, persistence, DI, HTTP contract, or E2E-live change is in scope.
- [x] 1.4 Confirm `DocuArchiCore`, `DocuArchi.Api`, `MiApp.Services`, and `MiApp.Repository` as implementation repositories; record the three no-package repositories as no-lock-file.
- [x] 1.5 Define the documentation route `Docs/Architecture/Opsxj/Core/SCRUM-388-lock-files-nuget/` and the compatible-sequence PR strategy.

## 2. Specification

- [x] 2.1 Complete the final requirements and scenarios in `specs/jira-scrum-388/spec.md`.
- [x] 2.2 Reference `openspec/context/OPSXJ_BACKEND_RULES.md` and document why its API/data rules are not applicable to this infrastructure change.
- [x] 2.3 Define positive and negative validation scenarios for valid lock files, stale lock files, unauthorized sources, local/CI parity, and lock identities.

## 3. Implementation

- [x] 3.1 Add the versioned `NuGet.config` and the lock-file policy in `DocuArchiCore`; generate and review lock files for the coordinator and its test project.
- [x] 3.2 Add the lock-file policy and generate/review `packages.lock.json` in `MiApp.Repository`.
- [x] 3.3 Add the lock-file policy and generate/review `packages.lock.json` in `MiApp.Services`.
- [x] 3.4 Add the lock-file policy and generate/review `packages.lock.json` in `DocuArchi.Api`.
- [x] 3.5 Update the canonical profile, validation scripts, contracts, fixtures, and reusable CI workflow to use the same locked restore and report lock-file identities.
- [x] 3.6 Add deterministic tests for valid locks, stale locks, source rejection, and profile/workflow parity.

## 4. Documentation

- [x] 4.1 Create the SCRUM-388 technical documentation with the change, official commands, validation outcomes, source policy, update procedure, and satellite risks.

## 5. Validation and Review

- [x] 5.1 Run the relevant OPSXJ/contract tests, locked restore, Release build, and focal tests. Evidence: locked restore and OPSXJ tests pass; Release build and focal tests expose documented baseline blockers unrelated to lock files.
- [x] 5.2 Run `openspec.cmd validate scrum-388-lock-files-nuget --strict`.
- [x] 5.3 Perform the backend architecture review, save `architecture-review.json` linked to the final commit, and correct blocking findings. The review has no blocking finding for SCRUM-388; inherited build/test blockers are documented separately.

## 6. Publication

- [x] 6.1 Obtain OpenSpec review confirmation after the final artifact review (confirmed by user on 2026-08-22).
- [x] 6.2 Run `opsxj:orchestrate:publish` only after all required satellite PRs are merged and the final integration checks pass (the publisher was attempted after the gates passed; its GitHub token returned 401, so the satellite and coordinator merges were verified and completed with GitHub CLI). <!-- opsxj:post-publish -->
- [x] 6.3 Deliver the modified files, validation evidence, documentation, and residual risks (all four implementation PRs are merged; residual CI, token, and focal-test limitations are recorded in the technical documentation). <!-- opsxj:post-publish -->
