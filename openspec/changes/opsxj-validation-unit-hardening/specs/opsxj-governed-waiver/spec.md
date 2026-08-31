## Purpose

Provide a tightly controlled exception path for merge policy while preserving
private repository visibility and an auditable explanation for every exception.

## ADDED Requirements

### Requirement: Merge waiver is explicit, bounded and verifiable
The only allowed CI exception SHALL be a versioned waiver bound to one pull
request number, head SHA, failing check IDs and failure codes. It SHALL include
reason, substitute evidence, authorized approver, creation time and expiration.
The merge policy gate SHALL succeed only when all normal requirements pass or a
valid waiver explicitly allows the observed failure category.

#### Scenario: Approved waivable external failure
- **WHEN** a permitted profile failure has a non-expired waiver matching the PR,
  head SHA and failure code
- **THEN** the merge policy gate reports `WAIVED` with the waiver identifier
- **AND** the original failed check remains visible in GitHub

#### Scenario: Waiver is stale, mismatched or forbidden
- **WHEN** a waiver is expired, targets another commit, lacks an authorized
  approval or attempts to waive a non-waivable integrity/security/build rule
- **THEN** the merge policy gate fails
- **AND** no merge authorization is granted

### Requirement: CI capacity preserves repository privacy
OPSXJ SHALL use approved private GitHub Actions capacity or an approved isolated
self-hosted runner with least-privilege repository-read access. It SHALL not
change a repository's visibility to obtain CI capacity.

#### Scenario: Private CI capacity is unavailable
- **WHEN** the selected runner or approved quota is unavailable
- **THEN** the flow returns an actionable capacity failure without changing any
  repository visibility
- **AND** no public/private restoration operation is attempted
