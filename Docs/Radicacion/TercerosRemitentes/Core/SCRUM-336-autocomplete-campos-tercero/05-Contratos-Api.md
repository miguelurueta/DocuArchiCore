# Contratos API

## Endpoint

Metodo: `POST`
Ruta: `/api/PlantillaRadicado/terceros/campos/autocomplete`
Controller: `TercerosPlantillaValidacionController`
Autenticacion: `[Authorize]`
Claim requerido: `defaulalias`

## Request

```json
{
  "idScript": 794,
  "nombreCampo": "NOMBRE",
  "textoBuscado": "AC"
}
```

## Response Success

```json
{
  "success": true,
  "message": "OK",
  "data": [
    {
      "idValue": "ACME",
      "texValue": "ACME"
    }
  ],
  "meta": {
    "status": "OK",
    "requestId": "trace-id"
  },
  "errors": []
}
```

## Codigos Funcionales

| Codigo | HTTP | Escenario |
|---|---:|---|
| `TERCEROS_AUTOCOMPLETE_VALIDATION` | 400 | Request invalido o script no resuelto. |
| `TERCEROS_AUTOCOMPLETE_CLAIM_REQUIRED` | 400 | Falta claim `defaulalias`. |
| `TERCEROS_AUTOCOMPLETE_FIELD_NOT_ALLOWED` | 400 | Campo no pertenece a metadata. |
| `TERCEROS_AUTOCOMPLETE_NOT_APPLICABLE` | 400 | Campo sin fuente autocomplete. |
| `TERCEROS_AUTOCOMPLETE_REPOSITORY_ERROR` | 500 | Error controlado de persistencia. |
| `TERCEROS_AUTOCOMPLETE_UNEXPECTED` | 500 | Error inesperado sanitizado. |

## Codigos HTTP

| HTTP | Uso |
|---:|---|
| 200 | Opciones encontradas o lista vacia funcional. |
| 400 | Validacion, claim faltante, campo no permitido o campo no aplicable. |
| 500 | Error de repository o inesperado sanitizado. |

## Sanitizacion

Los errores pasan por `TercerosPlantillaValidacionErrorResponseFactory`, que reemplaza SQL, rutas, tokens, passwords, cookies, authorization headers, connection strings y stack traces.

## Compatibilidad

El endpoint es aditivo. No modifica contratos de formulario, crear, editar, eliminar ni endpoints legacy de autocomplete.
