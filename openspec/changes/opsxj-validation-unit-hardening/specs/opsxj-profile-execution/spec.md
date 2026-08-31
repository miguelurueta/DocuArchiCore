## Purpose

Make selected CI validation profiles reproducible, isolated and diagnostically
useful, while keeping ticket-focused verification separate from global regression.

## ADDED Requirements

### Requirement: Every selected profile has deterministic bootstrap
CI SHALL provision every selected runtime from its lockfile before executing
that profile. The Node E2E profile SHALL run `npm ci` in `Tools/e2e-agent`
using its committed lockfile before any Node test command.

#### Scenario: Fresh CI runner executes Node E2E
- **WHEN** the `e2e-node` profile is selected on a clean runner
- **THEN** dependencies are installed from `Tools/e2e-agent/package-lock.json`
- **AND** the test command runs without depending on pre-existing `node_modules`

#### Scenario: Dependency bootstrap fails
- **WHEN** a profile cannot restore its declared dependencies
- **THEN** CI records that profile as failed with its bootstrap failure code
- **AND** it does not misclassify the failure as a product test failure

### Requirement: Focal and global suites are distinct contracts
A pull request validation unit SHALL run only the focal test selectors declared
for that unit. Full cross-domain regression SHALL run in a separately named,
scheduled nightly workflow and SHALL not be reported as focal ticket validation.

#### Scenario: Ticket focal validation is selected
- **WHEN** a unit declares a focal service or E2E selector
- **THEN** CI runs only that selector and required build profiles
- **AND** unrelated OCR or other global regression tests are not executed by the focal profile

#### Scenario: Nightly regression detects an unrelated failure
- **WHEN** the scheduled global suite fails outside a ticket's selected scope
- **THEN** it reports the owning suite and selector separately
- **AND** it does not invalidate historical focal evidence for an unrelated ticket

### Requirement: CI emits per-profile results
Each selected profile SHALL produce a structured result containing profile ID,
scope, command class, status, duration, attempt count, failure code and next
action. The merge gate SHALL expose those results without collapsing them into
one undifferentiated failure.

#### Scenario: More than one profile fails
- **WHEN** independent selected profiles fail in the same run
- **THEN** CI collects and publishes each profile result
- **AND** the gate identifies whether the failure is bootstrap, build, focal E2E,
  global regression or tooling
