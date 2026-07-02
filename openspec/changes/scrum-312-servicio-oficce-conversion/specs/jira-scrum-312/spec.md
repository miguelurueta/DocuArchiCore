## ADDED Requirements

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-312.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-312

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Office document conversion policy
The system MUST convert Office documents only when the resolved Office profile requests a document output mode.

#### Scenario: Conversion disabled by profile
- **WHEN** `output_document_mode` is `none`
- **THEN** the Office conversion service does not generate PDF or PDF/A artifacts
- **AND** it returns `OFFICE_CONVERSION_DISABLED`

#### Scenario: PDF/A cannot be validated
- **WHEN** `output_document_mode` is `pdfa` and no PDF/A validator is available
- **THEN** the system returns `OFFICE_PDFA_UNAVAILABLE`
- **AND** it does not mark PDF/A as validated
- **AND** it writes a conversion manifest for audit

### Requirement: Office artifact retention policy
The system MUST resolve retention for Office artifacts without deleting failure diagnostics.

#### Scenario: Failure artifact retention
- **WHEN** a conversion failure log or stderr log is evaluated
- **THEN** the effective policy preserves the diagnostic artifact
- **AND** the artifact is not marked temporary

### Requirement: Office conversion dependency injection
The system MUST register Office conversion and retention services through the Document Processing DI extension.

#### Scenario: Document Processing DI registration
- **WHEN** `AddDocumentProcessing` is invoked
- **THEN** `IOfficeDocumentConversionService` is registered as scoped
- **AND** `IOfficeRetentionPolicyResolver` is registered as scoped
