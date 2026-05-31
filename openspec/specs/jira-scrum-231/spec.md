# jira-scrum-231 Specification

## Purpose
TBD - created by archiving change scrum-231-actualizacion-resolver-usuario. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-231.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens proposal, design, tasks or specs
- **THEN** they identify Jira issue SCRUM-231 and the `ACTUALIZACION-RESOLVER-USUARIO` scope

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Backend constraints are explicit
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they identify impacted runtime paths
- **AND** they state that no new database model, repository, table, endpoint or frontend contract is required

### Requirement: JWT login source of truth
The backend MUST resolve the authenticated functional login from JWT claim `login` before using any legacy fallback.

#### Scenario: Valid login claim
- **WHEN** the current authenticated principal contains claim `login=LUZ.AGUILERA`
- **THEN** the user resolver returns `LUZ.AGUILERA`
- **AND** it does not return `usuario_autenticado`

#### Scenario: Login normalization
- **WHEN** the current authenticated principal contains claim `login= luz.aguilera `
- **THEN** the user resolver returns `LUZ.AGUILERA`

#### Scenario: Missing login in strict resolver
- **WHEN** a protected operation calls the strict login resolver and no valid login claim exists
- **THEN** resolution fails with a controlled security validation error
- **AND** the operation does not continue with a silent synthetic user

### Requirement: Central current user service
The backend MUST centralize authenticated user resolution in the existing `ICurrentUserService` / `CurrentUserService` contract instead of duplicating private controller claim parsing.

#### Scenario: Service exposes identity values
- **WHEN** a controller needs login, usuario id or alias
- **THEN** it obtains those values through `ICurrentUserService`
- **AND** it does not implement a new private `ResolveUsuario()` method

#### Scenario: Existing consumers remain compatible
- **WHEN** existing services use `UserId`, `uid`, `UserIdInt`, `Permisos`, `HasPermission` or `GetClaimValue`
- **THEN** those members remain available and keep compatible behavior

### Requirement: Usuario id resolution
The backend MUST resolve numeric user id from the current JWT using an explicit ordered strategy.

#### Scenario: usuarioid claim exists
- **WHEN** claim `usuarioid=169` exists
- **THEN** the user resolver returns user id `169`

#### Scenario: uid fallback
- **WHEN** claim `usuarioid` is missing and claim `uid=169` exists
- **THEN** the user resolver returns user id `169`

#### Scenario: NameIdentifier fallback
- **WHEN** `usuarioid` and `uid` are missing and `ClaimTypes.NameIdentifier=169` exists
- **THEN** the user resolver returns user id `169`

#### Scenario: Invalid user id
- **WHEN** the available user id claim is non-numeric, zero or negative
- **THEN** strict resolution fails with a controlled security validation error

### Requirement: Alias resolution
The backend MUST resolve the module/database alias from JWT claim `defaulalias` when an endpoint requires alias.

#### Scenario: Valid alias claim
- **WHEN** claim `defaulalias=DA` exists
- **THEN** the resolver returns `DA`

#### Scenario: Missing alias in strict resolver
- **WHEN** an endpoint requires alias and `defaulalias` is missing or blank
- **THEN** strict resolution fails with a controlled validation error
- **AND** the response contract remains compatible with existing `AppResponses`

### Requirement: Storage controller adoption
`AlmacenamientoDocumentalController` MUST use the central current user service for authenticated user resolution.

#### Scenario: Store document uses real login
- **WHEN** `POST /api/gestor-documental/almacenamiento` is executed with JWT claim `login=LUZ.AGUILERA`
- **THEN** the controller passes `LUZ.AGUILERA` to `IAlmacenarDocumentoUseCase.ExecuteAsync`
- **AND** it does not pass `usuario_autenticado`

#### Scenario: Temporary upload uses resolved user id
- **WHEN** temporary upload endpoints execute with claim `usuarioid=169`
- **THEN** the controller passes user id `169` to `IStorageLargeUploadService`

### Requirement: Replace PDF controller adoption
`ReemplazoPdfController` MUST use the central current user service for authenticated user resolution.

#### Scenario: Replace PDF uses real login
- **WHEN** `POST /api/gestor-documental/documentos/reemplazopdf` is executed with JWT claim `login=LUZ.AGUILERA`
- **THEN** the controller passes `LUZ.AGUILERA` to `IReemplazoPdfService.ExecuteAsync`
- **AND** it does not pass `usuario_autenticado`

#### Scenario: Replace PDF temporary upload uses resolved user id
- **WHEN** replace PDF temporary upload endpoints execute with claim `usuarioid=169`
- **THEN** the controller passes user id `169` to `IStorageLargeUploadService`

### Requirement: API contract compatibility
The change MUST preserve public API compatibility.

#### Scenario: No endpoint contract change
- **WHEN** clients call the affected endpoints
- **THEN** routes, HTTP methods, request DTOs, response DTOs, `AppResponses`, status code strategy and authorization attributes remain compatible

#### Scenario: Security validation remains controlled
- **WHEN** a required identity claim is invalid
- **THEN** the API returns the existing controlled validation/security response style
- **AND** it does not expose stacktrace, JWT, cookies or sensitive headers

### Requirement: Technical documentation
The change MUST document the resolver behavior and adoption details.

#### Scenario: Documentation created
- **WHEN** the implementation is complete
- **THEN** `Docs/Architecture/CurrentUserResolver/SCRUM-231-Resolver-Usuario-JWT.md` explains source-of-truth, resolution order, validation, observability, adopted controllers and tests

