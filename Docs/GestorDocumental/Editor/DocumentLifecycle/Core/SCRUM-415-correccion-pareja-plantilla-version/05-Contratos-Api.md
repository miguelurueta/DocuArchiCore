# Contratos API

## Autenticación y claims

Ambos endpoints exigen `[Authorize]`. `defaulalias` selecciona la base; `usuarioid` es además obligatorio en full-save y prevalece sobre campos de auditoría del body.

## GET /api/gestor-documental/editor/document/resolve

- Autorización: `[Authorize]`.
- Query: `contextCode:string`, `entityId:long`, `idTareaWf:long=0`, `templateDefinitionId:long?`, `templateCode:string?`, `prefer:string?`.
- Respuesta: `AppResponses<EditorResolveDocumentResponseDto?>`.

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "mode": "initial",
    "contextCode": "RAD_GESTION_RESPUESTA",
    "entityId": 672,
    "documentId": null,
    "templateDefinitionId": 1,
    "templateVersion": 1,
    "templateCode": "RAD_GESTION_RESPUESTA",
    "html": "<p>...</p>",
    "images": [],
    "tokensResueltos": {}
  }
}
```

## POST /api/gestor-documental/editor/document/full-save

- Autorización: `[Authorize]`.
- Entrada: `FullSaveEditorDocumentRequestDto`.
- Mapeo requerido: `resolve.data.templateDefinitionId -> request.templateId`; `resolve.data.templateVersion -> request.templateVersion`.
- `createdBy` y `updatedBy` del body no son confiables: el backend usa `usuarioid`.
- Pareja parcial/no positiva: HTTP 400, `GD_EDITOR_TEMPLATE_PAIR_INVALID`.
- Metadata existente incoherente: HTTP 409, `GD_EDITOR_TEMPLATE_RESOLUTION_INVALID`.

No se debe asumir el valor 1 ni resolver la pareja desde `templateCode`.

## Codigos HTTP

| HTTP | Condición |
|---|---|
| 200 | operación exitosa |
| 400 | request o pareja de entrada inválidos |
| 401 | claim requerido ausente/inválido |
| 404 | contexto o documento no encontrado |
| 409 | conflicto de contexto, multiplicidad o metadata de plantilla |
| 500 | error inesperado sanitizado |

## Codigos Funcionales

`GD_EDITOR_TEMPLATE_PAIR_INVALID`, `GD_EDITOR_TEMPLATE_RESOLUTION_INVALID`, `GD_EDITOR_DOCUMENT_CONTEXT_MISMATCH` y `GD_EDITOR_UNEXPECTED_ERROR`.

## Compatibilidad

Las rutas, verbos, nombres JSON camelCase y envoltura `AppResponses<T>` permanecen estables.

## Sanitizacion

Las respuestas públicas no incluyen SQL, stack trace, connection strings, JWT ni HTML dentro de errores; exponen código, mensaje seguro y `requestId`.
