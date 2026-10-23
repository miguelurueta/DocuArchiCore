## Context

Existing opsxj loads Jira settings and credentials, and provides implementation orchestration. Its generic REST helper retries mutations after transient failures; that behavior is unsuitable for issue creation. Temporary scripts demonstrated sprint-name and description limits, ambiguous destinations, and the need for readback. See proposal.md.

## Goals / Non-Goals

Goals: operator-controlled file/folder publication, generated plans, explicit dependency graphs, managed description updates, resumable journaling and sanitized errors.
Non-goals: infer architecture from prose; launch sprints; delete/rollback remote tickets; automatically run CI/Git/OpenSpec implementation; certify prompt semantics; publish live test tickets.

## Decisions

- D1: A thin PowerShell entry delegates through opsxj, reusing Get-JiraAuthContext and Get-ToolConfig, then invokes a Node built-in-only module. Credentials travel through temporary child environment variables, never argv/state/output. Existing command preflight remains unchanged; batch has isolated preflight and locking.
- D2: Paths are the normal input. Explicit CLI options or folder configuration supply destination; missing inputs fail with an actionable message, without interactive selection or fuzzy name matching. Optional `.opsxj-batch.json` supplies defaults/group overrides; optional `<!-- opsxj: { ... } -->` declares prompt ID, annexes and dependencies. README, 00 contracts and non-Markdown files are excluded from folder discovery; recursion is opt-in. No numeric dependency inference.
- D3: Plan stores exact ADF, source hashes, target IDs, before snapshots, graph and integrity digest under ignored `.opsxj/jira-batch`. Apply/resume require unchanged sources and plan. Credentials and raw error bodies never persisted. A host+project+source identity is stable across runs; moving published files requires an explicit stable metadata ID. Rebinding an already mapped identity to another ticket is rejected.
- D4: Repository-wide exclusive local lock covers mutations/mapping updates. Atomic JSON replacement and intent-before-write journals preserve recovery. Existing orchestration state schema is not reused. A crash lock is not automatically stolen; operator checks owner and removes only stale lock. Separate machines are not distributed-lock safe: use one publication workspace per target batch.
- D5: Jira calls are injected for tests. Production transport times out, rejects redirects and only retries GET on transient responses. Any uncertain POST/PUT is reconciled by remote reads; a missing result after ambiguous creation stays uncertain, never blindly re-created. Search is eventually consistent, so zero results cannot prove failed creation. No exactly-once promise.
- D6: New issues contain a marked managed description block. Updates preserve nodes outside the block and all other fields; planning captures full description+updated, apply checks again. Existing explicit ticket can be adopted by appending the block, never replacing existing prose. Folder updates require prior mapping. Manual edits inside the block conflict. Jira has no verified compare-and-swap here: final readback detects differences, but a concurrent edit between check and PUT is a documented residual risk; serialize publication with editors.
- D7: Names/size/fields/assignee/sprint/links validated before writes. Unknown required create fields fail rather than guess. No truncation: oversized descriptions require fewer explicitly chosen annexes. Sprint creation requires explicit flag and board; created sprints remain future. Group settings resolve to IDs. External dependency edges must be explicit, same project and checked for reachable cycles before linking. Internal links created after all issue identities are known.
- D8: Backend auto review invokes existing prompt-review and rejects both blockers and majors, regardless of exit PASS. Frontend/manual review requires a recorded review note and never claims backend validation. This is tooling, apiErrorReview is not_applicable: no application API/error contract changes.
- D9: Explicit `update KEY file --adopt-existing` may replace a previously published source paragraph and contiguous prompt code blocks with a managed block. It requires unique exact relative path, published SHA256 matching current source bytes, and complete concatenated text matching after CRLF normalization. All outside nodes are preserved. Ambiguous references, rich inline content, existing managed markers, extra annexes and source changes fail closed. This mode adopts an unchanged published prompt; it does not infer an older version of an edited file. Mapping is saved only after application and readback. Normal update without this flag keeps D6 append behavior for an unmanaged ticket.

## Risks / Trade-offs

- Jira eventual consistency/partial failures → per-operation intent, reconciliation and manual resolution when uncertain; no automatic deletes.
- Cross-machine concurrency → unsupported shared writers; one publisher workspace plus remote prechecks, explicit limitation.
- Large folders → bounded file count/bytes, paginated queries and scoped reads; no complete project description dump.
- Prompt classification → deterministic filename/metadata discovery and review table; explicit files supported, excluded files reported.
- No SCRUM assigned for this implementation → keep change-scoped documentation/evidence in OpenSpec, do not invent a ticket. Link a real SCRUM folder if later assigned.

## Migration Plan

Add command/module/tests without changing existing command behavior. Existing temporary-script publications are not automatically imported; explicit update binds a ticket and appends a managed section. Rollback removes CLI entry/module while retaining journals and remote resources; never delete tickets. Local tests use a fake repository; optional live verify is read-only and operator invoked.
