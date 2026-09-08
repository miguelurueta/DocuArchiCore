# Contratos API

## API publica nueva

No aplica API publica nueva.

La integracion SCRUM-323 entra por servicios internos y por el endpoint existente de Contexto Historico. No se crea controller nuevo, no se crea ruta HTTP nueva, no se crean DTOs publicos nuevos y no se cambia Swagger.

## Endpoint existente usado por E2E

| Campo | Valor |
|---|---|
| Metodo HTTP | `POST` |
| Ruta | `/api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos` |
| Controller | `RespuestaHistoricalContextIndexacionController` |
| Accion | `ExtraerDocumentos` |
| Autenticacion | JWT Bearer |
| Permiso | `gcor.ctxhist.index.operar` |
| Claims requeridos | `defaulalias`, `usuarioid`, permisos |
| Response | `AppResponses<RespuestaHistoricalDocumentExtractionRunResponseDto>` |
| Codigos HTTP | `200`, `400`, `403`, `500` ya documentados en controller existente |

## Request JSON usado por E2E

```json
{
  "idRespuestaRadicado": 615,
  "estados": ["pending", "failed", "ready", "unsupported", "pending_ocr", "skipped_duplicate"],
  "maxDocumentos": 20,
  "batchSize": 20,
  "maxFileBytes": 10485760,
  "maxExtractedChars": 120000,
  "fragmentMaxChars": 2000,
  "maxFragments": 80,
  "includeOcr": false,
  "ocrProvider": null,
  "dryRun": false,
  "force": true,
  "reason": "SCRUM-323 live E2E Document Processing id=615"
}
```

## Response esperado

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "requestId": "string",
    "operationId": "ctx-hist-index-doc-extract-*",
    "processed": 5,
    "pendingOcr": 5
  },
  "meta": {
    "status": "success",
    "requestId": "string"
  },
  "errors": []
}
```

Los nombres exactos pueden variar por serializacion existente, pero el contrato conserva `AppResponses<T>`.

## Contratos internos nuevos

### RespuestaHistoricalDocumentProcessingRequest

| Campo | Tipo | Obligatorio | Uso |
|---|---|---|---|
| `IdRespuestaRadicado` | `long` | Si | Trazabilidad funcional. |
| `IdAnexoRespuesta` | `long?` | No | Trazabilidad anexo. |
| `OperationId` | `string` | Si | Correlacion DocProc y contexto. |
| `StableSourceId` | `string` | Si | Dedupe y correlacion. |
| `SourceType` | `string` | Si | `stored-document` o `physical-path`. |
| `Gabinete` | `string?` | Para stored | Resolucion documento almacenado. |
| `IdDocumento` | `long?` | Para stored | Resolucion documento almacenado. |
| `DefaultAlias` | `string?` | Si | Alias DB. |
| `SafePhysicalPath` | `string?` | Para path | Ruta interna validada. |
| `SourceKind` | `string?` | No | Clasificacion funcional. |
| `UsuarioId` | `int` | Si | Ownership/seguridad DocProc. |
| `RequestId` | `string` | Si | Observabilidad. |
| `Metadata` | `Dictionary<string,string>?` | No | Diagnostico sin texto documental. |

### RespuestaHistoricalDocumentProcessingResult

| Campo | Tipo | Uso |
|---|---|---|
| `Success` | `bool` | Resultado normalizado. |
| `DocprocJobId` | `long?` | Correlacion `ra_docproc_job`. |
| `ProcessorType` | `string?` | Procesador decidido por DocProc. |
| `ProcessorJobId` | `long?` | Job OCR/Office cuando aplique. |
| `NormalizedStatus` | `string` | Estado historico compatible. |
| `OriginalStatus` | `string?` | Estado DocProc original. |
| `ErrorCode` | `string?` | Codigo funcional. |
| `UserMessage` | `string?` | Mensaje usuario sanitizado. |
| `Artifacts` | `IReadOnlyList` | Referencias DocProc sin contenido documental. |

## Codigos funcionales relevantes

| Codigo | Escenario | Accion recomendada |
|---|---|---|
| `CTX_HIST_DOCPROC_REQUEST_INVALID` | Request incompleto | Revisar seleccion/metadata. |
| `CTX_HIST_DOCPROC_STORED_DOCUMENT_INVALID` | Falta gabinete/idDocumento | Revisar indexacion de documento historico. |
| `CTX_HIST_DOCPROC_PHYSICAL_PATH_INVALID` | Ruta interna ausente | Revisar resolucion fisica. |
| `CTX_HIST_DOCPROC_NOT_ACCEPTED` | DocProc no acepta job | Revisar errores DocProc. |
| `CTX_HIST_DOCPROC_FAILED` | Excepcion controlada | Revisar logs con requestId/operationId. |
| `DOCPROC_USER_REQUIRED` | Usuario no viaja a DocProc | Corregido propagando `UsuarioId`. |

## Compatibilidad hacia atras

- El endpoint existente conserva ruta, request y response.
- Los clientes frontend no deben cambiar.
- El cambio es interno; si el adapter no esta disponible, el constructor acepta null para compatibilidad operativa.
