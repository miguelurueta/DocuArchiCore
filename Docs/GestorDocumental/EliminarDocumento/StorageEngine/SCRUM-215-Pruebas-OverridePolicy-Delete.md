# SCRUM-215 - Pruebas DeleteOverridePolicy

## Pruebas unitarias agregadas

| Test | Cubre |
|---|---|
| `DeleteOverridePolicyTests.CanOverrideAsync_ShouldAllowRadicadoInventory_WhenProduccionAndMasterDeleteByGabinete` | Override por inventario/radicado usando permiso real por gabinete. |
| `CanOverrideAsync_ShouldDenyRadicadoInventory_WhenSourceModuleIsNotProduccion` | Inventario/radicado no se anula desde `WORKFLOW`/`DOCUARCHI`. |
| `CanOverrideAsync_ShouldAllowSignedDocument_WhenSignatureMasterPermissionExists` | Documento firmado usa `gd.firma.master.elimina.documento`. |
| `CanOverrideAsync_ShouldDenySignedVersions_WhenPermissionIsMissing` | Versiones firmadas conservan bloqueo sin permiso. |
| `CanOverrideAsync_ShouldNeverOverrideWorkflowBlocked` | `DELETE_WORKFLOW_BLOCKED` no tiene override. |
| `CanOverrideAsync_ShouldDeny_WhenRequestIdIsMissing` | Runtime validation de contexto. |
| `CanOverrideAsync_ShouldDeny_WhenRuleIsUnknown` | Default deny ante ruleCode desconocido. |

## Pruebas actualizadas

| Archivo | Cambio |
|---|---|
| `DeleteRadicadoInventarioRuleTests.cs` | La regla ya no valida permiso master directamente; delega a `IDeleteOverridePolicy`. |
| `DeleteSignedRulesTests.cs` | Firma electronica ya no consulta provider directamente desde la regla; delega a policy. |

## Ejecucion validada

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~DeleteOverridePolicyTests|FullyQualifiedName~DeleteRadicadoInventarioRuleTests|FullyQualifiedName~DeleteSignedRulesTests" -p:UseSharedCompilation=false -m:1
```

Resultado inicial: `15/15` pruebas superadas.

## Ejecucion ampliada de no regresion

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~DeleteOverridePolicyTests|FullyQualifiedName~DeleteRadicadoInventarioRuleTests|FullyQualifiedName~DeleteSignedRulesTests|FullyQualifiedName~DeleteOwnershipRuleTests|FullyQualifiedName~DeleteDocuarchiGabinetePermissionRuleTests|FullyQualifiedName~DeleteWorkflowStateRuleTests" -p:UseSharedCompilation=false -m:1
```

Resultado ampliado: `38/38` pruebas superadas.

## E2E Agent

```powershell
npm.cmd --prefix Tools\e2e-agent test
```

Resultado: `79/79` pruebas superadas.

Los E2E destructivos reales contra API quedan omitidos hasta tener semilla segura y reproducible para documentos eliminables.

Dry-run con fixture:

```powershell
npm.cmd --prefix Tools\e2e-agent run flow:dry -- --target eliminar-documento --input-file Tools/e2e-agent/fixtures/scrum-215-delete-override-workflow-never-override.inputs.json
```

Resultado: genero reportes pero fallo autenticacion local con `Login failed with HTTP 0`. No ejecuto requests de negocio.
