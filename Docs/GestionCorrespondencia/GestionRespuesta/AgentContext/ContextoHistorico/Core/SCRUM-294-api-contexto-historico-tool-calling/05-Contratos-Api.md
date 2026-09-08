# Contratos API

## Endpoint

- Metodo: `POST`
- Ruta: `api/GestionCorrespondencia/respuestas/contexto-historico`
- Controller: `RespuestaHistoricalContextController`
- Auth: Bearer token con claims `defaulalias` y `usuarioid`
- Header: `X-Request-Id` opcional

## Request

Ver documento canonico `API-Contexto-Historico-ToolCalling.md`.

## Response Success

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "requestId": "req-294",
    "contextStatus": "ready",
    "clasificacion": { "posibleMalaClasificacion": false },
    "fuentes": [],
    "respuestas": [],
    "documentos": [],
    "datosFaltantes": [],
    "warnings": [],
    "limits": {},
    "sourceCoverage": {}
  },
  "meta": { "Status": "ready", "RequestId": "req-294" },
  "errors": []
}
```

## Estados

- `ready`: contexto preparado suficiente.
- `partial`: contexto incompleto, pendiente, unsupported o failed interno.
- `empty`: no hay resultados preparados.
- `stale`: read model indica desactualizacion.

## Error Funcional

Incluye `Code`, `UserMessage`, `requestId` y `meta.Status`.
