# SCRUM-220 - Pruebas Validacion Radicado Inventario Delete StorageEngine

## Suites actualizadas
- `tests/TramiteDiasVencimiento.Tests/DeleteRadicadoInventarioRuleTests.cs` (nuevo)
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteRestrictionDataProviderPermissionTests.cs`
- `tests/TramiteDiasVencimiento.Tests/EliminarDocumentoUseCaseTests.cs`

## Cobertura funcional de SCRUM-220

### DeleteRadicadoInventarioRule
- Allow cuando snapshot es nulo.
- Allow cuando existe relacion workflow funcional ya resuelta por SCRUM-238 para evitar doble bloqueo con `DeleteWorkflowStateRule`.
- Allow cuando usuario tiene master delete por gabinete.
- Block cuando no es master y hay inventario con radicado.
- Allow cuando no hay inventario.

### DataProvider (delegacion a lookup)
- Delegacion de `HasMasterDeleteByGabineteAsync`.
- Delegacion de `GetInventarioIdByDocumentAsync`.
- Delegacion de `GetRadicadoByInventarioIdAsync`.

### UseCase mapping
- `DELETE_RADICADO_INVENTORY_BLOCKED` mapea a `meta.status = business`.

## Ejecucion de pruebas (evidencia)

Comando ejecutado:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "DeleteRadicadoInventarioRuleTests|StorageDeleteRestrictionDataProviderPermissionTests|EliminarDocumentoUseCaseTests|DeleteOwnershipRuleTests|DeleteExpedienteStateRuleTests|DeleteSignedRulesTests|StorageDeleteRestrictionPipelineTests"
```

Resultado:
- Total: 29
- Pasan: 29
- Fallan: 0
- Omitidas: 0

## No regresion validada
- `DeleteOwnershipRule` conserva comportamiento.
- `DeleteWorkflowStateRule` conserva bloqueo de workflow.
- `DeleteExpedienteStateRule` conserva bloqueo por expediente cerrado/inactivo.
- Reglas de firma conservan comportamiento.

## Nota de entorno
- Se observaron warnings de compilacion preexistentes en la solucion (nulabilidad/plataforma), sin fallos funcionales de las pruebas ejecutadas.
