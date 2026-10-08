# SCRUM-148 — Integración Frontend: Full Save Editor Document

> Contrato vigente actualizado por SCRUM-413. Los endpoints son existentes; no se creó una API nueva.

## Endpoints

- `GET /api/gestor-documental/editor/document/resolve`
- `POST /api/gestor-documental/editor/document/full-save`

Ambos requieren JWT. `resolve` utiliza `defaulalias`; `full-save` valida independientemente `defaulalias` y `usuarioid`.

## Ciclo frontend

1. Invocar `resolve` con `contextCode` y `entityId`.
2. Conservar `documentId`, `templateDefinitionId` y `templateVersion` recibidos.
3. Enviar el contenido a `full-save`.
4. Repetir `resolve` para recargar el documento persistido.

`templateDefinitionId` y `templateVersion` son una pareja: ambos son positivos o ambos son `null`. El frontend no debe asumir `0` ni una versión `1`.

## Request de full-save

```json
{
  "documentId": 123,
  "templateId": 45,
  "templateVersion": 3,
  "documentTitle": "Respuesta",
  "documentHtml": "<p>...</p>",
  "statusCode": "saved",
  "contextCode": "RAD_GESTION_RESPUESTA",
  "entityId": 911,
  "imageUids": ["img-uid-1", "img-uid-2"]
}
```

`createdBy` y `updatedBy` permanecen aceptados por compatibilidad con clientes antiguos, pero se ignoran. El actor de auditoría se obtiene exclusivamente del claim JWT `usuarioid`.

En una actualización:

- si se omiten ambos campos de plantilla, el backend conserva la plantilla persistida;
- si se envía una plantilla diferente, responde `GD_EDITOR_TEMPLATE_CHANGE_FORBIDDEN`;
- si `documentId` pertenece a otro contexto, responde `GD_EDITOR_DOCUMENT_CONTEXT_MISMATCH`.

## Respuesta

Wrapper: `AppResponses<RaEditorDocument?>`.

- Éxito: `success=true` y `data.documentId > 0`.
- Falla: `success=false`, error sanitizado y rollback completo.
- `meta.Status`, `meta.RequestId`, `errors[].Code` y `errors[].Field` conservan el casing real del contrato.

## Referencia detallada

La trazabilidad de clases, firmas, DTOs, errores y pruebas está en `DocumentLifecycle/Core/SCRUM-413-actualizacion-contrato-guardar-editor/`.

