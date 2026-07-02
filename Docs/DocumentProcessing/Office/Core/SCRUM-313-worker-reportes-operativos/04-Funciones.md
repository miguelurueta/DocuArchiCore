# Funciones

## OfficeWorkerHostedService.ExecuteAsync

Nombre: `ExecuteAsync`
Ruta: `DocuArchi.Api/Infrastructure/HostedServices/OfficeWorkerHostedService.cs`
Repo: `DocuArchi.Api`
Namespace: `DocuArchi.Api.Infrastructure.HostedServices`
Clase: `OfficeWorkerHostedService`
Firma: `protected override Task ExecuteAsync(CancellationToken stoppingToken)`
Responsabilidad: iniciar batch inicial y ciclos periodicos cuando `DocumentProcessing:OfficeWorker:Enabled=true`.
Parametros: `stoppingToken` controla apagado limpio.
Retorno: `Task`.
Errores/excepciones: captura excepciones por iteracion y registra evento fallido sin tumbar DocuArchi.Api.
Validaciones: salta iteracion si `DefaultDbAlias` esta vacio; limita `PollIntervalSeconds` y `MaxBatchSize`.
Dependencias: `IServiceScopeFactory`, `IOptions<DocumentProcessingOfficeWorkerOptions>`, `ILogger`.
Observabilidad: `office_worker_hosted_started`, `office_worker_hosted_disabled`, `office_worker_hosted_iteration`, `office_worker_hosted_iteration_failed`.
Pruebas que la cubren: DI tests y validacion de configuracion en `opsxdeploy:test`.
Notas de compatibilidad: `Enabled=false` por defecto para no activar procesamiento inesperado.

## IOfficeJobQueueService.QueueAsync

Nombre: `QueueAsync`
Ruta: `MiApp.Services/Service/DocumentProcessing/Office/Workers/OfficeWorkerServices.cs`
Repo: `MiApp.Services`
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Workers`
Clase: `OfficeJobQueueService`
Firma: `Task<OfficeQueueJobResult> QueueAsync(OfficeQueueJobRequest request, CancellationToken cancellationToken)`
Responsabilidad: resolver configuracion Office y crear `ra_office_job` en estado `queued`.
Parametros: `OperationId`, `StableSourceId`, `InputFilePath`, `FileExtension`, `RequestedProfileKey`, metadata y token.
Retorno: `OfficeQueueJobResult` con `Success`, `OfficeJobId`, `Status`, `ErrorCode`, `UserMessage`.
Errores/excepciones: devuelve error controlado cuando no hay perfil/configuracion aplicable.
Validaciones: extension soportada, ruta fuente recibida, configuracion Office activa.
Dependencias: `IOfficeConfigurationResolver`, `IOfficeJobRepository`, `ILogger`.
Observabilidad: `office_job_queued`.
Pruebas que la cubren: `DocumentProcessingOcrIntegrationTests`, `OfficeWorkerServicesTests`.
Notas de compatibilidad: no crea DTO publico ni controller Office.

## IOfficeJobQueueService.ScheduleRetryAsync

Nombre: `ScheduleRetryAsync`
Ruta: `MiApp.Services/Service/DocumentProcessing/Office/Workers/OfficeWorkerServices.cs`
Repo: `MiApp.Services`
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Workers`
Clase: `OfficeJobQueueService`
Firma: `Task<OfficeRetryResult> ScheduleRetryAsync(OfficeRetryRequest request, CancellationToken cancellationToken)`
Responsabilidad: programar retry explicito y auditable.
Parametros: `OfficeJobId`, `Reason`, `ForceRetryReady`, `DefaultDbAlias`, `Usuario`.
Retorno: `OfficeRetryResult`.
Errores/excepciones: retorna `Success=false` cuando el estado no permite retry.
Validaciones: estados fallidos permitidos; `ready` solo con `ForceRetryReady=true`.
Dependencias: `IOfficeJobRepository`.
Observabilidad: `office_job_retry_scheduled`.
Pruebas que la cubren: `OfficeWorkerServicesTests`.
Notas de compatibilidad: no reprocesa `ready` de forma implicita.

## IOfficeJobQueueService.CancelAsync

Nombre: `CancelAsync`
Ruta: `MiApp.Services/Service/DocumentProcessing/Office/Workers/OfficeWorkerServices.cs`
Repo: `MiApp.Services`
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Workers`
Clase: `OfficeJobQueueService`
Firma: `Task<OfficeCancelResult> CancelAsync(OfficeCancelRequest request, CancellationToken cancellationToken)`
Responsabilidad: cancelar jobs pendientes en estados seguros.
Parametros: `OfficeJobId`, `Reason`, `DefaultDbAlias`, `Usuario`.
Retorno: `OfficeCancelResult`.
Errores/excepciones: retorna `Success=false` cuando el job no existe o no esta en estado cancelable.
Validaciones: solo `queued` y `retry_pending`.
Dependencias: `IOfficeJobRepository`.
Observabilidad: `office_job_cancelled`.
Pruebas que la cubren: `OfficeWorkerServicesTests`.
Notas de compatibilidad: no mata procesos externos en `processing`.

## IOfficeJobWorker.ExecuteNextAsync

Nombre: `ExecuteNextAsync`
Ruta: `MiApp.Services/Service/DocumentProcessing/Office/Workers/OfficeWorkerServices.cs`
Repo: `MiApp.Services`
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Workers`
Clase: `OfficeJobWorker`
Firma: `Task<OfficeWorkerExecutionResult> ExecuteNextAsync(OfficeWorkerExecutionRequest request, CancellationToken cancellationToken)`
Responsabilidad: listar jobs pendientes, tomarlos atomicamente y delegar al processor.
Parametros: `DefaultDbAlias`, `Usuario`, `MaxJobs`, `WorkerId`, `IncludeRetryPending`.
Retorno: `OfficeWorkerExecutionResult` con conteos e items por job.
Errores/excepciones: errores de job quedan registrados por item y no detienen el host completo.
Validaciones: `TryStartAsync` debe afectar filas para procesar.
Dependencias: `IOfficeJobRepository`, `IOfficeJobProcessor`.
Observabilidad: `office_job_started` desde transicion de procesamiento.
Pruebas que la cubren: `OfficeWorkerServicesTests`.
Notas de compatibilidad: soporta concurrencia evitando doble procesamiento.

## IDocumentProcessingOfficeWorkerCoordinator.ExecuteNextAsync

Nombre: `ExecuteNextAsync`
Ruta: `MiApp.Services/Service/DocumentProcessing/Core/DocumentProcessingOfficeServices.cs`
Repo: `MiApp.Services`
Namespace: `MiApp.Services.Service.DocumentProcessing.Core`
Clase: `DocumentProcessingOfficeWorkerCoordinator`
Firma: `Task<DocumentProcessingOfficeWorkerCoordinatorResult> ExecuteNextAsync(string defaultDbAlias, string usuario, CancellationToken cancellationToken = default)`
Responsabilidad: ejecutar un job Office y sincronizar resultado con `ra_docproc_job`, `ra_docproc_artifact` y `ra_docproc_event`.
Parametros: `defaultDbAlias`, `usuario`, `cancellationToken`.
Retorno: `DocumentProcessingOfficeWorkerCoordinatorResult`.
Errores/excepciones: propaga estado fallido al job global sin marcar exito.
Validaciones: busca relacion por processor `OFFICE` y `processor_job_id`.
Dependencias: `IOfficeJobWorker`, repositorios Document Processing, `IOfficeArtifactReflectionService`.
Observabilidad: `docproc_office_worker_completed`, `docproc_office_worker_failed`, `docproc_office_worker_synced`.
Pruebas que la cubren: pruebas focales de Document Processing/Office.
Notas de compatibilidad: no duplica orquestacion global; actua como sincronizador.

## IOfficeOperationalReportService.GetReportAsync

Nombre: `GetReportAsync`
Ruta: `MiApp.Services/Service/DocumentProcessing/Office/Workers/OfficeWorkerServices.cs`
Repo: `MiApp.Services`
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Workers`
Clase: `OfficeOperationalReportService`
Firma: `Task<OfficeOperationalReport> GetReportAsync(OfficeOperationalReportRequest request, CancellationToken cancellationToken)`
Responsabilidad: agrupar estados, errores, proveedor, extension, duracion promedio y chunks.
Parametros: filtros por alias DB, fecha, estado, proveedor, error, operationId y stableSourceId.
Retorno: `OfficeOperationalReport`.
Errores/excepciones: excepciones de repositorio se propagan al caller interno.
Validaciones: filtros opcionales normalizados.
Dependencias: `IOfficeJobRepository`, `IOfficeTextChunkRepository`.
Observabilidad: caller debe registrar `operationId`, `stableSourceId` y duracion si lo expone como API.
Pruebas que la cubren: `OfficeWorkerServicesTests`.
Notas de compatibilidad: no expone endpoint publico en SCRUM-313.
