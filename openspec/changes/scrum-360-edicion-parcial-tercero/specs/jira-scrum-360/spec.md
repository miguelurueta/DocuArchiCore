## ADDED Requirements

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-360.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-360

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Partial edit detects real field changes
When editing a third-party/remitter record, the backend MUST compare the requested values against the current persisted values and MUST derive the set of fields that actually changed.

#### Scenario: Full payload with unchanged rule fields
- **GIVEN** the current third-party record has name, identification and email
- **AND** the edit request sends a full payload where only email is different
- **WHEN** the backend processes the edit
- **THEN** only the email field is considered modified
- **AND** unchanged name and identification fields are not treated as edited.

#### Scenario: Partial payload missing rule fields
- **GIVEN** the edit request sends only a non-rule field
- **WHEN** rules require other fields to build effective values
- **THEN** the backend uses current persisted values for missing fields
- **AND** does not infer that missing fields changed.

### Requirement: Rule evaluation is filtered by changed participant fields
The backend MUST evaluate a duplication or homonymy rule during edit only when at least one configured participant field of that rule is present in the real modified-field set.

#### Scenario: Email-only edit does not trigger name homonymy
- **GIVEN** email does not participate in the active enterprise-name homonymy rule
- **WHEN** a user edits only email
- **THEN** the backend does not return `TERCEROS_HOMONIMIA_REQUIERE_REVISION`
- **AND** the edit can persist if field-level validation passes.

#### Scenario: Email-only edit does not trigger identification duplicate
- **GIVEN** email does not participate in the active identification duplicate rule
- **WHEN** a user edits only email
- **THEN** the backend does not block by unchanged identification
- **AND** the current record is not considered a duplicate of itself.

#### Scenario: Name edit triggers homonymy
- **WHEN** a user edits the enterprise name to a value equivalent to another active third party
- **THEN** the backend evaluates the homonymy rule
- **AND** returns candidates requiring review unless valid homonymy confirmation is present.

#### Scenario: Identification edit triggers strong duplicate
- **WHEN** a user edits identification to a value already used by another active third party
- **THEN** the backend evaluates the strong duplicate rule
- **AND** blocks the edit according to the existing duplicate policy.

### Requirement: Composite rules use effective values
For composite rules, if at least one participant field changes, the backend MUST evaluate the rule using the effective value set: changed values from the request plus unchanged current values from the database.

#### Scenario: One participant field changes
- **GIVEN** a composite rule uses name and identification
- **WHEN** only name changes
- **THEN** the rule is evaluated using the new name and current identification
- **AND** the same-record id is excluded from candidates.

### Requirement: Edit validation remains backend-owned
The frontend MUST NOT be trusted as the source of truth for which fields changed.

#### Scenario: Frontend marks a field as changed incorrectly
- **WHEN** the frontend sends a complete payload or any client-side change marker
- **THEN** the backend still compares against the persisted record
- **AND** rule evaluation is based on backend-detected differences.

### Requirement: Observability for selective rule evaluation
The backend MUST expose safe diagnostic evidence for edit field-change detection and rule filtering without logging sensitive values.

#### Scenario: Edit rules are filtered
- **WHEN** an edit request is processed
- **THEN** logs or test evidence can show `requestId`, `usuarioId`, `idScript`, `idRegistro`, changed-field count, evaluated-rule count, skipped-rule count, `durationMs`, `errorCode` and `metaStatus`
- **AND** logs do not expose tokens, passwords, connection strings, SQL sensitive text or full sensitive field values.
