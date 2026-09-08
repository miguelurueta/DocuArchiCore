# Contratos API

## Endpoint

- Metodo: `POST`
- Ruta: `/api/GestorDocumental/Documentos/ListaDocumentosRadicados/query`
- Controller: `ListaDocumentosRadicadoController`
- Autenticacion: `[Authorize]`
- Claims requeridos: `defaulalias`, `usuarioid`
- Envelope: `AppResponses<object>`

> Actualización SCRUM-368: el request también puede recibir `SourceModule` desde frontend. El contrato de eliminación por fila (`IdAlmacen`, `NombreGabinete`, `SourceModule`, `CanDelete`) está documentado en `../SCRUM-368-contrato-delete-lista-documentos-radicados/05-Contratos-Api.md`.

## Request JSON

```json
{
  "ViewMode": "flatDocuments",
  "DocumentRelationScope": "documentsOnly",
  "EnablePagination": false,
  "CampoRadicado": "ENLASE",
  "Radicado": "2500466700035",
  "NombreGabinete": "CORRESPO",
  "Page": 1,
  "PageSize": 25
}
```

## DocumentRelationScope

| Valor | Comportamiento |
|---|---|
| `documentsOnly` | Excluye filas relacionadas en `ra_anexos_respuesta`. Es el default. |
| `includeResponseAttachments` | Incluye documentos y anexos de respuesta. |
| `responseAttachmentsOnly` | Devuelve solo anexos de respuesta. |

## Response Success

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "tableId": "InboxListaDocumentosRadicado",
    "rows": [],
    "pagination": {
      "page": 1,
      "pageSize": 25,
      "total": 43
    }
  },
  "meta": {
    "status": "success",
    "total": 43,
    "page": 1,
    "pageSize": 25
  },
  "errors": []
}
```

## Response Validation

Campos con validacion controlada:

- `NombreGabinete`
- `CampoRadicado`
- `Radicado`
- `DocumentRelationScope`
- `Page`
- `PageSize`
- `StructuredFilters`

El endpoint retorna `400 BadRequest` con `meta.status = validation`.
