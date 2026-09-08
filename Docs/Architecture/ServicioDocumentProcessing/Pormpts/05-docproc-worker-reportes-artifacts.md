# Prompt 05 - Worker comun, artefactos seguros y reportes Document Processing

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

## LIMITE DE ALCANCE SOBRE ESTRUCTURA EXISTENTE

Este prompt implementa worker comun, retry/cancel, artefactos seguros y reportes operativos de Document Processing. No debe duplicar workers especializados OCR/Office ni exponer rutas fisicas.

Reglas obligatorias:

- No exponer rutas fisicas.
- No borrar artefactos antes de reflejarlos en `ra_docproc_artifact`.
- No reprocesar jobs `ready` sin retry explicito, motivo auditable y permiso operativo.
- No bloquear HTTP con procesamiento largo.
- No duplicar procesamiento si OCR/Office ya tiene worker especializado.
- No crear upload chunk nuevo.
- No crear nuevos servicios, DTOs, helpers, repositories ni clases extensas sueltas en la raiz de un directorio que ya tiene subcarpetas especializadas.
- Si se modifica un archivo existente en raiz, debe ser por fachada, compatibilidad o wiring minimo; no agregar ahi responsabilidades extensas.

Organizacion esperada para componentes nuevos, ajustable al patron real del repo:

- `DocumentProcessing/Workers/`
- `DocumentProcessing/Reports/`
- `DocumentProcessing/Artifacts/`
- `DocumentProcessing/Retry/`
- `DocumentProcessing/Status/`

Regla equivalente para documentacion:

- Cada prompt debe crear su propia carpeta tecnica.
- Dentro de esa carpeta, usar subcarpetas especializadas cuando aplique: `Sql/`, `Diagramas/`, `Evidencias/`, `Contratos/`, `Pruebas/`.
- La documentacion raiz del servicio `Docs/Architecture/ServicioDocumentProcessing/README.md` solo debe actuar como indice/arquitectura viva, no como contenedor unico de evidencia del prompt.
## ENTREGABLE FINAL

Reportar archivos modificados, SQL/migraciones, carpeta tecnica creada, documentacion actualizada, pruebas con comandos exactos, E2E o razon si no aplica, riesgos residuales y evidencia de `opsxj prompt-review` sin blockers.

## ROL ESPERADO
Arquitecto backend senior para jobs asincronos, reportes operativos y seguridad de artefactos.

## CONTEXTO
Document Processing debe coordinar estados comunes y exponer artefactos sin rutas fisicas.

## OBJETIVO
Implementar worker comun o integracion con workers especializados, reportes operativos ra_docproc_* y endpoint/servicio de artefactos seguros.

## RESTRICCIONES CRITICAS
- No exponer rutas fisicas.
- No borrar artefactos antes de reflejarlos.
- No reprocesar ready sin retry explicito.
- No bloquear HTTP largo.

## ESTRUCTURA AFECTADA
- DocumentProcessing/Workers/
- DocumentProcessing/Reports/
- DocumentProcessing/Artifacts/
- API artifacts/status.

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS
- IDocumentProcessingWorker
- IDocumentProcessingReportService
- IDocumentProcessingArtifactService
- IDocumentProcessingRetryService

## CONTRATOS OPERATIVOS ESPERADOS

Servicios minimos:

- `IDocumentProcessingWorker`
- `IDocumentProcessingReportService`
- `IDocumentProcessingArtifactService`
- `IDocumentProcessingRetryService`
- `IDocumentProcessingCancelService` si el repo no combina cancel en retry/status service

### `IDocumentProcessingWorker`

Metodo esperado:

```csharp
Task<DocumentProcessingWorkerResult> ExecuteNextAsync(DocumentProcessingWorkerRequest request, CancellationToken cancellationToken);
```

`DocumentProcessingWorkerRequest` minimo:

- `int MaxJobs`
- `string? WorkerId`
- `bool IncludeRetryPending`
- `DateTime? Now`

`DocumentProcessingWorkerResult` minimo:

- `int PickedCount`
- `int CompletedCount`
- `int FailedCount`
- `int RetryPendingCount`
- `int CancelledCount`
- `IReadOnlyList<DocumentProcessingJobStatusItem> Items`

### `IDocumentProcessingArtifactService`

Metodos esperados:

```csharp
Task<DocumentProcessingArtifactsResponseDto> GetArtifactsAsync(string operationId, CancellationToken cancellationToken);
Task<DocumentProcessingArtifactAccessResult> GetArtifactAccessAsync(long artifactId, CancellationToken cancellationToken);
```

Regla: retornar referencia logica/segura, nunca path fisico.

### `IDocumentProcessingReportService`

Metodo esperado:

```csharp
Task<DocumentProcessingOperationalReport> GetReportAsync(DocumentProcessingReportRequest request, CancellationToken cancellationToken);
```

DTOs/modelos minimos:

- `DocumentProcessingReportRequest`
- `DocumentProcessingOperationalReport`
- `DocumentProcessingStatusSummary`
- `DocumentProcessingErrorSummary`
- `DocumentProcessingJobStatusItem`
- `DocumentProcessingProcessorSummary`
- `DocumentProcessingSourceSummary`

### `IDocumentProcessingRetryService`

Metodos esperados:

```csharp
Task<DocumentProcessingRetryResult> RetryAsync(DocumentProcessingRetryRequest request, CancellationToken cancellationToken);
Task<DocumentProcessingCancelResult> CancelAsync(DocumentProcessingCancelRequest request, CancellationToken cancellationToken);
```

## MODOS DE WORKER Y BOUNDARIES

El worker comun debe definir explicitamente como convive con OCR/Office:

- Modo coordinador: toma `ra_docproc_job`, invoca orchestrator/adapters y deja que OCR/Office ejecuten su flujo.
- Modo sincronizador: observa jobs especializados y sincroniza estado comun.
- Modo mixto: permitido solo si esta documentado y no genera doble procesamiento.

Regla: no deben existir dos workers procesando el mismo documento sin toma atomica y estado claro.

## ESTADOS, TRANSICIONES Y CONCURRENCIA

Estados comunes relevantes:

- `queued`
- `processing`
- `ready`
- `failed`
- `retry_pending`
- `cancelled`
- `pending_dependency`
- `unsupported`
- `warning`

Transiciones permitidas:

- `queued -> processing -> ready`
- `queued -> processing -> failed`
- `queued -> processing -> pending_dependency`
- `queued -> cancelled`
- `failed -> retry_pending -> queued`
- `retry_pending -> processing`
- `processing -> failed`
- `processing -> ready`

No permitidas:

- `ready -> processing` directo.
- `cancelled -> processing`.
- `unsupported -> retry_pending` automatico.

Toma atomica compatible con MySQL 5.1:

```sql
UPDATE ra_docproc_job
SET status = 'processing',
    started_at = NOW(),
    updated_at = NOW()
WHERE id = @id
  AND status IN ('queued', 'retry_pending');
```

Regla: si `affected_rows = 0`, el worker no procesa ese job.

## ARTEFACTOS SEGUROS

`IDocumentProcessingArtifactService` debe validar:

- usuario autenticado;
- ownership/permisos sobre job/documento;
- artefacto pertenece al job;
- artefacto no expiro si aplica;
- no exponer ruta fisica.

Respuesta segura minima:

- `artifactId`
- `artifactType`
- `logicalRef`
- `mimeType`
- `sizeBytes`
- `artifactHash`
- `createdAt`

Eventos:

- `artifact_read_requested`
- `artifact_read_granted`
- `artifact_access_denied`

Errores minimos:

- `DOCPROC_ARTIFACT_NOT_FOUND`
- `DOCPROC_ARTIFACT_ACCESS_DENIED`
- `DOCPROC_ARTIFACT_EXPIRED`
- `DOCPROC_ARTIFACT_PATH_UNAVAILABLE`

## RETRY Y CANCEL

Retry:

- validar permiso operativo;
- validar estado reintentable;
- registrar motivo;
- registrar evento `job_retry_requested`;
- mover a `retry_pending` o `queued` segun politica documentada;
- preservar ultimo error.

Cancel:

- permitir cancelar `queued` y `retry_pending`.
- para `processing`, solo si existe soporte real; si no, rechazar o marcar cancelacion solicitada segun politica documentada.

Errores minimos:

- `DOCPROC_JOB_NOT_FOUND`
- `DOCPROC_JOB_ALREADY_PROCESSING`
- `DOCPROC_RETRY_NOT_ALLOWED`
- `DOCPROC_CANCEL_NOT_ALLOWED`
- `DOCPROC_WORKER_PROCESS_FAILED`
- `DOCPROC_REPORT_QUERY_FAILED`

## REPORTES OPERATIVOS MINIMOS

El reporte debe permitir agrupar/filtrar por:

- estado;
- `sourceType`;
- `processorType`;
- `errorCode`;
- rango de fechas;
- usuario;
- `operationId`;
- `stableSourceId`.

Resumen minimo:

- `totalJobs`
- `queued`
- `processing`
- `ready`
- `failed`
- `retryPending`
- `cancelled`
- `unsupported`
- `pendingDependency`
- `warning`
- `errorsByCode`
- `jobsByProcessor`
- `jobsBySourceType`
- `avgDurationMs`
## REPOSITORIOS
- D:\imagenesda\GestorDocumental\DocuArchiCore

## FLUJO OFICIAL
Jobs queued son procesados, estados comunes se actualizan, artefactos especializados se reflejan, reportes agrupan por estado/source/processor/error.

## OBSERVABILIDAD OBLIGATORIA
job queued/started/completed/failed/retry/cancel, artifact_read_requested, artifact_access_denied.

## PRUEBAS OBLIGATORIAS

Pruebas unitarias/focales minimas:

- worker toma `queued` con update atomico.
- worker no procesa si `affected_rows = 0`.
- transicion `queued -> processing -> ready`.
- transicion `queued -> processing -> failed`.
- transicion `queued -> processing -> pending_dependency`.
- retry de estado permitido registra motivo y evento.
- retry de `ready` sin permiso explicito se rechaza.
- cancel de `queued` y `retry_pending`.
- cancel de `processing` sigue politica documentada.
- artifact service valida ownership.
- artifact service no devuelve path fisico.
- artifact access denied registra evento.
- reportes agrupan por estado/source/processor/error.
- reportes filtran por rango de fechas.
- DI registra worker/report/artifact/retry services.
- build completo del proyecto afectado.

## E2E

E2E real obligatorio:

1. Crear `ra_docproc_job` real en estado `queued`.
2. Ejecutar worker real o metodo equivalente de aplicacion.
3. Validar cambio de estado comun.
4. Registrar o reflejar artefacto comun en `ra_docproc_artifact`.
5. Consultar status por API/servicio.
6. Consultar artifact por servicio seguro y validar que no retorna path fisico.
7. Consultar reporte operativo y validar que el job aparece en conteos correctos.
8. Ejecutar retry contra estado controlado.
9. Ejecutar cancel contra estado controlado.
10. Validar eventos `job_started`, `job_completed`/`job_failed`, `artifact_read_requested`, `job_retry_requested` o `job_cancel_requested` segun caso.

No cerrar la tarea si el E2E solo prueba mocks o si los artefactos exponen rutas fisicas.
## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Cada prompt debe crear su propia carpeta de documentacion tecnica bajo:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Para Document Processing, mapear el placeholder corporativo a la carpeta concreta del servicio de arquitectura: `Docs/Architecture/ServicioDocumentProcessing/SCRUM-000-worker-reportes-artifacts/`. Esta ruta documental no autoriza crear una carpeta `Core/` dentro del codigo del servicio ni mover archivos por deuda tecnica. Mantener referencia cruzada en:

`Docs/Architecture/ServicioDocumentProcessing/README.md`

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO
Documentar worker, reportes, seguridad de artefactos, estados y consultas SQL.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO
Actualizar docs que muestren rutas fisicas en respuesta publica.

## CRITERIOS DE ACEPTACION
Worker/reportes/artifacts seguros funcionan, pruebas pasan.
