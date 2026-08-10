# Contratos API

## Autenticacion y Claims

El endpoint mantiene `[Authorize]`. Los Claims requeridos son `defaulalias` y `usuarioid`; `SourceModule` no es un claim ni otorga permisos.

## Query Request

`POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query`

```json
{
  "viewMode": "flatDocuments",
  "nombreGabinete": "CORRESPO",
  "campoRadicado": "ENLASE",
  "radicado": "2500466700035",
  "sourceModule": "GD_PRODUCCION"
}
```

El catálogo normaliza el ejemplo a `PRODUCCION`.

## Response

El envelope es `AppResponses<object>` y conserva `success`, `message`, `data`, `meta` y `errors`.

```json
{
  "meta": {
    "documentId": 10071,
    "idAlmacen": 10071,
    "nombreGabinete": "CORRESPO",
    "sourceModule": "PRODUCCION",
    "canDelete": true
  }
}
```

Si `sourceModule` falta o es inválido, la respuesta de query sigue siendo exitosa y devuelve `canDelete: false` con `sourceModule: null`.

## Delete posterior

`DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}?nombreGabinete={nombreGabinete}&sourceModule={sourceModule}`

El endpoint DELETE valida de nuevo los parámetros, permisos y restricciones. Un `200` en query no garantiza que DELETE sea autorizado.

## Codigos HTTP

- `200 OK`: query válida, incluso si eliminar queda deshabilitado.
- `400 BadRequest`: request, claims o acción inválidos.
- El DELETE conserva los códigos HTTP definidos por `DeleteDocumentoController`.

## Codigos Funcionales

- `GD_LISTA_DOCUMENTOS_VALIDATION` y `GD_LISTA_DOCUMENTOS_ACTION_VALIDATION` para validaciones.
- `GD_LISTA_DOCUMENTOS_QUERY_ERROR`, `GD_LISTA_DOCUMENTOS_ACTION_ERROR` y códigos `*_UNEXPECTED` para errores controlados.

## Compatibilidad

`Meta.DocumentId`, `Values.ID`, `Values.NOMBRE_GABINETE` y el flujo `ver_documento` permanecen disponibles. Se agregan campos canónicos sin retirar los legacy.

## Sanitizacion

Los errores de esta API conservan `AppResponses<T>`, `meta.status`, `meta.requestId` y `errors[]` con `Code` y `UserMessage`. No se exponen SQL, secretos, rutas, stack traces ni `ex.Message` crudo.
