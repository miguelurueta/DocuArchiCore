# Prompt 04 - Worker asincrono y reportes Office

## ESTANDAR ENTERPRISE OPSXJ OBLIGATORIO

Este prompt debe cumplir `opsxj prompt-review`.

Rutas canonicas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`

Si crea/modifica API/controller debe exigir `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, controller sin SQL, No acceso directo a repositories desde controller, Delegar a service/use case, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Sanitizacion, `requestId`, `usuarioId`, `errorCode`, `metaStatus`, `Code`, `UserMessage`.

Si no crea API publica, debe documentar `No aplica API publica`; el consumo entra por `IDocumentProcessingService` o API Document Processing.

Repository: usar `DapperCrudEngine`, `QueryOptions`, prohibir Entity Framework y SQL concatenado.

DI: usar extension method modular. Program.cs debe limitarse a una llamada de alto nivel, por ejemplo `builder.Services.Add<Modulo>(builder.Configuration)`. Prohibido registrar servicios uno a uno en Program.cs.

Documentacion tecnica obligatoria en:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Archivos minimos:

01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos.md
05-Pruebas.md
06-Observabilidad.md
02-Modelo-De-Requerimientos.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md

Los archivos que no apliquen deben existir y explicar `No aplica` con justificacion tecnica. Documentar funciones, parametros, retorno y errores. Si es FIX/actualizacion/deuda tecnica, ubicar y actualizar documentacion existente o solicitar ruta al usuario si no se encuentra.

Pruebas obligatorias: build, unit, focal, contract si hay API/DTO, DI si hay registros, repository si hay repositorios, E2E real en `Tools/e2e-agent/` cuando aplique.

Observabilidad: incluir `requestId`, `usuarioId`, `operationId`, `stableSourceId`, `durationMs`, `errorCode`, `metaStatus`, `Code`, `UserMessage`. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

## ENTREGABLE FINAL

Reportar archivos modificados, SQL/migraciones, carpeta tecnica creada, documentacion actualizada, pruebas con comandos exactos, E2E o razon si no aplica, riesgos residuales y evidencia de `opsxj prompt-review` sin blockers.


## LIMITE DE ALCANCE SOBRE ESTRUCTURA EXISTENTE

Este prompt implementa worker asincrono, retry/cancelacion y reportes operativos para Office Extraction. No debe resolver deuda tecnica transversal ni reorganizar modulos que no sean necesarios para cumplir este flujo.

Reglas obligatorias:

- No crear API publica Office salvo que Document Processing ya exponga un endpoint operativo y requiera integracion documentada.
- No bloquear HTTP con conversiones o extracciones largas.
- No duplicar la orquestacion global de Document Processing.
- No ignorar `ra_docproc_job`; Office debe reflejar su estado o entregar eventos/resultado para que Document Processing lo actualice.
- No reprocesar jobs `ready` sin retry explicito y auditable.
- No cancelar procesos en ejecucion matando procesos externos sin control.
- No mover ni eliminar el extractor actual de Contexto Historico en esta fase.
- No romper consumidores existentes de `DocumentExtraction/Office`.
- No crear nuevos servicios, DTOs, helpers, repositories ni clases extensas sueltas en la raiz de un directorio que ya tiene subcarpetas especializadas.
- Si se modifica un archivo existente en raiz, debe ser por fachada, compatibilidad o wiring minimo; no agregar ahi responsabilidades extensas.

Organizacion esperada para componentes Office nuevos, ajustable al patron real del repo:

- `Office/Workers/`
- `Office/Queue/`
- `Office/Reports/`
- `Office/Retry/`
- `Office/Status/`

Regla equivalente para documentacion:

- Cada prompt debe crear su propia carpeta tecnica.
- Dentro de esa carpeta, usar subcarpetas especializadas cuando aplique: `Sql/`, `Diagramas/`, `Evidencias/`, `Contratos/`, `Pruebas/`.
- La documentacion raiz del servicio `Docs/Architecture/ServicioOfficeExtraction/README.md` solo debe actuar como indice/arquitectura viva, no como contenedor unico de evidencia del prompt.
## ROL ESPERADO
Arquitecto backend senior para procesos asincronos de documentos Office y reportes operativos.

## CONTEXTO
Depende de Prompts 01-03. Document Processing maneja job comun ra_docproc_job; Office conserva detalle ra_office_job.

## OBJETIVO
Implementar worker/retry/reportes Office alineados con Document Processing para documentos grandes o conversiones costosas.

## RESTRICCIONES CRITICAS
- No bloquear HTTP largo.
- No reprocesar ready sin retry explicito.
- No ignorar ra_docproc_job.
- No perder errores de conversion.

## ESTRUCTURA AFECTADA
- Office jobs.
- Hosted services/worker existente.
- Reportes operativos.

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS
- IOfficeJobQueueService
- IOfficeJobWorker
- IOfficeOperationalReportService
- IDocumentProcessingOfficeWorkerCoordinator
- OfficeWorkerHostedService

## CONTRATOS, MODELOS Y DTOS ESPERADOS

Este prompt debe acotar contratos asincronos y reportes. Los nombres pueden ajustarse al patron real del repo, pero no se debe omitir la separacion de responsabilidades.

### `OfficeWorkerHostedService`

Responsabilidad: ejecutar el worker Office automaticamente dentro de `DocuArchi.Api` como `BackgroundService`, homologado al patron real de `OcrWorkerHostedService`.

Ruta esperada:

`DocuArchi.Api/Infrastructure/HostedServices/OfficeWorkerHostedService.cs`

Registro esperado en DI:

```csharp
services.Configure<DocumentProcessingOfficeWorkerOptions>(
    configuration.GetSection("DocumentProcessing:OfficeWorker"));
services.AddHostedService<OfficeWorkerHostedService>();
```

Configuracion esperada:

```json
"DocumentProcessing": {
  "OfficeWorker": {
    "Enabled": false,
    "DefaultDbAlias": "DA",
    "WorkerUser": "office-worker",
    "PollIntervalSeconds": 10,
    "MaxBatchSize": 1
  }
}
```

Reglas:

- Si `Enabled = false`, el hosted service debe registrar `docproc_office_worker_hosted_disabled` y no procesar jobs.
- Si `Enabled = true`, debe ejecutar un primer batch al arrancar `DocuArchi.Api`.
- Luego debe ejecutar batches cada `PollIntervalSeconds`.
- Cada batch debe intentar procesar hasta `MaxBatchSize` jobs.
- Debe crear scope por iteracion o por batch usando `IServiceScopeFactory`, igual que OCR, para resolver servicios scoped.
- Debe llamar a `IDocumentProcessingOfficeWorkerCoordinator.ExecuteNextAsync(defaultDbAlias, workerUser, cancellationToken)` o contrato equivalente.
- `DefaultDbAlias` vacio debe saltar la iteracion con warning controlado, no romper el host.
- `OperationCanceledException` por shutdown debe cerrar limpio.
- Errores por iteracion deben loguearse con `errorCode` y no tumbar el proceso API.

### `DocumentProcessingOfficeWorkerOptions`

Modelo de opciones esperado:

- `bool Enabled`
- `string DefaultDbAlias`
- `string WorkerUser`
- `int PollIntervalSeconds`
- `int MaxBatchSize`

Defaults recomendados:

- `Enabled = false`
- `WorkerUser = "office-worker"`
- `PollIntervalSeconds = 10`
- `MaxBatchSize = 1`

### `IDocumentProcessingOfficeWorkerCoordinator`

Responsabilidad: coordinar el resultado del worker Office con `ra_docproc_job` y `ra_docproc_artifact`, equivalente al coordinador OCR existente.

Metodo esperado:

```csharp
Task<DocumentProcessingOfficeWorkerCoordinatorResult> ExecuteNextAsync(
    string defaultDbAlias,
    string usuario,
    CancellationToken cancellationToken = default);
```

Debe:

- llamar a `IOfficeJobWorker.ExecuteNextAsync`;
- buscar `ra_docproc_job` asociado por `processor_type = 'OFFICE'` y `processor_job_id = officeJobId`;
- reflejar artefactos Office a `ra_docproc_artifact`;
- actualizar `ra_docproc_job` con estado comun;
- crear eventos `ra_docproc_event`;
- retornar `no_job` cuando no haya trabajo pendiente.

### `IOfficeJobQueueService`

Responsabilidad: crear jobs Office en cola, programar retries y cancelar jobs en estados seguros.

Metodos esperados, ajustables al patron async real del repo:

```csharp
Task<OfficeQueueJobResult> QueueAsync(OfficeQueueJobRequest request, CancellationToken cancellationToken);
Task<OfficeRetryResult> ScheduleRetryAsync(OfficeRetryRequest request, CancellationToken cancellationToken);
Task<OfficeCancelResult> CancelAsync(OfficeCancelRequest request, CancellationToken cancellationToken);
```

Entrada minima `OfficeQueueJobRequest`:

- `string OperationId`
- `long? DocprocJobId`
- `string StableSourceId`
- `string InputFilePath`
- `string? InputFileHash`
- `ulong? InputFileSizeBytes`
- `string FileExtension`
- `string? RequestedProfileKey`
- `int? UsuarioId`
- `string? RequestId`
- `Dictionary<string, string>? Metadata`

Salida minima `OfficeQueueJobResult`:

- `bool Success`
- `long? OfficeJobId`
- `long? DocprocJobId`
- `string Status`
- `bool AlreadyExists`
- `string? ErrorCode`
- `string? UserMessage`

### `IOfficeJobWorker`

Responsabilidad: tomar jobs `queued`/`retry_pending`, ejecutar extraccion/conversion/artefactos y persistir estado final.

Metodo esperado:

```csharp
Task<OfficeWorkerExecutionResult> ExecuteNextAsync(OfficeWorkerExecutionRequest request, CancellationToken cancellationToken);
```

Entrada minima `OfficeWorkerExecutionRequest`:

- `int MaxJobs`
- `string? WorkerId`
- `DateTime? Now`
- `bool IncludeRetryPending`

Salida minima `OfficeWorkerExecutionResult`:

- `int PickedCount`
- `int CompletedCount`
- `int FailedCount`
- `int RetryScheduledCount`
- `int CancelledCount`
- `IReadOnlyList<OfficeJobStatusItem> Items`

### `IOfficeOperationalReportService`

Responsabilidad: entregar reportes operativos por estado, rango, error, extension, proveedor y relacion con Document Processing.

Metodos esperados:

```csharp
Task<OfficeOperationalReport> GetReportAsync(OfficeOperationalReportRequest request, CancellationToken cancellationToken);
Task<IReadOnlyList<OfficeJobStatusItem>> GetPendingAsync(OfficePendingJobsRequest request, CancellationToken cancellationToken);
```

DTOs/modelos minimos:

- `OfficeOperationalReportRequest`
- `OfficeOperationalReport`
- `OfficeJobStatusItem`
- `OfficeStatusSummary`
- `OfficeErrorSummary`
- `OfficeRetrySummary`

## ESTADOS, TRANSICIONES E IDEMPOTENCIA

Estados minimos de `ra_office_job.status`:

- `queued`
- `processing`
- `ready`
- `failed`
- `retry_pending`
- `cancelled`
- `unsupported`
- `low_quality`
- `converter_unavailable`
- `conversion_failed`

Transiciones permitidas:

- `queued -> processing -> ready`
- `queued -> processing -> failed`
- `queued -> processing -> retry_pending`
- `retry_pending -> processing -> ready`
- `retry_pending -> processing -> failed`
- `queued -> cancelled`
- `retry_pending -> cancelled`
- `failed -> retry_pending` solo con retry explicito
- `ready -> retry_pending` solo con retry explicito, motivo auditable y usuario/operacion

No permitidas:

- `ready -> processing` directo.
- `cancelled -> processing`.
- `unsupported -> retry_pending` salvo cambio explicito de configuracion y decision documentada.

Toma atomica compatible con MySQL 5.1:

```sql
UPDATE ra_office_job
SET status = 'processing',
    started_at = NOW(),
    attempt_count = attempt_count + 1,
    updated_at = NOW()
WHERE id = @id
  AND status IN ('queued', 'retry_pending');
```

Regla: si `affected_rows = 0`, el worker no procesa ese job porque otro worker lo tomo o el estado cambio.

## RETRY Y CANCELACION

Retry debe distinguir errores recuperables y no recuperables.

Errores recuperables tipicos:

- `OFFICE_CONVERTER_UNAVAILABLE`
- `OFFICE_PROVIDER_TIMEOUT`
- `OFFICE_ARTIFACT_WRITE_FAILED`
- `OFFICE_CONVERSION_FAILED`

Errores no recuperables tipicos:

- `OFFICE_UNSUPPORTED_EXTENSION`
- `OFFICE_INVALID_SAFE_PATH`
- `OFFICE_FILE_NOT_FOUND`

Campos/requisitos minimos:

- `attempt_count`
- maximo de intentos configurable
- motivo de retry
- usuario/operacion que solicita retry cuando sea manual
- fecha de proximo intento si el modelo actual lo soporta; si no existe, documentar limitacion y no simular scheduler
- preservar ultimo `error_code` y `error_message`

Cancelacion:

- permitir cancelar `queued` y `retry_pending`.
- para `processing`, solo marcar cancelacion solicitada si existe soporte real; no matar procesos externos sin supervision.

## RELACION CON DOCUMENT PROCESSING

Office no debe duplicar la orquestacion global.

Flujo esperado:

1. Document Processing crea o mantiene `ra_docproc_job`.
2. Document Processing determina que el procesador es Office.
3. Office crea o enlaza `ra_office_job` con `docprocJobId` cuando exista.
4. Worker Office procesa, escribe artefactos fisicos internos, crea `plain_text` en `ra_office_artifact`, segmenta texto en `ra_office_text_chunk` cuando aplique y actualiza `ra_office_job`.
5. Office retorna evento/resultado para que Document Processing refleje estado global en `ra_docproc_job`, o actualiza mediante repositorio autorizado si ese es el patron ya existente.
6. Reportes Office deben mostrar `officeJobId`, `docprocJobId`, `operationId`, `stableSourceId`, estado y error.

Regla: no marcar un job global como exitoso si Office termino `failed`, `low_quality`, `converter_unavailable` o `conversion_failed`.

## REPORTES OPERATIVOS MINIMOS

El reporte debe permitir ver:

- jobs pendientes;
- jobs en procesamiento;
- jobs listos;
- jobs fallidos;
- retries pendientes;
- jobs cancelados;
- errores por codigo;
- conteo por extension;
- conteo por proveedor;
- duracion promedio;
- jobs con converter no disponible;
- jobs grandes o costosos si existe metadata de tamano/duracion.
- conteo de chunks de texto por job cuando exista artefacto `plain_text`.
## REPOSITORIOS
- D:\imagenesda\GestorDocumental\DocuArchiCore

## FLUJO OFICIAL
Jobs queued/retry_pending son procesados por `OfficeWorkerHostedService` dentro de `DocuArchi.Api` cuando `DocumentProcessing:OfficeWorker:Enabled = true`. El hosted service ejecuta un batch inicial al arrancar y luego repite cada `PollIntervalSeconds`; cada batch procesa hasta `MaxBatchSize` jobs. Cada ejecucion actualiza `ra_office_job`, artefactos, chunks de texto y permite a Document Processing actualizar `ra_docproc_job`.

## OBSERVABILIDAD OBLIGATORIA
office_worker_hosted_started, office_worker_hosted_disabled, office_worker_hosted_iteration, office_worker_hosted_iteration_failed, office_job_queued, office_job_started, office_job_completed, office_job_failed, office_job_retry_scheduled, office_job_cancelled.

## PRUEBAS OBLIGATORIAS

Pruebas unitarias/focales minimas:

- transicion `queued -> processing -> ready`.
- transicion `queued -> processing -> failed`.
- transicion `failed -> retry_pending -> processing` con retry explicito.
- cancelacion de `queued`.
- cancelacion de `retry_pending`.
- no reprocesar `ready` sin retry explicito.
- idempotencia con dos workers intentando tomar el mismo job.
- errores recuperables programan retry cuando la politica lo permita.
- errores no recuperables no programan retry automatico.
- reportes por estado.
- reportes por rango de fechas.
- reportes por `error_code`.
- reportes por extension/proveedor si existen columnas o metadata.
- reportes incluyen conteo de `ra_office_text_chunk` para jobs con `plain_text`.
- relacion con `ra_docproc_job` queda reflejada o reportada.
- DI registra `IOfficeJobQueueService`, `IOfficeJobWorker`, `IOfficeOperationalReportService`, `IDocumentProcessingOfficeWorkerCoordinator` y `OfficeWorkerHostedService`.
- `DocumentProcessingOfficeWorkerOptions` se enlaza desde `DocumentProcessing:OfficeWorker`.
- `OfficeWorkerHostedService` no procesa jobs cuando `Enabled = false`.
- `OfficeWorkerHostedService` ejecuta batch inicial y luego respeta `PollIntervalSeconds`.
- `OfficeWorkerHostedService` procesa maximo `MaxBatchSize` jobs por batch.
- errores por iteracion del hosted service no tumban `DocuArchi.Api`.
- repository usa `DapperCrudEngine`, `QueryOptions` y SQL parametrizado.
- build completo del proyecto afectado.

## E2E

E2E real obligatorio con base de datos y archivo Office controlado:

1. Crear o reutilizar `ra_docproc_job` real para el caso de prueba.
2. Crear `ra_office_job` real en estado `queued`, enlazado a `docprocJobId` cuando exista.
3. Ejecutar worker real por `OfficeWorkerHostedService` con `Enabled = true` o invocar `IDocumentProcessingOfficeWorkerCoordinator.ExecuteNextAsync` como metodo equivalente de aplicacion, no simulacion aislada.
4. Procesar un archivo Office real soportado.
5. Validar `ra_office_job.status` final y `attempt_count`.
6. Validar artefactos en `ra_office_artifact` si el perfil exige conversion/artefactos.
7. Validar chunks en `ra_office_text_chunk` cuando el job genere texto `plain_text`.
8. Validar reflejo o evento de estado para `ra_docproc_job`.
9. Consultar `IOfficeOperationalReportService` y verificar que el job aparece con estado final, error, tiempos y conteo de chunks coherentes.

Casos E2E minimos:

- exito: `queued -> processing -> ready`.
- fallo controlado: converter no disponible, extension no soportada o archivo invalido.
- retry: `failed -> retry_pending -> processing` cuando el error sea recuperable.

No cerrar la tarea si el E2E solo valida mocks o datos hardcodeados sin persistencia real.

Validacion E2E adicional del hosted service:

- Configurar `DocumentProcessing:OfficeWorker:Enabled = true`.
- Configurar `PollIntervalSeconds` bajo para prueba controlada, por ejemplo `1`.
- Arrancar `DocuArchi.Api`.
- Crear job `ra_office_job` en `queued`.
- Validar que el hosted service lo toma sin llamada manual directa al worker.
- Validar logs `office_worker_hosted_started` y `office_worker_hosted_iteration`.
- Configurar `Enabled = false` y validar que registra disabled y no procesa jobs.
## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Cada prompt debe crear su propia carpeta de documentacion tecnica bajo:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Para Office Extraction, mapear el placeholder corporativo a la carpeta concreta del servicio de arquitectura: `Docs/Architecture/ServicioOfficeExtraction/SCRUM-000-worker-reportes-operativos/`. Esta ruta documental no autoriza crear una carpeta `Core/` dentro del codigo del servicio ni mover archivos por deuda tecnica. Mantener referencia cruzada en:

`Docs/Architecture/ServicioOfficeExtraction/README.md`

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO
Documentar worker, estados, retry, reportes y relacion con Document Processing.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO
Actualizar documentos que describan Office como exclusivamente sincronico.

## CRITERIOS DE ACEPTACION
Worker/reportes funcionan, no duplican orquestacion Document Processing, pruebas pasan.


