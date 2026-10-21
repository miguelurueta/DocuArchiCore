# Contrato HTTP

`POST /api/radicacion/estados/{idEstadoRadicado}/cierre`

Autenticación Bearer existente. `Idempotency-Key`: un único valor no vacío, máximo 128 caracteres, sin caracteres de control. ID positivo. Body mínimo:

```json
{"policyVersion":"1.0","confirmed":true}
```

No admite campos adicionales: usuario, alias, propietario, IP, estado ni contexto de clasificación se reciben del cliente. `policyVersion` es versión de contrato, no token de fila.

Éxito 200; la API configura nombres de propiedades sin camelCase global. El envelope conserva sus nombres existentes y los DTO usan PascalCase:

```json
{
  "success": true,
  "message": "RADICATION_CLOSED",
  "data": {
    "IdEstadoRadicado": 123,
    "PreviousState": 0,
    "CurrentState": 2,
    "ClosedAtUtc": "2026-10-21T12:00:00Z",
    "Replayed": false,
    "AuditId": 45
  },
  "errors": [],
  "meta": {"Status":"ok","RequestId":"request:example","ResponseVersion":"1.0"}
}
```

Ejemplo abreviado: AppMeta conserva además campos comunes de paginación/otros valores según el serializador. Replay mantiene datos originales, con `Replayed=true` y `meta.Status=replayed`; el RequestId corresponde al nuevo intento. La ausencia de resultado canónico compatible nunca convierte estado 2 en éxito.

| HTTP | errors[].Code |
|---|---|
| 400 | RADICATION_CLOSE_INVALID_REQUEST |
| 401 | Challenge del middleware de autenticación existente; no se sustituye por AppResponses. |
| 403 | RADICATION_CLOSE_ACCESS_DENIED |
| 404 | RADICATION_CLOSE_NOT_FOUND |
| 409 | RADICATION_CLOSE_POLICY_MISMATCH |
| 409 | RADICATION_CLOSE_CONCURRENCY_CONFLICT |
| 409 | RADICATION_CLOSE_IDEMPOTENCY_CONFLICT |
| 503 | RADICATION_CLOSE_ATOMICITY_UNAVAILABLE |
| 500 | RADICATION_CLOSE_UNEXPECTED_ERROR |

En los fallos del comando `message` contiene el código público; `errors[].UserMessage` contiene texto funcional. `meta.Metadata` publica Stage, Operation, TechnicalCode, TechnicalDetail y RollbackFailed controlados; RequestId permite correlación. No incluye alias, llave, hash, SQL o excepción cruda.

El GET `/politica-terminacion` conserva su contrato, mensajes/códigos/estados existentes; únicamente CloseRadication añade `NextAction.CommandUri` con la ruta canónica. El significado de message del GET no se reemplaza por el del POST.
