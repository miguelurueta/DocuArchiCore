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

## Extension SCRUM-238 - Pruebas workflow/permisos

Casos agregados al set actual:

- Relacion workflow funcional desde modulo externo sin master -> `DELETE_WORKFLOW_BLOCKED`.
- Relacion workflow funcional desde modulo externo con `MASTER_ELIMINAR_REGISTRO` -> permite continuar.
- Relacion workflow funcional desde `WORKFLOW` -> permite si no es principal bloqueante.
- Documento principal workflow sin sustituto -> `DELETE_WORKFLOW_BLOCKED`.
- Documento principal workflow con sustituto desde `WORKFLOW` -> `200` y update de `dat_adic_tar{nombreRuta}.ID_IMAGEN`.
- Auditoria `logdocuarchi.TIPOLOGIA_DOCUMENTAL` usa TRD/inventario o `TIPODOCUMENTO`, nunca `DBT`.

Ejecucion reciente:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj -c Release --filter "DeleteWorkflowStateRuleTests|DeleteSnapshotWorkflowStatePreservationTests|WorkflowDeleteRelationResolverTests" --no-restore
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj -c Release --filter "StorageDeleteWriteRepositoryTests|StorageDeleteTransactionCoordinatorTests|StorageDeleteRestrictionDataProviderPermissionTests|DeleteWorkflowStateRuleTests|WorkflowDeleteRelationResolverTests" --no-restore
```

Resultados:

- Focal workflow: `15/15` OK.
- Set amplio delete: `42/42` OK.
- E2E `16163` desde `GD_PRODUCCION`: `409 DELETE_WORKFLOW_BLOCKED`.
- E2E `16163` desde `WORKFLOW`: `200 DELETE_OK`, reemplazo `16163 -> 16164`.
