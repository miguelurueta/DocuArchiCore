## 1. Specification and state contract

- [x] 1.1 [S] Define immutable dependency requirements and failure scenarios. Área/archivos: `specs/jira-scrum-383/spec.md`. Origen: D-01, RQ-01. Verificación: `openspec.cmd validate scrum-383-resolucion-inmutable --strict` accepts every scenario.
- [x] 1.2 [S] Document the ticket input table, state 1.1, legacy migration, and sync projection. Área/archivos: `design.md`. Origen: D-02, D-03, RQ-02, RQ-03, RQ-05. Verificación: design contains no secret-bearing field and declares the reconstruction boundary.

## 2. Immutable resolution implementation

- [x] 2.1 [M] Parse and validate explicit dependency declarations against canonical catalog repositories. Área/archivos: `Tools/jira-open/opsxj.ps1`. Origen: D-02, RQ-03. Verificación: duplicate, noncanonical, and invalid-selection inputs fail with a machine-readable `OPSXJ_DEPENDENCY_*` code.
- [x] 2.2 [M] Resolve authorized merged-base or declared-PR SHA entries without PR-name inference. Área/archivos: `Tools/jira-open/opsxj.ps1`. Origen: D-02, RQ-01, RQ-03. Verificación: mocked GitHub responses produce one 40-hex entry per declared dependency and reject missing SHA or inaccessible permissions.
- [x] 2.3 [M] Add state schema 1.1, in-memory 1.0 compatibility, and deterministic sync projection. Área/archivos: `Tools/jira-open/opsxj.ps1`. Origen: D-03, RQ-02, RQ-05. Verificación: new state has `dependencyResolution`; a legacy state is read without rewriting its file.
- [x] 2.4 [M] Defer `Invoke-New` publication and reorder `Invoke-OrchestrateNew` after state persistence. Área/archivos: `Tools/jira-open/opsxj.ps1`. Origen: D-01, RQ-01. Verificación: state/sync validation occurs before the only coordinator commit, push, PR, and Jira lifecycle action.
- [x] 2.5 [S] Remove satellite execution-context preparation from `orchestrate:new` and emit the reconstruct next action. Área/archivos: `Tools/jira-open/opsxj.ps1`. Origen: D-04, RQ-04. Verificación: no `Resolve-OrchestratedRepoExecutionContext` call is reachable from `Invoke-OrchestrateNew`.

## 3. Focused regression tests

- [x] 3.1 [M] Cover successful resolution, publication ordering, and byte-stable retry. Área/archivos: `Tools/jira-open/test-opsxj-orchestration-state.ps1`. Origen: D-01, D-03, RQ-01, RQ-02. Verificación: focused PowerShell test passes with one coordinator PR.
- [x] 3.2 [M] Cover ambiguous PRs, invalid remotes, missing SHA, and denied remote reads without external side effects. Área/archivos: `Tools/jira-open/test-opsxj-orchestration-state.ps1`. Origen: D-02, RQ-01, RQ-03. Verificación: each fixture reports its corrective code and leaves no state/PR/Jira transition.
- [x] 3.3 [S] Assert new orchestration leaves busy and clean satellite checkouts untouched. Área/archivos: `Tools/jira-open/test-opsxj-orchestrate-worktree-flow.ps1`, `Tools/jira-open/test-opsxj-orchestrate-publish-flow.ps1`. Origen: D-04, RQ-04. Verificación: no worktree metadata or satellite branch change exists after `orchestrate:new`.

## 4. Evidence

- [x] 4.1 [S] Run strict OpenSpec validation and all focused OPSXJ regression tests. Área/archivos: change artifacts and `Tools/jira-open/test-opsxj-*.ps1`. Origen: RQ-01 through RQ-05. Verificación: all listed commands exit 0.
- [x] 4.2 [S] Record implementation, test evidence, and residual administrative constraints. Área/archivos: `design.md`, `tasks.md`. Origen: D-01 through D-04, RQ-01 through RQ-05. Verificación: task checklist and final handoff name changed files, commands, and risks.
