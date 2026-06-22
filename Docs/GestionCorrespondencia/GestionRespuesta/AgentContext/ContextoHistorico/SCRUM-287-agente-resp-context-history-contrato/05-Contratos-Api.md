# Contratos API

## Endpoint

```http
POST api/GestionCorrespondencia/respuestas/contexto-historico
```

## Autenticacion

- `[Authorize]`
- Claims requeridos: `defaulalias`, `usuarioid`

## Request

```json
{
  "tramiteDocumento": "ACCION_TUTELA",
  "radicado": "2026-001",
  "idTareaWf": 123,
  "idRespuestaRadicado": 456,
  "maxRespuestas": 10,
  "maxDocumentos": 20,
  "incluirResumen": true,
  "incluirFragmentos": true,
  "incluirUrlsTemporales": false,
  "modo": "contexto"
}
```

## Response Success

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "requestId": "trace-id",
    "contextStatus": "ready",
    "respuestas": [],
    "documentos": [],
    "warnings": [
      "El historico es referencia institucional y no prueba los hechos del caso actual."
    ],
    "limits": {
      "maxRespuestasSolicitado": 10,
      "maxRespuestasAplicado": 10,
      "maxDocumentosSolicitado": 20,
      "maxDocumentosAplicado": 20,
      "truncated": false
    }
  },
  "meta": {
    "status": "ready",
    "requestId": "trace-id"
  },
  "errors": []
}
```

## Estados

- `ready`: hay contexto preparado util.
- `partial`: hay contexto pero documentos pendientes/no soportados.
- `empty`: no hay contexto preparado para los filtros.
- `stale`: el read model indica atraso.
- `failed`: error tecnico o estado fallido.

## Errores Funcionales

- `CTX_HIST_INVALID_REQUEST`
- `CTX_HIST_DEFAULT_ALIAS_REQUIRED`
- `CTX_HIST_FILTER_REQUIRED`
- `CTX_HIST_INVALID_LIMIT`
- `CTX_HIST_REPOSITORY_FAILED`
- `CTX_HIST_UNEXPECTED`
