# Cambios Tecnicos

## Resumen General

| Repo | Archivo | Tipo | Descripcion |
|---|---|---|---|
| `MiApp.Models` | `Models/GestionCorrespondencia/AgentContext/ContextoHistorico/RespuestaHistoricalBackfillModels.cs` | Modelos internos | Opciones de ejecucion, fila fuente, candidato documental y resultado del lote. |
| `MiApp.Repository` | `Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalBackfillSourceRepository.cs` | Repositorio fuente | Lee respuestas efectivas por lote y resuelve documentos principal/anexos sin exponer paths ni bytes. |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Backfill/IRespuestaHistoricalBackfillService.cs` | Servicio batch | Orquesta checkpoint, lectura, resolucion documental, persistencia de read model, eventos y observabilidad. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/RespuestaHistoricalBackfillServiceTests.cs` | Pruebas | Cobertura focal de identidad estable, validacion `force/reason` y `dryRun`. |

## Funciones y Parametros

| Interface/Clase | Funcion | Parametros | Retorno | Ubicacion | Observaciones |
|---|---|---|---|---|---|
| `IRespuestaHistoricalBackfillSourceRepository` | `GetEffectiveBatchAsync` | `RespuestaHistoricalBackfillOptions options` | `AppResponses<List<RespuestaHistoricalBackfillSourceRow>>` | `MiApp.Repository/.../ContextoHistorico/` | Lee `ra_respuesta_radicado` con `FECHA_RESPUESTA IS NOT NULL`, orden ascendente por `ID_RESPUESTA_RADICADO` y limite `BatchSize`. |
| `IRespuestaHistoricalBackfillSourceRepository` | `ResolveDocumentsAsync` | `RespuestaHistoricalBackfillSourceRow source`, `string defaultDbAlias`, `string requestId` | `AppResponses<List<RespuestaHistoricalBackfillDocumentCandidate>>` | `MiApp.Repository/.../ContextoHistorico/` | Resuelve documento principal con `IMP03GESTIONTMP` + `ID_IMAGEN_RESPUESTA` y anexos con repositorio existente. |
| `RespuestaHistoricalBackfillSourceRepository` | `BuildMainStableSourceId` | `long idRespuestaRadicado`, `string gabinete`, `long idDocumento` | `string` | `MiApp.Repository/.../ContextoHistorico/` | Construye `historico:principal:{idRespuestaRadicado}:{gabinete}:{idDocumento}`. |
| `RespuestaHistoricalBackfillSourceRepository` | `BuildAttachmentStableSourceId` | `long idRespuestaRadicado`, `long idAnexoRespuesta`, `string gabinete`, `long idDocumento` | `string` | `MiApp.Repository/.../ContextoHistorico/` | Construye `historico:anexo:{idRespuestaRadicado}:{idAnexoRespuesta}:{gabinete}:{idDocumento}`. |
| `IRespuestaHistoricalBackfillService` | `RunBatchAsync` | `RespuestaHistoricalBackfillOptions options` | `AppResponses<RespuestaHistoricalBackfillBatchResult>` | `MiApp.Services/.../ContextoHistorico/Backfill/` | Ejecuta un lote reentrante. `force=true` exige `Reason`; `DryRun=true` no persiste operacion, indice, evento ni checkpoint. |

## Modelos

| Modelo | Responsabilidad | Campos clave |
|---|---|---|
| `RespuestaHistoricalBackfillOptions` | Entrada operativa del lote. | `OperationId`, `RequestId`, `ProcessName`, `CheckpointType`, `DefaultDbAlias`, `TramiteDocumento`, `DesdeIdRespuestaRadicado`, `HastaIdRespuestaRadicado`, `BatchSize`, `MaxRegistros`, `DryRun`, `Force`, `Reason`. |
| `RespuestaHistoricalBackfillSourceRow` | Proyeccion controlada de `ra_respuesta_radicado`. | `IdRespuestaRadicado`, `TramiteDocumento`, `Radicado`, `IdTareaWf`, `FechaRespuesta`, `IdImagenRespuesta`, `SourceUpdatedAt`. |
| `RespuestaHistoricalBackfillDocumentCandidate` | Documento listo para indexacion. | `SourceType`, `IdRespuestaRadicado`, `IdAnexoRespuesta`, `IdDocumento`, `Gabinete`, `StableSourceId`, `ContentHash`. |
| `RespuestaHistoricalBackfillBatchResult` | Resultado observable del lote. | `OperationId`, `BatchId`, `ReadCount`, `IndexedCount`, `SkippedCount`, `FailedCount`, `MainDocumentCount`, `AttachmentCount`, `LastIdRespuestaRadicado`, `DurationMs`, `MetaStatus`. |

## Flujo

```text
RespuestaHistoricalBackfillService.RunBatchAsync
  -> valida opciones
  -> normaliza OperationId, RequestId, BatchSize y DefaultDbAlias
  -> lee checkpoint por process_name/checkpoint_type
  -> inserta operacion si no es DryRun
  -> lee lote efectivo desde ra_respuesta_radicado
  -> omite filas sin FechaRespuesta
  -> resuelve documento principal y anexos
  -> inserta contexto historico
  -> evita reprocesar documentos existentes por stable_source_id salvo Force
  -> inserta documentos y eventos
  -> actualiza checkpoint
  -> devuelve conteos y metaStatus
```

## Reglas Tecnicas

- `BatchSize` permitido: 1 a 1000.
- `ProcessName` por defecto: `respuesta_historical_backfill`.
- `CheckpointType` por defecto: `id_respuesta_radicado`.
- Documento principal: gabinete fijo `IMP03GESTIONTMP` con `ID_IMAGEN_RESPUESTA`.
- Respuestas fuente: solo `FECHA_RESPUESTA IS NOT NULL` desde el repositorio fuente.
- Un error de documento o fila se registra y no debe detener todo el lote.
- No se guardan bytes, paths fisicos ni URLs temporales.
- No se introduce Entity Framework.
- No se modifica `DapperCrudEngine`.

## Observabilidad

Logs por lote:

- `batchId`
- `operationId`
- `requestId`
- `fromId`
- `toId`
- `read`
- `indexed`
- `failed`
- `mainDocuments`
- `attachments`
- `durationMs`
- `metaStatus`

Logs por error:

- `requestId`
- `idRespuestaRadicado`
- `errorCode`
- etapa logica

No se loguea contenido documental, paths fisicos, tokens, passwords, connection strings ni SQL sensible.

## Alcance de Solucion

La solucion deja listo el nucleo batch para ser invocado desde un worker/job o desde una API administrativa futura. La API administrativa no se crea en este ticket; debe implementarse mediante el prompt operativo aprobado para `indexacion/backfill`.

