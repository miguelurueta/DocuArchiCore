## ADDED Requirements

### Requirement: Orchestration creation uses persisted phase contracts
The system SHALL separate discovery, proposal, application, publication,
reconciliation and archive into explicit phase contracts. A phase SHALL accept
only the persisted output of its predecessor and SHALL be safely retryable.

#### Scenario: Operator starts a new multi-repository ticket
- **WHEN** the operator executes the creation workflow
- **THEN** discovery persists the ticket snapshot, repository impact graph and
  decision fingerprint before proposal or repository mutation
- **AND** later phases do not repeat discovery questions or reinterpret an
  already approved impact plan

### Requirement: Repository hygiene rejects undeclared gitlinks
The orchestration preflight SHALL fail when the index contains a gitlink without
a matching declared submodule configuration, except for an explicitly approved
repository contract.

#### Scenario: Residual temporary gitlink is present
- **WHEN** preflight detects a gitlink under a temporary path without an entry
  in `.gitmodules`
- **THEN** it fails with a repository-hygiene failure code before cleanup or CI
- **AND** it identifies the exact tracked path for safe remediation
