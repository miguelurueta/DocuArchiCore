# Funciones

## StorageCommandManualMapper.MapToCommand

| Campo | Detalle |
| --- | --- |
| Ruta | `MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental/StorageCommandManualMapper.cs` |
| Repo | `MiApp.Services` |
| Clase | `StorageCommandManualMapper` |
| Firma | `AlmacenarDocumentoCommand MapToCommand(AlmacenarDocumentoRequest request, string requestId)` |
| Responsabilidad | Convertir el request publico en command interno de almacenamiento. |
| Parametros | `request`: contrato publico; `requestId`: identificador normalizado. |
| Retorno | `AlmacenarDocumentoCommand`. |
| Errores | No lanza errores propios; depende de estructura valida del request. |
| Validaciones | El flujo de validacion posterior valida estructura y reglas de negocio. |
| Observabilidad | No registra logs. |
| Pruebas | `StorageCommandMappingTests.MapToCommand_ShouldMapRequestAndInternalInputModels`. |

## CabinetIndexSeedEnvelopeValidationService.Validate

| Campo | Detalle |
| --- | --- |
| Ruta | `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexSeedEnvelopeValidationService.cs` |
| Repo | `MiApp.Services` |
| Clase | `CabinetIndexSeedEnvelopeValidationService` |
| Firma | `void Validate(StorageContext context, StorageCabinetIndexProviderPolicy? policy = null)` |
| Responsabilidad | Validar metadata y payload especializado de `CabinetIndexSeed`. |
| Parametros | `context`: contexto de almacenamiento; `policy`: politica opcional del provider. |
| Retorno | `void`. |
| Errores | `StorageValidationException` con codigos `CABIDX_*`. |
| Validaciones | `ProviderKey`, semver, payload objeto, tamano maximo, propiedades comunes, propiedades fisicas/SQL y whitelist por policy. |
| Observabilidad | No registra logs directamente. El flujo superior debe correlacionar con `requestId`. |
| Pruebas | `SeedValidation_ShouldRejectInvalidSemver`, `SeedValidation_ShouldRejectCommonContextDuplicationInPayload`. |

## CabinetIndexProviderExecutionContextBuilder.Build

| Campo | Detalle |
| --- | --- |
| Ruta | `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexProviderExecutionContextBuilder.cs` |
| Repo | `MiApp.Services` |
| Clase | `CabinetIndexProviderExecutionContextBuilder` |
| Firma | `CabinetIndexProviderExecutionContext Build(StorageContext context, StorageCabinetIndexProviderPolicy? policy = null)` |
| Responsabilidad | Construir el contexto que recibe un Cabinet Index Provider. |
| Parametros | `context`: contexto de almacenamiento; `policy`: politica resuelta del provider. |
| Retorno | `CabinetIndexProviderExecutionContext`. |
| Errores | `ArgumentNullException` si `context` es null; `StorageValidationException` si falta `Command`. |
| Validaciones | Exige `StorageContext.Command`. |
| Observabilidad | No registra logs directamente. |
| Pruebas | `ExecutionContextBuilder_ShouldSeparateCommonContextAndSpecializedPayload`. |

## CabinetIndexResolutionPoint.ResolveAsync

| Campo | Detalle |
| --- | --- |
| Ruta | `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexResolutionPoint.cs` |
| Repo | `MiApp.Services` |
| Clase | `CabinetIndexResolutionPoint` |
| Firma | `Task ResolveAsync(StorageContext context)` |
| Responsabilidad | Resolver seed opcional y campos efectivos antes del flujo transaccional. |
| Parametros | `context`: contexto de almacenamiento. |
| Retorno | `Task`. |
| Errores | `StorageValidationException` si policy/provider/seed son invalidos. |
| Validaciones | Seed opcional, policy, provider, resolution y campos efectivos. |
| Observabilidad | Registra fases del flujo Cabinet Index si la implementacion superior lo configura. |
| Pruebas | `ResolutionPoint_WithoutSeed_ShouldBuildEffectiveFieldsWithoutProvider`, `ResolutionPoint_WithSeed_ShouldExecuteProviderOnceAndFillResolution`, `ResolutionPoint_WithSeedAndMissingProvider_ShouldFailBeforeResolution`. |
