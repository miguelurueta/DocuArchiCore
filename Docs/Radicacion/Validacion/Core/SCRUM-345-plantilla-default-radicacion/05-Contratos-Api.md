# Contratos API

## GET /api/PlantillaRadicado/plantilla-default

## Autenticacion

Requiere `[Authorize]` y token JWT valido.

## Claim

| Claim | Uso |
|---|---|
| `defaulalias` | Selecciona alias de base de datos usado por el repository. |

### Success

```json
{
  "success": true,
  "message": "YES",
  "data": {
    "idPlantillaRadicado": 67,
    "nombrePlantilla": "RAD_GESTION",
    "tipoPlantilla": "RADICACION ENTRANTE"
  },
  "meta": {
    "status": "OK",
    "requestId": "0HNN6LVIT3VF4:00000002",
    "total": 1
  },
  "errors": []
}
```

### Sin configuracion

```json
{
  "success": false,
  "message": "No se pudo encontrar la plantilla de radicacion por defecto.",
  "data": null,
  "meta": {
    "status": "PLANTILLA_RADICACION_DEFAULT_NOT_FOUND",
    "requestId": "request-id"
  },
  "errors": [
    {
      "type": "NotFound",
      "code": "PLANTILLA_RADICACION_DEFAULT_NOT_FOUND",
      "field": "PLANTILLA_RADICACION_DEFAULT_NOT_FOUND",
      "message": "No se pudo encontrar la plantilla de radicacion por defecto.",
      "userMessage": "No se pudo encontrar la plantilla de radicacion por defecto."
    }
  ]
}
```

## Response

El response siempre usa `AppResponses<PlantillaRadicacionDefaultDto>` para exito y errores controlados propios del endpoint.

## Codigos HTTP

| HTTP | Caso |
|---:|---|
| 200 | Plantilla default encontrada. |
| 400 | Claim invalido, sin default o error funcional controlado. |
| 500 | Excepcion inesperada sanitizada. |

## Codigos Funcionales

| Codigo | HTTP esperado | Tipo |
|---|---:|---|
| `PLANTILLA_RADICACION_DEFAULT_CLAIM_REQUIRED` | 400 | Validation |
| `PLANTILLA_RADICACION_DEFAULT_NOT_FOUND` | 400 | NotFound |
| `PLANTILLA_RADICACION_DEFAULT_UNEXPECTED` | 500 | Technical |

## Sanitizacion

No se expone `ex.Message` crudo, SQL, connection strings, password, token, stack trace ni rutas fisicas. Los errores tecnicos se normalizan con mensaje publico.

## Compatibilidad

| Endpoint | Estado |
|---|---|
| `GET /api/PlantillaRadicado/listaPlantilla` | Sin cambios de contrato. |

## Confirmacion SCRUM-346

El endpoint final confirmado para consumo frontend es:

```http
GET /api/PlantillaRadicado/plantilla-default
```

No recibe body. La base de datos se resuelve exclusivamente desde el claim `defaulalias`. La respuesta publica no expone `SystemPlantillaRadicado`; solo retorna `PlantillaRadicacionDefaultDto`.
