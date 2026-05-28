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
