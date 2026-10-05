# SCRUM-411 — Observabilidad

## requestId

Se garantiza en `meta.requestId` y logs; se usa TraceIdentifier o GUID N.

## fase

Campos `stage`: claims, service, repository, integrity, conditional_get o success; se mide `durationMs`.

## error

Se registra `errorCode`, HTTP status y detalle ya sanitizado sólo para infraestructura. Duplicidad/integridad es Error; validación/404/storage es Warning.

## log

Permitido: requestId, usuarioId confiable, hash UID, storage, MIME, tamaños, status, errorCode, fase y duración. Prohibido: UID completo, alias, JWT/Authorization, bytes/Base64, HTML, SQL, rutas, secrets/passwords y connection strings.
