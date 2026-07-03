# Contratos API

## Request

```http
GET /api/gestor-documental/configuracion-upload?nameProceso=CORRESPO
Authorization: Bearer <token>
Accept: application/json
```

No se envia body.

## Query

| Campo | Tipo | Obligatorio | Descripcion |
|---|---|---|---|
| `nameProceso` | string | Si | Nombre del proceso. Ejemplo: `CORRESPO`. |

## Response 200

```json
{
  "success": true,
  "message": "YES",
  "data": [
    {
      "IdConfigUploadGestion": 3,
      "ExtensionUpload": ".PDF,.DOC,.DOCX,.ZIP,.XLS,.XLSX",
      "LengUpload": 600000000,
      "NameProceso": "CORRESPO",
      "EstadoProceso": 1
    }
  ],
  "meta": null,
  "errors": []
}
```

## Response 400 - nameProceso requerido

```json
{
  "success": false,
  "message": "NameProceso requerido",
  "data": [],
  "meta": {
    "Status": "validation",
    "RequestId": "<trace-id>"
  },
  "errors": [
    {
      "Type": "Validation",
      "Field": "nameProceso",
      "Message": "NameProceso requerido"
    }
  ]
}
```

## Swagger

El controller declara:

- `ProducesResponseType` para `200`.
- `ProducesResponseType` para `400`.
- Tipo de response: `AppResponses<List<ConfiguracionUploadResponseDto>>`.
