# Contratos API

Ambos endpoints requieren JWT mediante `[Authorize]`.

## GET `/api/gestor-documental/editor/document/resolve`

Parámetros: `contextCode:string`, `entityId:long`, `idTareaWf:long=0`, `templateDefinitionId:long?`, `templateCode:string?`, `prefer:string?` (`existing|initial`).

Respuesta existente:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "mode": "existing",
    "contextCode": "RAD",
    "entityId": 911,
    "documentId": 123,
    "templateDefinitionId": 45,
    "templateVersion": 3,
    "templateCode": "RAD",
    "html": "<p>...</p>",
    "images": [],
    "tokensResueltos": null
  },
  "meta": { "Status": "ok", "RequestId": "...", "ResponseVersion": "1.0", "Total": 1 },
  "errors": []
}
```

## POST `/api/gestor-documental/editor/document/full-save`

Request:

```json
{
  "documentId": 123,
  "contextCode": "RAD",
  "entityId": 911,
  "templateId": 45,
  "templateVersion": 3,
  "documentTitle": "Documento",
  "documentHtml": "<p>...</p>",
  "statusCode": "saved",
  "imageUids": []
}
```

`createdBy` y `updatedBy`, si llegan desde clientes antiguos, se ignoran. En éxito `data.documentId` es positivo y `data.createdBy`/`data.updatedBy` reflejan identidad confiable.

## Errores

| Código | HTTP | Caso |
|---|---:|---|
| `GD_EDITOR_ALIAS_INVALID` | 401 | Alias ausente/incorrecto |
| `GD_EDITOR_ACTOR_INVALID` | 401 | Actor ausente/incorrecto |
| `GD_EDITOR_REQUEST_INVALID` | 400 | Parámetros inválidos |
| `GD_EDITOR_TEMPLATE_PAIR_INVALID` | 400 | Pareja parcial/no positiva |
| `GD_EDITOR_TEMPLATE_RESOLUTION_INVALID` | 409 | Plantilla persistida o inicial incoherente |
| `GD_EDITOR_TEMPLATE_CHANGE_FORBIDDEN` | 409 | Cambio de plantilla no autorizado |
| `GD_EDITOR_DOCUMENT_NOT_FOUND` | 404 | Documento inexistente |
| `GD_EDITOR_DOCUMENT_CONTEXT_MISMATCH` | 409 | Documento ajeno al contexto |
| `GD_EDITOR_UNEXPECTED` | 500 | Falla inesperada sanitizada |

