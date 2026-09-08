## 1. Discovery and design baseline

- [x] 1.1 [S] Confirm SCRUM-386 is a coordinator-only CI/OPSXJ change with no business API or data model. Área/archivos: `openspec/changes/scrum-386-plan-ci-atestacion/`. Origen: D-01, RQ-01. Verificación: Jira prompt, orchestration state and repository impact classify satellites as `traceability_only`.
- [x] 1.2 [S] Regenerate/check the multi-repo workspace context and verify the seven-repository manifest topology. Área/archivos: `Tools/jira-open/workspace-reconstruct.ps1`, `openspec/context/multi-repo-context.md`. Origen: D-03, RQ-01. Verificación: `npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -NonInteractive` completes without publishing a change.
- [x] 1.3 [S] Record that no table, Controller, DTO, Model, Service, Repository or DI registration is applicable. Área/archivos: `design.md`. Origen: D-01, RQ-01. Verificación: Scope and non-scope section names the exclusions.
- [x] 1.4 [S] Read the backend architecture review standard and preserve OPSXJ constraints as non-applicable API checks. Área/archivos: `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`, `openspec/context/OPSXJ_BACKEND_RULES.md`. Origen: D-01, RQ-01. Verificación: design and technical documentation state the tooling-only boundary.

## 2. Requirements and execution plan

- [x] 2.1 [M] Replace the scaffolded specification with deterministic-plan, immutable-snapshot, profile, attestation and concurrency requirements. Área/archivos: `specs/jira-scrum-386/spec.md`. Origen: D-01, D-02, D-03, D-04, D-05, RQ-02–RQ-06. Verificación: every requirement has a testable scenario.
- [x] 2.2 [M] Complete the design decisions, single-repo PR composition strategy, scope and verification plan. Área/archivos: `design.md`. Origen: D-01–D-05, RQ-01–RQ-06. Verificación: strategy is `single_repo`, final integration PR and reconstruct policy are explicit.
- [x] 2.3 [M] Replace generic implementation checklist entries with atomic tasks and requirement traceability. Área/archivos: `tasks.md`. Origen: D-01–D-05, RQ-01–RQ-06. Verificación: each remaining task identifies one deliverable, area, origin and primary verification.

## 3. Validation plan classifier

- [x] 3.1 [M] Add a reusable deterministic validation-plan generator with explicit base/head SHA and changed-path inputs. Área/archivos: `Tools/jira-open/ci-validation-plan.ps1`. Origen: D-01, D-02, RQ-02. Verificación: JSON includes normalized identity, profiles, required checks, reasons and `blocked` state without leaking paths or credentials.
- [x] 3.2 [M] Classify full PR snapshots, reliable push ranges and the post-snapshot evidence allowlist. Área/archivos: `Tools/jira-open/ci-validation-plan.ps1`, `Tools/jira-open/multirepo-contracts.ps1`. Origen: D-02, D-03, RQ-02, RQ-03. Verificación: functional changes create a new unit; allowlisted paths require compatible remote evidence; incomplete inputs remain blocked.
- [x] 3.3 [S] Extend the CLI compatibility wrapper to return plan fields through JSON and `GITHUB_OUTPUT`. Área/archivos: `Tools/jira-open/ci-pr-validation.ps1`. Origen: D-01, D-04, RQ-02. Verificación: existing metadata guard validation remains supported and workflow-facing outputs include plan state/unit/checks.
- [x] 3.4 [S] Pin the implementation snapshot to the exact seven-repository manifest used by the new CI plan. Área/archivos: `openspec/changes/scrum-386-plan-ci-atestacion/build-manifest.json`. Origen: D-03, RQ-02, RQ-03. Verificación: `multirepo-manifest.ps1 validate` accepts the manifest and its coordinator SHA is the functional implementation commit.

## 4. CI workflows and remote attestation

- [x] 4.1 [M] Replace PR range detection with explicit base/head diff collection and persist the normalized plan between workflow jobs. Área/archivos: `.github/workflows/multirepo-backend-build.yml`. Origen: D-02, D-04, RQ-02, RQ-06. Verificación: PR path contains no `github.event.before`; plans use the same classifier invocation and all events retain a visible gate.
- [x] 4.2 [M] Split lightweight-gate and heavy-validation concurrency domains. Área/archivos: `.github/workflows/multirepo-backend-build.yml`, `.github/workflows/reusable-multirepo-backend-build.yml`. Origen: D-04, RQ-06. Verificación: gate keys by PR/ref and heavy execution keys by `validationUnitId` without cancelling an evidence event's unit.
- [x] 4.3 [M] Consume the serialized plan through the canonical local validator and generate a remote attestation only after required checks succeed. Área/archivos: `.github/workflows/reusable-multirepo-backend-build.yml`, `Tools/jira-open/ci-validate.ps1`. Origen: D-05, RQ-04, RQ-05. Verificación: artifact JSON has remote origin, run ID, commands, conclusion and exact materialized heads; blocked/failed paths do not upload success evidence.

## 5. Focused regression coverage

- [x] 5.1 [M] Add deterministic classifier tests for PR open/synchronize/reopen, push, missing PR `before`, profile union and invalid inputs. Área/archivos: `Tools/jira-open/test-ci-pr-validation.ps1`. Origen: D-01, D-02, RQ-02, RQ-04. Verificación: focused PowerShell test exits zero and asserts `blocked` rather than false green.
- [x] 5.2 [M] Add attestation reuse tests for compatible evidence, incompatible evidence and a later functional change. Área/archivos: `Tools/jira-open/test-ci-pr-validation.ps1`, `Tools/jira-open/fixtures/multirepo-contracts/`. Origen: D-03, D-05, RQ-03, RQ-05. Verificación: only matching successful remote evidence reuses a unit.
- [x] 5.3 [S] Assert workflow structure for PR SHA handling, plan handoff, artifact publication and independent concurrency groups. Área/archivos: `Tools/jira-open/test-ci-pr-validation.ps1`. Origen: D-04, D-05, RQ-05, RQ-06. Verificación: focused test reads both YAML workflows and validates required tokens/absence of deprecated PR range handling.

## 6. Documentation, validation and review

- [x] 6.1 [M] Document plan fields, attestation lifecycle, commands, workflow behavior and future branch-protection prerequisites. Área/archivos: `Docs/Architecture/Opsxj/Core/SCRUM-386-plan-ci-atestacion/`. Origen: D-01–D-05, RQ-01–RQ-06. Verificación: documentation covers use, contracts, observability, tests and residual risks without secrets.
- [x] 6.2 [S] Run strict OpenSpec validation and focused OPSXJ contract/classifier suites. Área/archivos: `openspec/changes/scrum-386-plan-ci-atestacion/`, `Tools/jira-open/`. Origen: D-01–D-05, RQ-01–RQ-06. Verificación: `openspec.cmd validate scrum-386-plan-ci-atestacion --strict`, `opsxj:test-ci-pr-validation` and contract tests pass.
- [x] 6.3 [M] Record an architecture review tied to the final implementation HEAD and resolve blocking findings. Área/archivos: `openspec/changes/scrum-386-plan-ci-atestacion/architecture-review.json`. Origen: D-01–D-05, RQ-01–RQ-06. Verificación: review result is approved, sanitized and references final commit SHA.
- [x] 6.4 [M] Validate documentation-only reconciliation and archive PRs through an isolated `docs` unit, including archived-manifest resolution. Área/archivos: `ci-validation-plan.ps1`, both multi-repo workflows and `test-ci-pr-validation.ps1`. Origen: D-03–D-06, RQ-03–RQ-05. Verificación: the focused suite proves a documentation-only PR is validated rather than skipped, and the workflow structure resolves archived manifests.
- [x] 6.5 [S] Publish only after review and all OpenSpec tasks are complete. Área/archivos: OPSXJ flow. Origen: D-04, D-05, RQ-05, RQ-06. Verificación: publicación funcional verificada en PR #529 (CI remoto/atestación exitosa), ajuste de política y reconciliación en PR #530 (checks exitosos), y archivo validado/mergeado en PR #531; Jira `Finalizado` y repositorio restaurado a `PRIVATE`. <!-- opsxj:post-publish -->
