# SCRUM-239 / SCRUM-215 - DeleteOverridePolicy para StorageEngine Delete

## Identificacion

- Jira implementado: `SCRUM-239`.
- Documento fuente: `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/TIKET/SCRUM-215-Prompt-Implementacion-DeleteOverridePolicy.md`.
- OpenSpec: `openspec/changes/scrum-239-implementacion-politicas-de-eliminacion`.
- Alcance: centralizar overrides reales de eliminacion documental en `IDeleteOverridePolicy`.
- Repos con codigo: `MiApp.Services`, `DocuArchi.Api`.
- Repo coordinador/pruebas: `DocuArchiCore`.

## Resumen ejecutivo

SCRUM-239 introduce una politica explicita para decidir si una restriccion de delete puede ser anulada por permisos maestros. La decision queda fuera de las reglas concretas y se concentra en `DeleteOverridePolicy`, con default deny, validacion runtime, lista `NeverOverride` y logging estructurado.

El cambio no modifica endpoints, rutas, `AppResponses`, codigos de error, mensajes visibles, DTOs publicos ni persistencia. Las reglas siguen detectando la condicion bloqueante; solo delegan la excepcion permitida a la politica.

## Trazabilidad contra el TIKET fuente

| Requisito fuente | Estado | Implementacion / evidencia | Observacion arquitectonica |
|---|---|---|---|
| Crear `IDeleteOverridePolicy` | Cumplido | `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Policy/IDeleteOverridePolicy.cs` | Contrato separado de MVC/HTTP y de `AppResponses`. |
| Crear `DeleteOverridePolicy` | Cumplido | `DeleteOverridePolicy.cs` | Centraliza override, default deny, validacion runtime y logging. |
| No modificar endpoint delete | Cumplido | No cambia `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}` | Compatibilidad frontal y E2E preservada. |
| No modificar `AppResponses` | Cumplido | La policy retorna `DeleteOverrideDecision`; las reglas conservan construccion existente de respuesta | Evita acoplar la policy a contrato HTTP. |
| No introducir SQL manual nuevo para override | Cumplido | Usa providers/permisos existentes | La regla de radicado conserva `HasMasterDeleteByGabineteAsync`. |
| `DELETE_RADICADO_INVENTORY_BLOCKED` override solo en `PRODUCCION` | Cumplido | `DeleteRadicadoInventarioRule` delega y la policy valida modulo canonico/alias | `DOCUARCHI` y otros modulos no convierten el bloqueo en allow. |
| `DELETE_SIGNED_DOCUMENT_BLOCKED` override con permiso firma master | Cumplido | `DeleteSignedDocumentRule` delega a policy | Requiere `gd.firma.master.elimina.documento`. |
| `DELETE_SIGNED_VERSIONS_BLOCKED` override con permiso firma master | Cumplido | `DeleteSignedVersionsRule` delega a policy | Misma politica que documento firmado. |
| `DELETE_WORKFLOW_BLOCKED` nunca override | Cumplido | Lista `NeverOverride` + tests | No se toca `DeleteWorkflowStateRule`, `workflow` ni `logdocuarchi`. |
| Ownership no debe convertirse en override policy | Cumplido | `DeleteOwnershipRule` queda fuera de adopcion | Es autorizacion base, no excepcion de negocio. |
| Permiso gabinete DocuArchi no debe convertirse en override policy | Cumplido | `DeleteDocuarchiGabinetePermissionRule` queda fuera de adopcion | Es autorizacion base de canal. |
| Runtime validation obligatoria | Cumplido | Tests de `ruleCode`, contexto, `sourceModule` y `requestId` | Ante contexto invalido, default deny. |
| Observabilidad obligatoria | Cumplido | Logging estructurado en policy y decision explicita | Registra allow/deny sin exponer secretos. |
| E2E Agent con matriz completa | Parcial cumplido | Fixtures completos creados en `Tools/e2e-agent/fixtures` | Pendiente ejecucion real/dry-run por login/API/semillas seguras. |
| Documentacion tecnica detallada | Cumplido en coordinador | Este documento, matriz, pruebas, E2E, ADR y arquitectura final actualizados | Archive sigue bloqueado hasta cierre o aceptacion formal de E2E real. |

## Artefactos tocados y creados

| Repo | Artefacto | Tipo | Cambio | Que mejora | Que corrige |
|---|---|---|---|---|---|
| `MiApp.Services` | `Service/GestorDocumental/EliminarDocumento/Restriction/Policy/IDeleteOverridePolicy.cs` | Creado | Contrato asincrono para evaluar override por `ruleCode` y contexto. | Frontera unica para reglas overrideables. | Evita permisos dispersos en reglas. |
| `MiApp.Services` | `Service/GestorDocumental/EliminarDocumento/Restriction/Policy/DeleteOverridePolicy.cs` | Creado | Implementa default deny, `NeverOverride`, aliases de modulo, permisos y logging. | Centraliza politica de excepcion. | Evita que permisos maestros actuen como bypass global. |
| `MiApp.Services` | `Service/GestorDocumental/EliminarDocumento/Restriction/Policy/DeleteOverrideDecision.cs` | Creado | Resultado explicito: allowed, rule, module, permission, reason. | Hace auditable cada decision. | Evita booleanos anonimos sin causa. |
| `MiApp.Services` | `Service/GestorDocumental/EliminarDocumento/Restriction/Policy/DeleteRestrictionCode.cs` | Creado | Constantes alineadas con `DeleteErrorCatalog`. | Evita strings duplicados en politica/tests. | Reduce drift de codigos. |
| `MiApp.Services` | `Service/GestorDocumental/EliminarDocumento/Restriction/Policy/DeletePermissionCode.cs` | Creado | Constantes de permisos usados por overrides. | Centraliza nombres de permisos. | Evita literals dispersos. |
| `MiApp.Services` | `DeleteRadicadoInventarioRule.cs` | Modificado | Detecta inventario/radicado y delega override a politica. | Regla queda enfocada en causal. | Preserva bloqueo y centraliza excepcion. |
| `MiApp.Services` | `DeleteSignedDocumentRule.cs` | Modificado | Delegacion de override de documento firmado. | Reduce dependencia directa al provider. | Unifica firma con matriz de politica. |
| `MiApp.Services` | `DeleteSignedVersionsRule.cs` | Modificado | Delegacion de override de versiones firmadas. | Reduce duplicacion. | Unifica firma con matriz de politica. |
| `DocuArchi.Api` | `Program.cs` | Modificado | Registra `IDeleteOverridePolicy -> DeleteOverridePolicy`. | Completa DI runtime. | Evita fallos de activacion de reglas. |
| `DocuArchiCore` | `DeleteOverridePolicyTests.cs` | Creado | Cubre allow/deny, aliases, never override y runtime validation. | Bloquea regresiones de politica. | Detecta bypass no autorizado. |
| `DocuArchiCore` | `DeleteRadicadoInventarioRuleTests.cs` | Modificado | Prueba delegacion a policy. | Alinea tests con nueva frontera. | Evita que la regla vuelva a decidir permisos. |
| `DocuArchiCore` | `DeleteSignedRulesTests.cs` | Modificado | Prueba delegacion a policy. | Alinea tests con nueva frontera. | Evita dependencias directas al provider. |
| `DocuArchiCore` | `Tools/e2e-agent/fixtures/scrum-215-delete-*.inputs.json` | Creados/actualizados | Matriz obligatoria del TIKET fuente con `expectedResponse` y `preconditions`. | Permite ejecutar validacion reproducible cuando existan semillas. | Corrige brecha documental/E2E detectada antes del archive. |
| `DocuArchiCore` | `openspec/changes/scrum-239-implementacion-politicas-de-eliminacion/*` | Modificado | OpenSpec sincronizado con estado real post-merge. | Evita archivar un cambio con tareas E2E incompletas ocultas. | Corrige drift entre implementacion, specs y documento fuente. |
| `DocuArchiCore` | `Docs/GestorDocumental/EliminarDocumento/StorageEngine/*` | Modificado | Documentacion tecnica, pruebas, E2E y arquitectura final actualizadas. | Deja trazabilidad auditable por ruta. | Corrige contradicciones historicas sobre workflow override. |

## Reglas adoptadas

| Regla | Codigo | Override permitido | Permiso/fuente | Observacion |
|---|---|---|---|---|
| `DeleteRadicadoInventarioRule` | `DELETE_RADICADO_INVENTORY_BLOCKED` | Si | `PRODUCCION` + `HasMasterDeleteByGabineteAsync` | Preserva validacion por gabinete existente. |
| `DeleteSignedDocumentRule` | `DELETE_SIGNED_DOCUMENT_BLOCKED` | Si | `gd.firma.master.elimina.documento` | No anula otras restricciones previas. |
| `DeleteSignedVersionsRule` | `DELETE_SIGNED_VERSIONS_BLOCKED` | Si | `gd.firma.master.elimina.documento` | Mismo permiso que documento firmado. |

## Reglas explicitamente no adoptadas

| Regla | Motivo |
|---|---|
| `DeleteOwnershipRule` | Es autorizacion base por modulo/owner, no excepcion de negocio. |
| `DeleteDocuarchiGabinetePermissionRule` | Es permiso base de gabinete DocuArchi, no override global. |
| `DeleteWorkflowStateRule` | Workflow conserva integridad transaccional y `DELETE_WORKFLOW_BLOCKED` es `NeverOverride`. |

## Decision tecnica final de override

| Restriccion | Decision | Permiso que puede anular | Modulo valido | Resultado esperado |
|---|---|---|---|---|
| `DELETE_RADICADO_INVENTORY_BLOCKED` | Override real | `MASTER_ELIMINAR_REGISTRO` por gabinete | `PRODUCCION` | Allow si no hay reglas previas. |
| `DELETE_SIGNED_DOCUMENT_BLOCKED` | Override real | `gd.firma.master.elimina.documento` | Cualquier modulo validado por reglas previas | Allow si no hay reglas previas. |
| `DELETE_SIGNED_VERSIONS_BLOCKED` | Override real | `gd.firma.master.elimina.documento` | Cualquier modulo validado por reglas previas | Allow si no hay reglas previas. |
| `DELETE_WORKFLOW_BLOCKED` | NeverOverride | Ninguno | Ninguno | Siempre Deny. |
| `DELETE_EXPEDIENTE_BLOCKED` | NeverOverride | Ninguno | Ninguno | Siempre Deny. |
| `DELETE_SNAPSHOT_INCONSISTENT` | NeverOverride | Ninguno | Ninguno | Siempre Deny. |
| `DELETE_ALREADY_REMOVED` | NeverOverride | Ninguno | Ninguno | Siempre Deny. |
| `DELETE_NOT_FOUND` | NeverOverride | Ninguno | Ninguno | Siempre Deny. |

La politica no decide ownership ni permisos base de canal. Esa separacion evita que un permiso maestro se convierta en bypass global y mantiene el pipeline de restricciones con una frontera verificable: la regla detecta la causal, la policy solo decide si esa causal especifica es anulable.

## Rutas de implementacion versionadas

| Categoria | Ruta |
|---|---|
| Policy contract | `..\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Restriction\Policy\IDeleteOverridePolicy.cs` |
| Policy implementation | `..\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Restriction\Policy\DeleteOverridePolicy.cs` |
| Policy decision | `..\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Restriction\Policy\DeleteOverrideDecision.cs` |
| Restriction codes | `..\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Restriction\Policy\DeleteRestrictionCode.cs` |
| Permission codes | `..\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Restriction\Policy\DeletePermissionCode.cs` |
| Radicado/inventario rule | `..\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Restriction\Rules\DeleteRadicadoInventarioRule.cs` |
| Signed document rule | `..\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Restriction\Rules\DeleteSignedDocumentRule.cs` |
| Signed versions rule | `..\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Restriction\Rules\DeleteSignedVersionsRule.cs` |
| API DI | `..\DocuArchi.Api\Program.cs` |
| OpenSpec | `openspec/changes/scrum-239-implementacion-politicas-de-eliminacion` |
| E2E fixtures | `Tools/e2e-agent/fixtures/scrum-215-delete-*.inputs.json` |
| Documentacion tecnica | `Docs/GestorDocumental/EliminarDocumento/StorageEngine` |

## Validaciones ejecutadas

| Validacion | Resultado |
|---|---|
| `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore` | Passed, 157 warnings historicos, 0 errores. |
| `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore` | Passed, 172 warnings historicos, 0 errores. |
| `dotnet build DocuArchiCore.sln --no-restore` | Passed, 8 warnings historicos, 0 errores. |
| `dotnet test ... --filter DeleteOverridePolicyTests/DeleteRadicadoInventarioRuleTests/DeleteSignedRulesTests/DeleteOwnershipRuleTests/DeleteDocuarchiGabinetePermissionRuleTests/DeleteWorkflowStateRuleTests` | Passed, 38/38. |
| `npm.cmd --prefix Tools/e2e-agent test` | Passed, 79/79. |
| `openspec.cmd validate scrum-239-implementacion-politicas-de-eliminacion --strict` | Passed. Telemetria PostHog fallo por red restringida, no por OpenSpec. |
| Dry-run matriz completa `scrum-215-delete*.inputs.json` | Passed, 31/31 fixtures con API local `https://localhost:7101`, login OK, Swagger OK, 0 inputs faltantes. |
| E2E real seguro `DELETE_NOT_FOUND` | Passed, HTTP 404, code `DELETE_NOT_FOUND`, `meta.Status=not_found`, sin mutacion esperada. |

## Riesgos residuales

| Riesgo | Estado | Mitigacion |
|---|---|---|
| E2E destructivo contra API real con datos semilla | Skipped documentado | Ejecutar fixtures seguros cuando existan datos controlados. |
| Warnings historicos del ecosistema | Existente | No introducidos por SCRUM-239; mantener backlog tecnico separado. |
| Drift futuro de codigos | Reducido | `DeleteRestrictionCode` centraliza uso interno de policy. |
