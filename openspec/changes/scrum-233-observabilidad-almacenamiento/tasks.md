## 1. Discovery

- [x] 1.1 Revisar `AlmacenamientoDocumentalController`, `AlmacenarDocumentoUseCase`, `DocumentStorageOrchestrator` y confirmar puntos exactos de instrumentacion.
- [x] 1.2 Revisar `StorageValidationPipeline`, metadata analyzer, transaction coordinator, physical executor y servicios XML para ubicar stages internos sin cambiar comportamiento.
- [x] 1.3 Confirmar que `MiApp.DTOs`, `MiApp.Repository` y `MiApp.Models` no requieren cambios para este alcance.

## 2. Instrumentation Foundation

- [x] 2.1 Crear `StoragePerfContext` y `StorageStageTimer` en `MiApp.Services` con `Stopwatch`, logs estructurados y relanzamiento de excepciones.
- [x] 2.2 Agregar pruebas unitarias de `StorageStageTimer` para exito, excepcion, `durationMs`, `StoragePerf` y `StoragePerfError`.
- [x] 2.3 Verificar que la utilidad no expone secrets ni full physical paths.

## 3. Controller And UseCase

- [x] 3.1 Instrumentar `api.total`, `api.claims`, `api.featureFlag` y `api.useCase` en `AlmacenamientoDocumentalController`.
- [x] 3.2 Instrumentar `usecase.total`, `usecase.basicValidation`, `usecase.ensureUploadCompleted`, `usecase.contextBuild` y `usecase.orchestrator`.
- [x] 3.3 Preservar contrato `AppResponses`, status codes y mapping de errores existentes.

## 4. Orchestrator And Validation

- [x] 4.1 Instrumentar `orchestrator.total`, `orchestrator.validation`, `orchestrator.metadata`, `orchestrator.transaction`, `orchestrator.physical` y `orchestrator.compensation` cuando aplique.
- [x] 4.2 Instrumentar `validation.total` y `validation.{ValidatorName}` para cada validator ejecutado.
- [x] 4.3 Agregar o ajustar pruebas para comprobar que la instrumentacion no cambia errores ni respuestas.

## 5. Metadata, Transaction, Physical And XML

- [x] 5.1 Instrumentar metadata: `metadata.total`, `metadata.fileExists`, `metadata.fileSize`, `metadata.pageCount`, `metadata.pageFallback`.
- [x] 5.2 Instrumentar transaction coordinator: open connection, begin, identity reserve, locks, updates, inserts, expediente, indice electronico, workflow, commit y rollback.
- [x] 5.3 Medir espera/ejecucion de `LockByGabineteAsync`, `LockDiskStatusAsync`, lock legacy por expediente y `LockExpedienteAsync`.
- [x] 5.4 Instrumentar physical: `physical.total`, `physical.buildFilePlan`, `physical.copyFile`, `physical.buildXml`, `physical.writeXml`, `physical.updateExpedienteXml`, `physical.compensation`.
- [x] 5.5 Instrumentar XML indice: `xmlIndice.total`, `xmlIndice.getRoute`, `xmlIndice.buildModel`, `xmlIndice.loadXml`, `xmlIndice.findParent`, `xmlIndice.nextOrder`, `xmlIndice.appendNode`, `xmlIndice.writeTemp`, `xmlIndice.replaceFile`, `xmlIndice.deleteBackup`.

## 6. Documentation And Evidence

- [x] 6.1 Actualizar documentacion tecnica de almacenamiento con el contrato de logs `StoragePerf` y `StoragePerfError`.
- [x] 6.2 Documentar como repetir `flow:load` y como interpretar avg/p95/max por stage.
- [x] 6.3 Dejar una tabla de evidencia post-instrumentacion o documentar el bloqueo si no hay API/ambiente disponible.

## 7. Validation

- [x] 7.1 Ejecutar `openspec.cmd validate scrum-233-observabilidad-almacenamiento`.
- [x] 7.2 Ejecutar build de los proyectos impactados.
- [x] 7.3 Ejecutar pruebas unitarias/focalizadas del cambio.
- [x] 7.4 Ejecutar o dejar preparado el comando `flow:load` con evidencia de resultado.
- [x] 7.5 Actualizar `sync.md` con PRs/estado reales antes de merge/archive.
