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

La matriz completa de fixtures del TIKET fuente queda versionada en:

```text
Tools/e2e-agent/fixtures/scrum-215-delete-*.inputs.json
```

Los fixtures incluyen `expectedResponse` y `preconditions` para documentar:

- HTTP esperado.
- Codigo funcional esperado.
- Decision `Allow`, `Deny` o `No aplica`.
- Permisos requeridos o ausentes.
- Si el caso es destructivo.
- Si requiere semilla disposable.

Los E2E destructivos reales contra API quedan omitidos hasta tener semilla segura y reproducible para documentos eliminables. Los casos `Allow` con HTTP `200` no deben ejecutarse contra datos manuales o productivos.

Dry-run con fixture:

```powershell
npm.cmd --prefix Tools\e2e-agent run flow:dry -- --target eliminar-documento --input-file Tools/e2e-agent/fixtures/scrum-215-delete-override-workflow-never-override.inputs.json
```

Resultado: genero reportes pero fallo autenticacion local con `Login failed with HTTP 0`. No ejecuto requests de negocio.

## E2E Agent dry-run SCRUM-239

Con `DocuArchi.Api` local levantada en `https://localhost:7101`, se ejecuto dry-run autenticado de la matriz completa:

```powershell
npm.cmd --prefix Tools\e2e-agent run flow:dry -- --target eliminar-documento --input-file Tools/e2e-agent/fixtures/<fixture>.inputs.json
```

Resultado: `31/31` fixtures passed, login OK, Swagger OK, `0` inputs faltantes, sin mutaciones.

Rango de reportes:

```text
Tools/e2e-agent/reports/api-e2e-auto-20260606T205049Z-eliminar-documento
...
Tools/e2e-agent/reports/api-e2e-auto-20260606T205114Z-eliminar-documento
```

## E2E real seguro SCRUM-239

Se ejecuto un caso real no destructivo con feature flag activo:

```text
FeatureFlags__DELETE_STORAGE_ENGINE_V2=true
```

Caso:

```text
DELETE /api/gestor-documental/eliminar-documento/16132555?nombreGabinete=Contabil&sourceModule=PRODUCCION
```

Resultado:

| Campo | Valor |
|---|---|
| Reporte | `Tools/e2e-agent/reports/api-e2e-auto-20260606T205418Z-eliminar-documento/api-e2e-auto-20260606T205418Z.summary.json` |
| HTTP | `404` |
| Codigo | `DELETE_NOT_FOUND` |
| `meta.Status` | `not_found` |
| Mensaje tecnico | `No existe documento para el idAlmacen indicado` |
| Mensaje usuario | `No se encontro el documento solicitado` |
| Mutacion | Ninguna esperada; documento inexistente |

## E2E real concurrente `DELETE_ALREADY_REMOVED`

Semilla provista:

```text
idAlmacen=16138
nombreGabinete=CONTABIL
sourceModule=WORKFLOW
```

Comando:

```powershell
npm.cmd --prefix Tools\e2e-agent run flow:load -- --target eliminar-documento --input-file Tools/e2e-agent/.tmp/scrum-239-delete-concurrency-already-removed.inputs.json --users 5 --iterations 1 --allow-mutations --allow-destructive-methods --force
```

Resultado:

| Campo | Valor |
|---|---|
| Reporte | `Tools/e2e-agent/reports/api-e2e-load-20260606T211630Z-eliminar-documento/api-e2e-load-20260606T211630Z.summary.json` |
| Total requests | `5` |
| HTTP observado | `200` x1, `409` x1, `404` x3 |
| Codigo confirmado por log API | `DELETE_ALREADY_REMOVED` |
| RequestId confirmado | `fe372d963d954b52a13ce4f2c6befd35` |
| Interpretacion | Carrera transaccional reproducida: un request elimino, otro fallo en DB phase con `DELETE_ALREADY_REMOVED`, tres llegaron tarde y devolvieron `DELETE_NOT_FOUND`. |

## E2E real concurrente multi-id

Semillas provistas:

```text
idAlmacen=16130..16137
nombreGabinete=CONTABIL
sourceModule=WORKFLOW
```

Comando:

```powershell
npm.cmd --prefix Tools\e2e-agent run flow:load -- --target eliminar-documento --input-file Tools/e2e-agent/.tmp/scrum-239-delete-multi-id-concurrency.inputs.json --users 8 --iterations 1 --allow-mutations --allow-destructive-methods --force
```

Resultado:

| Campo | Valor |
|---|---|
| Reporte | `Tools/e2e-agent/reports/api-e2e-load-20260606T212747Z-eliminar-documento/api-e2e-load-20260606T212747Z.summary.json` |
| Total requests | `8` |
| HTTP observado | `200` x8 |
| Failed | `0` |
| Unexpected 500 | `0` |
| Timeouts/network errors | `0` |
| Codigo esperado | `DELETE_OK` |
| Interpretacion | Eliminaciones paralelas sobre documentos distintos no mostraron bloqueo cruzado ni regresion transaccional. Los logs API confirman fase DB, fase fisica y respuesta final OK para cada ID `16130..16137`. |

## E2E real allow de overrides

Se ejecutaron los tres casos destructivos de override con API local `https://localhost:7101`, `FeatureFlags__DELETE_STORAGE_ENGINE_V2=true` y permisos temporales restaurados al finalizar.

| Restriccion | Semilla | Permiso temporal | HTTP | Resultado | Evidencia |
|---|---|---|---|---|---|
| `DELETE_RADICADO_INVENTORY_BLOCKED` | `14831`, `CONTABIL`, `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO=1` para `IdUsuarioDa=4` | `200` | `DELETE_OK` | `Tools/e2e-agent/reports/api-e2e-auto-20260607T114056Z-eliminar-documento/api-e2e-auto-20260607T114056Z.summary.json` |
| `DELETE_SIGNED_DOCUMENT_BLOCKED` | `15303`, `CONTABIL`, `PRODUCCION` | `UTIL_FIR_MASTER_ELIMINA_DOCUMENTO=1` para usuario `141` | `200` | `DELETE_OK` | `Tools/e2e-agent/reports/api-e2e-auto-20260607T115645Z-eliminar-documento/api-e2e-auto-20260607T115645Z.summary.json` |
| `DELETE_SIGNED_VERSIONS_BLOCKED` | `15353`, `CONTABIL`, `PRODUCCION` | `UTIL_FIR_MASTER_ELIMINA_DOCUMENTO=1` para usuario `141` | `200` | `DELETE_OK` | `Tools/e2e-agent/reports/api-e2e-auto-20260607T120522Z-eliminar-documento/api-e2e-auto-20260607T120522Z.summary.json` |

Hallazgo corregido durante la prueba:

| Hallazgo | Correccion |
|---|---|
| `DeleteOverridePolicy` consultaba `MASTER_ELIMINAR_REGISTRO` con `context.UsuarioId=141`. | Ahora resuelve `IdUsuarioDa` del claim y consulta `permisos_usuarios_gabinetes.USUARIOS_DA_Clave_Usuario=4`. |

## Pendientes de cierre E2E

| Pendiente | Motivo | Criterio de cierre |
|---|---|---|
| Dry-run por matriz completa | Cerrado | Ejecutado `31/31`. |
| E2E real para casos Deny | Cerrado para matriz critica validada en sesion. | Reportes y logs API documentados en `SCRUM-239-Implementacion-DeleteOverridePolicy-StorageEngine.md`. |
| E2E real para casos Allow | Cerrado para restricciones anulables. | Ejecutados allow de radicado/inventario, documento firmado y versiones firmadas. |
| Validacion automatica de `expectedResponse` | El agente aun no afirma todos los campos semanticos | Ampliar agente o documentar revision manual por reporte. |
