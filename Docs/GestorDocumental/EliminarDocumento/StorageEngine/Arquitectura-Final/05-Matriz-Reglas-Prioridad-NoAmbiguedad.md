# Matriz Reglas, Prioridad y No Ambigüedad

## Nota SCRUM-243

Los valores canonicos de `sourceModule` para Delete son `DOCUARCHI`, `WORKFLOW` y `PRODUCCION`. `RADICACION` es modulo oficial de auditoria/radicacion, pero no es valido para Delete.

Aliases legacy aceptados:

- `DA_CONSULTA_LIBRE` -> `DOCUARCHI`
- `GD_PRODUCCION`, `GD PRODUCCION`, `-GD PRODUCCION` -> `PRODUCCION`
- `Workflow`, `workflow`, `WF`, `WORKFLOW DOCUMENTAL` -> `WORKFLOW`

Las matrices siguientes conservan referencias legacy por trazabilidad historica; para integraciones nuevas deben usarse nombres oficiales.

## Orden de ejecución
1. `10` `DeleteDocumentExistsRule` -> `DELETE_NOT_FOUND`
2. `20` `DeleteAlreadyRemovedRule` -> `DELETE_ALREADY_REMOVED`
3. `25` `DeleteSharedDocumentRule` -> `DEL-BIZ-SHARED-ACTIVE`
4. `27` `DeleteProductionRadicadoRule` -> `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`
5. `30` `DeleteOwnershipRule` -> `DELETE_FORBIDDEN_OWNER`
6. `35` `DeleteDocuarchiGabinetePermissionRule` -> `DELETE_FORBIDDEN_OWNER` (`DOCUARCHI`; alias legacy `DA_CONSULTA_LIBRE`)
7. `40` `DeleteWorkflowStateRule` -> `DELETE_WORKFLOW_BLOCKED`
8. `45` `DeleteRadicadoInventarioRule` -> `DELETE_RADICADO_INVENTORY_BLOCKED`
9. `50` `DeleteExpedienteStateRule` -> `DELETE_EXPEDIENTE_BLOCKED`
10. `55` `DeleteSignedDocumentRule` -> `DELETE_SIGNED_DOCUMENT_BLOCKED`
11. `56` `DeleteSignedVersionsRule` -> `DELETE_SIGNED_VERSIONS_BLOCKED`
12. `60` `DeleteSnapshotConsistencyRule` -> `DELETE_SNAPSHOT_INCONSISTENT`

## Dueño único por causal
1. Documento compartido activo -> `DeleteSharedDocumentRule`.
2. Producción + radicado activo -> `DeleteProductionRadicadoRule`.
3. Relacion workflow funcional y reemplazo workflow -> `DeleteWorkflowStateRule`.
4. Ownership por módulo -> `DeleteOwnershipRule`.

## Regla de no ambigüedad
1. La causal no debe tener dos códigos distintos.
2. La causal no debe bloquear en dos reglas dueñas simultáneamente.
3. Cualquier nueva regla debe declarar su causal y su code estable.

## Matriz profesional de permisos y jerarquias

| Prioridad | Regla | Codigo | PRODUCCION | WORKFLOW | DOCUARCHI | Override |
|---:|---|---|---|---|---|---|
| 10 | Documento no existe | `DELETE_NOT_FOUND` | bloquea | bloquea | bloquea | Ninguno |
| 20 | Ya eliminado | `DELETE_ALREADY_REMOVED` | bloquea | bloquea | bloquea | Ninguno |
| 25 | Compartido activo | `DEL-BIZ-SHARED-ACTIVE` | bloquea | bloquea | bloquea | Ninguno |
| 27 | Produccion/radicado activo | `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE` | bloquea | no aplica | no aplica | Ninguno |
| 30 | Permiso modulo / ownership | `DELETE_FORBIDDEN_OWNER` | requiere `GA_ELIMINA_DOCUMENTOS` | propietario o `MASTER_ELIMINAR_REGISTRO` | no aplica | Segun modulo |
| 35 | Permiso gabinete DocuArchi | `DELETE_FORBIDDEN_OWNER` | no aplica | no aplica | `ELIMINAR_REGISTRO` o `MASTER_ELIMINAR_REGISTRO` | `MASTER_ELIMINAR_REGISTRO` |
| 40 | Relacion workflow funcional desde modulo externo | `DELETE_WORKFLOW_BLOCKED` | bloquea | no aplica | bloquea | Ninguno |
| 40 | Principal workflow sin sustituto | `DELETE_WORKFLOW_BLOCKED` | bloquea | bloquea | bloquea | Ninguno |
| 40 | Principal workflow con sustituto | `DELETE_WORKFLOW_BLOCKED` | bloquea si externo | permite y reemplaza | bloquea si externo | Ninguno desde modulos externos; solo `WORKFLOW` puede continuar por reemplazo transaccional |
| 45 | Inventario/radicado | `DELETE_RADICADO_INVENTORY_BLOCKED` | bloquea | no aplica | no aplica | `MASTER_ELIMINAR_REGISTRO` |
| 50 | Expediente cerrado | `DELETE_EXPEDIENTE_BLOCKED` | bloquea | bloquea | bloquea | Ninguno |
| 55 | Documento firmado | `DELETE_SIGNED_DOCUMENT_BLOCKED` | bloquea | bloquea | bloquea | `gd.firma.master.elimina.documento` |
| 56 | Versiones firmadas | `DELETE_SIGNED_VERSIONS_BLOCKED` | bloquea | bloquea | bloquea | `gd.firma.master.elimina.documento` |
| 60 | Snapshot inconsistente | `DELETE_SNAPSHOT_INCONSISTENT` | bloquea | bloquea | bloquea | Ninguno |

## Reglas de precedencia

1. Integridad global siempre gana sobre permisos.
2. `WORKFLOW` gana sobre modulos externos cuando existe fila funcional en `dat_adic_tar{nombreRuta}`.
3. `MASTER_ELIMINAR_REGISTRO` es override de gabinete/inventario/radicado en `PRODUCCION`, no permiso global absoluto.
4. `gd.firma.master.elimina.documento` solo anula firma; no anula expediente, workflow sin sustituto, compartidos ni inexistencia.
5. Si una regla anterior bloquea, el codigo visible principal corresponde a esa regla por `Order`.
6. Desde SCRUM-239 `DELETE_WORKFLOW_BLOCKED` es `NeverOverride`: no debe anularse desde `DeleteOverridePolicy`.

## SCRUM-251 - Reglas de cleanup post-restricciones

| Prioridad | Regla | Código | Resultado |
|---:|---|---|---|
| 70 | Sin relacion `ra_anexos_respuesta` | `DELETE_RESPONSE_ATTACHMENT_NOT_FOUND` | No bloquea; reporta `0/0` |
| 71 | Relacion unica coincidente | n/a | Elimina fila; continua |
| 72 | Multiples relaciones coincidentes | `DELETE_RESPONSE_ATTACHMENT_DUPLICATED` | No bloquea si todas son consistentes; elimina todas y registra warning |
| 73 | Fila inconsistente con documento | `DELETE_RESPONSE_ATTACHMENT_INCONSISTENT` | Rollback total |
| 74 | Falla resolver/delete o mismatch rows | `DELETE_RESPONSE_ATTACHMENT_CLEANUP_FAILED` | Rollback total |

Estas reglas ocurren despues del pipeline de restricciones y dentro de la fase transaccional DB. No sustituyen bloqueos previos de negocio; cierran integridad referencial funcional si el delete ya fue autorizado.
