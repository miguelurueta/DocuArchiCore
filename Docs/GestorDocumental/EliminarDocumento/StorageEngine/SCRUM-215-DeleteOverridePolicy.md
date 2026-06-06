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

## Validaciones ejecutadas

| Validacion | Resultado |
|---|---|
| `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore` | Passed, 157 warnings historicos, 0 errores. |
| `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore` | Passed, 172 warnings historicos, 0 errores. |
| `dotnet build DocuArchiCore.sln --no-restore` | Passed, 8 warnings historicos, 0 errores. |
| `dotnet test ... --filter DeleteOverridePolicyTests/DeleteRadicadoInventarioRuleTests/DeleteSignedRulesTests/DeleteOwnershipRuleTests/DeleteDocuarchiGabinetePermissionRuleTests/DeleteWorkflowStateRuleTests` | Passed, 38/38. |
| `npm.cmd --prefix Tools/e2e-agent test` | Passed, 79/79. |
| `openspec.cmd validate scrum-239-implementacion-politicas-de-eliminacion --strict` | Passed. Telemetria PostHog fallo por red restringida, no por OpenSpec. |

## Riesgos residuales

| Riesgo | Estado | Mitigacion |
|---|---|---|
| E2E destructivo contra API real con datos semilla | Skipped documentado | Ejecutar fixtures seguros cuando existan datos controlados. |
| Warnings historicos del ecosistema | Existente | No introducidos por SCRUM-239; mantener backlog tecnico separado. |
| Drift futuro de codigos | Reducido | `DeleteRestrictionCode` centraliza uso interno de policy. |
