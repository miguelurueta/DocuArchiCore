# jira-scrum-268 Specification

## Purpose
TBD - created by archiving change scrum-268-organizar-modelos-almacenamiento. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The change MUST keep traceability between OpenSpec artifacts, Jira issue
SCRUM-268 and the technical model organization scope.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal, design, tasks and specs identify Jira issue SCRUM-268
- **AND** the artifacts describe the structural model organization scope

### Requirement: Preserve existing organized folders
The implementation MUST preserve existing `AlmacenamientoDocumental`
subfolders.

#### Scenario: Existing folder is already organized
- **WHEN** a model is already inside `CabinetIndexProviders`, `Enums`, `Exceptions`, `Expediente`, `ExpedienteXml`, `Inventario`, `Metadata`, `Physical` or `TemporaryUpload`
- **THEN** the model is not moved by this ticket
- **AND** the folder structure is not reorganized

#### Scenario: Root model belongs to existing folder
- **WHEN** a root model naturally belongs to an existing folder such as `Inventario`, `Metadata`, `Physical` or `Expediente`
- **THEN** it is moved to the existing folder
- **AND** no duplicate equivalent folder is created

### Requirement: Organize root models by StorageEngine subdomain
The implementation MUST classify root models by functional StorageEngine
subdomain.

#### Scenario: Root model has approved destination
- **WHEN** a root model belongs to core, validation, options, identity, disk quota, gabinete, indice electronico, anexos respuesta, workflow, compensation, preindex, xml or naming
- **THEN** it is moved to the approved subdomain folder
- **AND** the movement is recorded in the movement matrix

#### Scenario: Root model is not listed in the initial matrix
- **WHEN** inventory finds a root model not listed in the ticket
- **THEN** the model is classified into an approved folder or explicitly justified
- **AND** it is included in the movement matrix

### Requirement: Namespace follows physical path
Moved models MUST use namespaces aligned with their physical destination path.

#### Scenario: Model is moved
- **WHEN** a model is moved from the root into a subfolder
- **THEN** its namespace is updated to match the destination folder
- **AND** all affected `using` statements are updated

#### Scenario: Reflection blocks namespace movement
- **WHEN** a model is used through reflection or full type name lookup
- **THEN** the implementation documents the impact and mitigation
- **AND** the model is not moved until lookup safety is validated

### Requirement: Zero functional change
The implementation MUST NOT alter StorageEngine behavior.

#### Scenario: Model is moved
- **WHEN** a model file is moved and namespace is updated
- **THEN** class name, property names, property types, constructors, visibility and JSON attributes remain unchanged
- **AND** no endpoint, SQL, repository, service behavior or business rule changes

#### Scenario: Public JSON contract is validated
- **WHEN** critical storage models are serialized and deserialized
- **THEN** JSON shape remains equivalent to the pre-move contract
- **AND** public properties remain the same

### Requirement: Reflection, serialization, AutoMapper and DI are audited
The implementation MUST audit dynamic discovery mechanisms before and after the
move.

#### Scenario: Dynamic lookup exists
- **WHEN** reflection, assembly scanning, AutoMapper scanning or DI scanning references moved types
- **THEN** the impact is documented
- **AND** tests or build validation prove the lookup still works

#### Scenario: Serialization attributes exist
- **WHEN** a moved model has JSON or data contract attributes
- **THEN** those attributes are preserved
- **AND** serialization contract tests validate the final shape

### Requirement: Contract tests cover critical models
The implementation MUST include focused contract tests for critical
StorageEngine models.

#### Scenario: Critical models are tested
- **WHEN** tests run
- **THEN** they cover `StorageContext`, `StoragePlanModel`, `StorageTransactionResult`, `StorageValidationResult`, `AlmacenarDocumentoCommand` and `AlmacenarDocumentoResult`
- **AND** they validate public properties and JSON roundtrip where applicable

### Requirement: Build, focused tests and E2E validate no regression
The implementation MUST validate the structural refactor through builds, focused
tests and E2E.

#### Scenario: Build validation runs
- **WHEN** the refactor is complete
- **THEN** `MiApp.Models`, `MiApp.Services` and `DocuArchi.Api` build successfully
- **AND** new warnings are fixed or documented

#### Scenario: E2E storage flow runs
- **WHEN** `Tools/e2e-agent` executes an existing SCRUM-250 or SCRUM-267 storage scenario
- **THEN** login, upload init, chunk, status, complete, storage and cleanup pass
- **AND** the report JSON/HTML is documented

### Requirement: Technical documentation records the migration
The implementation MUST document the model organization and evidence.

#### Scenario: Documentation is reviewed
- **WHEN** a reviewer opens the technical docs
- **THEN** they include previous structure, final structure, movement matrix, namespace policy, reflection audit, serialization audit, AutoMapper audit, DI audit, build evidence, test evidence, E2E evidence, risks and exceptions

