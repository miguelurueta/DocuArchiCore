# jira-scrum-300 Specification

## Purpose
TBD - created by archiving change scrum-300-servicio-ocr-modelo-dtos. Update Purpose after archive.
## Requirements
### Requirement: OCR configuration persistence model
The system MUST define auditable persistence for OCR engines, profiles, prepared jobs and artifacts using the `ra_ocr_*` table family.

#### Scenario: DDL defines ra_ocr tables
- **WHEN** the SCRUM-300 SQL is reviewed
- **THEN** it defines `ra_ocr_engine_config`, `ra_ocr_profile_config`, `ra_ocr_job` and `ra_ocr_artifact`
- **AND** `ra_ocr_job` includes `selected_config_json`
- **AND** profile configuration includes PDF/PDF-A policy columns

### Requirement: OCR configuration resolver
The system MUST resolve OCR configuration from active `ra_ocr_*` records and fall back to `RespuestaHistoricalOcrOptions` when no valid DB profile/engine exists.

#### Scenario: Active DB profile resolves
- **GIVEN** an active profile and active engine match source kind and extension
- **WHEN** `IOcrConfigurationResolver.ResolveAsync` is called
- **THEN** it returns `Success=true`
- **AND** `UsedFallback=false`
- **AND** the snapshot preserves provider, profile and PDF/PDF-A policy

#### Scenario: Missing DB profile falls back
- **GIVEN** no active compatible profile exists
- **WHEN** `IOcrConfigurationResolver.ResolveAsync` is called
- **THEN** it returns fallback configuration from `RespuestaHistoricalOcrOptions`
- **AND** `UsedFallback=true`
- **AND** the fallback reason is reported

#### Scenario: Prepared job stores snapshot
- **WHEN** `IOcrConfigurationResolver.CreatePreparedJobAsync` is called
- **THEN** it creates `ra_ocr_job` in `prepared` state
- **AND** persists the selected configuration snapshot as JSON
- **AND** does not execute OCR real

### Requirement: No public OCR API
SCRUM-300 MUST NOT expose a public OCR controller or frontend contract.

#### Scenario: OCR remains internal
- **WHEN** the change is reviewed
- **THEN** there is no new OCR controller in `DocuArchi.Api/Controllers`
- **AND** frontend documentation states that no direct UI consumption applies

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Implementation follows backend rules
- **WHEN** SCRUM-300 is reviewed
- **THEN** repositories use `DapperCrudEngine` and `QueryOptions`
- **AND** DI registration is modular
- **AND** tests and technical documentation are present

