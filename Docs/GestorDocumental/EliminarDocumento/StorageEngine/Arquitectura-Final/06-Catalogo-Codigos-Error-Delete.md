# Catálogo de Códigos de Error Delete

## Prefijos
1. `DEL-VAL-*` validación.
2. `DEL-BIZ-*` negocio.
3. `DEL-FS-*` físico/compensación.
4. `DELETE_*` legado interno estable.

## Códigos clave SCRUM-228
1. `DEL-BIZ-SHARED-ACTIVE`
2. `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`
3. `DEL-FS-COMPENSATION-PERSISTED`
4. `DEL-FS-COMPENSATION-FAILED`
5. `DEL-FS-XML-INDEX-RECONCILE`

## Códigos workflow SCRUM-238
1. `DELETE_WORKFLOW_BLOCKED`
   - HTTP esperado: `409`.
   - `meta.status`: `business`.
   - Causales:
     - documento con relacion funcional en `dat_adic_tar{nombreRuta}` eliminado desde modulo distinto a `WORKFLOW` y sin `MASTER_ELIMINAR_REGISTRO`;
     - documento principal workflow sin sustituto valido;
     - documento principal workflow con sustituto intentado desde modulo externo.
   - No se decide por `logdocuarchi.ID_TAREA_WF` solamente; ese campo es pista historica.
2. `DELETE_RUNTIME_INVALID`
   - HTTP esperado: `400`.
   - Causales workflow:
     - `nombreRuta`, `nombreGabinete`, `defaulaliaswf` o metadatos dinamicos invalidos para consultar `dat_adic_tar{nombreRuta}`.

## Mapping funcional
1. `validation` -> HTTP `400`
2. `forbidden` -> HTTP `403`
3. `not_found` -> HTTP `404`
4. `business` -> HTTP `409`
5. `error` -> HTTP `500`

## Contrato de respuesta
1. `message` técnico resumido con `requestId`.
2. `errors[].Message` enfocado a usuario.
3. `errors[].code` identificador estable.
4. `meta.requestId` correlación soporte.

## Códigos SCRUM-251 - Anexos respuesta en delete

| Código | Tipo | Uso |
|---|---|---|
| `DELETE_RESPONSE_ATTACHMENT_NOT_FOUND` | warning/informativo | No hay filas coincidentes en `ra_anexos_respuesta`; no bloquea delete |
| `DELETE_RESPONSE_ATTACHMENT_DUPLICATED` | warning/informativo | Existen multiples filas coincidentes; se limpian todas si son consistentes |
| `DELETE_RESPONSE_ATTACHMENT_INCONSISTENT` | business | Fila resuelta no coincide con `idAlmacen`/`nombreGabinete` o FK invalida |
| `DELETE_RESPONSE_ATTACHMENT_CLEANUP_FAILED` | error | Resolver/delete falla o filas eliminadas no coinciden con filas resueltas |

Los codigos son catalogados en `StorageAnexoRespuestaErrorCatalog` para reutilizar el contrato existente de anexos respuesta.
