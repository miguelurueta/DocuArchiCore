# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Infrastructure/HostedServices/OfficeWorkerHostedService.cs` | Hosted service | Ejecutar worker Office en background sin bloquear HTTP | `DocumentProcessingOfficeWorkerOptions`, `IServiceScopeFactory`, `ILogger` | Iteraciones controladas y logs operativos | Runtime API |
| DocuArchi.Api | `Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs` | DI modular | Registrar adapter, coordinator, cola, worker, processor, reportes y hosted service | `IConfiguration`, service collection | Servicios scoped y hosted | Composicion |
| DocuArchi.Api | `appsettings*.json`, `web.config` | Configuracion runtime | Declarar `DocumentProcessing:OfficeWorker` y variables IIS | Env vars/config JSON | Worker configurable por ambiente | Publicacion IIS |
| MiApp.Services | `Service/DocumentProcessing/Core/DocumentProcessingServices.cs` | Orquestador comun | Seleccionar Office para extensiones Office y crear relacion con `ra_docproc_job` | `CreateJob` comun, extension archivo | Job aceptado con processor `OFFICE` | Integracion Document Processing |
| MiApp.Services | `Service/DocumentProcessing/Core/DocumentProcessingOfficeServices.cs` | Adapter/coordinator | Encolar Office, reflejar artefactos y sincronizar `ra_docproc_job` | Job Office, repos docproc, repos artifact/event | Estado global sincronizado | Orquestacion interna |
| MiApp.Services | `Service/DocumentProcessing/Office/Workers/OfficeWorkerModels.cs` | Modelos internos | Definir requests/results para queue, retry, cancel, worker y reportes | Datos internos normalizados | Contratos internos tipados | Sin DTO publico |
| MiApp.Services | `Service/DocumentProcessing/Office/Workers/OfficeWorkerServices.cs` | Servicios Office | Queue, retry/cancel, toma de jobs, procesamiento, reportes | Requests internos, repositorios, extractores, artifact store | Estados Office, artefactos, chunks y reportes | Worker/reporting |
| MiApp.Services | `Service/DocumentProcessing/Office/Extraction/OfficeExtractionModels.cs` | Estados | Agregar `queued`, `retry_pending`, `cancelled` | Estados de job Office | Transiciones soportadas | Compatibilidad estados |
| MiApp.Repository | `Repositorio/DocumentProcessing/Office/Configuration/OfficeConfigurationRepository.cs` | Repository | Agregar retry/cancel/reporting sobre `ra_office_job` | `QueryOptions`, id job, filtros | Persistencia parametrizada | MySQL 5.1 compatible |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests` | Tests | Cubrir worker, retry/cancel, reportes, DI y seleccion Office | Tests xUnit focales | Evidencia automatizada | Calidad |
| DocuArchiCore | `Tools/iis-deploy` | Tooling publicacion | Validar variables `DocumentProcessing__OfficeWorker__*` | Package/web.config | Deploy consistente IIS | Publicacion |
| DocuArchiCore | `Docs/DocumentProcessing/Office/Core/SCRUM-313-worker-reportes-operativos` | Documentacion | Evidencia tecnica del SCRUM | Implementacion y comandos | Docs del cambio | Cumplimiento skill |

## Detalle por pieza

### `OfficeWorkerHostedService`

Nombre: `OfficeWorkerHostedService`
Repo: `DocuArchi.Api`
Ubicacion dentro del repo: `Infrastructure/HostedServices/OfficeWorkerHostedService.cs`
Namespace: `DocuArchi.Api.Infrastructure.HostedServices`
Clase/interfaz: `OfficeWorkerHostedService`, `DocumentProcessingOfficeWorkerOptions`
Funcion o metodo principal: `ExecuteAsync`
Firma: `protected override Task ExecuteAsync(CancellationToken stoppingToken)`
Responsabilidad: ejecutar un batch inicial y ciclos periodicos cuando `Enabled=true`.
Parametros: `CancellationToken stoppingToken`.
Retorno: `Task`.
Errores/excepciones: captura errores por iteracion; `OperationCanceledException` cierra limpio.
Validaciones: `DefaultDbAlias` no vacio, `PollIntervalSeconds` y `MaxBatchSize` con valores seguros.
Dependencias: `IServiceScopeFactory`, `IOptions<DocumentProcessingOfficeWorkerOptions>`, `ILogger`.
Observabilidad: `office_worker_hosted_started`, `office_worker_hosted_disabled`, `office_worker_hosted_iteration`, `office_worker_hosted_iteration_failed`.
Alcance: procesamiento asincrono interno.
Fuera de alcance: endpoint publico Office y control manual de procesos externos.
Pruebas que lo cubren: `OcrDependencyInjectionTests`, pruebas focales de DI y configuracion.

### `OfficeJobRepository`

Nombre: `OfficeJobRepository`
Repo: `MiApp.Repository`
Ubicacion dentro del repo: `Repositorio/DocumentProcessing/Office/Configuration/OfficeConfigurationRepository.cs`
Namespace: `MiApp.Repository.Repositorio.DocumentProcessing.Office.Configuration`
Clase/interfaz: `IOfficeJobRepository`, `OfficeJobRepository`
Funcion o metodo principal: `ScheduleRetryAsync`, `CancelAsync`, `QueryOperationalAsync`
Responsabilidad: persistir transiciones operativas Office.
Parametros: id de job, motivo, filtros operativos, alias DB y usuario.
Retorno: resultados booleanos o lista de `OfficeJobRecord`.
Tablas: `ra_office_job`.
Columnas relevantes: `id`, `status`, `attempt_count`, `error_code`, `error_message`, `started_at`, `finished_at`, `updated_at`.
Filtros: status, provider, error_code, operation_id, stable_source_id y rango de fechas.
Mecanismo de acceso: `DapperCrudEngine` + `QueryOptions`, sin Entity Framework.
Errores/excepciones: retorna `false` cuando la transicion no es permitida o el estado cambio.
Validaciones: retry solo en estados permitidos; cancel solo en `queued`/`retry_pending`.
Pruebas que lo cubren: `OfficeWorkerServicesTests`.

## Persistencia

No se agregan tablas nuevas. Se extiende uso de:

- `ra_office_job`
- `ra_office_artifact`
- `ra_office_text_chunk`
- `ra_docproc_job`
- `ra_docproc_artifact`
- `ra_docproc_event`

## Configuracion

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
