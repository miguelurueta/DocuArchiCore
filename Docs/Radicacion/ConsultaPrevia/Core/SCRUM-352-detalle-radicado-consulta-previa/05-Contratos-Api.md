# Contratos API

Metodo: `GET`
Ruta: `/api/radicacion/consulta-previa/{radicado}/detalle?idPlantilla={idPlantilla}&tipo=entrante|saliente`
Autenticacion: Bearer JWT.
Claims: `defaulalias`, `usuarioid`.

Codigos HTTP:
- `200 OK`: detalle encontrado.
- `400 BadRequest`: request invalido o claim requerido ausente.
- `401 Unauthorized`: token ausente o invalido.
- `404 NotFound`: radicado inexistente para plantilla/tipo.
- `500 InternalServerError`: error tecnico sanitizado.

Response 200:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "radicado": "2600466700062",
    "idRadicado": 954,
    "idPlantilla": 67,
    "tipo": "entrante",
    "nombrePlantilla": "Plantilla 67",
    "campos": [
      {
        "nombreCampo": "CONSECUTIVO_RADICADO",
        "nombreCanonico": "radicado",
        "etiqueta": "Radicado",
        "valor": "2600466700062",
        "tipoDato": "text",
        "orden": 0,
        "destacado": true,
        "visible": true
      }
    ],
    "accionesDisponibles": {
      "puedeVerDocumentos": true,
      "puedeCopiarDatos": true,
      "puedeAnexarExpediente": true,
      "puedeRelacionar": true
    },
    "requestId": "trace-id"
  },
  "errors": [],
  "meta": {
    "status": "ok",
    "requestId": "trace-id",
    "responseVersion": "1.0"
  }
}
```

Codigos Funcionales:

| HTTP | Codigo | Escenario |
|---|---|---|
| 400 | `CONSULTA_PREVIA_DETALLE_RADICADO_INVALIDO` | radicado vacio o invalido |
| 400 | `CONSULTA_PREVIA_DETALLE_ID_PLANTILLA_INVALIDO` | plantilla no positiva |
| 400 | `CONSULTA_PREVIA_DETALLE_TIPO_INVALIDO` | tipo diferente a entrante/saliente |
| 400 | `CONSULTA_PREVIA_DETALLE_CLAIM_REQUIRED` | claim requerido ausente |
| 404 | `CONSULTA_PREVIA_DETALLE_NOT_FOUND` | radicado inexistente |
| 500 | `CONSULTA_PREVIA_DETALLE_REPOSITORY_ERROR` | fallo repository sanitizado |
| 500 | `CONSULTA_PREVIA_DETALLE_UNEXPECTED` | fallo inesperado sanitizado |

Sanitizacion:
- No se exponen SQL, rutas fisicas, tokens, passwords, connection strings ni stack traces.
- `message` incluye codigo funcional y requestId.
- `errors[]` incluye `Code` y `UserMessage`.

Compatibilidad:
- No cambia los endpoints de estructura ni query.
- Agrega un endpoint nuevo compatible para el flujo detalle.
- No introduce campos HTML ni ids WebForms.
