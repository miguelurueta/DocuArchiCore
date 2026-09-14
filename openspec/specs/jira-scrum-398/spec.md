# jira-scrum-398 Specification

## Purpose
TBD - created by archiving change scrum-398-calculo-retencion-instrmentos. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-398.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-398

### Requirement: RQ-02 Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: RQ-03 Live end-to-end verification of retention calculation

The change MUST include and execute a versioned live E2E runner against an
authorized running instance of `DocuArchi.Api`, using real JWT authentication
and real configured retention data. Inventory, dry-run, mocked HTTP, in-memory
controller tests and skipped tests MUST NOT count as E2E acceptance evidence.

#### Scenario: TRD configured retention is calculated end to end
- **WHEN** the live runner requests retention for an existing TRD instrument, series/subseries and valid base date with configured management and central retention
- **THEN** the HTTP response succeeds, conforms to `AppResponses<InstrumentoArchivisticoRetencionDto>`, and returns management and central dates derived from the real configuration

#### Scenario: TVD does not invent management retention
- **WHEN** the live runner requests retention for an existing TVD case whose legacy configuration only calculates central retention
- **THEN** the response returns the configured central date and leaves management retention null

#### Scenario: Missing configuration is reported end to end
- **WHEN** the live runner requests a valid instrument and series/subseries combination without retention configuration
- **THEN** the API returns the documented warning or functional error and does not invent dates

#### Scenario: Invalid base date is rejected end to end
- **WHEN** the live runner sends an invalid `fechaBase`
- **THEN** the API returns the documented functional error with `requestId`, `Code`, `UserMessage` and `metaStatus`, without an unexpected 500 response

#### Scenario: Missing series is rejected end to end
- **WHEN** the live runner requests an identifier confirmed not to exist in the authorized environment
- **THEN** the API returns the documented functional error with `requestId`, `Code`, `UserMessage` and `metaStatus`, without an unexpected 500 response

#### Scenario: Anonymous access is rejected
- **WHEN** the endpoint is called without a JWT
- **THEN** the API rejects the request with the documented authorization status

#### Scenario: Sanitized evidence is retained
- **WHEN** the live E2E suite finishes
- **THEN** it writes JSON/HTML evidence containing scenario outcomes, HTTP status, requestId, error contract and durations without credentials, JWT, connection strings or sensitive SQL

### Requirement: RQ-04 Implementation guide remains authoritative

The implementation MUST use `implementation-guide.md` as mandatory context for
the HTTP and internal entry points, validation, correlation, security, business
rules, repository filters, error mapping and verification of SCRUM-398.

#### Scenario: Implementation starts
- **WHEN** a developer begins an implementation task for SCRUM-398
- **THEN** the affected code and tests follow the flow, boundaries and invariants documented in `implementation-guide.md`

#### Scenario: Implementation discovers a different real contract
- **WHEN** legacy or database inspection proves that a proposed signature, filter, table, column or rule differs from the guide
- **THEN** the design, specification and implementation guide are updated and validated before that divergence is implemented

#### Scenario: Retention is consumed internally
- **WHEN** another backend service needs the retention calculation
- **THEN** it consumes `IInstrumentoArchivisticoRetencionService` through DI with resolved alias, usuarioId and requestId rather than invoking the controller

#### Scenario: HTTP user lacks manager permission
- **WHEN** an authenticated user with valid business context calls the endpoint without `GA_MANAGER_GESTION`
- **THEN** the calculation does not reject the request solely because that permission is absent

#### Scenario: Request correlation is propagated
- **WHEN** a request crosses the HTTP boundary
- **THEN** a validated or server-generated requestId is identical in the response header, `AppResponses.meta.RequestId` and structured logs

#### Scenario: Final technical documentation is delivered
- **WHEN** SCRUM-398 is ready for architectural review and publication
- **THEN** `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-398-instrumentos-calculo-retencion/03-Flujo-Tecnico-Detallado.md` contains the approved end-to-end flow updated with the actual implemented classes, methods, parameters, validations, security decisions, repository filters, business branches and HTTP errors

