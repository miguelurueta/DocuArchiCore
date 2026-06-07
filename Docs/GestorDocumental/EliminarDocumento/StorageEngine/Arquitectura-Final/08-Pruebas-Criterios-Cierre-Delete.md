# Pruebas y Criterios de Cierre Delete

## Casos funcionales obligatorios
1. Shared activo bloquea con `DEL-BIZ-SHARED-ACTIVE`.
2. Producción+radicado activo bloquea con `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`.
3. Sin ambigüedad de causal/código por regla dueña.
4. Compensación persistida retorna `DEL-FS-COMPENSATION-PERSISTED`.
5. Falla de persistencia retorna `DEL-FS-COMPENSATION-FAILED`.
6. Relacion workflow funcional desde `GD_PRODUCCION` bloquea con `DELETE_WORKFLOW_BLOCKED`.
7. Relacion workflow funcional desde `DA_CONSULTA_LIBRE` bloquea con `DELETE_WORKFLOW_BLOCKED`.
8. Relacion workflow funcional desde modulo externo con `MASTER_ELIMINAR_REGISTRO` bloquea con `DELETE_WORKFLOW_BLOCKED` para SCRUM-239; workflow queda `NeverOverride`.
9. Documento principal workflow con sustituto desde `WORKFLOW` actualiza `dat_adic_tar{nombreRuta}.ID_IMAGEN`.
10. Documento principal workflow sin sustituto bloquea con `DELETE_WORKFLOW_BLOCKED`.

## Casos de contrato
1. Mantiene `success/message/data/meta/errors`.
2. `errors[].code` es opcional y presente en bloqueos.
3. `meta.requestId` presente en errores y éxito.
4. `meta.status` conserva semántica y mapeo HTTP.
5. `400` se materializa como `BadRequestObjectResult`.
6. `404` se materializa como `NotFoundObjectResult`.
7. `403`, `409` y `500` se materializan como `ObjectResult` con `StatusCode` explícito.
8. `errors[].Message` conserva detalle técnico seguro sanitizado cuando existe.
9. `errors[].UserMessage` viene del catálogo y no del detalle técnico.

## Casos de seguridad
1. Mensaje técnico redacta paths absolutos.
2. No se exponen stacktraces en respuesta pública.
3. Mensaje técnico redacta SQL, bearer tokens, passwords, cookies, connection strings y rutas UNC/Linux/Windows.

## Estado ejecución local
1. Cambios de pruebas implementados.
2. Pruebas focales SCRUM-238 ejecutadas: `15/15` OK para workflow rule/resolver/preservacion.
3. Pruebas amplias delete ejecutadas: `42/42` OK para reglas, transaccion y auditoria.
4. E2E `16163` desde `GD_PRODUCCION`: HTTP `409`, `DELETE_WORKFLOW_BLOCKED`.
5. E2E `16163` desde `WORKFLOW`: HTTP `200`, reemplazo `16163 -> 16164`.

## SCRUM-251 - Evidencia de pruebas

### Unitarias focales

```bash
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "StorageDeleteWriteRepositoryTests|StorageDeleteTransactionCoordinatorTests"
```

Resultado: 25/25.

Cobertura agregada:

1. `ResolveAnexosRespuestaByDocumentoAsync` usa `ra_anexos_respuesta`, `id_imagen_gabinete`, `nombre_gabinete` y `ForUpdate`.
2. `DeleteAnexosRespuestaByDocumentoAsync` elimina por la llave source-of-truth.
3. Coordinador reporta `0/0` cuando no hay anexos.
4. Coordinador elimina una relacion y reporta `RowsAffected["delete_response_attachments"] = 1`.
5. Mismatch de filas dispara `DELETE_RESPONSE_ATTACHMENT_CLEANUP_FAILED` y rollback.

### Regresion amplia

```bash
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~Delete|FullyQualifiedName~StorageDelete"
```

Resultado: 145/145.

### SCRUM-251 E2E local

Comando:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target eliminar-documento --input-file Tools/e2e-agent/fixtures/scrum-251-delete-anexo-respuesta-workflow-9931.inputs.json --allow-mutations --allow-destructive
```

Resultado: passed.

Evidencia:
- Reporte: `Tools/e2e-agent/reports/api-e2e-auto-20260604T124810Z-eliminar-documento/api-e2e-auto-20260604T124810Z.summary.json`.
- Endpoint: `DELETE /api/gestor-documental/eliminar-documento/9931?nombreGabinete=Correspo&sourceModule=WORKFLOW`.
- Cleanup `ra_anexos_respuesta`: `idRespuestaRadicado=640`, `attachmentRowsFound=1`, `attachmentRowsDeleted=1`, `attachmentCleanupExecuted=True`, `attachmentCleanupFailed=False`.
- Transaccion DB: commit exitoso antes de fase fisica.
- Fase fisica: `DELETE_PHYSICAL_OK`.

Pendiente para cierre total: evidencia integration/E2E con MySQL/Testcontainers o skip explicito por disponibilidad de Docker.

## SCRUM-239 - Evidencia DeleteOverridePolicy

### Validacion implementada

| Validacion | Resultado |
|---|---|
| Build `MiApp.Services` | Passed, 157 warnings historicos, 0 errores. |
| Build `DocuArchi.Api` | Passed, 172 warnings historicos, 0 errores. |
| Build `DocuArchiCore.sln` | Passed, 8 warnings historicos, 0 errores. |
| Tests focalizados override/rules/delete | Passed, 38/38. |
| Tests internos `Tools/e2e-agent` | Passed, 79/79. |
| OpenSpec strict | Passed; telemetria PostHog fallo por red restringida, no por validacion. |
| Dry-run E2E Agent matriz completa | Passed, 31/31 fixtures, login OK, Swagger OK, 0 inputs faltantes. |
| E2E real seguro `DELETE_NOT_FOUND` | Passed, HTTP 404, `DELETE_NOT_FOUND`, `meta.Status=not_found`. |
| E2E real concurrente `DELETE_ALREADY_REMOVED` | Passed, `idAlmacen=16138`, HTTP `200` x1, `409` x1, `404` x3; log API confirma `DELETE_ALREADY_REMOVED`. |
| E2E real concurrente multi-id `DELETE_OK` | Passed, `idAlmacen=16130..16137`, gabinete `CONTABIL`, `sourceModule=WORKFLOW`, HTTP `200` x8, `0` errores, `0` timeouts, `0` 500. |
| E2E real allow `DELETE_RADICADO_INVENTORY_BLOCKED` | Passed, `idAlmacen=14831`, gabinete `CONTABIL`, `sourceModule=PRODUCCION`, HTTP `200`, `DELETE_OK`; log API confirma `overrideGranted=True` con `MASTER_ELIMINAR_REGISTRO`. |
| E2E real allow `DELETE_SIGNED_DOCUMENT_BLOCKED` | Passed, `idAlmacen=15303`, gabinete `CONTABIL`, `sourceModule=PRODUCCION`, HTTP `200`, `DELETE_OK`; log API confirma `overrideGranted=True` con `gd.firma.master.elimina.documento`. |
| E2E real allow `DELETE_SIGNED_VERSIONS_BLOCKED` | Passed, `idAlmacen=15353`, gabinete `CONTABIL`, `sourceModule=PRODUCCION`, HTTP `200`, `DELETE_OK`; log API confirma `overrideGranted=True` con `gd.firma.master.elimina.documento`. |

### Matriz E2E obligatoria

La matriz completa queda materializada en `Tools/e2e-agent/fixtures/scrum-215-delete-*.inputs.json`.

| Grupo | Cobertura | Estado |
|---|---|---|
| Errores base | not found, already removed, shared active, produccion/radicado active | Ejecutado con API local y semillas manuales/controladas. |
| Workflow | produccion/docuarchi bloqueados, owner allow/deny | Workflow `NeverOverride` validado; concurrencia multi-id WORKFLOW ejecutada con `DELETE_OK` sobre `16130..16137`; owner deny validado con `15514`. |
| Override radicado/inventario | deny, allow, modulo incorrecto | Allow ejecutado con `14831`; deny validado con semillas manuales. |
| Override firma | documento firmado y versiones firmadas allow/deny/master incorrecto | Allow ejecutado con `15303` y `15353`; deny validado con semillas manuales. |
| No override | expediente, snapshot inconsistente, sourceModule invalido | Ejecutado con API local y semillas manuales/controladas. |
| Autorizacion base | DocuArchi permisos, aliases de modulo | Permisos gabinete/owner validados; aliases conservan cobertura por fixtures/dry-run. |

### Criterio de cierre SCRUM-239

1. `DELETE_WORKFLOW_BLOCKED` debe permanecer no anulable por cualquier permiso.
2. `MASTER_ELIMINAR_REGISTRO` solo anula `DELETE_RADICADO_INVENTORY_BLOCKED` desde `PRODUCCION`.
3. `gd.firma.master.elimina.documento` solo anula `DELETE_SIGNED_DOCUMENT_BLOCKED` y `DELETE_SIGNED_VERSIONS_BLOCKED`.
4. `DeleteOwnershipRule` y `DeleteDocuarchiGabinetePermissionRule` siguen siendo autorizacion base.
5. La concurrencia same-id debe responder sin 500 ni timeout y puede producir combinacion esperada `DELETE_OK`/`DELETE_ALREADY_REMOVED`/`DELETE_NOT_FOUND`.
6. La concurrencia multi-id debe permitir eliminaciones paralelas independientes sin bloqueo cruzado ni regresion transaccional.
7. No se debe archivar OpenSpec hasta validar/mergear la correccion final `IdUsuarioDa` de `DeleteOverridePolicy` y aprobar cierre operativo.

## SCRUM-258 - Evidencia de normalización de errores

### Unitarias focales

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build --filter "FullyQualifiedName~DeleteDocumentoControllerTests|FullyQualifiedName~DeleteErrorResponseFactoryTests|FullyQualifiedName~EliminarDocumentoUseCaseTests"
```

Resultado: 39/39.

Cobertura agregada:

1. `DeleteDocumentoController` retorna `BadRequestObjectResult` para validaciones `400`.
2. `DeleteDocumentoController` retorna `NotFoundObjectResult` para `DELETE_NOT_FOUND`.
3. `DeleteDocumentoController` retorna `ObjectResult` con `409` para errores de negocio.
4. `DeleteDocumentoController` retorna `ObjectResult` con `500` para errores técnicos.
5. `DeleteErrorResponseFactory` preserva `sourceMessage` seguro en `AppError.Message`.
6. `DeleteErrorResponseFactory` mantiene `AppError.UserMessage` desde descriptor.
7. `DeleteErrorResponseFactory` sanitiza paths, SQL y tokens.
8. La normalización DELETE en `MiApp.Services/Errors` no referencia `Microsoft.AspNetCore.Http`, `Microsoft.AspNetCore.Mvc` ni `StatusCodes.`.

### Build

```powershell
dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore -p:UseSharedCompilation=false -m:1
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore -p:UseSharedCompilation=false -m:1
dotnet build DocuArchiCore.sln --no-restore -p:UseSharedCompilation=false -m:1
```

Resultado:

- `MiApp.Services`: passed, 0 warnings, 0 errores.
- `DocuArchi.Api`: passed, 0 warnings, 0 errores.
- `DocuArchiCore.sln`: passed, 1 warning NU1510 existente.

### Fallo no relacionado

`StorageAnexoRespuestaErrorTests.Catalog_ShouldExposeAllRequiredCodes` mantiene un fallo existente: el test espera solo códigos `STORAGE_ANEXO_RESPUESTA_*`, pero el catálogo actual también expone `DELETE_RESPONSE_ATTACHMENT_*`.

### SCRUM-258 E2E real local

Ambiente:

- API: `DocuArchi.Api` levantada localmente en `https://localhost:7101`.
- Feature flag de prueba: `FeatureFlags__DELETE_STORAGE_ENGINE_V2=true`.
- Agente: `Tools/e2e-agent`.
- Gabinete: `Contabil`.
- Autenticacion: login real configurado en `Tools/e2e-agent/config.local.json`.

Comandos base:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --config config.local.json --target eliminar-documento --input-file <fixture> --allow-destructive
```

Resultado:

| Caso | Request | HTTP | Codigo | `meta.status` | Reporte |
|---|---|---:|---|---|---|
| Inventario/radicado bloqueado | `DELETE /api/gestor-documental/eliminar-documento/15546?nombreGabinete=Contabil&sourceModule=PRODUCCION` | `409` | `DELETE_RADICADO_INVENTORY_BLOCKED` | `business` | `Tools/e2e-agent/reports/api-e2e-auto-20260606T164755Z-eliminar-documento/api-e2e-auto-20260606T164755Z.summary.json` |
| Workflow desde modulo incorrecto | `DELETE /api/gestor-documental/eliminar-documento/16174?nombreGabinete=Contabil&sourceModule=DOCUARCHI` | `409` | `DELETE_WORKFLOW_BLOCKED` | `business` | `Tools/e2e-agent/reports/api-e2e-auto-20260606T164802Z-eliminar-documento/api-e2e-auto-20260606T164802Z.summary.json` |
| Documento inexistente | `DELETE /api/gestor-documental/eliminar-documento/16132555?nombreGabinete=Contabil&sourceModule=PRODUCCION` | `404` | `DELETE_NOT_FOUND` | `not_found` | `Tools/e2e-agent/reports/api-e2e-auto-20260606T164809Z-eliminar-documento/api-e2e-auto-20260606T164809Z.summary.json` |
| Workflow dueño | `DELETE /api/gestor-documental/eliminar-documento/16174?nombreGabinete=Contabil&sourceModule=WORKFLOW` | `409` | `DELETE_WORKFLOW_BLOCKED` | `business` | `Tools/e2e-agent/reports/api-e2e-auto-20260606T165120Z-eliminar-documento/api-e2e-auto-20260606T165120Z.summary.json` |

Mensaje real observado para el caso `WORKFLOW`:

```text
Delete blocked by active workflow: Documento principal workflow sin documento sustituto. Eliminación bloqueada. | code=DELETE_WORKFLOW_BLOCKED | requestId=fba23495f4624e9999f97693612234b4
```

Observaciones:

1. El caso `15546` no llego a bloqueo ownership puro; la primera regla bloqueante fue inventario/radicado.
2. El caso `16174` con `DOCUARCHI` valida bloqueo por modulo incorrecto.
3. El caso `16174` con `WORKFLOW` avanza mas en el pipeline y valida bloqueo por documento principal workflow sin sustituto.
4. En todos los casos el contrato `AppResponses` fue valido segun `Tools/e2e-agent`.
5. La API se cerro al finalizar y los fixtures temporales usados para la ejecucion no se versionaron.
