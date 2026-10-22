# Contrato API — SCRUM-426

Consultar el [catálogo de códigos de error](10-Catalogo-De-Codigos-De-Error.md) para conocer el significado de cada código público y técnico, sus posibles causas y qué revisar.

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
