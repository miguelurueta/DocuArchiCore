# jira-scrum-326 Specification

## Purpose
TBD - created by archiving change scrum-326-correcion-modulo-radicado-tipo-modulo-ra. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-326.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-326

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Canonical audit module for radicacion Q07
The system MUST persist `MODULO_REGISTRO = RADICACION` in Q07 for radicacion entrante regardless of the functional plantilla modality.

#### Scenario: Simplified radicacion modality
- **WHEN** `Descripcion_tipo_radicacion` is `RADICACION SIMPLIFICADA`
- **THEN** the service keeps the description as functional configuration
- **AND** the repository receives `moduloRegistro = RADICACION`

#### Scenario: Internal radicacion modality
- **WHEN** `Descripcion_tipo_radicacion` is `RADICACION INTERNA`
- **THEN** Q07 MUST not receive `RADICACION INTERNA` as `MODULO_REGISTRO`
- **AND** Q07 MUST use `RADICACION`

#### Scenario: Public radicacion modality
- **WHEN** `Descripcion_tipo_radicacion` is `RADICACION PUBLICA`
- **THEN** Q07 MUST not receive `RADICACION PUBLICA` as `MODULO_REGISTRO`
- **AND** Q07 MUST use `RADICACION`

### Requirement: Defensive normalization for radicacion aliases
The audit module catalog MUST normalize radicacion modality aliases to the canonical audit module while preserving strict validation for non-radicacion modules.

#### Scenario: Aliases without accents
- **WHEN** the catalog receives `RADICACION SIMPLIFICADA`, `RADICACION INTERNA`, or `RADICACION PUBLICA`
- **THEN** it MUST normalize the value to `RADICACION`

#### Scenario: Aliases with accents
- **WHEN** the catalog receives `RADICACIÓN SIMPLIFICADA`, `RADICACIÓN INTERNA`, or `RADICACIÓN PUBLICA`
- **THEN** it MUST normalize the value to `RADICACION`

#### Scenario: Non-radicacion module in Q07 builder
- **WHEN** the Q07 log builder receives `WORKFLOW`, `DOCUARCHI`, or `PRODUCCION`
- **THEN** it MUST reject the value and not emit a radicacion log field

### Requirement: Public API and frontend compatibility
The fix MUST NOT change the public endpoint contract or require frontend to send audit module data.

#### Scenario: Frontend request remains unchanged
- **WHEN** frontend calls `POST /api/radicacion/registrar-entrante?tipoModuloRadicacion=1`
- **THEN** it MUST NOT send `ModuloRegistro` or `MODULO_REGISTRO`
- **AND** backend MUST derive the audit module internally

