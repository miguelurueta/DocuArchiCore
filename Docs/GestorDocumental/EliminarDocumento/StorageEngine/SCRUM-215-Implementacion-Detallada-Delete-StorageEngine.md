# SCRUM-215 - Implementacion Detallada Delete StorageEngine (API Boundary)

## Matriz recomendada de reglas, modulos y overrides

Esta matriz define la jerarquia funcional esperada para las reglas de eliminacion. El `Order` del pipeline determina el orden de evaluacion, pero esta matriz documenta que permisos pueden autorizar o saltar una restriccion y cuales bloqueos no deben ser anulados.

| Regla | Codigo | GD_PRODUCCION | WORKFLOW | DA_CONSULTA_LIBRE | Override permitido |
|---|---|---|---|---|---|
| Documento no existe | `DELETE_NOT_FOUND` | bloquea | bloquea | bloquea | Ninguno |
| Ya eliminado | `DELETE_ALREADY_REMOVED` | bloquea | bloquea | bloquea | Ninguno |
| Documento compartido activo | `DEL-BIZ-SHARED-ACTIVE` | bloquea | bloquea | bloquea | Ninguno, salvo decision explicita futura |
| Radicado produccion activo | `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE` | bloquea | no aplica | no aplica | Recomendado: ninguno |
| Ownership / permiso modulo | `DELETE_FORBIDDEN_OWNER` | requiere `GA_ELIMINA_DOCUMENTOS` | owner o `MASTER_ELIMINAR_REGISTRO` | permiso gabinete | Si, segun modulo |
| Permiso gabinete consulta libre | `DELETE_FORBIDDEN_OWNER` | no aplica | no aplica | `ELIMINAR_REGISTRO` o `MASTER_ELIMINAR_REGISTRO` | Si |
| Workflow activo | `DELETE_WORKFLOW_BLOCKED` | bloquea | bloquea | bloquea | Recomendado: ninguno |
| Inventario/radicado | `DELETE_RADICADO_INVENTORY_BLOCKED` | bloquea | no aplica | no aplica | `MASTER_ELIMINAR_REGISTRO` |
| Expediente cerrado | `DELETE_EXPEDIENTE_BLOCKED` | bloquea | bloquea | bloquea | Recomendado: ninguno |
| Documento firmado | `DELETE_SIGNED_DOCUMENT_BLOCKED` | bloquea | bloquea | bloquea | `gd.firma.master.elimina.documento` |
| Versiones firmadas | `DELETE_SIGNED_VERSIONS_BLOCKED` | bloquea | bloquea | bloquea | `gd.firma.master.elimina.documento` |
| Snapshot inconsistente | `DELETE_SNAPSHOT_INCONSISTENT` | bloquea | bloquea | bloquea | Ninguno |
| Estado BD inconsistente | `DELETE_DB_INCONSISTENT_STATE` | bloquea | bloquea | bloquea | Ninguno |

### Alcance de permisos

- `GA_ELIMINA_DOCUMENTOS`: autoriza eliminacion desde `GD_PRODUCCION`; no anula restricciones de negocio, firma o integridad.
- `ELIMINAR_REGISTRO=1`: autoriza eliminacion desde `DA_CONSULTA_LIBRE`; no anula restricciones de negocio, firma o integridad.
- `MASTER_ELIMINAR_REGISTRO=1`: actua como master de gabinete; puede saltar ownership en `WORKFLOW`, autorizar `DA_CONSULTA_LIBRE` y saltar `DELETE_RADICADO_INVENTORY_BLOCKED` en `GD_PRODUCCION`.
- `gd.firma.master.elimina.documento`: permiso especifico para saltar bloqueos por firma digital.

### Bloqueos no anulables por permisos de gabinete

Los siguientes bloqueos no deben ser anulados por `ELIMINAR_REGISTRO` ni por `MASTER_ELIMINAR_REGISTRO`:

- `DELETE_NOT_FOUND`
- `DELETE_ALREADY_REMOVED`
- `DEL-BIZ-SHARED-ACTIVE`
- `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`
- `DELETE_WORKFLOW_BLOCKED`
- `DELETE_EXPEDIENTE_BLOCKED`
- `DELETE_SNAPSHOT_INCONSISTENT`
- `DELETE_DB_INCONSISTENT_STATE`

## Componentes creados

### API
- `DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteDocumentoController.cs`
- `DocuArchi.Api/Program.cs` (registro DI del use case)
- `DocuArchi.Api/appsettings.json` (feature flag)
- `DocuArchi.Api/appsettings.Development.json` (feature flag)

### Servicios
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/IEliminarDocumentoUseCase.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/EliminarDocumentoUseCase.cs`

### Modelos
- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteRequest.cs`
- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteResult.cs`

## Contrato HTTP implementado
- Método: `DELETE`
- Ruta: `/api/gestor-documental/eliminar-documento/{idAlmacen:long}`
- Body: no aplica
- Header opcional: `X-Request-Id`
- Claims obligatorios:
  - `defaulalias`
  - `usuarioid`

## Lógica implementada en controller
- Validación de `idAlmacen > 0`.
- Validación de claims con `IClaimValidationService`.
- Parse estricto de `usuarioid`.
- Gate por toggle `DELETE_STORAGE_ENGINE_V2`.
- Resolución de IP con `IIpHelper`.
- Construcción de request interno `StorageDeleteRequest`.
- Mapeo de estados de negocio:
  - `validation` -> 400
  - `forbidden` -> 403
  - `not_found` -> 404
  - `business` -> 409
  - `error`/default -> 500

## Lógica implementada en use case
- Validaciones de frontera:
  - request no nulo
  - `IdAlmacen > 0`
  - `DefaultDbAlias` requerido
  - `UsuarioId > 0`
- Respuesta funcional de esta fase:
  - `success=false`
  - `meta.status=business`
  - código `DELETE_NOT_IMPLEMENTED`

## Restricciones cumplidas
- Sin SQL manual.
- Sin repositorios.
- Sin transacciones DB.
- Sin delete físico.
- Sin duplicación de servicios existentes.

## Bloqueos Reproducibles Para Frontend (Matriz QA)

Esta sección documenta **cómo reproducir** cada bloqueo del pipeline de restricciones en ambientes QA/UAT.

### Request base para pruebas
- Método: `DELETE`
- Ruta: `/api/gestor-documental/eliminar-documento/{idAlmacen}`
- Query obligatoria:
  - `nombreGabinete`
  - `sourceModule` (`GD_PRODUCCION`, `WORKFLOW`, `DA_CONSULTA_LIBRE`)
- Header recomendado:
  - `X-Request-Id: QA-DELETE-<caso>`
- Claims obligatorios:
  - `defaulalias`
  - `usuarioid`

Ejemplo base:
```bash
curl -X DELETE "https://<host>/api/gestor-documental/eliminar-documento/12345?nombreGabinete=GAB_PRUEBA&sourceModule=GD_PRODUCCION" \
  -H "Authorization: Bearer <token>" \
  -H "X-Request-Id: QA-DELETE-BASE-01"
```

### Matriz de bloqueos (1 ejemplo por restricción)

| # | Regla / Código | Cómo preparar el escenario (precondición) | Request de ejemplo | Respuesta esperada |
|---|---|---|---|---|
| 1 | `DeleteDocumentExistsRule` / `DELETE_NOT_FOUND` | Usar `idAlmacen` inexistente en la tabla del gabinete (`nombreGabinete` válido). | `DELETE .../99999999?nombreGabinete=GAB_PRUEBA&sourceModule=GD_PRODUCCION` | HTTP `404`, `meta.status=not_found`, `errors[0].code=DELETE_NOT_FOUND`. |
| 2 | `DeleteAlreadyRemovedRule` / `DELETE_ALREADY_REMOVED` | Documento con `Snapshot.LastOperation` conteniendo `ELIM` (vía metadata de operación histórica). | `DELETE .../{idEliminado}?nombreGabinete=GAB_PRUEBA&sourceModule=GD_PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DELETE_ALREADY_REMOVED`. |
| 3 | `DeleteSharedDocumentRule` / `DEL-BIZ-SHARED-ACTIVE` | Documento relacionado en `ra_cd_doumentos_gabinete_compartidos` y registro principal compartido activo. | `DELETE .../{idCompartido}?nombreGabinete=GAB_PRUEBA&sourceModule=GD_PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DEL-BIZ-SHARED-ACTIVE`. |
| 4 | `DeleteProductionRadicadoRule` / `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE` | Documento con registro en producción y relación activa con radicado. | `DELETE .../{idProdRad}?nombreGabinete=GAB_PRUEBA&sourceModule=GD_PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`. |
| 5 | `DeleteOwnershipRule` / `DELETE_FORBIDDEN_OWNER` (GD_PRODUCCION) | Usuario sin permiso `GA_ELIMINA_DOCUMENTOS`. | `DELETE .../{idDoc}?nombreGabinete=GAB_PRUEBA&sourceModule=GD_PRODUCCION` | HTTP `403`, `meta.status=forbidden`, `errors[0].code=DELETE_FORBIDDEN_OWNER`. |
| 6 | `DeleteOwnershipRule` / `DELETE_FORBIDDEN_OWNER` (WORKFLOW) | `MASTER_ELIMINAR_REGISTRO=0` y `login` actual distinto al `USER` del gabinete para `ID=idAlmacen`. | `DELETE .../{idWorkflowOwner}?nombreGabinete=GAB_PRUEBA&sourceModule=WORKFLOW` | HTTP `403`, `meta.status=forbidden`, `errors[0].code=DELETE_FORBIDDEN_OWNER`. |
| 7 | `DeleteDocuarchiGabinetePermissionRule` / `DELETE_FORBIDDEN_OWNER` | `sourceModule=DA_CONSULTA_LIBRE` y usuario DA sin permiso eliminar en `permisos_usuarios_gabinetes` para ese gabinete. | `DELETE .../{idDoc}?nombreGabinete=GAB_PRUEBA&sourceModule=DA_CONSULTA_LIBRE` | HTTP `403`, `meta.status=forbidden`, `errors[0].code=DELETE_FORBIDDEN_OWNER`. |
| 8 | `DeleteWorkflowStateRule` / `DELETE_WORKFLOW_BLOCKED` | Documento con `IdTareaWorkflow > 0` en snapshot. | `DELETE .../{idWFActivo}?nombreGabinete=GAB_PRUEBA&sourceModule=GD_PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DELETE_WORKFLOW_BLOCKED`. |
| 9 | `DeleteRadicadoInventarioRule` / `DELETE_RADICADO_INVENTORY_BLOCKED` | En `GD_PRODUCCION`, documento inventariado con radicado asociado activo (sin workflow activo para evitar duplicidad con regla 8). | `DELETE .../{idInventarioRad}?nombreGabinete=GAB_PRUEBA&sourceModule=GD_PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DELETE_RADICADO_INVENTORY_BLOCKED`. |
| 10 | `DeleteExpedienteStateRule` / `DELETE_EXPEDIENTE_BLOCKED` | Documento vinculado a expediente cerrado (`IsExpedienteClosed=true`). | `DELETE .../{idExpCerrado}?nombreGabinete=GAB_PRUEBA&sourceModule=GD_PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DELETE_EXPEDIENTE_BLOCKED`. |
| 11 | `DeleteSignedDocumentRule` / `DELETE_SIGNED_DOCUMENT_BLOCKED` | Documento marcado como firmado y usuario sin bypass master de firma (`UTIL_FIR_MASTER_ELIMINA_DOCUMENTO`). | `DELETE .../{idFirmado}?nombreGabinete=GAB_PRUEBA&sourceModule=GD_PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DELETE_SIGNED_DOCUMENT_BLOCKED`. |
| 12 | `DeleteSignedVersionsRule` / `DELETE_SIGNED_VERSIONS_BLOCKED` | Documento con versiones firmadas (`SignedVersionsCount > 1`) y sin bypass master. | `DELETE .../{idVersFirmadas}?nombreGabinete=GAB_PRUEBA&sourceModule=GD_PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DELETE_SIGNED_VERSIONS_BLOCKED`. |
| 13 | `DeleteSnapshotConsistencyRule` / `DELETE_SNAPSHOT_INCONSISTENT` | Forzar inconsistencia de snapshot (metadatos críticos incompletos o conflictivos para el mismo documento). | `DELETE .../{idInconsistente}?nombreGabinete=GAB_PRUEBA&sourceModule=GD_PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DELETE_SNAPSHOT_INCONSISTENT`. |

### Casos de validación de borde (útiles para FE)

| Caso | Cómo reproducir | Esperado |
|---|---|---|
| SourceModule inválido | `sourceModule=OTRO_MODULO` | HTTP `400`, `meta.status=validation`, `errors[0].code=DELETE_RUNTIME_INVALID`. |
| nombreGabinete vacío | omitir `nombreGabinete` o enviar vacío | HTTP `400`, `meta.status=validation`, `errors[0].field=nombreGabinete`. |
| idAlmacen inválido | `idAlmacen <= 0` | HTTP `400`, `meta.status=validation`, `errors[0].field=idAlmacen`. |

### Ejemplo de payload de respuesta bloqueada
```json
{
  "success": false,
  "message": "Delete blocked: DEL-BIZ-SHARED-ACTIVE | requestId=QA-DELETE-CASE-03 | El documento tiene una relacion compartida activa",
  "data": null,
  "meta": {
    "Status": "business",
    "RequestId": "QA-DELETE-CASE-03"
  },
  "errors": [
    {
      "Type": "Business",
      "Code": "DEL-BIZ-SHARED-ACTIVE",
      "Field": "shared",
      "Message": "El documento tiene una relacion compartida activa",
      "UserMessage": "El documento tiene una relacion compartida activa"
    }
  ]
}
```

### Nota para pruebas FE
- Para reproducibilidad estable, QA debe mantener una **bolsa de IDs de prueba** por escenario (`idCompartido`, `idProdRad`, `idWFActivo`, etc.).
- Siempre enviar `X-Request-Id` para correlacionar UI/backend en logs y facilitar soporte.

### Matriz de ejecución por SourceModule (para QA Front)

Esta matriz ayuda a ejecutar pruebas por módulo sin ambigüedad.

#### GD_PRODUCCION

| Prioridad lógica | Regla/código a probar | Precondición mínima | Esperado |
|---|---|---|---|
| 1 | `DELETE_NOT_FOUND` | ID inexistente en gabinete válido | 404 `not_found` |
| 2 | `DELETE_ALREADY_REMOVED` | `LastOperation` contiene `ELIM` | 409 `business` |
| 3 | `DEL-BIZ-SHARED-ACTIVE` | Relación compartida activa | 409 `business` |
| 4 | `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE` | Producción + radicado activo | 409 `business` |
| 5 | `DELETE_FORBIDDEN_OWNER` (permiso GD) | Usuario sin `GA_ELIMINA_DOCUMENTOS` | 403 `forbidden` |
| 6 | `DELETE_WORKFLOW_BLOCKED` | `IdTareaWorkflow > 0` | 409 `business` |
| 7 | `DELETE_RADICADO_INVENTORY_BLOCKED` | Inventario con radicado activo y sin workflow activo | 409 `business` |
| 8 | `DELETE_EXPEDIENTE_BLOCKED` | Expediente cerrado | 409 `business` |
| 9 | `DELETE_SIGNED_DOCUMENT_BLOCKED` | Documento firmado, sin master firma | 409 `business` |
| 10 | `DELETE_SIGNED_VERSIONS_BLOCKED` | Versiones firmadas > 1, sin master firma | 409 `business` |
| 11 | `DELETE_SNAPSHOT_INCONSISTENT` | Snapshot inconsistente | 409 `business` |

Ejemplo rápido:
```bash
curl -X DELETE "https://<host>/api/gestor-documental/eliminar-documento/{id}?nombreGabinete=GAB_PRUEBA&sourceModule=GD_PRODUCCION" \
  -H "Authorization: Bearer <token>" -H "X-Request-Id: QA-GDP-01"
```

#### WORKFLOW

| Prioridad lógica | Regla/código a probar | Precondición mínima | Esperado |
|---|---|---|---|
| 1 | `DELETE_NOT_FOUND` | ID inexistente en gabinete | 404 `not_found` |
| 2 | `DELETE_ALREADY_REMOVED` | `LastOperation` con `ELIM` | 409 `business` |
| 3 | `DELETE_FORBIDDEN_OWNER` (ownership workflow) | `MASTER_ELIMINAR_REGISTRO=0` y owner != login | 403 `forbidden` |
| 4 | `DELETE_WORKFLOW_BLOCKED` | `IdTareaWorkflow > 0` | 409 `business` |
| 5 | `DELETE_EXPEDIENTE_BLOCKED` | Expediente cerrado (si aplica snapshot) | 409 `business` |
| 6 | `DELETE_SNAPSHOT_INCONSISTENT` | Snapshot inconsistente | 409 `business` |

Ejemplo rápido:
```bash
curl -X DELETE "https://<host>/api/gestor-documental/eliminar-documento/{id}?nombreGabinete=GAB_PRUEBA&sourceModule=WORKFLOW" \
  -H "Authorization: Bearer <token>" -H "X-Request-Id: QA-WF-01"
```

#### DA_CONSULTA_LIBRE

| Prioridad lógica | Regla/código a probar | Precondición mínima | Esperado |
|---|---|---|---|
| 1 | `DELETE_NOT_FOUND` | ID inexistente en gabinete | 404 `not_found` |
| 2 | `DELETE_ALREADY_REMOVED` | `LastOperation` con `ELIM` | 409 `business` |
| 3 | `DELETE_FORBIDDEN_OWNER` (permisos gabinete DA) | Usuario/grupo sin permiso eliminar en gabinete | 403 `forbidden` |
| 4 | `DELETE_WORKFLOW_BLOCKED` | `IdTareaWorkflow > 0` | 409 `business` |
| 5 | `DELETE_EXPEDIENTE_BLOCKED` | Expediente cerrado (si aplica snapshot) | 409 `business` |
| 6 | `DELETE_SNAPSHOT_INCONSISTENT` | Snapshot inconsistente | 409 `business` |

Ejemplo rápido:
```bash
curl -X DELETE "https://<host>/api/gestor-documental/eliminar-documento/{id}?nombreGabinete=GAB_PRUEBA&sourceModule=DA_CONSULTA_LIBRE" \
  -H "Authorization: Bearer <token>" -H "X-Request-Id: QA-DA-01"
```

### Nota de precedencia (global vs módulo)
- Las validaciones globales de existencia/estado (`DELETE_NOT_FOUND`, `DELETE_ALREADY_REMOVED`) se evalúan antes de bloqueos específicos de módulo.
- Si dos causales pudieran coexistir, el pipeline devuelve la causal de la primera regla que bloquee por orden.
- Para pruebas determinísticas de frontend, prepara datos para activar **una sola causal** por caso.

### Matriz UI (Toast esperado por código)

Esta matriz define la traducción sugerida para UI según respuesta de la API.

| Código | HTTP | meta.status | Toast esperado | Mensaje UI (fuente) |
|---|---:|---|---|---|
| `DELETE_RUNTIME_INVALID` | 400 | `validation` | `warning` | `errors[].UserMessage` (o `errors[].Message`) |
| `DELETE_NOT_FOUND` | 404 | `not_found` | `error` | `errors[].UserMessage` |
| `DELETE_ALREADY_REMOVED` | 409 | `business` | `warning` | `errors[].UserMessage` |
| `DEL-BIZ-SHARED-ACTIVE` | 409 | `business` | `warning` | `errors[].UserMessage` |
| `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE` | 409 | `business` | `warning` | `errors[].UserMessage` |
| `DELETE_FORBIDDEN_OWNER` | 403 | `forbidden` | `error` | `errors[].UserMessage` |
| `DELETE_WORKFLOW_BLOCKED` | 409 | `business` | `warning` | `errors[].UserMessage` |
| `DELETE_RADICADO_INVENTORY_BLOCKED` | 409 | `business` | `warning` | `errors[].UserMessage` |
| `DELETE_EXPEDIENTE_BLOCKED` | 409 | `business` | `warning` | `errors[].UserMessage` |
| `DELETE_SIGNED_DOCUMENT_BLOCKED` | 409 | `business` | `warning` | `errors[].UserMessage` |
| `DELETE_SIGNED_VERSIONS_BLOCKED` | 409 | `business` | `warning` | `errors[].UserMessage` |
| `DELETE_SNAPSHOT_INCONSISTENT` | 409 | `business` | `warning` | `errors[].UserMessage` |
| `DEL-FS-COMPENSATION-PERSISTED` | 409 | `business` | `warning` | `errors[].UserMessage` |
| `DEL-FS-COMPENSATION-FAILED` | 500 | `error` | `error` | `errors[].UserMessage` |
| `DEL-INT-UNEXPECTED` | 500 | `error` | `error` | `message` fallback |

Reglas UI de fallback:
1. Si `errors[]` existe, usar primero `errors[0].UserMessage`; si no existe, `errors[0].Message`.
2. Si no hay `errors[]`, usar `message`.
3. Mantener `message` como técnico y `errors[]` como orientado a usuario.
