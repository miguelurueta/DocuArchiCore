# jira-scrum-334 Specification

## Purpose
TBD - created by archiving change scrum-334-implementacion-api-editar. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-334.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-334

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Edit tercero endpoint
The system MUST expose `PUT /api/PlantillaRadicado/terceros/{idRegistro}` to update an existing tercero/remitente for the validation template associated with `idScript`.

#### Scenario: Successful tercero update
- **WHEN** an authenticated user with edit permission sends a valid `TerceroActualizarRequestDto`
- **THEN** the controller validates claim `defaulalias`
- **AND** validates permission `DocuArchiRAClaims.TerceroEditar`
- **AND** delegates to `ITercerosPlantillaValidacionService.ActualizarAsync`
- **AND** returns HTTP 200 with `AppResponses<TerceroOperacionResponseDto>`
- **AND** `data.rowTom` reflects the updated record

#### Scenario: Invalid idRegistro
- **WHEN** `idRegistro` is less than or equal to zero
- **THEN** the API returns `TERCEROS_EDITAR_VALIDATION`
- **AND** the repository is not called to update data

#### Scenario: Existing record is not found
- **WHEN** no record exists for the resolved primary key and `idRegistro`
- **THEN** the API returns `TERCEROS_EDITAR_NOT_FOUND`
- **AND** no update is executed

#### Scenario: Primary key lookup is duplicated
- **WHEN** the primary key lookup for `idRegistro` returns more than one record
- **THEN** the API returns `TERCEROS_EDITAR_DUPLICATED_PK`
- **AND** no update is executed

### Requirement: Edit validations align with create tercero
The edit implementation MUST reuse the same metadata-driven field validation pipeline used by tercero creation.

#### Scenario: Shared validation pipeline is used by create and edit
- **WHEN** create and edit validate `campos`
- **THEN** both operations use the same shared validator, helper, or service for metadata whitelist, required fields, type and length validation, email validation, and JSON value normalization
- **AND** edit MUST NOT copy those rules into an independent validation method with separate parsing logic
- **AND** operation-specific error codes MAY be mapped after the shared validation result is produced

#### Scenario: Required fields use Obligatorio_Campo
- **WHEN** metadata marks a field with `Obligatorio_Campo = 1`
- **THEN** edit validates the field as required through the shared validation pipeline using `Obligatorio_Campo`
- **AND** it MUST NOT use legacy `_pqr` required flags as the source of truth

#### Scenario: Field type and length use Tipo_Campo
- **WHEN** a submitted field exists in `campos_plantilla_validacion.Tipo_Campo`
- **THEN** edit validates type and size through the shared validation pipeline using the same rules as create tercero
- **AND** supports at minimum `VARCHAR(n)`, `CHAR(n)`, `INT`, `DECIMAL`, `NUMERIC`, `DOUBLE`, `FLOAT`, `DATE`, and `DATETIME`

#### Scenario: Email field validation
- **WHEN** metadata has `Campo_correo_electrnico_pqr = 1`
- **THEN** edit validates the submitted value as an email through the shared validation pipeline
- **AND** returns `TERCEROS_EDITAR_FIELD_TYPE_INVALID` when the email format is invalid

#### Scenario: Field whitelist
- **WHEN** a submitted field is not present in plantilla metadata
- **THEN** edit detects the invalid field through the shared validation pipeline
- **AND** returns `TERCEROS_EDITAR_FIELD_NOT_ALLOWED`
- **AND** the repository does not update the record

#### Scenario: Primary key modification forbidden
- **WHEN** the request attempts to update the resolved primary key field
- **THEN** edit returns `TERCEROS_EDITAR_PRIMARY_KEY_CHANGE_FORBIDDEN`
- **AND** the repository does not update the record

#### Scenario: Edit keeps operation-specific rules outside shared validation
- **WHEN** edit validates an update request
- **THEN** `idRegistro`, `DocuArchiRAClaims.TerceroEditar`, existing-record lookup, primary key modification policy, duplicate exclusion for the current record, and update execution remain edit-specific rules
- **AND** create-specific insert behavior remains outside the shared field validation pipeline

### Requirement: Edit duplicate validation
The edit implementation MUST validate business duplicates consistently with create tercero while excluding the current record.

#### Scenario: Identification duplicate
- **WHEN** the request changes a field marked `Campo_Iidenti_pqr = 1`
- **AND** another record in the same plantilla already has that value
- **AND** the matching record has a different primary key than `idRegistro`
- **THEN** edit returns `TERCEROS_EDITAR_DUPLICATED_FIELD`

#### Scenario: Same identification value on current record
- **WHEN** the request keeps the existing identification value for the same `idRegistro`
- **THEN** edit MUST NOT return duplicate error for that same record

#### Scenario: Name duplicate when identification is absent
- **WHEN** the request does not include a usable identification field
- **AND** it changes a field marked `Campo_nombre_pqr = 1`
- **AND** another record in the same plantilla already has that name
- **AND** the matching record has a different primary key than `idRegistro`
- **THEN** edit returns `TERCEROS_EDITAR_DUPLICATED_FIELD`

#### Scenario: Name change with same sender identity
- **WHEN** the user changes one letter in a name but the identification still identifies the same tercero
- **THEN** edit uses `Campo_Iidenti_pqr` as the primary business identity
- **AND** it MUST NOT treat the current record as a duplicate of itself

### Requirement: Edit persistence boundary
The edit repository MUST use the existing repository boundary and safe query primitives.

#### Scenario: Update uses metadata whitelist and QueryOptions
- **WHEN** edit updates a tercero
- **THEN** the repository receives only fields allowed by metadata
- **AND** uses `IDapperCrudEngine` and `QueryOptions` or the established dynamic update equivalent
- **AND** uses parameterized filters by resolved primary key and `idRegistro`
- **AND** does not build SQL by interpolating user input

#### Scenario: RowTom is rebuilt after update
- **WHEN** update succeeds
- **THEN** the service reloads the record by primary key
- **AND** builds `rowTom.idValue` from the primary key
- **AND** builds `rowTom.texValue` using the same preferred display fields as create tercero

