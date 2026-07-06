## Endpoint

Metodo: `POST`
Ruta: `/api/radicacion/pendientes/{idEstadoRadicado}/enviar-pendiente`
Controller: `RadicacionPendientesController`
Accion: `EnviarPendiente`
Autenticacion: Bearer JWT
Claims requeridos: `defaulalias`, `usuarioid`

## Request

```json
{
  "motivo": "opcional"
}
```

El backend no usa `usuarioid`, alias, plantilla ni radicador desde body/query.

## Response Success

HTTP: `200 OK`

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "idEstadoRadicado": 99,
    "consecutivoRadicado": "RAD-99",
    "estadoAnterior": 0,
    "estadoActual": 1,
    "tieneTramiteDocumentalActivoEstado0": false,
    "destinoPostRegistro": "resumen",
    "mensaje": "Radicado enviado a pendiente correctamente."
  },
  "errors": [],
  "meta": {
    "status": "ok",
    "requestId": "trace-id",
    "responseVersion": "1.0"
  }
}
```

## Errores Funcionales

| Codigo | Escenario | HTTP |
|---|---|---|
| `RADICACION_ENVIAR_PENDIENTE_CLAIM_INVALID` | `usuarioid` no numerico | 400 |
| `RADICACION_ENVIAR_PENDIENTE_VALIDATION` | Entrada, usuario o plantilla invalida | 400 |
| `RADICACION_ENVIAR_PENDIENTE_NOT_FOUND` | Registro inexistente | 400 |
| `RADICACION_ENVIAR_PENDIENTE_FORBIDDEN` | Registro de otro usuario o plantilla | 400 |
| `RADICACION_ENVIAR_PENDIENTE_ALREADY_PENDING` | Registro ya esta en estado 1 | 400 |
| `RADICACION_ENVIAR_PENDIENTE_INVALID_STATE` | Registro no esta en estado 0 | 400 |
| `RADICACION_ENVIAR_PENDIENTE_CONCURRENCY` | Update no afecto exactamente una fila | 400 |
| `RADICACION_ENVIAR_PENDIENTE_UNEXPECTED` | Error inesperado | 500 |

Todos los errores publicos incluyen `requestId`, `Code` y `UserMessage`.
