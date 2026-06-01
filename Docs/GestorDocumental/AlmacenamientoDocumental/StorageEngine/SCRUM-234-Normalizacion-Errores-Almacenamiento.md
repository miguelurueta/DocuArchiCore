# SCRUM-234 Normalizacion de Errores Almacenamiento

## Alcance

Normaliza errores de `AlmacenamientoDocumentalController` y `AlmacenarDocumentoUseCase` sin cambiar el shape base de `AppResponses`.

Endpoint principal:

- `POST /api/gestor-documental/almacenamiento`

Endpoints relacionados de upload temporal:

- `POST /api/gestor-documental/almacenamiento/upload-temporal/init`
- `PUT /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}`
- `GET /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status`
- `POST /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete`
- `DELETE /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}`

## Contrato

```json
{
  "success": false,
  "message": "Storage gabinete is required | code=STO-VAL-GABINETE-REQUIRED | requestId=REQ-123",
  "data": null,
  "meta": {
    "status": "validation",
    "requestId": "REQ-123"
  },
  "errors": [
    {
      "type": "Validation",
      "code": "STO-VAL-GABINETE-REQUIRED",
      "field": "nombreGabinete",
      "message": "Debe indicar el gabinete donde se almacenara el documento",
      "userMessage": "Debe indicar el gabinete donde se almacenara el documento"
    }
  ]
}
```

## Regla principal

`message` queda para diagnostico tecnico resumido:

- codigo
- requestId
- fase logica
- detalle sanitizado si aplica

`errors[].Message` queda para usuario:

- claro
- accionable
- sin stacktrace
- sin ruta fisica
- sin SQL
- sin secretos

## Componentes

- `StorageErrorCatalog`: fuente unica de codigos, mensajes, causa probable, HTTP, fase y accion sugerida.
- `StorageErrorDescriptor`: descriptor inmutable de cada codigo.
- `StorageErrorResponseFactory`: construye `AppResponses`, `AppError`, `AppMeta` y sanitiza detalles.
- `AlmacenarDocumentoUseCase`: usa catalogo/factory para validaciones runtime y excepciones StorageEngine.
- `AlmacenamientoDocumentalController`: normaliza alias, usuario, feature flag, upload temporal y catch global.

## Mapping general

| Origen | Codigo principal | HTTP | meta.status |
|---|---|---:|---|
| Request invalido | `STO-VAL-*` | 400 | validation |
| Claims/contexto usuario | `STO-AUTH-*` | 400 | validation |
| Regla funcional | `STO-BIZ-*` | 409 | business |
| Upload temporal | `STO-TMP-*` | 400 | validation |
| DB | `STO-DB-*` | 500 | error |
| FileSystem | `STO-FS-*` | 500 | error |
| XML | `STO-XML-*` | 500 | error |
| Compensacion | `STO-COMP-*` | 500 | error |
| No controlado | `STO-UNEXPECTED-*` | 500 | error |

## Compatibilidad

El frontend puede seguir leyendo `errors[0].message`. El campo `errors[0].code` permite nuevas validaciones sin parsear textos. `meta.status` conserva semantica para toast.

## No alcance

No cambia:

- reglas funcionales de almacenamiento
- persistencia
- estructura de tablas
- StorageEngineV2
- contrato base de `AppResponses`
