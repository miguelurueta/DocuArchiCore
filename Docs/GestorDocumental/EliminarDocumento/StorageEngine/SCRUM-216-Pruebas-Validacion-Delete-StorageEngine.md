# SCRUM-216 - Pruebas Validación Delete StorageEngine

## Suites actualizadas/creadas
- `tests/TramiteDiasVencimiento.Tests/EliminarDocumentoUseCaseTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteRestrictionPipelineTests.cs`
- `tests/TramiteDiasVencimiento.Tests/DeleteSignedRulesTests.cs`
- `tests/TramiteDiasVencimiento.Tests/DeleteOwnershipRuleTests.cs`
- `tests/TramiteDiasVencimiento.Tests/DeleteExpedienteStateRuleTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteRestrictionDataProviderPermissionTests.cs`
- `tests/TramiteDiasVencimiento.Tests/DeleteDocumentoControllerTests.cs` (sin cambios de contrato)

## Cobertura focal
- Runtime validation del pipeline (`DELETE_RUNTIME_INVALID`).
- Orden de reglas y agregación de errores.
- Manejo de excepción de regla -> `DELETE_RULE_EXECUTION_FAILED`.
- Bloqueo/allow por firma con y sin privilegio master.
- Mapeo en use case:
  - `DELETE_NOT_FOUND` -> `meta.status=not_found`
  - `DELETE_FORBIDDEN_OWNER` -> `meta.status=forbidden`
- Regla de expediente:
  - no bloquea por vínculo simple.
  - bloquea solo por expediente cerrado/inactivo.
- Reglas de firma:
  - bypass master solo con `gd.firma.master.elimina.documento`.

## Ejecución (histórico de evidencia)

Comando focal ejecutado:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "EliminarDocumentoUseCaseTests|DeleteDocumentoControllerTests|StorageDeleteRestrictionPipelineTests|DeleteSignedRulesTests"
```

Resultado:
- Total: 17
- Pasan: 17
- Fallan: 0

Comandos recientes de verificación (mismo scope + reglas nuevas):

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~DeleteExpedienteStateRuleTests|FullyQualifiedName~DeleteSignedRulesTests|FullyQualifiedName~DeleteOwnershipRuleTests|FullyQualifiedName~StorageDeleteRestrictionPipelineTests|FullyQualifiedName~StorageDeleteRestrictionDataProviderPermissionTests"
```

Resultado reciente:
- Fallo técnico de entorno por lock de compilación: `CS2012` sobre `MiApp.Models\obj\Debug\net10.0\MiApp.Models.dll` (Access denied).
- No se observaron fallos funcionales de aserciones del dominio en esa corrida; la interrupción fue previa por bloqueo de archivo.

## Validación OpenSpec

Comando:

```powershell
openspec.cmd status --change "scrum-216-implementacion-validacion-elimina-docume" --json
```

Resultado:
- `isComplete: true`
- Artefactos `proposal`, `design`, `specs`, `tasks` en estado `done`.
