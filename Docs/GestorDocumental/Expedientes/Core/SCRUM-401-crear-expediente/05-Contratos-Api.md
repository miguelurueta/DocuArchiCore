# Contrato API

## Claim y autorización

Bearer obligatorio por `[Authorize]`. `usuarioid`/`uid`, `emp`, `login` y `defaulalias` se resuelven en backend; el body no puede sustituirlos. El permiso funcional es `GA_REGISTRA_EXPEDIENTES`.

## Codigos HTTP

`201` éxito; `400` model binding o dominio; `401` autenticación; `403` permiso/scope; `404` instrumento; `422` clasificación, referencia o retención; `500` infraestructura.

## Codigos Funcionales

`EXPEDIENTE_CREATED`, `EXPEDIENTE_CREATE_FORBIDDEN`, `EXPEDIENTE_SCOPE_FORBIDDEN`, `EXPEDIENTE_CONTEXT_INVALID`, `EXPEDIENTE_REQUEST_INVALID`, `EXPEDIENTE_DATES_INVALID`, `EXPEDIENTE_INSTRUMENT_NOT_FOUND`, `EXPEDIENTE_CLASSIFICATION_INVALID`, `EXPEDIENTE_RETENTION_NOT_CONFIGURED`, `EXPEDIENTE_REFERENCE_INVALID` y `EXPEDIENTE_CREATE_FAILED`.

## Compatibilidad

Endpoint aditivo; conserva `create-model`. Los `400` de DataAnnotations usan `ValidationProblemDetails`; los errores del caso de uso usan `AppResponses`.

## Sanitizacion

No expone SQL, rutas, stack trace, secretos, token ni connection string. El dominio entrega código, mensaje seguro y `requestId`.

## POST /api/gestion-expedientes

Autorización: Bearer JWT y permiso `GA_REGISTRA_EXPEDIENTES`.

Request de ejemplo:

```json
{
  "nombreExpediente": "SCRUM-401 E2E 20260917T141500Z",
  "aliasExpediente": "Prueba automática SCRUM-401",
  "idTipoExpediente": 1,
  "idTipoUnidadDocumental": 2,
  "idInstrumento": 10,
  "idCiclo": 1,
  "idFondo": 3,
  "idOrganigrama": 1,
  "idArea": 12,
  "idSerie": 20,
  "idSubSerie": 30,
  "fechaExtremaInicial": "2026-09-17T00:00:00",
  "fechaExtremaFinal": null,
  "numeroFolios": 10,
  "nombreResponsable": "Responsable contractual",
  "identificacionResponsable": "DOC-001",
  "idUnidadConservacion": 4
}
```

Los IDs son ilustrativos; una prueba live debe descubrir valores reales desde los catálogos. Están prohibidas las propiedades `codigoUnico`, `codigoCorto`, `consecutivo`, `defaultAlias`, `scope` y `empresaId`.

Respuesta `201 Created` observada en el E2E real final del 2026-09-18:

```json
{
  "success": true,
  "message": "EXPEDIENTE_CREATED",
  "data": {
    "idExpediente": 586,
    "codigoUnico": "2600000604",
    "codigoCorto": "26-2-141-604",
    "consecutivo": 604,
    "aliasExpediente": "SCRUM-401 E2E 2026-09-18T14:55:12.439Z",
    "fechaRetencionGestion": "2027-09-18T00:00:00",
    "fechaRetencionCentral": "2037-09-18T00:00:00"
  },
  "meta": { "status": "success", "requestId": "..." },
  "errors": []
}
```

El E2E confirmó 56 rechazos reales y cero filas creadas. Existen dos formas de error implementadas:

- Model binding/DataAnnotations devuelve `400 ValidationProblemDetails` para tipos incompatibles, `[Required]`, `[Range]` y `[StringLength]`. Contiene `title`, `status`, `errors` y `traceId`; no contiene `success` ni código funcional.
- Las reglas de `CrearExpedienteUseCase` devuelven `AppResponses<CrearExpedienteResponseDto>` con `success:false`, código funcional, `meta.RequestId` y `AppError` tipado.

Esta diferencia es comportamiento AS-BUILT comprobado. Si el producto exige `AppResponses<T>` también para model binding, requiere una normalización explícita adicional.

## Errores

| HTTP | Códigos implementados | Significado |
|---:|---|---|
| 400 | `EXPEDIENTE_*_INVALID`, `EXPEDIENTE_CONTEXT_INVALID` | contrato/contexto inválido |
| 401 | middleware de autenticación | token ausente o inválido |
| 403 | `EXPEDIENTE_CREATE_FORBIDDEN`, `EXPEDIENTE_SCOPE_FORBIDDEN` | permiso o alcance |
| 404 | `EXPEDIENTE_INSTRUMENT_NOT_FOUND` | instrumento inexistente/inactivo |
| 422 | `EXPEDIENTE_CLASSIFICATION_INVALID`, `EXPEDIENTE_REFERENCE_INVALID`, `EXPEDIENTE_RETENTION_NOT_CONFIGURED` | combinación archivística inválida |
| 500 | `EXPEDIENTE_CREATE_FAILED` | fallo técnico sanitizado |

No se anuncia `409`: la implementación no clasifica todavía un conflicto transaccional específico. Un fallo técnico no clasificado se sanitiza como `500 EXPEDIENTE_CREATE_FAILED`.

## SCRUM-426 — diagnóstico seguro

El cambio es aditivo. `message` sigue siendo `EXPEDIENTE_CREATE_FAILED`, y el mensaje mostrado al usuario sigue en `errors[].UserMessage`. `meta.Metadata` aporta etapa, operación, código y detalle seguros disponibles. Contexto desconocido se omite; no se inventa una causa.

| HTTP | Resultado preservado / ajuste explícito |
|---|---|
| 201 | Creado; éxito sin diagnóstico nuevo. |
| 400 | Request inválido; se conserva el comportamiento de DataAnnotations. |
| 401 | No autenticado. |
| 403 | Permiso o alcance denegado. |
| 404 | Instrumento ausente. |
| 422 | Referencia, clasificación o retención inválida. |
| 500 | Infraestructura. Acceso XML denegado se clasifica aquí; antes podía confundirse con scope 403. |

Respuesta real del host Kestrel Production (persistencia doblada explícitamente), sin proveedor Console. Los demás campos se conservan:

```json
{
  "success": false,
  "message": "EXPEDIENTE_CREATE_FAILED",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "error",
    "RequestId": "0HNPFP9QD7B23:00000001",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": {
      "TechnicalCode": "EXPEDIENTE_LOOKUP_FAILED",
      "TechnicalDetail": "No fue posible consultar las referencias del expediente. Falló una operación de entrada o salida.",
      "Stage": "lookup",
      "Operation": "resolve-lookup"
    }
  },
  "errors": [
    {
      "Type": "Infrastructure",
      "Code": "EXPEDIENTE_CREATE_FAILED",
      "Message": "No fue posible crear el expediente.",
      "UserMessage": "No fue posible crear el expediente.",
      "Field": "create"
    }
  ]
}
```

La evidencia completa correlaciona ese RequestId con el evento seguro en [http-known.json](evidencias/scrum426/http-known.json). Las integraciones MySQL reales se identifican aparte. `RollbackFailed` y `CompensationFailed` se agregan solo si son verdaderos; `CleanupFailed` permanece exclusivamente en logs. `EXPEDIENTE_COMMIT_FAILED` exige verificar persistencia. `EXPEDIENTE_RESOURCES_RELEASE_FAILED` indica escritura confirmada y liberación fallida; consultar antes de reintentar.

La comprobacion final del ejemplo 201 y del schema generado usa los nombres JSON reales en camelCase; ver [openapi-final.json](evidencias/scrum426/openapi-final.json). El ajuste documental no cambia el payload ni la respuesta.
