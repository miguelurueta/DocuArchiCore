# SCRUM-411 — Observabilidad implementada

## Controller

`GetContent` registra un evento `Information` de inicio y luego un evento de desenlace:

- `Information` para `200` y `304` mediante `LogOutcome`.
- `Warning` para HTTP menor de 500 mediante `Error`.
- `Error` para HTTP 500 mediante `Error`.

Campos del template: `RequestId`, `UserId`, `ImageUidHash`, `StorageTypeCode`, `ContentType`, `PersistedSize`, `ActualSize`, `HttpStatus`, `ErrorCode`, `Stage`, `DurationMs` y `MetaStatus`. En inicio y error varios campos son null porque todavía no existe resultado válido.

## fase

Los valores observados en `Stage` son `start`, `claims`, `service`, `conditional_get`, `success`, `repository` e `integrity`, según la capa que emite el log.

## Service

- Duplicidad: `Error`, stage `repository`, hash y código de integridad.
- Fallo repository: `Error`, stage `repository`, hash, código y detalle pasado por `Sanitize`.
- Diferencia de tamaño: `Warning`, stage `integrity`, storage, MIME y tamaños.

## requestId y hash

- `EnsureRequestId` usa `HttpContext.TraceIdentifier` recortado o crea GUID formato N.
- `HashUid` usa SHA-256 y conserva 12 caracteres hexadecimales minúsculos.
- El hash no es autorización ni ETag.

## Datos excluidos

No se registran `ImageBytes`, Base64, UID completo, alias, JWT/Authorization, HTML ni Blob URL. `Sanitize` redacta el detalle completo si detecta SQL, authorization/bearer/token, password/secret, connection string, `defaultalias`, stack trace o rutas Windows/Unix conocidas; si no detecta esos patrones, limita a 256 caracteres.

## Elementos no verificados

No se verificó un backend remoto de logs, alertas, métricas, Activity/OpenTelemetry ni dashboard específico porque esta implementación sólo contiene llamadas `ILogger`.
