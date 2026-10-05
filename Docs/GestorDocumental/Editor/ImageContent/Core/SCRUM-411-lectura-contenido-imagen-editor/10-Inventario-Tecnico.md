# SCRUM-411 — Inventario técnico verificado

## API / endpoint

| Verbo | Ruta completa | Autorización | Entrada | Salida de éxito | Salida de error | Implementación |
|---|---|---|---|---|---|---|
| GET | `/api/gestor-documental/editor/images/{imageUid}/content` | `[Authorize]`; Bearer gestionado por middleware; `defaulalias` requerido | Route `imageUid: string`; header opcional `If-None-Match`; sin body | `200 FileContentResult` PNG/JPEG/WebP o `304` | `AppResponses<object?>` para 400/404/409/500; 401/403 pertenecen al pipeline | `DocuArchi.Api/Controllers/GestorDocumental/Editor/SolicitaEditorImageContentController.cs` |

No existe DTO de entrada ni DTO de éxito: el parámetro es route y el éxito es binario.

## Tipos, interfaces y métodos

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Controller | `DocuArchi.Api: Controllers/GestorDocumental/Editor/SolicitaEditorImageContentController.cs` | `SolicitaEditorImageContentController` | Constructor | `IClaimValidationService`, `IServiceSolicitaEditorImageContent`, `ILogger<SolicitaEditorImageContentController>` | Instancia | Inyecta dependencias | `ControllerBase`, `[ApiController]`, `[Authorize]` |
| Endpoint | Misma ruta | `SolicitaEditorImageContentController` | `GetContent` | `string imageUid`, `CancellationToken cancellationToken` | `Task<IActionResult>` | Ejecuta el flujo HTTP | Claim service, service, factory |
| Helper privado | Misma ruta | `SolicitaEditorImageContentController` | `Error` | `string code`, `string requestId`, `string? imageUid`, `long started`, `string stage` | `ObjectResult` | Registra y construye error seguro | Descriptors y factory |
| Helper privado | Misma ruta | `SolicitaEditorImageContentController` | `LogOutcome` | `string requestId`, `string imageUid`, `EditorImageContentResult result`, `int status`, `string? errorCode`, `string stage`, `long started` | `void` | Log de éxito/304 | Logger, `HashUid` |
| Helper privado | Misma ruta | `SolicitaEditorImageContentController` | `SetSecurityHeaders` | No aplica | `void` | Fija nosniff, cache privada y CSP | `HttpResponse.Headers` |
| Extensión DI | `DocuArchi.Api: Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs` | `GestorDocumentalServiceCollectionExtensions` | `AddGestorDocumental` | `IServiceCollection services`, `IConfiguration configuration` | `IServiceCollection` | Compone el módulo | Invoca `AddEditorImageContent` |
| Helper DI privado | Misma ruta | `GestorDocumentalServiceCollectionExtensions` | `AddEditorImageContent` | `IServiceCollection services` | `IServiceCollection` | Registra dos pares scoped | Repository y service focales |
| Interface service | `MiApp.Services: Service/GestorDocumental/Editor/ServiceSolicitaEditorImageContent.cs` | `IServiceSolicitaEditorImageContent` | `GetAsync` | `string? imageUid`, `string? defaultDbAlias`, `CancellationToken cancellationToken` | `Task<EditorImageContentResult>` | Contrato del caso de uso | Repository indirecto |
| Service | Misma ruta | `ServiceSolicitaEditorImageContent` | Constructor | `ISolicitaEditorImageContentRepository`, `ILogger<ServiceSolicitaEditorImageContent>` | Instancia | Inyecta dependencias | Repository y logger |
| Service | Misma ruta | `ServiceSolicitaEditorImageContent` | `GetAsync` | `string? imageUid`, `string? defaultDbAlias`, `CancellationToken cancellationToken` | `Task<EditorImageContentResult>` | Valida y obtiene bytes | Implementa interface |
| Función estática | Misma ruta | `ServiceSolicitaEditorImageContent` | `TryNormalizeUid` | `string? imageUid`, `out string normalizedUid` | `bool` | Normaliza GUID a N minúsculo | `Guid.TryParse` |
| Función estática | Misma ruta | `ServiceSolicitaEditorImageContent` | `HashUid` | `string? imageUid` | `string` | Hash truncado para log | SHA-256 |
| Helper privado | Misma ruta | `ServiceSolicitaEditorImageContent` | `Error` | `EditorImageContentStatus status`, `string code` | `EditorImageContentResult` | Crea resultado de error | No aplica |
| Enum | Misma ruta | `EditorImageContentStatus` | `Success`, `ValidationError`, `NotFound`, `UnsupportedStorage`, `IntegrityError`, `InfrastructureError` | No aplica | Enum | Estados del service | Consumido por controller |
| Interface repository | `MiApp.Repository: Repositorio/GestorDocumental/Editor/SolicitaEditorImageContentRepository.cs` | `ISolicitaEditorImageContentRepository` | `GetActiveByUidAsync` | `string imageUid`, `string defaultDbAlias`, `CancellationToken cancellationToken` | `Task<EditorImageContentRepositoryResult>` | Contrato de lectura focal | No aplica |
| Repository | Misma ruta | `SolicitaEditorImageContentRepository` | Constructor | `IDapperCrudEngine dapperCrudEngine` | Instancia | Inyecta engine | `IDapperCrudEngine` |
| Repository | Misma ruta | `SolicitaEditorImageContentRepository` | `GetActiveByUidAsync` | `string imageUid`, `string defaultDbAlias`, `CancellationToken cancellationToken` | `Task<EditorImageContentRepositoryResult>` | Consulta y clasifica cardinalidad/fallo | Implementa interface; `QueryOptions` |
| Enum | Misma ruta | `EditorImageContentRepositoryStatus` | `Success`, `NotFound`, `Duplicate`, `InfrastructureError` | No aplica | Enum | Estados de persistencia | Consumido por service |
| Infraestructura reutilizada | `MiApp.Repository: Repositorio/DataAccess/DapperCrudEngine.cs` | `IDapperCrudEngine` | `GetAllAsync<T>` | `QueryOptions option` | `Task<QueryResult<T>>` | Ejecuta consulta configurada | Implementación `DapperCrudEngine` |
| Descriptor | `MiApp.Services: Service/GestorDocumental/Editor/EditorImageContentErrors.cs` | `EditorImageContentErrorDescriptors` | `Resolve` | `string? code` | `EditorImageContentErrorDescriptor` | Resuelve o usa ReadFailed | Catálogo interno |
| Descriptor | Misma ruta | `EditorImageContentErrorDescriptors` | `All` | No aplica | `IReadOnlyCollection<EditorImageContentErrorDescriptor>` | Expone descriptores | Diccionario interno |
| Helper privado | Misma ruta | `EditorImageContentErrorDescriptors` | `D` | `string code`, `string type`, `string field`, `string userMessage`, `int httpStatus`, `string metaStatus` | `EditorImageContentErrorDescriptor` | Construye descriptor | Sólo inicialización estática |
| Factory | Misma ruta | `EditorImageContentErrorResponseFactory` | `Build<T>` | `string code`, `string? requestId` | `AppResponses<T>` | Construye error público | `AppMeta`, `AppError` |
| Factory | Misma ruta | `EditorImageContentErrorResponseFactory` | `ResolveHttpStatus` | `string code` | `int` | Obtiene HTTP del descriptor | `Resolve` |
| Factory | Misma ruta | `EditorImageContentErrorResponseFactory` | `EnsureRequestId` | `string? requestId` | `string` | Reutiliza valor no vacío o genera GUID N | `Guid.NewGuid` |
| Factory | Misma ruta | `EditorImageContentErrorResponseFactory` | `Sanitize` | `string? technicalDetail` | `string` | Redacta patrones sensibles y trunca a 256 | Regex generado |
| Regex privado | Misma ruta | `EditorImageContentErrorResponseFactory` | `SensitiveTechnicalDetail` | No aplica | `Regex` | Detecta SQL, auth, secrets, alias, stack y paths | `[GeneratedRegex]` |
| Catálogo | Misma ruta | `EditorImageContentErrorCatalog` | Seis constantes `GD_EDITOR_IMAGE_*` | No aplica | `string` | Códigos funcionales | Factory/descriptors |

## DTOs, resultados y modelos usados

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Resultado interno | `MiApp.Services: Service/GestorDocumental/Editor/ServiceSolicitaEditorImageContent.cs` | `EditorImageContentResult` | Propiedades | `Status: EditorImageContentStatus` requerido por C#; `ErrorCode: string?`; `ImageUid: string?`; `ContentType: string?`; `StorageTypeCode: string?`; `PersistedFileSize: long`; `Bytes: byte[]?`; `ContentLength: long` calculado | No aplica | Resultado service; bytes sólo en Success | Controller |
| Resultado interno | `MiApp.Repository: Repositorio/GestorDocumental/Editor/SolicitaEditorImageContentRepository.cs` | `EditorImageContentRepositoryResult` | Constructor posicional | `Status: EditorImageContentRepositoryStatus`; `Image: RaEditorDocumentImage? = null`; `TechnicalDetail: string? = null` | Instancia record | Resultado repository | Service |
| Descriptor interno | `MiApp.Services: Service/GestorDocumental/Editor/EditorImageContentErrors.cs` | `EditorImageContentErrorDescriptor` | Constructor posicional | `Code: string`; `Type: string`; `Field: string`; `UserMessage: string`; `HttpStatus: int`; `MetaStatus: string` | Instancia record | Metadatos de error | Factory |
| Modelo persistente | `MiApp.Models: Models/GestorDocumental/Editor/RaEditorDocumentImage.cs` | `RaEditorDocumentImage` | Propiedades proyectadas | `ImageUid: string` requerido; `ContentType: string` requerido; `FileSize: long`; `StorageTypeCode: string` requerido; `ImageBytes: byte[]?`; `DeletedAt: DateTime?` | No aplica | Fila de `ra_editor_document_images` | Repository |
| Configuración query | `MiApp.Repository: Repositorio/DataAccess/DapperCrudEngine.cs` | `QueryOptions` | Propiedades usadas | `TableName: string`; `DefaultAlias: string`; `RawSelect: string`; `Filters: Dictionary<string,object>`; `AdvancedFilters: List<AdvancedFilterCondition>`; `Limit: int?` | No aplica | Proyecta esquema `snake_case`, parametriza `image_uid` y filtra `deleted_at IS NULL` | Engine |
| Condición query | Misma ruta | `AdvancedFilterCondition` | Propiedades usadas | `Column: string = "deleted_at"`; `Operators: string = "IS NULL"`; `Value: object = DBNull.Value` | No aplica | Expresa la condición de imagen activa | `QueryOptions.AdvancedFilters` |
| Resultado engine | Misma ruta | `QueryResult<RaEditorDocumentImage>` | Propiedades consumidas | `Success: bool`; `Data: IEnumerable<RaEditorDocumentImage>`; `ErrorMessage: string`; `Message: string` | No aplica | Respuesta del engine | Repository |
| Claim result | `MiApp.Services: Service/Seguridad/Autorizacion/CurrentClaim/ClaimValidationService.cs` | `ClaimValidationResult<string>` | Propiedades | `Success: bool`; `ClaimValue: string?`; `Response: AppResponses<string>?` | No aplica | Resultado de validación del claim | Controller |
| Envelope reutilizado | `MiApp.DTOs: DTOs/Utilidades/AppResponses.cs` | `AppResponses<object?>` | Propiedades | `success: bool`; `message: string`; `data: object?`; `meta: AppMeta?`; `errors: object[]?` | JSON | Error HTTP; no se usa en éxito | Factory/controller |
| Metadata reutilizada | Misma ruta | `AppMeta` | Propiedades asignadas | `Total: int`; `Status: string?`; `RequestId: string?`; `ResponseVersion: string?` | JSON | Trazabilidad del error | `AppResponses<T>` |
| Error reutilizado | `MiApp.DTOs: DTOs/Errors/AppError.cs` | `AppError` | Propiedades asignadas | `Type: string`; `Code: string?`; `Message: string`; `UserMessage: string?`; `Field: string?` | JSON | Error funcional seguro | `errors` se declara como `object[]?` |

## Validaciones de obligatoriedad

- `imageUid` es obligatorio por semántica y se rechaza si null/vacío/no GUID; el parámetro route es `string` no nullable.
- `defaultDbAlias` es nullable en el contrato del service y se rechaza si null/vacío/whitespace.
- `Status` del resultado service usa `required`; los records repository/descriptor exigen sus parámetros posicionales no opcionales salvo los indicados.
- Las anotaciones `[Required]` existen en el modelo para `ImageUid`, `ContentType` y `StorageTypeCode`; el endpoint no ejecuta validación DataAnnotations sobre este modelo.
