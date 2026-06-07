# SCRUM-215 - Implementacion Detallada Delete StorageEngine (API Boundary)

## Nota SCRUM-243 - Modulos oficiales

Desde SCRUM-243 los nombres canonicos de modulo son:

- `DOCUARCHI`: reemplaza funcionalmente a `DA_CONSULTA_LIBRE`.
- `PRODUCCION`: reemplaza funcionalmente a `GD_PRODUCCION`.
- `WORKFLOW`: se mantiene.
- `RADICACION`: modulo oficial de auditoria/radicacion, invalido como `sourceModule` de Delete.

Las referencias a `DA_CONSULTA_LIBRE`, `GD_PRODUCCION`, `Workflow`, `WF` o `WORKFLOW DOCUMENTAL` en este documento deben leerse como aliases legacy de entrada o historicos, no como valores canonicos nuevos. Las nuevas escrituras en `logdocuarchi.MODULO_REGISTRO` deben persistir `DOCUARCHI`, `PRODUCCION` o `WORKFLOW`.

## Actualizacion SCRUM-243 - Fase DB Delete

Cambios vigentes para la API `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}`:

1. `sourceModule` se normaliza antes de ejecutar reglas y auditoria:
   - `GD_PRODUCCION`, `GD PRODUCCION`, `-GD PRODUCCION`, `Produccion` -> `PRODUCCION`
   - `DA_CONSULTA_LIBRE`, `DOCUARCHI CONTENEDOR` -> `DOCUARCHI`
   - `Workflow`, `WF`, `WORKFLOW DOCUMENTAL` -> `WORKFLOW`
2. Cuando la eliminacion llega a commit DB, `logdocuarchi.MODULO_REGISTRO` debe persistir el valor oficial normalizado.
3. Si el documento tiene registro en `registro_producion_documental`, la fase DB debe eliminar fisicamente esa fila. Ya no se debe actualizar `ESTADO_ELIMINA_PRODUCION_DOCUMENTAL=1` como politica de eliminacion.
4. Si al revertir folios de expediente el calculo de `NUMERO_FOLIOS_CONTENIDOS` o `NUMERO_ELECTRONICO_CONTENIDO` queda negativo, el contador final se normaliza a `0` y se registra warning tecnico. Esto evita bloquear una eliminacion valida por datos historicos ya inconsistentes.
5. La no-negatividad de `disco_detalle.NUMERO_IMAGENES`, `disco_detalle.NUMPAG_CARP` y folios de unidad de conservacion se mantiene como control de integridad transaccional.

Evidencia E2E:

- Documento `16169`, gabinete `CONTABIL`, `sourceModule=PRODUCCION`.
- Resultado: HTTP `200`, `DELETE_DB_OK`, `DELETE_PHYSICAL_OK`, `DELETE_OK`.
- Se observo clamp de folios a `0` para expediente `439`.

## Matriz recomendada de reglas, modulos y overrides

Esta matriz define la jerarquia funcional esperada para las reglas de eliminacion. El `Order` del pipeline determina el orden de evaluacion, pero esta matriz documenta que permisos pueden autorizar o saltar una restriccion y cuales bloqueos no deben ser anulados.

| Regla | Codigo | PRODUCCION | WORKFLOW | DOCUARCHI | Override permitido |
|---|---|---|---|---|---|
| Documento no existe | `DELETE_NOT_FOUND` | bloquea | bloquea | bloquea | Ninguno |
| Ya eliminado | `DELETE_ALREADY_REMOVED` | bloquea | bloquea | bloquea | Ninguno |
| Documento compartido activo | `DEL-BIZ-SHARED-ACTIVE` | bloquea | bloquea | bloquea | Ninguno, salvo decision explicita futura |
| Radicado produccion activo | `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE` | bloquea | no aplica | no aplica | Recomendado: ninguno |
| Ownership / permiso modulo | `DELETE_FORBIDDEN_OWNER` | requiere `GA_ELIMINA_DOCUMENTOS` | owner o `MASTER_ELIMINAR_REGISTRO` | permiso gabinete | Si, segun modulo |
| Permiso gabinete DocuArchi | `DELETE_FORBIDDEN_OWNER` | no aplica | no aplica | `ELIMINAR_REGISTRO` o `MASTER_ELIMINAR_REGISTRO` | Si |
| Relacion workflow funcional desde modulo externo | `DELETE_WORKFLOW_BLOCKED` | bloquea si hay fila en `dat_adic_tar{nombreRuta}` | no aplica | bloquea si hay fila en `dat_adic_tar{nombreRuta}` | Ninguno desde SCRUM-239; `NeverOverride` |
| Documento principal workflow sin sustituto | `DELETE_WORKFLOW_BLOCKED` | bloquea | bloquea | bloquea | Ninguno |
| Documento principal workflow con sustituto | `DELETE_WORKFLOW_BLOCKED` | bloquea si origen no es `WORKFLOW` | permite y reemplaza | bloquea si origen no es `WORKFLOW` | Ninguno desde SCRUM-239; en `WORKFLOW` aplica flujo normal |
| Inventario/radicado | `DELETE_RADICADO_INVENTORY_BLOCKED` | bloquea | no aplica | no aplica | `MASTER_ELIMINAR_REGISTRO` |
| Expediente cerrado | `DELETE_EXPEDIENTE_BLOCKED` | bloquea | bloquea | bloquea | Recomendado: ninguno |
| Documento firmado | `DELETE_SIGNED_DOCUMENT_BLOCKED` | bloquea | bloquea | bloquea | `gd.firma.master.elimina.documento` |
| Versiones firmadas | `DELETE_SIGNED_VERSIONS_BLOCKED` | bloquea | bloquea | bloquea | `gd.firma.master.elimina.documento` |
| Snapshot inconsistente | `DELETE_SNAPSHOT_INCONSISTENT` | bloquea | bloquea | bloquea | Ninguno |
| Estado BD inconsistente | `DELETE_DB_INCONSISTENT_STATE` | bloquea | bloquea | bloquea | Ninguno |

### Jerarquia de permisos y restricciones

La eliminacion se decide en dos planos: primero las restricciones globales de integridad y negocio, luego la autorizacion propia del modulo. Un permiso nunca convierte un documento inexistente, eliminado o inconsistente en eliminable. Los permisos solo autorizan el canal de eliminacion cuando la restriccion de negocio lo permite.

1. Reglas no anulables:
   `DELETE_NOT_FOUND`, `DELETE_ALREADY_REMOVED`, `DEL-BIZ-SHARED-ACTIVE`, `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`, `DELETE_EXPEDIENTE_BLOCKED`, `DELETE_SNAPSHOT_INCONSISTENT`, `DELETE_DB_INCONSISTENT_STATE`.
2. Reglas anulables solo por permiso especializado:
   `DELETE_SIGNED_DOCUMENT_BLOCKED` y `DELETE_SIGNED_VERSIONS_BLOCKED` solo con `gd.firma.master.elimina.documento`.
3. Reglas autorizables por master de gabinete:
   ownership `WORKFLOW`, permisos de `DOCUARCHI` y `DELETE_RADICADO_INVENTORY_BLOCKED` en `PRODUCCION`.
4. Regla workflow con jerarquia superior al modulo:
   si existe fila funcional en `dat_adic_tar{nombreRuta}`, el documento pertenece al estado de una tarea workflow. Por defecto solo `sourceModule=WORKFLOW` puede eliminarlo cuando la propia regla workflow lo permite. `PRODUCCION` y `DOCUARCHI` quedan bloqueados y `MASTER_ELIMINAR_REGISTRO` no anula `DELETE_WORKFLOW_BLOCKED` desde SCRUM-239.

### Correccion SCRUM-238: bloqueo workflow funcional

`DELETE_WORKFLOW_BLOCKED` no debe decidirse usando solamente
`logdocuarchi.ID_TAREA_WF`. Ese campo es historico/auditoria y solo sirve como
pista para ubicar la tarea. La fuente funcional de verdad queda en
`dat_adic_tar{nombreRuta}`.

Flujo actualizado:

1. `StorageDeleteRestrictionDataProvider` resuelve el snapshot base y entrega
   el ultimo log historico al `WorkflowDeleteRelationResolver`.
2. `WorkflowDeleteRelationResolver` consulta `IWorkflowDeleteRelationRepository`.
3. El repositorio resuelve `nombreRuta` desde `rutas_workflow.Nombre_Ruta` y
   consulta `dat_adic_tar{nombreRuta}` por
   `INICIO_TAREAS_WORKFLOW_ID_TAREA`.
4. Si no hay fila funcional, el delete permite continuar aunque el historico
   tenga `ID_TAREA_WF`.
5. Si `ID_IMAGEN` apunta al documento eliminado, se trata como documento
   principal workflow.
6. Para documento principal se busca sustituto en `<nombreGabinete>` con
   `ENLASE = RADICADO` e `ID <> idAlmacen`.
7. Si hay sustituto y el origen es `WORKFLOW`, se agenda
   `WorkflowDeleteReplacementUpdate`.
8. `StorageDeleteTransactionCoordinator` actualiza
   `dat_adic_tar{nombreRuta}.ID_IMAGEN` dentro de la misma transaccion del
   delete. Si el update falla, se hace rollback completo.
9. Si existe fila funcional en `dat_adic_tar{nombreRuta}` y el origen no es
   `WORKFLOW`, se bloquea `DELETE_WORKFLOW_BLOCKED` para evitar que otro modulo
   rompa la referencia de la tarea. Desde SCRUM-239 este bloqueo queda
   clasificado como `NeverOverride`; ningun permiso lo anula.

Decisiones:

- Sin fila funcional en `dat_adic_tar{nombreRuta}`: permite.
- Documento no principal workflow desde `WORKFLOW`: permite.
- Documento no principal workflow desde modulo externo: bloquea
  `DELETE_WORKFLOW_BLOCKED`; `MASTER_ELIMINAR_REGISTRO` no lo anula desde SCRUM-239.
- Documento principal sin sustituto: bloquea `DELETE_WORKFLOW_BLOCKED`.
- Documento principal con sustituto desde origen distinto a `WORKFLOW`: bloquea
  `DELETE_WORKFLOW_BLOCKED`; `MASTER_ELIMINAR_REGISTRO` no lo anula desde SCRUM-239.
- Documento principal con sustituto desde `WORKFLOW`: permite y reemplaza
  `dat_adic_tar{nombreRuta}.ID_IMAGEN` dentro de la transaccion.
- Identificadores dinamicos invalidos: bloquea `DELETE_RUNTIME_INVALID`.

### Alcance de permisos

- `GA_ELIMINA_DOCUMENTOS`: autoriza eliminacion desde `PRODUCCION`; no anula restricciones de negocio, firma o integridad.
- `ELIMINAR_REGISTRO=1`: autoriza eliminacion desde `DOCUARCHI`; no anula restricciones de negocio, firma o integridad.
- `MASTER_ELIMINAR_REGISTRO=1`: actua como master de gabinete; puede saltar ownership en `WORKFLOW`, autorizar `DOCUARCHI` y saltar `DELETE_RADICADO_INVENTORY_BLOCKED` en `PRODUCCION`. Desde SCRUM-239 no anula `DELETE_WORKFLOW_BLOCKED`.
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

Nota SCRUM-239: este documento historicamente describia
`DELETE_WORKFLOW_BLOCKED` como parcialmente anulable. La decision vigente lo
reclasifica como `NeverOverride`. Si el bloqueo se origina por workflow, la
salida esperada es Deny aunque el usuario tenga `MASTER_ELIMINAR_REGISTRO`.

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
  - `sourceModule` (`PRODUCCION`, `WORKFLOW`, `DOCUARCHI`; aliases legacy aceptados por compatibilidad)
- Header recomendado:
  - `X-Request-Id: QA-DELETE-<caso>`
- Claims obligatorios:
  - `defaulalias`
  - `usuarioid`

Ejemplo base:
```bash
curl -X DELETE "https://<host>/api/gestor-documental/eliminar-documento/12345?nombreGabinete=GAB_PRUEBA&sourceModule=PRODUCCION" \
  -H "Authorization: Bearer <token>" \
  -H "X-Request-Id: QA-DELETE-BASE-01"
```

### Matriz de bloqueos (1 ejemplo por restricción)

| # | Regla / Código | Cómo preparar el escenario (precondición) | Request de ejemplo | Respuesta esperada |
|---|---|---|---|---|
| 1 | `DeleteDocumentExistsRule` / `DELETE_NOT_FOUND` | Usar `idAlmacen` inexistente en la tabla del gabinete (`nombreGabinete` valido). | `DELETE .../99999999?nombreGabinete=GAB_PRUEBA&sourceModule=PRODUCCION` | HTTP `404`, `meta.status=not_found`, `errors[0].code=DELETE_NOT_FOUND`. |
| 2 | `DeleteAlreadyRemovedRule` / `DELETE_ALREADY_REMOVED` | Documento con `Snapshot.LastOperation` conteniendo `ELIM` (via metadata de operacion historica). | `DELETE .../{idEliminado}?nombreGabinete=GAB_PRUEBA&sourceModule=PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DELETE_ALREADY_REMOVED`. |
| 3 | `DeleteSharedDocumentRule` / `DEL-BIZ-SHARED-ACTIVE` | Documento relacionado en `ra_cd_doumentos_gabinete_compartidos` y registro principal compartido activo. | `DELETE .../{idCompartido}?nombreGabinete=GAB_PRUEBA&sourceModule=PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DEL-BIZ-SHARED-ACTIVE`. |
| 4 | `DeleteProductionRadicadoRule` / `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE` | Documento con registro en produccion y relacion activa con radicado. | `DELETE .../{idProdRad}?nombreGabinete=GAB_PRUEBA&sourceModule=PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`. |
| 5 | `DeleteOwnershipRule` / `DELETE_FORBIDDEN_OWNER` (PRODUCCION) | Usuario sin permiso `GA_ELIMINA_DOCUMENTOS`. | `DELETE .../{idDoc}?nombreGabinete=GAB_PRUEBA&sourceModule=PRODUCCION` | HTTP `403`, `meta.status=forbidden`, `errors[0].code=DELETE_FORBIDDEN_OWNER`. |
| 6 | `DeleteOwnershipRule` / `DELETE_FORBIDDEN_OWNER` (WORKFLOW) | `MASTER_ELIMINAR_REGISTRO=0` y `login` actual distinto al `USER` del gabinete para `ID=idAlmacen`. | `DELETE .../{idWorkflowOwner}?nombreGabinete=GAB_PRUEBA&sourceModule=WORKFLOW` | HTTP `403`, `meta.status=forbidden`, `errors[0].code=DELETE_FORBIDDEN_OWNER`. |
| 7 | `DeleteDocuarchiGabinetePermissionRule` / `DELETE_FORBIDDEN_OWNER` | `sourceModule=DOCUARCHI` y usuario sin permiso eliminar en `permisos_usuarios_gabinetes` para ese gabinete. | `DELETE .../{idDoc}?nombreGabinete=GAB_PRUEBA&sourceModule=DOCUARCHI` | HTTP `403`, `meta.status=forbidden`, `errors[0].code=DELETE_FORBIDDEN_OWNER`. |
| 8 | `DeleteWorkflowStateRule` / `DELETE_WORKFLOW_BLOCKED` | Documento con pista workflow y fila funcional en `dat_adic_tar{nombreRuta}`. Desde modulo externo y sin `MASTER_ELIMINAR_REGISTRO`. | `DELETE .../{idWFRelacionado}?nombreGabinete=GAB_PRUEBA&sourceModule=PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DELETE_WORKFLOW_BLOCKED`. |
| 9 | `DeleteRadicadoInventarioRule` / `DELETE_RADICADO_INVENTORY_BLOCKED` | En `PRODUCCION`, documento inventariado con radicado asociado activo (sin relacion workflow funcional para evitar duplicidad con regla 8). | `DELETE .../{idInventarioRad}?nombreGabinete=GAB_PRUEBA&sourceModule=PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DELETE_RADICADO_INVENTORY_BLOCKED`. |
| 10 | `DeleteExpedienteStateRule` / `DELETE_EXPEDIENTE_BLOCKED` | Documento vinculado a expediente cerrado (`IsExpedienteClosed=true`). | `DELETE .../{idExpCerrado}?nombreGabinete=GAB_PRUEBA&sourceModule=PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DELETE_EXPEDIENTE_BLOCKED`. |
| 11 | `DeleteSignedDocumentRule` / `DELETE_SIGNED_DOCUMENT_BLOCKED` | Documento marcado como firmado y usuario sin bypass master de firma (`UTIL_FIR_MASTER_ELIMINA_DOCUMENTO`). | `DELETE .../{idFirmado}?nombreGabinete=GAB_PRUEBA&sourceModule=PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DELETE_SIGNED_DOCUMENT_BLOCKED`. |
| 12 | `DeleteSignedVersionsRule` / `DELETE_SIGNED_VERSIONS_BLOCKED` | Documento con versiones firmadas (`SignedVersionsCount > 1`) y sin bypass master. | `DELETE .../{idVersFirmadas}?nombreGabinete=GAB_PRUEBA&sourceModule=PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DELETE_SIGNED_VERSIONS_BLOCKED`. |
| 13 | `DeleteSnapshotConsistencyRule` / `DELETE_SNAPSHOT_INCONSISTENT` | Forzar inconsistencia de snapshot (metadatos criticos incompletos o conflictivos para el mismo documento). | `DELETE .../{idInconsistente}?nombreGabinete=GAB_PRUEBA&sourceModule=PRODUCCION` | HTTP `409`, `meta.status=business`, `errors[0].code=DELETE_SNAPSHOT_INCONSISTENT`. |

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

#### PRODUCCION

| Prioridad lógica | Regla/código a probar | Precondición mínima | Esperado |
|---|---|---|---|
| 1 | `DELETE_NOT_FOUND` | ID inexistente en gabinete válido | 404 `not_found` |
| 2 | `DELETE_ALREADY_REMOVED` | `LastOperation` contiene `ELIM` | 409 `business` |
| 3 | `DEL-BIZ-SHARED-ACTIVE` | Relación compartida activa | 409 `business` |
| 4 | `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE` | Producción + radicado activo | 409 `business` |
| 5 | `DELETE_FORBIDDEN_OWNER` (permiso produccion) | Usuario sin `GA_ELIMINA_DOCUMENTOS` | 403 `forbidden` |
| 6 | `DELETE_WORKFLOW_BLOCKED` | Fila funcional workflow en `dat_adic_tar{nombreRuta}` y usuario sin `MASTER_ELIMINAR_REGISTRO` | 409 `business` |
| 7 | `DELETE_RADICADO_INVENTORY_BLOCKED` | Inventario con radicado activo y sin relacion workflow funcional | 409 `business` |
| 8 | `DELETE_EXPEDIENTE_BLOCKED` | Expediente cerrado | 409 `business` |
| 9 | `DELETE_SIGNED_DOCUMENT_BLOCKED` | Documento firmado, sin master firma | 409 `business` |
| 10 | `DELETE_SIGNED_VERSIONS_BLOCKED` | Versiones firmadas > 1, sin master firma | 409 `business` |
| 11 | `DELETE_SNAPSHOT_INCONSISTENT` | Snapshot inconsistente | 409 `business` |

Ejemplo rápido:
```bash
curl -X DELETE "https://<host>/api/gestor-documental/eliminar-documento/{id}?nombreGabinete=GAB_PRUEBA&sourceModule=PRODUCCION" \
  -H "Authorization: Bearer <token>" -H "X-Request-Id: QA-PROD-01"
```

#### WORKFLOW

| Prioridad lógica | Regla/código a probar | Precondición mínima | Esperado |
|---|---|---|---|
| 1 | `DELETE_NOT_FOUND` | ID inexistente en gabinete | 404 `not_found` |
| 2 | `DELETE_ALREADY_REMOVED` | `LastOperation` con `ELIM` | 409 `business` |
| 3 | `DELETE_FORBIDDEN_OWNER` (ownership workflow) | `MASTER_ELIMINAR_REGISTRO=0` y owner != login | 403 `forbidden` |
| 4 | `DELETE_WORKFLOW_BLOCKED` | Documento principal workflow sin sustituto; o relacion runtime invalida | 409 `business` |
| 5 | `DELETE_OK` con reemplazo | Documento principal con sustituto valido | 200; actualiza `dat_adic_tar{nombreRuta}.ID_IMAGEN` |
| 6 | `DELETE_EXPEDIENTE_BLOCKED` | Expediente cerrado (si aplica snapshot) | 409 `business` |
| 7 | `DELETE_SNAPSHOT_INCONSISTENT` | Snapshot inconsistente | 409 `business` |

Ejemplo rápido:
```bash
curl -X DELETE "https://<host>/api/gestor-documental/eliminar-documento/{id}?nombreGabinete=GAB_PRUEBA&sourceModule=WORKFLOW" \
  -H "Authorization: Bearer <token>" -H "X-Request-Id: QA-WF-01"
```

#### DOCUARCHI

| Prioridad lógica | Regla/código a probar | Precondición mínima | Esperado |
|---|---|---|---|
| 1 | `DELETE_NOT_FOUND` | ID inexistente en gabinete | 404 `not_found` |
| 2 | `DELETE_ALREADY_REMOVED` | `LastOperation` con `ELIM` | 409 `business` |
| 3 | `DELETE_FORBIDDEN_OWNER` (permisos gabinete DocuArchi) | Usuario/grupo sin permiso eliminar en gabinete | 403 `forbidden` |
| 4 | `DELETE_WORKFLOW_BLOCKED` | Fila funcional workflow en `dat_adic_tar{nombreRuta}` y usuario sin `MASTER_ELIMINAR_REGISTRO` | 409 `business` |
| 5 | `DELETE_EXPEDIENTE_BLOCKED` | Expediente cerrado (si aplica snapshot) | 409 `business` |
| 6 | `DELETE_SNAPSHOT_INCONSISTENT` | Snapshot inconsistente | 409 `business` |

Ejemplo rápido:
```bash
curl -X DELETE "https://<host>/api/gestor-documental/eliminar-documento/{id}?nombreGabinete=GAB_PRUEBA&sourceModule=DOCUARCHI" \
  -H "Authorization: Bearer <token>" -H "X-Request-Id: QA-DOCUARCHI-01"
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

## SCRUM-251 - Limpieza transaccional de `ra_anexos_respuesta`

### Objetivo
Cerrar la brecha de integridad funcional donde un documento eliminado por Delete StorageEngineV2 podia dejar relaciones en `ra_anexos_respuesta` apuntando a un `id_imagen_gabinete` inexistente.

### Source of truth

| Tabla | Columnas relevantes | Uso |
|---|---|---|
| `ra_anexos_respuesta` | `id_anexo_respuesta`, `ra_respuesta_radicado_ID_RESPUESTA_RADICADO`, `id_imagen_gabinete`, `nombre_gabinete`, `nombre_archivo` | Relacion funcional entre respuesta radicado y documento almacenado |

La clave oficial de limpieza es:

```text
id_imagen_gabinete = idAlmacen
nombre_gabinete = nombreGabinete
```

`nombre_archivo` es metadata de validacion/reporte, no llave de limpieza.

### Implementacion

- `IStorageDeleteWriteRepository` agrega `ResolveAnexosRespuestaByDocumentoAsync` y `DeleteAnexosRespuestaByDocumentoAsync`.
- Ambas operaciones usan `DapperCrudEngine`, `QueryOptions`, `IDbConnection` e `IDbTransaction` compartidos.
- `StorageDeleteTransactionCoordinator` resuelve anexos luego del lock de documento/disco y elimina relaciones antes del commit.
- `StorageDeleteMutationReport` agrega campos `ResponseAttachmentRowsFound`, `ResponseAttachmentRowsDeleted`, `ResponseAttachmentCleanupExecuted`, `ResponseAttachmentCleanupFailed` y `RollbackExecuted`.
- `RowsAffected["delete_response_attachments"]` registra filas eliminadas.

### Politica

| Caso | Resultado |
|---|---|
| Sin filas coincidentes | Continua delete; reporta `0/0` |
| Una fila | Elimina relacion; continua |
| Multiples filas | Elimina todas; registra warning |
| Metadata no bloqueante (`nombre_gabinete` o `nombre_archivo` fuera de politica) | Continua cleanup; registra warning estructurado |
| Resolver/delete falla | Rollback total |
| Filas eliminadas != filas resueltas | Rollback total |
| FK/source-of-truth inconsistente | Rollback total |

### Evidencia

```bash
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "StorageDeleteWriteRepositoryTests|StorageDeleteTransactionCoordinatorTests"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~Delete|FullyQualifiedName~StorageDelete"
```

Resultados: pruebas focales 25/25 y pruebas amplias Delete/StorageDelete 145/145.

E2E SCRUM-251 local:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target eliminar-documento --input-file Tools/e2e-agent/fixtures/scrum-251-delete-anexo-respuesta-workflow-9931.inputs.json --allow-mutations --allow-destructive
```

Resultado: passed. El delete de `idAlmacen=9931`, `nombreGabinete=Correspo`, `sourceModule=WORKFLOW` ejecuto cleanup con `idRespuestaRadicado=640`, `attachmentRowsFound=1`, `attachmentRowsDeleted=1`, `attachmentCleanupExecuted=True`, `attachmentCleanupFailed=False`, commit DB exitoso y fase fisica `DELETE_PHYSICAL_OK`.
