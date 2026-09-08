# Cambios Tecnicos

## Resumen General

| Repo | Archivo | Tipo | Descripcion |
|---|---|---|---|
| `MiApp.Models` | `Models/GestionCorrespondencia/AgentContext/ContextoHistorico/RespuestaHistoricalDocumentExtractionModels.cs` | Modelos internos | Opciones, referencias documentales, resultado de lote, resultado por item, fragmentos y constantes de estado. |
| `MiApp.Repository` | `Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextPersistenceRepository.cs` | Persistencia | Agrega `UpdateExtractionAsync` para actualizar estado de extraccion por `stable_source_id` usando `DapperCrudEngine` + `QueryOptions`. |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/IRespuestaHistoricalDocumentExtractionService.cs` | Servicio batch | Orquesta resolucion fisica, validacion de limites, extraccion TXT/PDF, hash, fragmentacion, persistencia y eventos. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/RespuestaHistoricalDocumentExtractionServiceTests.cs` | Pruebas | Cubre validacion `force/reason`, extraccion TXT real con fragmentacion y estado `pending_ocr` para imagen. |

## Funciones y Parametros

| Interface/Clase | Funcion | Parametros | Retorno | Ubicacion | Observaciones |
|---|---|---|---|---|---|
| `IRespuestaHistoricalDocumentExtractionService` | `RunBatchAsync` | `RespuestaHistoricalDocumentExtractionOptions options` | `AppResponses<RespuestaHistoricalDocumentExtractionBatchResult>` | `MiApp.Services/.../AgentContext/ContextoHistorico/DocumentExtraction/` | Ejecuta lote controlado por `stable_source_id`. Valida alias, documentos, batch y `force/reason`. |
| `RespuestaHistoricalDocumentExtractionService` | `ResolveDocumentFileAsync` | `RespuestaHistoricalDocumentIndexRecord record`, `StorageDocumentLocationModel location`, `RespuestaHistoricalDocumentExtractionOptions options` | Resultado interno con path o error sanitizado | `MiApp.Services/.../DocumentExtraction/` | Reutiliza `IReemplazoPdfDocumentLocationRepository`, `IStorageRouteRepository`, `IStorageFolderLegacyPolicy` e `IStoragePathResolver`. No expone path en respuesta. |
| `RespuestaHistoricalDocumentExtractionService` | `ExtractText` | `string filePath`, `string extension`, `RespuestaHistoricalDocumentExtractionOptions options` | Resultado interno de texto y paginas | `MiApp.Services/.../DocumentExtraction/` | Soporta `.txt` y `.pdf`. PDF usa dependencia iText existente. |
| `RespuestaHistoricalDocumentExtractionService` | `BuildFragments` | `string stableSourceId`, `string text`, `int fragmentMaxChars`, `int maxFragments` | `List<RespuestaHistoricalDocumentExtractionFragment>` | `MiApp.Services/.../DocumentExtraction/` | Genera `fragment_id` estable con formato `{stableSourceId}:fragment:{sequence:D4}`. |
| `RespuestaHistoricalDocumentExtractionService` | `PersistTerminalAsync` | Registro, opciones, estado, error, hash, fragmentos, paginas, cronometro | `RespuestaHistoricalDocumentExtractionItemResult` | `MiApp.Services/.../DocumentExtraction/` | Actualiza indice, inserta fragmentos si aplica y registra evento. |
| `IRespuestaHistoricalDocumentIndexRepository` | `UpdateExtractionAsync` | `RespuestaHistoricalDocumentIndexRecord record`, `string defaultDbAlias`, `string requestId` | `AppResponses<int>` | `MiApp.Repository/.../AgentContext/ContextoHistorico/` | Actualiza `content_hash`, `extraction_status`, errores, resumen, `fragments_json`, `metadata_json`, paginas y conteo. |

## Modelos

| Modelo | Responsabilidad | Campos clave |
|---|---|---|
| `RespuestaHistoricalDocumentExtractionOptions` | Entrada operativa del lote. | `OperationId`, `RequestId`, `DefaultDbAlias`, `Documents`, `BatchSize`, `MaxFileBytes`, `MaxExtractedChars`, `FragmentMaxChars`, `MaxFragments`, `DryRun`, `Force`, `Reason`. |
| `RespuestaHistoricalDocumentExtractionReference` | Referencia minima del documento a procesar. | `StableSourceId`. |
| `RespuestaHistoricalDocumentExtractionBatchResult` | Resultado observable del lote. | `OperationId`, `BatchId`, conteos por estado, `DurationMs`, `MetaStatus`, `Items`, `Warnings`. |
| `RespuestaHistoricalDocumentExtractionItemResult` | Resultado por documento. | `StableSourceId`, `IdRespuestaRadicado`, `IdDocumento`, `Gabinete`, `Extension`, `ExtractionStatus`, `ErrorCode`, `FragmentCount`, `ExtractedChars`, `DurationMs`. |
| `RespuestaHistoricalDocumentExtractionFragment` | Fragmento persistible/trazable. | `FragmentId`, `Sequence`, `Text`. |
| `RespuestaHistoricalDocumentExtractionStatuses` | Estados oficiales. | `ready`, `failed`, `unsupported`, `pending`, `pending_ocr`, `skipped`. |

## Flujo

```text
RunBatchAsync
  -> valida opciones
  -> normaliza OperationId, RequestId, limites y BatchSize
  -> registra operacion si no es DryRun
  -> por cada stable_source_id:
      -> lee indice documental historico
      -> omite si ya esta ready con hash y Force=false
      -> resuelve metadata fisica del gabinete
      -> resuelve ruta fisica segura
      -> valida tamano
      -> clasifica extension
      -> extrae TXT/PDF o marca pending_ocr/unsupported
      -> calcula hash SHA-256
      -> fragmenta texto y genera fragment_id estable
      -> actualiza indice y registra evento
  -> devuelve conteos y metaStatus
```

## Reglas Tecnicas

- `BatchSize`: 1 a 1000.
- `MaxFileBytes`: normalizado entre 1 byte y 100 MB; valor por defecto 10 MB.
- `MaxExtractedChars`: normalizado entre 1 y 500000; valor por defecto 120000.
- `FragmentMaxChars`: normalizado entre 250 y 8000; valor por defecto 2000.
- `MaxFragments`: normalizado entre 1 y 500; valor por defecto 80.
- `force=true` exige `Reason`.
- `DryRun=true` no persiste operacion, indice, fragmentos ni eventos.
- TXT y PDF quedan en `ready` si la lectura produce texto.
- Imagenes quedan en `pending_ocr`.
- DOC/DOCX/XLS/XLSX/PPT/PPTX/XML quedan en `unsupported`.
- Error por documento no detiene el lote completo.
- No se persisten paths fisicos en read model publico.
- No se modifica `DapperCrudEngine`.

## Observabilidad

Logs por lote:

- `batchId`
- `operationId`
- `requestId`
- `processed`
- `ready`
- `pendingOcr`
- `unsupported`
- `failed`
- `skipped`
- `durationMs`
- `metaStatus`

Logs por documento/ruta:

- `stableSourceId`
- `idDocumento`
- `gabinete`
- `requestId`
- etapa logica

No se loguea contenido documental, texto extraido completo, bytes, path fisico, tokens, passwords, connection strings ni SQL sensible.

## Alcance De Solucion

La solucion deja disponible el servicio interno para ser invocado por worker/job o por una API administrativa futura. La API operativa no se habilita en SCRUM-291; corresponde a una tarea posterior alineada con los prompts de API administrativa de Contexto Historico.

