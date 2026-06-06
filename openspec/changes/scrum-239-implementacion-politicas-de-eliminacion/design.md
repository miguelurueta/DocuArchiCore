## Context

- Jira issue key: `SCRUM-239`
- Jira summary: `IMPLEMENTACION-POLITICAS-DE-ELIMINACION`
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-239
- Documento tecnico fuente: `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/TIKET/SCRUM-215-Prompt-Implementacion-DeleteOverridePolicy.md`

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/`
- `Tools/e2e-agent/`

## Problem Statement

El StorageEngine Delete tiene reglas de restriccion que mezclan deteccion de bloqueo con permisos especiales de bypass. SCRUM-239 debe separar esas responsabilidades:

```text
Restriction Rule
  detecta condicion bloqueante
  |
  v
IDeleteOverridePolicy
  decide si un bloqueo anulable puede saltarse
```

La policy no es autorizacion base. La autorizacion base responde si el usuario normalmente puede eliminar; el override responde si un bloqueo especial puede ser saltado por un permiso excepcional.

## Architecture Decision

Crear `IDeleteOverridePolicy` como unica autoridad para overrides reales, con default deny y lista `NeverOverride`.

Ubicacion esperada:

```text
MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Policy/
```

Archivos esperados:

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

Reglas de contrato:

- Async obligatorio.
- Default deny.
- No construir `AppResponses`.
- No construir `AppError`.
- No conocer MVC ni HTTP.
- No cambiar mensajes tecnicos, mensajes de usuario, codigos ni campos de error.
- No lanzar excepciones por validaciones de runtime; ante error interno, denegar y loguear.

## Override Matrix

| Restriccion | Codigo | SourceModule | Permiso | Decision |
|---|---|---|---|---|
| Documento no existe | `DELETE_NOT_FOUND` | cualquiera | cualquiera | Deny |
| Ya eliminado | `DELETE_ALREADY_REMOVED` | cualquiera | cualquiera | Deny |
| Documento compartido activo | `DEL-BIZ-SHARED-ACTIVE` | cualquiera | cualquiera | Deny |
| Produccion + radicado activo | `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE` | `PRODUCCION` | cualquiera | Deny |
| Ownership | `DELETE_FORBIDDEN_OWNER` | cualquiera | permisos base | No aplica a override |
| Workflow activo | `DELETE_WORKFLOW_BLOCKED` | cualquiera | cualquiera | Deny |
| Inventario/radicado | `DELETE_RADICADO_INVENTORY_BLOCKED` | `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | Allow |
| Inventario/radicado | `DELETE_RADICADO_INVENTORY_BLOCKED` | no `PRODUCCION` | `MASTER_ELIMINAR_REGISTRO` | Deny |
| Expediente cerrado | `DELETE_EXPEDIENTE_BLOCKED` | cualquiera | cualquiera | Deny |
| Documento firmado | `DELETE_SIGNED_DOCUMENT_BLOCKED` | cualquiera | `gd.firma.master.elimina.documento` | Allow |
| Versiones firmadas | `DELETE_SIGNED_VERSIONS_BLOCKED` | cualquiera | `gd.firma.master.elimina.documento` | Allow |
| Snapshot inconsistente | `DELETE_SNAPSHOT_INCONSISTENT` | cualquiera | cualquiera | Deny |
| Estado DB inconsistente | `DELETE_DB_INCONSISTENT_STATE` | cualquiera | cualquiera | Deny |

## NeverOverride

`DeleteOverridePolicy` debe denegar siempre estos codigos, aun si el usuario tiene permisos master:

- `DELETE_NOT_FOUND`
- `DELETE_ALREADY_REMOVED`
- `DEL-BIZ-SHARED-ACTIVE`
- `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`
- `DELETE_WORKFLOW_BLOCKED`
- `DELETE_EXPEDIENTE_BLOCKED`
- `DELETE_SNAPSHOT_INCONSISTENT`
- `DELETE_DB_INCONSISTENT_STATE`

## Adoption Scope

### Adoptar policy

- `DeleteRadicadoInventarioRule`
- `DeleteSignedDocumentRule`
- `DeleteSignedVersionsRule`

### No adoptar como override

- `DeleteOwnershipRule`: preservar ownership, fallback owner/login de `WORKFLOW` y permisos base existentes.
- `DeleteDocuarchiGabinetePermissionRule`: preservar `IdUsuarioDa`, grupo DocuArchi, permisos por gabinete y master.
- `DeleteWorkflowStateRule`: no tocar logica workflow/logdocuarchi; `DELETE_WORKFLOW_BLOCKED` queda `NeverOverride`.

## SourceModule Canonicalization

Valores canonicos:

- `PRODUCCION`
- `WORKFLOW`
- `DOCUARCHI`

Aliases legacy aceptados solo por compatibilidad:

- `GD_PRODUCCION` -> `PRODUCCION`
- `DA_CONSULTA_LIBRE` -> `DOCUARCHI`

Toda comparacion interna debe pasar por `DeleteSourceModuleCatalog.TryNormalize`.

## Runtime Validation

La policy debe denegar sin romper el pipeline cuando encuentre:

- `ruleCode` nulo, vacio o no catalogado.
- `context` nulo.
- `requestId` faltante.
- `sourceModule` nulo, vacio o invalido.
- Permisos nulos o insuficientes.
- Usuario/documento/gabinete insuficiente para la decision.
- Excepcion interna de la policy.

## Observability

Registrar decision con campos:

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

- Information: solicitud, decision allow/deny.
- Warning: runtime input insuficiente, permiso faltante, sourceModule invalido, ruleCode no catalogado.
- Error: excepcion inesperada dentro de la policy.

## Dependency and DI

`DocuArchi.Api/Program.cs` debe registrar:

```csharp
services.AddScoped<IDeleteOverridePolicy, DeleteOverridePolicy>();
```

No se deben agregar dependencias inversas de Services hacia API/MVC.

## Data Access

No se introduce SQL manual nuevo. Si una decision necesita datos adicionales, debe usar abstracciones existentes:

- `IStorageDeleteRestrictionDataProvider`
- repositorios existentes
- `DapperCrudEngine`
- `QueryOptions`

## E2E Strategy

Crear fixtures explicitos en:

```text
Tools/e2e-agent/fixtures/
```

Prefijo:

```text
scrum-215-delete-override-*.inputs.json
```

Cada fixture debe documentar `idAlmacen`, `nombreGabinete`, `sourceModule`, usuario/permisos esperados, precondicion de datos, codigo HTTP esperado y si el caso es destructivo.

Los casos allow con HTTP 200 solo pueden ejecutarse con documentos semilla descartables.

## Documentation

Crear o actualizar en `Docs/GestorDocumental/EliminarDocumento/StorageEngine/`:

- `SCRUM-215-DeleteOverridePolicy.md`
- `SCRUM-215-Matriz-Overrides-Delete.md`
- `SCRUM-215-Pruebas-OverridePolicy-Delete.md`
- `SCRUM-215-E2E-Agent-DeleteOverridePolicy.md`
- `SCRUM-215-Observabilidad-OverridePolicy-Delete.md`
- `SCRUM-215-Compatibilidad-Frontend-DeleteOverridePolicy.md`
- `SCRUM-215-ADR-DeleteOverridePolicy.md`

Actualizar si aplica:

- `SCRUM-215-Implementacion-Detallada-Delete-StorageEngine.md`
- `SCRUM-215-Pruebas-Delete-StorageEngine.md`
- `SCRUM-215-Observabilidad-Delete-StorageEngine.md`
- `SCRUM-237-E2E-Compatibility-DeleteErrors.md`
- `Arquitectura-Final/05-Matriz-Reglas-Prioridad-NoAmbiguedad.md`
- `Arquitectura-Final/08-Pruebas-Criterios-Cierre-Delete.md`

## Mermaid Decision Flow

```mermaid
flowchart TD
    A[Restriction Rule detecta condicion] --> B{Es bloqueo anulable?}
    B -- No --> C[Block con codigo existente]
    B -- Si --> D[IDeleteOverridePolicy.CanOverrideAsync]
    D --> E{NeverOverride?}
    E -- Si --> F[Deny]
    E -- No --> G{Permiso y modulo cumplen matriz?}
    G -- Si --> H[Allow]
    G -- No --> F[Deny]
    H --> I[Rule retorna Allow]
    F --> J[Rule retorna Block con codigo original]
```
