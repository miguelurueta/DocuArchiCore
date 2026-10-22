# jira-scrum-429 Specification

## Purpose
TBD - created by archiving change scrum-429-expediente-actualizar-detalle. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Complete persisted detail
The existing GET MUST project and map all 31 declared properties from the documented sources without adding a parallel public DTO.

#### Scenario: Populated record
- **WHEN** a representative persisted record contains distinct values for every field
- **THEN** the serialized HTTP response matches SQL property by property, including the twelve previously omitted fields

#### Scenario: Existing properties
- **WHEN** the corrected detail is returned
- **THEN** all existing JSON names and types remain unchanged

### Requirement: RQ-02 Preserve absence and public state
The GET MUST preserve legitimate null values and MUST read estadoPublico from its persisted NOT NULL column without substituting CLR defaults.

#### Scenario: Real nulls
- **WHEN** optional persisted fields are null
- **THEN** the response preserves null without zero, current date or catalog defaults

#### Scenario: Public state
- **WHEN** separate fixtures persist zero and a permitted nonzero public state
- **THEN** each response exposes the corresponding exact integer

### Requirement: RQ-03 Use catalog type identity
The detail MUST use RA_TIP_EXPE_ID_TIPO_EXPEDIENTE as idTipoExpediente, consistently with the verified FK, write path and edit-model.

#### Scenario: Different legacy columns
- **WHEN** TIPO_EXPEDIENTE and the catalog FK have distinguishable values
- **THEN** the GET returns the catalog FK value and selection retains its existing state rule

#### Scenario: Missing catalog identity
- **WHEN** the catalog FK is null
- **THEN** the detail returns null without falling back to TIPO_EXPEDIENTE

### Requirement: RQ-04 Resolve organization deterministically
Organization resolution MUST use the area relationship and return an ID only for exactly one distinct positive candidate, sharing the read rule with edit-model.

#### Scenario: Unique organization
- **WHEN** one valid organization is related to the area
- **THEN** detail and edit-model return the same organization

#### Scenario: Missing or ambiguous organization
- **WHEN** no candidate or multiple distinct positive candidates are supplied in an isolated defensive test
- **THEN** detail returns idOrganigrama null without selecting an arbitrary row or treating the expediente as nonexistent

#### Scenario: Organization query failure
- **WHEN** the relation query fails
- **THEN** the API returns its existing public read error with contextual safe diagnostics

### Requirement: RQ-05 Preserve version semantics
The GET MUST use the single existing version algorithm through a dependency-compatible shared implementation, without exposing fecha_registro or altering edit validation.

#### Scenario: Registration date exists
- **WHEN** detail and edit-model read the same unchanged registration date
- **THEN** their rowVersion tokens are identical and use the same precision without timezone conversion

#### Scenario: Registration date absent
- **WHEN** fecha_registro is null
- **THEN** detail returns rowVersion null and edit-model/edit retain their existing missing-version protection

### Requirement: RQ-06 Read only and preserve security boundaries
The GET MUST retain authentication, authenticated alias, ID filtering and public signatures, and MUST NOT write business data, audit, XML or version state.

#### Scenario: Authenticated lookup
- **WHEN** an authorized test identity requests a positive ID
- **THEN** the repository uses the authenticated alias and exact ID filter

#### Scenario: No token
- **WHEN** a request omits a valid JWT
- **THEN** authentication rejects it before business lookup

#### Scenario: No side effects
- **WHEN** repeated detail requests complete or fail
- **THEN** SQL values and business counts, registration date, audit and XML snapshots remain unchanged

### Requirement: RQ-07 Compatible safe diagnostics
The GET MUST apply ERR-01 through ERR-08, preserving existing message semantics, public codes and HTTP statuses while providing available sanitized technical context in meta.Metadata and correlated logs.

#### Scenario: Known provider failure
- **WHEN** a real isolated query fails with a classifiable provider error
- **THEN** HTTP remains 400 with EXPEDIENTE_READ_FAILED, safe operation context and the same RequestId as the log

#### Scenario: Unknown cause and failed result
- **WHEN** a test supplies an unknown exception or Success=false without an exception
- **THEN** the original available cause is preserved internally, public details do not invent a cause and no raw provider message escapes

#### Scenario: Production without Console
- **WHEN** the HTTP host runs in Production without a Console logger
- **THEN** the response still contains safe available diagnostic context and a captured structured event is correlated

#### Scenario: Hostile input
- **WHEN** nested cause text contains secrets, paths or document content including beyond the truncation boundary
- **THEN** neither serialized HTTP nor captured logger arguments expose that content

#### Scenario: Existing statuses
- **WHEN** invalid ID, missing record and successful record are requested
- **THEN** responses remain 400 EXPEDIENTE_ID_INVALID, 404 EXPEDIENTE_NOT_FOUND and 200 OK respectively

### Requirement: RQ-08 Reusable real verification
Verification MUST reuse existing infrastructure and include real SQL projection, serialized HTTP and a complete authenticated E2E comparison rather than relying only on fabricated DTOs.

#### Scenario: Complete E2E
- **WHEN** the corrected API reads a representative isolated MySQL schema using a real JWT
- **THEN** every declared field is compared to SQL and before/after snapshots prove read-only behavior

#### Scenario: Regression consumers
- **WHEN** existing selection, search, edit-model and React normalization tests run against the changed behavior
- **THEN** existing semantics remain valid and only obsolete incomplete-detail assertions are replaced with stronger source-based assertions

#### Scenario: Unavailable environment
- **WHEN** a required real test cannot run
- **THEN** the result is recorded as blocked or skipped with the exact reason and acceptance is not declared passed

### Requirement: RQ-09 Own implementation documentation
SCRUM-429 MUST have its own technical documentation folder and evidence, with focused updates and cross-references to the existing SCRUM-394 endpoint manual and SCRUM-402 shared edit behavior.

#### Scenario: Implementation dossier
- **WHEN** a reviewer opens the SCRUM-429 folder
- **THEN** requirements, changed functions, complete field sources, error code meanings, test evidence and limitations are discoverable

#### Scenario: Historical traceability
- **WHEN** existing component documentation is updated
- **THEN** historical evidence is preserved and new results are not attributed to old executions

### Requirement: RQ-10 Verified multirepository integration
The change MUST preserve Jira SCRUM-429 traceability, follow OPSXJ_BACKEND_RULES and implement the compatible PR sequence with verified dependencies, final reconstruction and architectural evidence.

#### Scenario: Impact accuracy
- **WHEN** the refined orchestration plan is read
- **THEN** Repository, Services, API and Core require implementation while DTOs only require traceability and Models/React have no code changes

#### Scenario: Final integration
- **WHEN** the implementation is prepared for publication
- **THEN** actual tests and ERR-01 through ERR-08 evidence bind the reviewed code and verified dependency SHAs; no pending test is marked passed

