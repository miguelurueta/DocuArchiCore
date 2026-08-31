## Purpose

Keep the orchestration lifecycle truthful after remote changes and leave every
archive with complete, measurable and non-misleading operational evidence.

## ADDED Requirements

### Requirement: Reconciliation projects remote truth idempotently
`opsxj:orchestrate:reconcile` SHALL obtain PR state, merge SHA/time, checks,
workflow evidence and dependency state from GitHub and project the results into
the change state and `sync.md`. Without `--write` it SHALL be read-only; with
`--write` it SHALL mutate only a changed projection and emit an auditable
before/after summary.

#### Scenario: Remote PR was merged outside the local flow
- **WHEN** GitHub reports a persisted PR as merged
- **THEN** reconciliation records its merge facts and advances the matching node
- **AND** `sync.md` and `orchestration-state.json` agree after the write

#### Scenario: Reconciliation sees no new remote fact
- **WHEN** the remote snapshot has the same semantic fingerprint as the
  persisted projection
- **THEN** `--write` makes no versioned file change
- **AND** it reports `unchanged` with the audit correlation ID

### Requirement: Archive has mandatory measured evidence
Every archive SHALL contain valid `operationalSnapshot.json` and
`flow-metrics.json` generated from lifecycle events and remote facts. Metrics
SHALL include planning, publication, dependency wait, CI, merge, evidence,
archive and Jira; each phase SHALL state a measured duration or an explicit
unavailable reason, plus retries and blocking-cause taxonomy where applicable.

#### Scenario: Archive is prepared by OPSXJ
- **WHEN** archive prepares its single archive commit
- **THEN** it includes the operational snapshot, complete flow metrics and the
  reconciled validation evidence
- **AND** archive CI rejects the commit if any mandatory artifact is absent or invalid

#### Scenario: Historical rule is no longer active
- **WHEN** `orchestrate:status` reports an archived change
- **THEN** gates that apply only to active publication are returned as `N/A`
- **AND** they do not turn an otherwise valid closed flow into `WARN`
