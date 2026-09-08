# Contratos API

## POST `/api/radicacion/consulta-previa/anexar-expediente`

Request:

```json
{
  "radicadoOrigen": "2500466700033",
  "radicadoDestino": "2500496700032",
  "idRadicacionTemporal": null,
  "expedienteOrigen": "Egresos mayo 16-31 2025",
  "modo": "agrega",
  "confirmar": false
}
```

Response `200`:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "radicadoOrigen": "2500466700033",
    "radicadoDestino": "2500496700032",
    "idRadicacionTemporal": null,
    "expedienteRelacionado": "Egresos mayo 16-31 2025",
    "modo": "agrega",
    "aplicado": false,
    "requiereConfirmacion": true,
    "totalExpedientesRelacionados": 0,
    "requestId": "..."
  }
}
```

## POST `/api/radicacion/consulta-previa/relacionar`

Request:

```json
{
  "radicadoOrigen": "2500466700033",
  "radicadoDestino": "2500496700032",
  "idRadicacionTemporal": null,
  "modo": "agrega",
  "tipoRelacion": "relacionado",
  "confirmar": false
}
```

Response:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "radicadoOrigen": "2500466700033",
    "radicadoDestino": "2500496700032",
    "idRadicacionTemporal": null,
    "modo": "agrega",
    "tipoRelacion": "relacionado",
    "totalRelaciones": 0,
    "aplicado": false,
    "duplicadoEvitado": false,
    "requestId": "..."
  }
}
```

Errores funcionales:

| HTTP | Codigo |
|---|---|
| 400 | `CONSULTA_PREVIA_RELACION_REQUEST_INVALIDO` |
| 400 | `CONSULTA_PREVIA_RELACION_MODO_INVALIDO` |
| 400 | `CONSULTA_PREVIA_RELACION_TIPO_INVALIDO` |
| 400 | `CONSULTA_PREVIA_RELACION_CLAIM_REQUIRED` |
| 403 | `CONSULTA_PREVIA_RELACION_FORBIDDEN` |
| 404 | `CONSULTA_PREVIA_RELACION_RADICADO_ORIGEN_NOT_FOUND` |
| 409 | `CONSULTA_PREVIA_RELACION_EXPEDIENTE_NO_EXISTE` |
| 500 | `CONSULTA_PREVIA_RELACION_REPOSITORY_ERROR` |

