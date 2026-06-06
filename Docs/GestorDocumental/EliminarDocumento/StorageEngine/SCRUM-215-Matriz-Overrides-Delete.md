# SCRUM-215 - Matriz de Overrides Delete

## Matriz canonica

| Codigo | Regla dueña | Override | Condicion | Razon si deniega |
|---|---|---|---|---|
| `DELETE_RADICADO_INVENTORY_BLOCKED` | `DeleteRadicadoInventarioRule` | Si | `sourceModule=PRODUCCION` y `HasMasterDeleteByGabineteAsync(usuarioId, gabinete, defaultDbAlias)` | `permission_missing` o `radicado_inventory_requires_produccion` |
| `DELETE_SIGNED_DOCUMENT_BLOCKED` | `DeleteSignedDocumentRule` | Si | `HasPermission(gd.firma.master.elimina.documento)` | `permission_missing` |
| `DELETE_SIGNED_VERSIONS_BLOCKED` | `DeleteSignedVersionsRule` | Si | `HasPermission(gd.firma.master.elimina.documento)` | `permission_missing` |
| `DELETE_WORKFLOW_BLOCKED` | `DeleteWorkflowStateRule` | No | Nunca | `never_override` |
| `DELETE_NOT_FOUND` | `DeleteDocumentExistsRule` | No | Nunca | `never_override` |
| `DELETE_ALREADY_REMOVED` | `DeleteAlreadyRemovedRule` | No | Nunca | `never_override` |
| `DEL-BIZ-SHARED-ACTIVE` | `DeleteSharedDocumentRule` | No | Nunca | `never_override` |
| `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE` | `DeleteProductionRadicadoRule` | No | Nunca | `never_override` |
| `DELETE_EXPEDIENTE_BLOCKED` | `DeleteExpedienteStateRule` | No | Nunca | `never_override` |
| `DELETE_SNAPSHOT_INCONSISTENT` | `DeleteSnapshotConsistencyRule` | No | Nunca | `never_override` |
| `DELETE_DB_INCONSISTENT_STATE` | Transaccion/estado interno | No | Nunca | `never_override` |

## Modulos

| Entrada legacy | Modulo normalizado |
|---|---|
| `GD_PRODUCCION` | `PRODUCCION` |
| `GD PRODUCCION` | `PRODUCCION` |
| `-GD PRODUCCION` | `PRODUCCION` |
| `DA_CONSULTA_LIBRE` | `DOCUARCHI` |
| `WF` | `WORKFLOW` |
| `WORKFLOW DOCUMENTAL` | `WORKFLOW` |

## Regla tecnica

`IDeleteOverridePolicy` no reemplaza la autorizacion base. La regla primero detecta la causal real; solo despues de confirmar la causal consulta si existe una excepcion permitida.

