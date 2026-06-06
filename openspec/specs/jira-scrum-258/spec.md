# jira-scrum-258 Specification

## Purpose
TBD - created by archiving change scrum-258-normalizacion-errores-eliminar-documento. Update Purpose after archive.
## Requirements
### Requirement: Delete document MVC contract is preserved
The delete document API MUST preserve the existing MVC result contract while normalizing errors.

#### Scenario: Bad request remains BadRequestObjectResult
- **WHEN** `DeleteDocumentoController` maps a delete error with HTTP status `400`
- **THEN** the action result uses `BadRequest(response)`
- **AND** MVC returns `BadRequestObjectResult`
- **AND** the response body remains `AppResponses<StorageDeleteResult?>`

#### Scenario: Not found remains NotFoundObjectResult
- **WHEN** `DeleteDocumentoController` maps a delete error with HTTP status `404`
- **THEN** the action result uses `NotFound(response)`
- **AND** MVC returns `NotFoundObjectResult`
- **AND** the response body remains `AppResponses<StorageDeleteResult?>`

#### Scenario: Conflict remains explicit status result
- **WHEN** `DeleteDocumentoController` maps a delete error with HTTP status `409`
- **THEN** MVC returns an `ObjectResult`
- **AND** `StatusCode` is `409`
- **AND** the response body remains `AppResponses<StorageDeleteResult?>`

#### Scenario: Internal error remains explicit status result
- **WHEN** `DeleteDocumentoController` maps a delete error with HTTP status `500`
- **THEN** MVC returns an `ObjectResult`
- **AND** `StatusCode` is `500`
- **AND** the response body remains `AppResponses<StorageDeleteResult?>`

### Requirement: Delete error HTTP mapping stays in API layer
HTTP/MVC result mapping for delete document errors MUST live in `DocuArchi.Api`, not in `MiApp.Services`.

#### Scenario: Controller delegates HTTP mapping
- **WHEN** `DeleteDocumentoController` receives a normalized delete error response and status code
- **THEN** it delegates MVC result creation to `DeleteHttpResultMapper` or an equivalent API-layer helper
- **AND** the controller does not duplicate switch logic across actions

#### Scenario: Services do not depend on ASP.NET Core HTTP
- **WHEN** `MiApp.Services.csproj` is inspected
- **THEN** it does not require `Microsoft.AspNetCore.Http`
- **AND** it does not require `Microsoft.AspNetCore.Mvc`

### Requirement: Delete error response preserves AppResponses contract
Normalized delete errors MUST preserve the existing `AppResponses<StorageDeleteResult?>` envelope.

#### Scenario: Error envelope remains complete
- **WHEN** `DeleteErrorResponseFactory` builds an error response
- **THEN** the response contains `meta`
- **AND** `meta.status` is populated
- **AND** `requestId` is populated
- **AND** `code` is populated
- **AND** `errors` is not null
- **AND** `userMessage` is populated

#### Scenario: Existing error codes remain stable
- **WHEN** delete error descriptors are normalized
- **THEN** existing delete error codes are not renamed
- **AND** clients can continue matching the same codes

### Requirement: Source message is preserved safely
The delete error response factory MUST preserve useful technical detail from `sourceMessage` only after sanitization.

#### Scenario: Safe source message is retained
- **WHEN** `sourceMessage` contains a safe diagnostic message
- **THEN** `AppError.Message` contains the sanitized source message
- **AND** `AppError.UserMessage` remains `descriptor.UserMessage`

#### Scenario: Sensitive source message is redacted
- **WHEN** `sourceMessage` contains a Windows path, Linux path, UNC path, SQL, password, bearer token, cookie, connection string, stack trace, newline, or excessive content
- **THEN** sensitive content is redacted or removed
- **AND** the response does not expose the original sensitive value
- **AND** `AppError.UserMessage` remains `descriptor.UserMessage`

#### Scenario: Missing source message falls back safely
- **WHEN** `sourceMessage` is null or empty
- **THEN** `AppError.Message` uses `descriptor.TechnicalMessage`
- **AND** if `descriptor.TechnicalMessage` is unavailable it uses `descriptor.UserMessage`

### Requirement: Unknown or inconsistent descriptors fall back safely
The delete error factory MUST tolerate invalid input without throwing or leaking implementation details.

#### Scenario: Unknown code uses safe fallback
- **WHEN** the factory receives an unknown delete error code
- **THEN** it returns a safe fallback response
- **AND** the fallback uses the established internal unexpected error code or documented equivalent
- **AND** no sensitive source detail is exposed

#### Scenario: Invalid descriptor data does not break response creation
- **WHEN** descriptor data is missing, inconsistent, or partially null
- **THEN** the factory still returns a valid `AppResponses<StorageDeleteResult?>`
- **AND** the response can be mapped to an HTTP result

### Requirement: Delete error normalization does not activate unrelated features
The change MUST NOT activate StorageEngineV2 or unrelated delete workflow behavior.

#### Scenario: Development appsettings are not changed accidentally
- **WHEN** `DocuArchi.Api/appsettings.Development.json` is part of the diff
- **THEN** changes to `DELETE_STORAGE_ENGINE_V2` or `CleanupIntervalMinutes` are either absent
- **OR** explicitly documented with reason, risk, and validation evidence

#### Scenario: Delete workflow behavior remains unchanged
- **WHEN** delete document error normalization is implemented
- **THEN** permissions, workflow rules, physical delete behavior, and StorageEngine behavior remain unchanged unless separately specified

### Requirement: Validation evidence is recorded
The implementation MUST report focused build and test evidence for the affected repos.

#### Scenario: Build evidence is available
- **WHEN** implementation is complete
- **THEN** results are reported for `MiApp.Services.csproj`
- **AND** results are reported for `DocuArchi.Api.csproj`
- **AND** results are reported for `DocuArchiCore.sln`

#### Scenario: Focused test evidence is available
- **WHEN** implementation is complete
- **THEN** results are reported for `DeleteDocumentoControllerTests`
- **AND** results are reported for `EliminarDocumentoUseCaseTests`
- **AND** results are reported for `StorageDelete*`
- **AND** results are reported for `StorageAnexoRespuestaErrorTests`

