## 1. Discovery and architecture

- [x] 1.1 Confirm Jira SCRUM-387 scope, Prompt 15 constraints and the active plan/attestation/archive implementation.
- [x] 1.2 Confirm DocuArchiCore is the sole implementation repository and record satellite/API/DTO/model/service/repository/DI work as not applicable.
- [x] 1.3 Confirm no data model or table is required.
- [x] 1.4 Review the backend architecture standard and select `Docs/Architecture/Opsxj/Core/SCRUM-387-validacion-gate-archive/` for technical documentation.

## 2. Contract and gate

- [x] 2.1 Refine the OpenSpec requirement, design, allowlist and administrative rollout instructions.
- [x] 2.2 Extend the validation plan and attestation contract with normalized materialized heads and required check results.
- [x] 2.3 Implement the fail-closed lightweight `validation-gate` script with readable failure code and next action.
- [x] 2.4 Update CI so heavy validation precedes the final gate only when needed and reused evidence does not rebuild.
- [x] 2.5 Add focused tests for compatible evidence, absent and incompatible attestations, required/skipped checks and functional post-snapshot changes.

## 3. Archive alignment

- [x] 3.1 Require the immutable validation-gate when resuming or merging an archive PR.
- [x] 3.2 Prepare archive state, operational snapshot and flow metrics before the single archive commit; recover the existing PR idempotently on resume.
- [x] 3.3 Extend archive-flow tests for no duplicate evidence commit, no active-gate rerun, no heavy archive rebuild, and caller checkout preservation.

## 4. Documentation and validation

- [x] 4.1 Document contract, functions, allowlist, risks, tests and manual GitHub administrative rollout.
- [x] 4.2 Run OpenSpec validation, focused OPSXJ tests and workflow/static contract tests; record results.
- [ ] 4.3 Execute the architecture review, persist `architecture-review.json`, and correct blocking findings.

## 5. Publication

- [ ] 5.1 Run `opsxj:orchestrate:publish` only with a current approved architecture review. <!-- opsxj:post-publish -->
- [ ] 5.2 Deliver changed files, verification evidence and residual risks. <!-- opsxj:post-publish -->
