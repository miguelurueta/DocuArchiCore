# SCRUM-212 Integracion Frontend

## Compatibilidad

- Endpoint sin cambios: `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query`
- DTOs sin cambios (`ListaDocumentosRadicadosTreeQueryRequestDto` y respuestas).
- Envelope `AppResponses` sin cambios.

## Cambio Funcional Esperado

- Ya no existe fallback silencioso por backend.
- Frontend debe enviar:
  - `NombreGabinete` valido.
  - `CampoRadicado` en `RADICADO` o `ENLASE`.
  - `Radicado` no vacio.

## Respuestas de Validacion

Cuando el request no cumple reglas, backend responde `meta.status = validation` con mensaje canónico y detalle en `errors`.

## Actualizacion SCRUM-316

Frontend puede enviar `DocumentRelationScope`:

- `documentsOnly`: default, excluye documentos que tienen relacion en `ra_anexos_respuesta`.
- `includeResponseAttachments`: incluye documentos base y anexos de respuesta.
- `responseAttachmentsOnly`: retorna solo documentos relacionados como anexos de respuesta.

Para refrescos completos del arbol se debe enviar `EnablePagination=false`; backend devuelve todas las filas filtradas sin `Limit/Offset`.
