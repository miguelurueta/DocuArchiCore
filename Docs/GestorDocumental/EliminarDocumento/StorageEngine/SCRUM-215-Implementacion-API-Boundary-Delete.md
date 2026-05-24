# SCRUM-215 - Implementacion API Boundary Delete

## Alcance
- Se implementa la frontera API para eliminacion documental en dominio separado `EliminarDocumento`.
- No se implementa delete DB ni delete fisico en esta fase.

## Endpoint Canonico
- Metodo: `DELETE`
- Ruta: `/api/gestor-documental/eliminar-documento/{idAlmacen:long}`
- Controller: `DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteDocumentoController.cs`

## Componentes Implementados
- UseCase:
  - `MiApp.Services/Service/GestorDocumental/EliminarDocumento/IEliminarDocumentoUseCase.cs`
  - `MiApp.Services/Service/GestorDocumental/EliminarDocumento/EliminarDocumentoUseCase.cs`
- Modelos internos:
  - `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteRequest.cs`
  - `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteResult.cs`
- DI:
  - Registro de `IEliminarDocumentoUseCase` en `DocuArchi.Api/Program.cs`
- Feature toggle:
  - `FeatureFlags:DELETE_STORAGE_ENGINE_V2` en `appsettings.json` y `appsettings.Development.json`

## Reutilizacion Obligatoria
- `IClaimValidationService` para `defaulalias` y `usuarioid`.
- `IIpHelper` para resolucion de IP.
- `IFeatureToggleService` para gate funcional.
- Convenciones `AppResponses<T>` y `AppMeta`.

## Validaciones de Frontera
- `idAlmacen > 0`
- claim `defaulalias` obligatorio
- claim `usuarioid` obligatorio y numerico
- `requestId` desde header `X-Request-Id` o generado

## Comportamiento de Esta Fase
- Si el feature toggle esta deshabilitado, la API bloquea la ejecucion.
- Si la validacion falla, responde error controlado.
- Si la validacion pasa, el use case responde estado de negocio `DELETE_NOT_IMPLEMENTED` (fase siguiente implementa ejecucion DB/FS).

## Evidencia Tecnica
- Build: `dotnet build DocuArchiCore.sln` OK.
- Tests focales:
  - `DeleteDocumentoControllerTests`
  - `EliminarDocumentoUseCaseTests`
  - Resultado: 9/9 pruebas OK.

## Riesgo Residual
- El ticket no elimina documentos realmente; solo habilita contrato y boundary API.
- La ejecucion transaccional/FS se implementa en tickets siguientes (restriction pipeline, snapshot, transaction, physical phase y compensation).
