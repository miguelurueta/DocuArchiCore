## ADDED Requirements

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-405.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-405

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Detailed final technical flow
The implementation MUST deliver a technical flow diagram that corresponds to the final compiled code and covers Cliente, Controller, Service, Repository and Respuesta without inventing participants or behavior.

#### Scenario: Reviewer traces the successful operation
- **WHEN** a reviewer follows the main path in the technical flow
- **THEN** every block identifies the exact implemented class or interface, method, typed parameters and return, validations, security, business rules, repository filters and response result

#### Scenario: Reviewer traces conditional and error paths
- **WHEN** the implementation branches by authenticated context, permission, resource ownership, resolver result, scope or repository outcome
- **THEN** the diagram represents each implemented decision, alternative path and terminal HTTP status with its functional error code when one exists

#### Scenario: Documentation is reconciled at completion
- **WHEN** code, dependency injection and tests are finalized
- **THEN** the diagram is updated in the same change, references the supporting repository paths and contains no provisional or unverifiable implementation claims
