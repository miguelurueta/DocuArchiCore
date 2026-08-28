## 1. Plan validation boundary

- [x] 1.1 Introduce a single internal execution-plan representation from one Jira snapshot, including declared repository impact, PR composition, plan rows and dependencies.
- [x] 1.2 Extract reusable PR-composition validation so `orchestrate:new`, `orchestrate:publish` and `orchestrate:archive` use the same rules at their respective gates.
- [x] 1.3 Reject incomplete, placeholder or contradictory execution plans before `Invoke-New`, state creation or any Jira/Git/GitHub mutation.

## 2. Safe orchestration and artifact materialization

- [x] 2.1 Make `orchestrate:new` invoke the existing workspace guard as strict and required, and verify coordinator GitHub access before branch/commit creation.
- [x] 2.2 Pass the validated plan through artifact generation, sync projection, dependency resolution and state creation without a second Jira read or impact-resolution pass.
- [x] 2.3 Generate plan-specific coordinator artifacts and preserve idempotent retry behavior after branch, push or PR failures without transitioning or commenting Jira prematurely.

## 3. Regression tests and CI

- [x] 3.1 Extend orchestration tests to prove incomplete tickets create no change, branch, commit, PR, Jira transition or Jira comment.
- [x] 3.2 Cover explicit repository classification, including Prompt 10 as an incomplete-plan blocker and a complete multi-repo fixture with the exact expected repositories.
- [x] 3.3 Cover strict workspace guard, GitHub-access failure, post-state publication failure and retry reuse of state/PR evidence.
- [x] 3.4 Include the focused orchestration suite in the tooling CI workflow without weakening existing `new`, `publish`, `status` or `archive` coverage.

## 4. Documentation and verification

- [x] 4.1 Update OPSXJ documentation to describe the complete-plan prerequisite, blocked outcome and recovery semantics.
- [x] 4.2 Run OpenSpec strict validation and all focused tooling tests; record residual risks without running Jira or GitHub production operations.
