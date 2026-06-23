# Cambios Tecnicos

## Resumen General

| Repo | Archivo | Tipo | Descripcion |
|---|---|---|---|
| `MiApp.Models` | `Models/GestionCorrespondencia/AgentContext/ContextoHistorico/RespuestaHistoricalIncrementalModels.cs` | Modelos internos | Opciones de lote incremental, opciones de reconciliacion, fila fuente, resultado, modos y capacidades. |
| `MiApp.Repository` | `Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalIncrementalSourceRepository.cs` | Repositorio fuente | Lee respuestas nuevas por ID, cambios por columna confiable y ventanas de reconciliacion usando `IDapperCrudEngine` + `QueryOptions`. |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Incremental/IRespuestaHistoricalIncrementalService.cs` | Servicio batch | Orquesta modo incremental, checkpoint, resolucion documental, comparacion por hash, persistencia, eventos y observabilidad. |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/` | Refactor tecnico | Organiza el caso de uso de consulta historica y separa interfaz, service, catalogo y factory de errores. |
| `DocuArchi.Api` | `Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs` | Integracion | Actualiza `using` del servicio de consulta a namespace `ContextoHistorico.Consulta`; no agrega endpoint nuevo. |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs` | DI | Actualiza registro de `IRespuestaHistoricalContextService` y `RespuestaHistoricalContextService` al namespace `Consulta`. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/RespuestaHistoricalIncrementalServiceTests.cs` | Pruebas | Cobertura focal de validacion `force/reason`, modo `by_id_plus_reconciliation` y modo `by_updated_at`. |

## Funciones y Parametros

| Interface/Clase | Funcion | Parametros | Retorno | Ubicacion | Observaciones |
|---|---|---|---|---|---|
| `IRespuestaHistoricalIncrementalSourceRepository` | `GetNewByIdBatchAsync` | `RespuestaHistoricalIncrementalOptions options` | `AppResponses<List<RespuestaHistoricalIncrementalSourceRow>>` | `MiApp.Repository/.../ContextoHistorico/` | Lee `ra_respuesta_radicado` con `FECHA_RESPUESTA IS NOT NULL`, rango por ID y orden ascendente. |
| `IRespuestaHistoricalIncrementalSourceRepository` | `GetUpdatedAtBatchAsync` | `RespuestaHistoricalIncrementalOptions options` | `AppResponses<List<RespuestaHistoricalIncrementalSourceRow>>` | `MiApp.Repository/.../ContextoHistorico/` | Solo permite columnas confiables `UPDATED_AT` o `FECHA_ACTUALIZACION_CONTEXTO`. |
| `IRespuestaHistoricalIncrementalSourceRepository` | `GetReconciliationWindowAsync` | `RespuestaHistoricalReconciliationOptions options` | `AppResponses<List<RespuestaHistoricalIncrementalSourceRow>>` | `MiApp.Repository/.../ContextoHistorico/` | Lee ventana acotada por ID para revisar registros antiguos sin scan completo frecuente. |
| `IRespuestaHistoricalIncrementalService` | `RunIncrementalBatchAsync` | `RespuestaHistoricalIncrementalOptions options` | `AppResponses<RespuestaHistoricalIncrementalBatchResult>` | `MiApp.Services/.../ContextoHistorico/Incremental/` | Ejecuta lote incremental. Sin `UPDATED_AT` confiable usa modo `by_id_plus_reconciliation`; con columna aprobada usa `by_updated_at`. |
| `IRespuestaHistoricalIncrementalService` | `RunReconciliationBatchAsync` | `RespuestaHistoricalReconciliationOptions options` | `AppResponses<RespuestaHistoricalIncrementalBatchResult>` | `MiApp.Services/.../ContextoHistorico/Incremental/` | Ejecuta ventana de reconciliacion para detectar cambios antiguos por recalculo documental/hash. |

## Modelos

| Modelo | Responsabilidad | Campos clave |
|---|---|---|
| `RespuestaHistoricalIncrementalOptions` | Entrada operativa del lote incremental. | `OperationId`, `RequestId`, `ProcessName`, `CheckpointType`, `DefaultDbAlias`, `DesdeIdRespuestaRadicado`, `HastaIdRespuestaRadicado`, `DesdeUpdatedAt`, `HastaUpdatedAt`, `BatchSize`, `DryRun`, `Force`, `Reason`, `SourceHasReliableUpdatedAt`, `UpdatedAtColumnName`, `Mode`, `Capability`. |
| `RespuestaHistoricalReconciliationOptions` | Entrada operativa para reconciliacion por ventana. | `OperationId`, `RequestId`, `DefaultDbAlias`, `DesdeIdRespuestaRadicado`, `HastaIdRespuestaRadicado`, `BatchSize`, `DryRun`, `Force`, `Reason`. |
| `RespuestaHistoricalIncrementalSourceRow` | Proyeccion controlada de `ra_respuesta_radicado`. | `IdRespuestaRadicado`, `TramiteDocumento`, `Radicado`, `IdTareaWf`, `FechaRespuesta`, `IdImagenRespuesta`, `SourceUpdatedAt`. |
| `RespuestaHistoricalIncrementalBatchResult` | Resultado observable del lote. | `OperationId`, `BatchId`, `Mode`, `Capability`, `DetectedCount`, `UpdatedCount`, `SkippedSameHashCount`, `FailedCount`, `LastIdRespuestaRadicado`, `LastUpdatedAt`, `DurationMs`, `MetaStatus`. |
| `RespuestaHistoricalIncrementalModes` | Constantes de modo operativo. | `by_id_plus_reconciliation`, `by_updated_at`, `reconciliation`. |
| `RespuestaHistoricalIncrementalCapabilities` | Constantes de capacidad real. | `insert_only`, `updated_at_incremental`, `reconciliation`. |

## Flujo

```text
RespuestaHistoricalIncrementalService.RunIncrementalBatchAsync
  -> valida opciones
  -> normaliza OperationId, RequestId, BatchSize y DefaultDbAlias
  -> decide modo segun SourceHasReliableUpdatedAt y UpdatedAtColumnName
  -> lee checkpoint por process_name/checkpoint_type
  -> inserta operacion si no es DryRun
  -> lee lote por ID o por fecha
  -> resuelve documento principal y anexos reutilizando BackfillSourceRepository
  -> consulta documentos existentes por stable_source_id
  -> omite hash igual salvo Force
  -> inserta/actualiza contexto, documentos y eventos
  -> actualiza checkpoint solo despues del lote
  -> devuelve conteos, ultimo checkpoint y metaStatus
```

```text
RespuestaHistoricalIncrementalService.RunReconciliationBatchAsync
  -> valida ventana por ID
  -> lee registros efectivos antiguos
  -> recalcula candidatos documentales
  -> compara hash contra read model
  -> actualiza solo cambios reales
  -> registra evento y metricas
```

## Reglas Tecnicas

- `BatchSize` permitido: 1 a 1000.
- Sin columna confiable, el proceso no promete incrementalidad completa: queda en `by_id_plus_reconciliation`.
- Columnas confiables permitidas para fecha: `UPDATED_AT` y `FECHA_ACTUALIZACION_CONTEXTO`.
- `force=true` exige `Reason`.
- `DryRun=true` no persiste operacion, contexto, documentos, eventos ni checkpoint.
- El checkpoint avanza solo despues de procesar el lote.
- No se guardan bytes, paths fisicos ni URLs temporales.
- No se introduce Entity Framework.
- No se modifica `DapperCrudEngine`.

## Observabilidad

Logs por lote:

- `batchId`
- `operationId`
- `requestId`
- `mode`
- `capability`
- checkpoint anterior y nuevo
- `detected`
- `updated`
- `skippedSameHash`
- `failed`
- `durationMs`
- `metaStatus`

Logs por error:

- `requestId`
- `operationId`
- `idRespuestaRadicado`
- `errorCode`
- etapa logica

No se loguea contenido documental, paths fisicos, tokens, passwords, connection strings ni SQL sensible.

## Alcance de Solucion

La solucion deja listo el nucleo incremental para ser invocado desde un worker/job o desde una API administrativa futura. La API administrativa no se crea en este ticket; debe implementarse mediante el prompt operativo aprobado `09-api-operativa-indexacion-contexto-historico.md`.
