# SCRUM-215 - Implementacion Detallada Delete StorageEngine (API Boundary)

## Componentes creados

### API
- `DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteDocumentoController.cs`
- `DocuArchi.Api/Program.cs` (registro DI del use case)
- `DocuArchi.Api/appsettings.json` (feature flag)
- `DocuArchi.Api/appsettings.Development.json` (feature flag)

### Servicios
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/IEliminarDocumentoUseCase.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/EliminarDocumentoUseCase.cs`

### Modelos
- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteRequest.cs`
- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteResult.cs`

## Contrato HTTP implementado
- Método: `DELETE`
- Ruta: `/api/gestor-documental/eliminar-documento/{idAlmacen:long}`
- Body: no aplica
- Header opcional: `X-Request-Id`
- Claims obligatorios:
  - `defaulalias`
  - `usuarioid`

## Lógica implementada en controller
- Validación de `idAlmacen > 0`.
- Validación de claims con `IClaimValidationService`.
- Parse estricto de `usuarioid`.
- Gate por toggle `DELETE_STORAGE_ENGINE_V2`.
- Resolución de IP con `IIpHelper`.
- Construcción de request interno `StorageDeleteRequest`.
- Mapeo de estados de negocio:
  - `validation` -> 400
  - `forbidden` -> 403
  - `not_found` -> 404
  - `business` -> 409
  - `error`/default -> 500

## Lógica implementada en use case
- Validaciones de frontera:
  - request no nulo
  - `IdAlmacen > 0`
  - `DefaultDbAlias` requerido
  - `UsuarioId > 0`
- Respuesta funcional de esta fase:
  - `success=false`
  - `meta.status=business`
  - código `DELETE_NOT_IMPLEMENTED`

## Restricciones cumplidas
- Sin SQL manual.
- Sin repositorios.
- Sin transacciones DB.
- Sin delete físico.
- Sin duplicación de servicios existentes.
