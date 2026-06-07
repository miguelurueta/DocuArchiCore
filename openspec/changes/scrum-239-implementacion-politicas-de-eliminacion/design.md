## Context

- Jira issue key: `SCRUM-239`
- Jira summary: `IMPLEMENTACION-POLITICAS-DE-ELIMINACION`
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-239
- Documento tecnico fuente: `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/TIKET/SCRUM-215-Prompt-Implementacion-DeleteOverridePolicy.md`
- Estado al refinamiento: codigo core mergeado; documentacion y matriz E2E requieren sincronizacion mas profunda antes de archivar.

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/`
- `Tools/e2e-agent/`

## Problem Statement

StorageEngine Delete debe distinguir autorizacion base de override.

```text
Autorizacion base:
  "El usuario normalmente puede eliminar?"

Override:
  "Existe un bloqueo especial; este usuario puede saltarse ese bloqueo?"
```

SCRUM-239 centraliza solo overrides reales. No convierte ownership, permisos DocuArchi por gabinete ni workflow en politica de override.

## Architecture Decision

Crear `IDeleteOverridePolicy` como autoridad unica para overrides reales, con default deny, validacion runtime, observabilidad y lista `NeverOverride`.

Ubicacion:

```text
MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Policy/
```

Archivos:

- `IDeleteOverridePolicy.cs`
- `DeleteOverridePolicy.cs`
- `DeleteOverrideDecision.cs`
- `DeleteRestrictionCode.cs`
- `DeletePermissionCode.cs`

Contrato:

```csharp
public interface IDeleteOverridePolicy
{
    Task<DeleteOverrideDecision> CanOverrideAsync(
        string ruleCode,
        StorageDeleteRestrictionContext context,
        CancellationToken cancellationToken = default);
}
```

Reglas obligatorias:

- Async.
- Default deny.
- No construir `AppResponses`.
- No construir `AppError`.
- No conocer MVC ni HTTP.
- No cambiar mensajes tecnicos, mensajes de usuario, codigos ni campos de error.
- No lanzar excepciones por validaciones runtime.
- Ante excepcion interna: deny + log error.

## Decision Flow

```mermaid
flowchart TD
    A[Restriction Rule detecta condicion] --> B{Es bloqueo anulable?}
    B -- No --> C[Block con codigo existente]
    B -- Si --> D[IDeleteOverridePolicy.CanOverrideAsync]
    D --> E{Input runtime valido?}
    E -- No --> F[Deny con reason]
    E -- Si --> G{NeverOverride?}
    G -- Si --> F
    G -- No --> H{Permiso y modulo cumplen matriz?}
    H -- Si --> I[Allow]
    H -- No --> F
    I --> J[Rule retorna Allow]
    F --> K[Rule retorna Block con codigo original]
```

## Override Matrix

| Restriccion | Codigo | SourceModule | Permiso | Decision | Estado |
|---|---|---|---|---|---|
| Documento no existe | `DELETE_NOT_FOUND` | cualquiera | cualquiera | Deny | `NeverOverride` |
| Ya eliminado | `DELETE_ALREADY_REMOVED` | cualquiera | cualquiera | Deny | `NeverOverride` |
| Documento compartido activo | `DEL-BIZ-SHARED-ACTIVE` | cualquiera | cualquiera | Deny | `NeverOverride` |
| Produccion + radicado activo | `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE` | `PRODUCCION` | cualquiera | Deny | `NeverOverride` |
| Ownership | `DELETE_FORBIDDEN_OWNER` | cualquiera | permisos base | No aplica | autorizacion base |
| Workflow activo | `DELETE_WORKFLOW_BLOCKED` | cualquiera | cualquiera | Deny | `NeverOverride` |
| Inventario/radicado | `DELETE_RADICADO_INVENTORY_BLOCKED` | `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` por gabinete | Allow | override real |
| Inventario/radicado | `DELETE_RADICADO_INVENTORY_BLOCKED` | no `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | Deny | modulo invalido para override |
| Expediente cerrado | `DELETE_EXPEDIENTE_BLOCKED` | cualquiera | cualquiera | Deny | `NeverOverride` |
| Documento firmado | `DELETE_SIGNED_DOCUMENT_BLOCKED` | cualquiera | `gd.firma.master.elimina.documento` | Allow | override real |
| Documento firmado | `DELETE_SIGNED_DOCUMENT_BLOCKED` | cualquiera | `MASTER_ELIMINAR_REGISTRO` sin firma master | Deny | permiso incorrecto |
| Versiones firmadas | `DELETE_SIGNED_VERSIONS_BLOCKED` | cualquiera | `gd.firma.master.elimina.documento` | Allow | override real |
| Versiones firmadas | `DELETE_SIGNED_VERSIONS_BLOCKED` | cualquiera | `MASTER_ELIMINAR_REGISTRO` sin firma master | Deny | permiso incorrecto |
| Snapshot inconsistente | `DELETE_SNAPSHOT_INCONSISTENT` | cualquiera | cualquiera | Deny | `NeverOverride` |
| Estado DB inconsistente | `DELETE_DB_INCONSISTENT_STATE` | cualquiera | cualquiera | Deny | `NeverOverride` |

## NeverOverride

`DeleteOverridePolicy` debe denegar siempre:

- `DELETE_NOT_FOUND`
- `DELETE_ALREADY_REMOVED`
- `DEL-BIZ-SHARED-ACTIVE`
- `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`
- `DELETE_WORKFLOW_BLOCKED`
- `DELETE_EXPEDIENTE_BLOCKED`
- `DELETE_SNAPSHOT_INCONSISTENT`
- `DELETE_DB_INCONSISTENT_STATE`

Estos codigos no se anulan aunque el usuario tenga:

- `GA_ELIMINA_DOCUMENTOS`
- `MASTER_ELIMINAR_REGISTRO`
- `ELIMINAR_REGISTRO`
- `gd.firma.master.elimina.documento`

## Adoption Scope

### Adoptar policy

- `DeleteRadicadoInventarioRule`: detecta inventario/radicado, consulta policy y preserva bloqueo `DELETE_RADICADO_INVENTORY_BLOCKED` si deniega.
- `DeleteSignedDocumentRule`: detecta `IsSignedDocument`, consulta policy y preserva bloqueo `DELETE_SIGNED_DOCUMENT_BLOCKED` si deniega.
- `DeleteSignedVersionsRule`: detecta `SignedVersionsCount > 1`, consulta policy y preserva bloqueo `DELETE_SIGNED_VERSIONS_BLOCKED` si deniega.

### No adoptar como override

- `DeleteOwnershipRule`: autorizacion base; preserva owner/login fallback en `WORKFLOW` y `GA_ELIMINA_DOCUMENTOS` para `PRODUCCION` si aplica.
- `DeleteDocuarchiGabinetePermissionRule`: autorizacion base por gabinete; preserva `IdUsuarioDa`, grupo DocuArchi, permisos por gabinete y campos de error.
- `DeleteWorkflowStateRule`: no tocar `workflow/logdocuarchi`; `DELETE_WORKFLOW_BLOCKED` queda `NeverOverride`.

## SourceModule Canonicalization

Valores canonicos:

- `PRODUCCION`
- `WORKFLOW`
- `DOCUARCHI`

Aliases legacy aceptados solo por compatibilidad:

- `GD_PRODUCCION` -> `PRODUCCION`
- `DA_CONSULTA_LIBRE` -> `DOCUARCHI`

Toda comparacion interna debe usar `DeleteSourceModuleCatalog.TryNormalize`.

## Runtime Validation

La policy debe denegar sin romper el pipeline cuando encuentre:

- `ruleCode` nulo, vacio o no catalogado.
- `context` nulo.
- `requestId` faltante.
- `sourceModule` nulo, vacio o invalido.
- usuario/documento/gabinete insuficiente para la decision.
- permiso insuficiente o inconsistente.
- excepcion interna de provider/policy.

Razones esperadas:

- `rule_code_required`
- `rule_code_unknown`
- `context_required`
- `request_id_required`
- `source_module_invalid`
- `nombre_gabinete_required`
- `radicado_inventory_requires_produccion`
- `permission_missing`
- `never_override`
- `policy_exception`

## Observability

Campos obligatorios en logs:

- `requestId`
- `sourceModule`
- `ruleCode`
- `permissionCode`
- `overrideRequested`
- `overrideGranted`
- `overrideDenied`
- `decisionReason`
- `usuarioId`
- `idAlmacen`
- `nombreGabinete`
- `durationMs`

Niveles:

- Information: solicitud, allow/deny normal.
- Warning: input insuficiente, permiso faltante, modulo invalido, codigo no catalogado.
- Error: excepcion inesperada dentro de policy.

## Dependency and DI

`DocuArchi.Api/Program.cs` registra:

```csharp
services.AddScoped<IDeleteOverridePolicy, DeleteOverridePolicy>();
```

No se agregan dependencias de `MiApp.Services` hacia `DocuArchi.Api`, MVC ni HTTP.

## Data Access

No se introduce SQL manual nuevo.

La decision de inventario/radicado reutiliza abstracciones existentes, especialmente `IStorageDeleteRestrictionDataProvider`. Si un caso requiere datos nuevos, debe resolverse con provider/repositorios existentes, `DapperCrudEngine` o `QueryOptions`, no con `QueryAsync`/`ExecuteAsync` manual nuevo.

## E2E Agent Strategy

El documento base exige fixtures explicitos por escenario, no solo planner automatico.

Ruta:

```text
Tools/e2e-agent/fixtures/
```

Prefijo:

```text
scrum-215-delete-override-*.inputs.json
```

Cada fixture debe documentar:

- `idAlmacen`
- `nombreGabinete`
- `sourceModule`
- usuario E2E requerido
- permisos requeridos
- estado del documento
- relacion workflow si aplica
- relacion radicado/inventario si aplica
- expediente cerrado si aplica
- firma documental si aplica
- versiones firmadas si aplica
- snapshot inconsistente si aplica
- si el documento es destructivo/disposable
- si requiere seed previo
- HTTP esperado
- `errors[0].code` esperado
- decision `Allow/Deny/No aplica`

## Mandatory E2E Matrix

| Fixture | Escenario | SourceModule | Permiso usuario E2E | HTTP | Codigo esperado | Override |
|---|---|---|---|---|---|---|
| `scrum-215-delete-not-found.inputs.json` | Documento inexistente | `PRODUCCION` | cualquiera | 404 | `DELETE_NOT_FOUND` | Deny |
| `scrum-215-delete-already-removed.inputs.json` | Documento ya eliminado | `PRODUCCION` | cualquiera | 409 | `DELETE_ALREADY_REMOVED` | Deny |
| `scrum-215-delete-shared-active.inputs.json` | Compartido activo | `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | 409 | `DEL-BIZ-SHARED-ACTIVE` | Deny |
| `scrum-215-delete-production-radicado-active.inputs.json` | Produccion + radicado activo | `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | 409 | `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE` | Deny |
| `scrum-215-delete-workflow-blocked-produccion.inputs.json` | Workflow activo desde produccion | `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | 409 | `DELETE_WORKFLOW_BLOCKED` | Deny |
| `scrum-215-delete-workflow-blocked-docuarchi.inputs.json` | Workflow activo desde DocuArchi | `DOCUARCHI` | `gd.firma.master.elimina.documento` | 409 | `DELETE_WORKFLOW_BLOCKED` | Deny |
| `scrum-215-delete-radicado-inventory-deny.inputs.json` | Inventario/radicado sin master | `PRODUCCION` | ninguno | 409 | `DELETE_RADICADO_INVENTORY_BLOCKED` | Deny |
| `scrum-215-delete-radicado-inventory-allow.inputs.json` | Inventario/radicado con master | `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | 200 | `DELETE_OK` | Allow |
| `scrum-215-delete-radicado-inventory-docuarchi-deny.inputs.json` | Inventario/radicado modulo incorrecto | `DOCUARCHI` | `MASTER_ELIMINAR_REGISTRO` | 409/403 | no debe permitir override | Deny |
| `scrum-215-delete-expediente-blocked-master.inputs.json` | Expediente cerrado con master | `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | 409 | `DELETE_EXPEDIENTE_BLOCKED` | Deny |
| `scrum-215-delete-expediente-blocked-firma.inputs.json` | Expediente cerrado con permiso firma | `PRODUCCION` | `gd.firma.master.elimina.documento` | 409 | `DELETE_EXPEDIENTE_BLOCKED` | Deny |
| `scrum-215-delete-signed-document-deny.inputs.json` | Documento firmado sin firma master | `PRODUCCION` | ninguno | 409 | `DELETE_SIGNED_DOCUMENT_BLOCKED` | Deny |
| `scrum-215-delete-signed-document-allow.inputs.json` | Documento firmado con firma master | `PRODUCCION` | `gd.firma.master.elimina.documento` | 200 | `DELETE_OK` | Allow |
| `scrum-215-delete-signed-document-master-deny.inputs.json` | Documento firmado con master registro | `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | 409 | `DELETE_SIGNED_DOCUMENT_BLOCKED` | Deny |
| `scrum-215-delete-signed-versions-deny.inputs.json` | Versiones firmadas sin firma master | `PRODUCCION` | ninguno | 409 | `DELETE_SIGNED_VERSIONS_BLOCKED` | Deny |
| `scrum-215-delete-signed-versions-allow.inputs.json` | Versiones firmadas con firma master | `PRODUCCION` | `gd.firma.master.elimina.documento` | 200 | `DELETE_OK` | Allow |
| `scrum-215-delete-signed-versions-master-deny.inputs.json` | Versiones firmadas con master registro | `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | 409 | `DELETE_SIGNED_VERSIONS_BLOCKED` | Deny |
| `scrum-215-delete-snapshot-inconsistent.inputs.json` | Snapshot inconsistente | `PRODUCCION` | cualquiera | 409 | `DELETE_SNAPSHOT_INCONSISTENT` | Deny |
| `scrum-215-delete-workflow-owner-allow.inputs.json` | WORKFLOW owner login match | `WORKFLOW` | sin master | 200 | `DELETE_OK` | No aplica |
| `scrum-215-delete-workflow-owner-deny.inputs.json` | WORKFLOW no owner sin master | `WORKFLOW` | sin permiso | 403 | `DELETE_FORBIDDEN_OWNER` | No aplica |
| `scrum-215-delete-docuarchi-eliminar-registro.inputs.json` | DOCUARCHI permiso normal | `DOCUARCHI` | `ELIMINAR_REGISTRO` | 200 | `DELETE_OK` | No aplica |
| `scrum-215-delete-docuarchi-master.inputs.json` | DOCUARCHI master registro | `DOCUARCHI` | `MASTER_ELIMINAR_REGISTRO` | 200 | `DELETE_OK` | No aplica |
| `scrum-215-delete-docuarchi-no-idusuario.inputs.json` | DOCUARCHI sin IdUsuarioDa | `DOCUARCHI` | cualquiera | 403 | `DELETE_FORBIDDEN_OWNER` | No aplica |
| `scrum-215-delete-docuarchi-no-gabinete-permission.inputs.json` | DOCUARCHI sin permiso gabinete | `DOCUARCHI` | ninguno | 403 | `DELETE_FORBIDDEN_OWNER` | No aplica |
| `scrum-215-delete-produccion-alias.inputs.json` | Alias legacy produccion | `GD_PRODUCCION` | equivalente | mismo que `PRODUCCION` | normalizado | Compat |
| `scrum-215-delete-docuarchi-alias.inputs.json` | Alias legacy DocuArchi | `DA_CONSULTA_LIBRE` | equivalente | mismo que `DOCUARCHI` | normalizado | Compat |
| `scrum-215-delete-source-invalid-radicacion.inputs.json` | Modulo invalido | `RADICACION` | cualquiera | 400 | `DELETE_RUNTIME_INVALID` | Deny |

## E2E Execution Requirements

Cada ejecucion E2E debe validar:

- HTTP status esperado.
- `success` esperado.
- `meta.requestId`.
- `meta.status`.
- `errors[0].code`.
- `errors[0].message`.
- `errors[0].userMessage`.
- ausencia de `ProblemDetails`.
- ausencia de `unexpected_500`.
- ausencia de stacktrace, SQL o paths expuestos.
- requestId de request igual a response.
- para Deny: no muta DB ni filesystem.
- para Allow: solo documento semilla disposable.

## Documentation Deliverables

Documentos obligatorios:

- `SCRUM-215-DeleteOverridePolicy.md`
- `SCRUM-215-Matriz-Overrides-Delete.md`
- `SCRUM-215-Pruebas-OverridePolicy-Delete.md`
- `SCRUM-215-E2E-Agent-DeleteOverridePolicy.md`
- `SCRUM-215-Observabilidad-OverridePolicy-Delete.md`
- `SCRUM-215-Compatibilidad-Frontend-DeleteOverridePolicy.md`
- `SCRUM-215-ADR-DeleteOverridePolicy.md`

Documentos a revisar/actualizar si aplica:

- `SCRUM-215-Implementacion-Detallada-Delete-StorageEngine.md`
- `SCRUM-215-Pruebas-Delete-StorageEngine.md`
- `SCRUM-215-Observabilidad-Delete-StorageEngine.md`
- `SCRUM-237-E2E-Compatibility-DeleteErrors.md`
- `Arquitectura-Final/05-Matriz-Reglas-Prioridad-NoAmbiguedad.md`
- `Arquitectura-Final/08-Pruebas-Criterios-Cierre-Delete.md`

## Gap Analysis Against Source Document

| Area | Estado actual | Accion requerida |
|---|---|---|
| Codigo core policy | Cumplido y mergeado | Mantener evidencia en docs. |
| DI API | Cumplido y mergeado | Mantener evidencia en docs. |
| Unit/rule tests | Cumplido parcialmente con 38/38 | Separar/nombrar matrix tests si se requiere granularidad. |
| E2E Agent unit suite | Cumplido, 79/79 | Documentar comando y resultado. |
| Fixtures E2E | Parcial, existen 4 fixtures genericos | Crear matriz completa de fixtures obligatorios. |
| Dry-run por fixture | Parcial, intento bloqueo por login HTTP 0 | Ejecutar cuando API/config autenticacion esten disponibles. |
| E2E real | Pendiente/skipped | Requiere semilla disposable y usuarios/permisos controlados. |
| Documentacion tecnica | Parcial | Expandir docs con matriz de cumplimiento, rutas, artefactos, reportes y brechas. |
| Archive | No debe ejecutarse todavia | Bloquear hasta cerrar/documentar E2E obligatorio o aceptar excepcion formal. |
