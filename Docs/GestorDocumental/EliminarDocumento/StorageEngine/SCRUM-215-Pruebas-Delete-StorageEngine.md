# SCRUM-215 - Pruebas Delete StorageEngine (API Boundary)

## Suites creadas/actualizadas
- `tests/TramiteDiasVencimiento.Tests/DeleteDocumentoControllerTests.cs`
- `tests/TramiteDiasVencimiento.Tests/EliminarDocumentoUseCaseTests.cs`

## Casos cubiertos

### Controller
- claim alias faltante -> 400.
- `idAlmacen <= 0` -> 400 validation.
- feature toggle off -> 400 `feature_disabled`.
- `X-Request-Id` ausente -> se genera requestId.
- `X-Request-Id` presente -> se propaga al use case.

### UseCase
- request nulo -> validation.
- `idAlmacen` inválido -> validation.
- alias vacío -> validation.
- request válido -> `business` con `DELETE_NOT_IMPLEMENTED`.

## Ejecución
- Build:
  - `dotnet build DocuArchiCore.sln` -> OK.
- Tests focales:
  - `dotnet test ... --filter "FullyQualifiedName~DeleteDocumentoControllerTests|FullyQualifiedName~EliminarDocumentoUseCaseTests"` -> 9/9 OK.

## Riesgos de prueba pendientes (fuera de alcance SCRUM-215)
- Integración transaccional DB.
- Integración fase física FS/XML.
- Compensación post-commit.
