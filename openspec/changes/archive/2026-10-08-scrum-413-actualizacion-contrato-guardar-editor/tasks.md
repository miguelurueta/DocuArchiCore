## 1. Discovery and architecture

- [x] 1.1 Review Jira SCRUM-413 and inspect the current controller, DTO, model, service, repository and tests.
- [x] 1.2 Confirm affected repositories and physical routes.
- [x] 1.3 Confirm no new table, model, endpoint or repository is required.
- [x] 1.4 Review backend architecture rules and multi-repo context.
- [x] 1.5 Classify the change as an end-to-end correction of existing APIs.

## 2. Specification

- [x] 2.1 Replace the generated proposal with the verified scope.
- [x] 2.2 Define testable resolve, audit, update-integrity and error-contract requirements.
- [x] 2.3 Document decisions, rejected alternatives and risks.

## 3. Implementation

- [x] 3.1 Make resolve template ID/version nullable and expose `TemplateVersion`.
- [x] 3.2 Mark body audit fields obsolete while preserving JSON compatibility.
- [x] 3.3 Validate `defaulalias` and `usuarioid` independently in full-save.
- [x] 3.4 Preserve creator and template metadata during update.
- [x] 3.5 Reject document/context mismatch and unauthorized template changes before writing.
- [x] 3.6 Add sanitized editor document error catalog and requestId metadata.
- [x] 3.7 Propagate cancellation from controllers into modified services.
- [x] 3.8 Correct the existing editor repository/model mappings to the real `snake_case` MySQL columns found by the live E2E.

## 4. Tests

- [x] 4.1 Update controller tests for trusted claims and status mapping.
- [x] 4.2 Add full-save service tests for partial template, rollback, trusted actor and update preservation.
- [x] 4.3 Add resolve service tests for initial/existing template metadata and partial-pair rejection.
- [x] 4.4 Add camelCase serialization contract coverage.
- [x] 4.5 Execute the complete build and focal test suite.
- [x] 4.6 Execute the real API/MySQL E2E for resolve, create, reload, update and final reload.
- [x] 4.7 Verify commit, physical persistence, rollback, trusted audit fields, authentication and fixture cleanup; emit transaction and QA evidence.

## 5. Documentation

- [x] 5.1 Create the canonical SCRUM-413 technical documentation and link historical resolve/full-save documents.
- [x] 5.2 Document API contracts, functions, security, errors, observability, tests, risks and frontend integration.
- [x] 5.3 Add sequence/component diagrams and code traceability.

## 6. Review and delivery

- [x] 6.1 Run backend architecture review and record commit-bound evidence.
- [x] 6.2 Commit and publish only the repositories with functional diffs. The real E2E added functional diffs in DTOs, Models, Repository and Core. <!-- opsxj:post-publish -->
- [x] 6.3 Complete the publish flow, verify all CI/PRs, transition Jira to review and report residual risks. PRs 183, 128, 195 and 663 merged with green CI; Jira transitioned to `En revisión`. <!-- opsxj:post-publish -->
