# Prompt 04 - Worker asincrono OCR y reportes operativos


## ESTANDAR ENTERPRISE OPSXJ OBLIGATORIO

Este prompt debe cumplir el estandar enterprise validado por `opsxj prompt-review`.

### Rutas canonicas esperadas

Cuando cree o modifique componentes, debe usar rutas canonicas del repo y no rutas improvisadas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`

Para OCR interno, reemplazar `<Dominio>/<Componente>` por la ruta real acordada del modulo `DocumentProcessing/Ocr` o por la ruta existente equivalente del repo. Si una ruta canonica no existe, crearla siguiendo el patron del repo y documentar la decision.

### Controller/API si aplica

Si el prompt crea o modifica API/controller, debe exigir obligatoriamente:

- Ruta fisica canonica en `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.
- `[ApiController]`.
- `[Authorize]`.
- Respuestas `AppResponses<T>`.
- Swagger/OpenAPI documentando request, response success/error, codigos HTTP y OperationFilter si hay archivos.
- Controller sin SQL.`r`n- No acceso directo a repositories desde controller.`r`n- Delegar a service/use case.
- Controller sin acceso directo a repositories.
- Controller delegando a service/use case.
- Patron de errores con `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y sanitizacion.
- Errores/metadata con `requestId`, `usuarioId`, `errorCode`, `metaStatus`, `Code` y `UserMessage`.

Si este prompt no crea API publica, debe documentar explicitamente `No aplica API publica` y explicar que el consumo entra por `IDocumentProcessingService` o por la API Document Processing definida en `Docs/Architecture/ServicioDocumentProcessing/README.md`.

### Repository y datos

Todo repository nuevo o modificado debe:

- Usar `DapperCrudEngine`.
- Usar `QueryOptions`.
- Prohibir Entity Framework.
- Prohibir SQL concatenado.
- No ser invocado directamente desde controller.
- Tener pruebas focales de repository cuando aplique.

### DI

La inyeccion de dependencias debe:

- Usar extension method modular en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`.
- Limitar `Program.cs` a una llamada de alto nivel, por ejemplo `builder.Services.Add<Modulo>(builder.Configuration)`.
- Prohibir multiples `AddScoped` directos en `Program.cs`.

### Documentacion tecnica obligatoria exacta

Crear carpeta tecnica propia del prompt en:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Dentro de esa carpeta, este prompt debe crear o actualizar como minimo:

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

Los diagramas deben usar Mermaid cuando aplique. Si algun archivo no aplica por tratarse de servicio interno sin UI o sin API publica directa, el archivo debe existir y explicar `No aplica` con justificacion tecnica.

Documentar funciones, parametros, retorno y errores.

Si es FIX, actualizacion, refactor o deuda tecnica, debe ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra.

### Pruebas obligatorias enterprise

Ejecutar y reportar comandos exactos de:

- build.
- unit tests.
- pruebas focales segun impacto.
- contract tests si hay API/DTO.
- DI tests si hay registros nuevos.
- repository tests si hay repositorios.
- E2E real en `Tools/e2e-agent/` cuando el flujo sea end-to-end o toque procesamiento documental.

### Observabilidad y sanitizacion

Toda observabilidad nueva debe incluir cuando aplique:

- `requestId`.
- `usuarioId`.
- `operationId`.
- `stableSourceId`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.
- `Code`.
- `UserMessage`.

No registrar en logs:

- tokens.
- passwords.
- connection strings.
- contenido documental.
- SQL sensible.

## ENTREGABLE FINAL

El cierre del agente debe reportar:

- Archivos de codigo modificados.
- Archivos SQL/migraciones creados.
- Carpeta tecnica creada para este prompt.
- Archivos de documentacion actualizados.
- Pruebas ejecutadas con comandos exactos y resultado.
- E2E ejecutado o razon tecnica si no aplica.
- Riesgos residuales.
- Evidencia de que `opsxj prompt-review` del prompt no tiene blockers.


## LIMITE DE ALCANCE SOBRE ESTRUCTURA EXISTENTE

Este prompt no corrige deuda tecnica estructural y no debe convertirse en un refactor de carpetas.

Reglas obligatorias de alcance:

- No mover servicios existentes como objetivo principal.
- No reorganizar archivos raiz de `DocumentExtraction/`.
- No tocar Office ni rutas `Office/`.
- No implementar motor OCR base; el worker debe invocar `IOcrProcessingService`.
- No implementar artefactos PDF/A ni politicas de retencion; eso pertenece al prompt de artefactos.
- No crear API publica ni endpoints de administracion si no estan definidos por Document Processing.
- No migrar componentes OCR reutilizables; eso pertenece al prompt de migracion/centralizacion OCR.
- No migrar consumidores funcionales de Contexto Historico; eso pertenece a los prompts de integracion Contexto Historico.
- No crear una cola paralela incompatible con `ra_docproc_job`.

Ubicacion permitida para codigo nuevo de este prompt:

- Subcarpetas OCR especializadas existentes o equivalentes: `Ocr/Workers/`, `Ocr/Queue/`, `Ocr/Reports/`.
- Si existe ruta reusable `DocumentProcessing/Ocr/`, usar subcarpetas equivalentes: `DocumentProcessing/Ocr/Workers/`, `DocumentProcessing/Ocr/Queue/`, `DocumentProcessing/Ocr/Reports/`.

Si se modifica un archivo existente en raiz, debe ser solo por compatibilidad minima, fachada o wiring necesario para worker/reportes OCR. No agregar ahi nuevas responsabilidades extensas.

Regla equivalente para documentacion:

- Cada prompt debe crear su propia carpeta tecnica.
- Dentro de esa carpeta, usar subcarpetas especializadas cuando aplique: `Sql/`, `Diagramas/`, `Evidencias/`, `Contratos/`, `Pruebas/`.
- La documentacion raiz del servicio, por ejemplo `Docs/Architecture/SevicioOCR/README.md`, solo debe actuar como indice/arquitectura viva, no como contenedor unico de evidencia del prompt.

## ROL ESPERADO

Actua como arquitecto senior backend especializado en procesos asincronos, trabajos de alto volumen, observabilidad y operacion documental. Debes implementar el procesamiento OCR asincrono alineado con Document Processing.

## CONTEXTO

Depende de los Prompts 01, 02 y 03. Ya deben existir jobs OCR, procesamiento OCR y artefactos.

Document Processing define el job comun `ra_docproc_job`. OCR conserva detalle en `ra_ocr_job`.

## OBJETIVO

Implementar o preparar el worker OCR asincrono para documentos grandes/costosos y reportes operativos OCR, sin crear una cola paralela incompatible con `ra_docproc_*`.

## RESTRICCIONES CRITICAS

- No bloquear requests HTTP largos.
- No crear worker que ignore `ra_docproc_job`.
- No reprocesar jobs `ready` sin solicitud explicita.
- No perder errores tecnicos.
- No eliminar artefactos antes de que Document Processing los refleje.
- No hardcodear prioridad ni concurrencia.

## ESTRUCTURA AFECTADA

- Servicios OCR internos.
- Repositorios `ra_ocr_job`.
- Integracion con `ra_docproc_job` si ya existe.
- Hosted services o infraestructura de jobs existente.
- Reportes admin/operativos existentes si aplican.

## MODELOS Y DTOS ESPERADOS

Este prompt debe acotar los tipos usados para cola, worker, retry, cancelacion y reportes operativos. No debe crear DTOs de motor OCR, PDF/A, Office, API publica ni fragmentacion.

### Modelos internos esperados

Ruta sugerida, ajustable al patron real del repo:

`MiApp.Services/Service/.../DocumentProcessing/Ocr/Workers/`

Tipos minimos:

- `OcrQueuedJob`
- `CreateOcrQueueJobRequest`
- `OcrWorkerExecutionRequest`
- `OcrWorkerExecutionResult`
- `OcrRetryRequest`
- `OcrCancelRequest`
- `OcrOperationalReportRequest`
- `OcrOperationalReport`
- `OcrJobStatusItem`
- `OcrStatusSummary`
- `OcrErrorSummary`

#### `OcrQueuedJob`

Campos esperados:

- `long OcrJobId`
- `string OperationId`
- `string StableSourceId`
- `string Status`
- `string Provider`
- `string? ProfileKey`
- `int AttemptCount`
- `DateTime CreatedAt`
- `DateTime? LastAttemptAt`
- `string? SelectedConfigJson`

#### `CreateOcrQueueJobRequest`

Campos esperados:

- `string OperationId`
- `string StableSourceId`
- `string InputFilePath`
- `string? InputFileHash`
- `ulong? InputFileSizeBytes`
- `string Provider`
- `long? ProfileConfigId`
- `string? SelectedConfigJson`
- `string Priority`
- `Dictionary<string, string>? Metadata`

#### `OcrWorkerExecutionRequest`

Campos esperados:

- `long OcrJobId`
- `string OperationId`
- `string StableSourceId`
- `CancellationToken CancellationToken`

#### `OcrWorkerExecutionResult`

Campos esperados:

- `long OcrJobId`
- `string FinalStatus`
- `decimal? MeanConfidence`
- `int? TextLength`
- `int? PageCount`
- `string? ErrorCode`
- `string? ErrorMessage`
- `TimeSpan Duration`
- `IReadOnlyList<long> ArtifactIds`

#### `OcrRetryRequest`

Campos esperados:

- `long OcrJobId`
- `string Reason`
- `bool ForceRetryReady`
- `string RequestedBy`

Regla: `ForceRetryReady=true` debe requerir permiso operativo explicito y evento auditable.

#### `OcrCancelRequest`

Campos esperados:

- `long OcrJobId`
- `string Reason`
- `string RequestedBy`

#### `OcrOperationalReportRequest`

Filtros esperados:

- `DateTime? DateFrom`
- `DateTime? DateTo`
- `string? Status`
- `string? Provider`
- `string? ProfileKey`
- `string? ErrorCode`
- `string? OperationId`
- `string? StableSourceId`

#### `OcrOperationalReport`

Campos esperados:

- `int Total`
- `OcrStatusSummary StatusSummary`
- `IReadOnlyList<OcrErrorSummary> ErrorsByCode`
- `IReadOnlyList<OcrProviderSummary> ByProvider`
- `IReadOnlyList<OcrProfileSummary> ByProfile`
- `double? AverageDurationMs`
- `int LargeDocuments`
- `DateTime GeneratedAt`

Si `OcrProviderSummary` u `OcrProfileSummary` no existen, crearlos como modelos internos simples o documentar equivalente.

#### `OcrStatusSummary`

Campos esperados:

- `int Queued`
- `int Processing`
- `int Ready`
- `int Failed`
- `int LowQuality`
- `int RetryPending`
- `int Cancelled`

#### `OcrErrorSummary`

Campos esperados:

- `string ErrorCode`
- `int Count`
- `string? LastErrorMessage`

### Tipos que NO deben crearse en este prompt

No crear todavia:

- DTOs de OCR real o extraccion textual.
- DTOs de PDF/A o retencion.
- DTOs de Office.
- DTOs de API publica Document Processing.
- DTOs de Contexto Historico o fragmentacion.

## MATRIZ DE ESTADOS Y TRANSICIONES VALIDAS

Estados minimos:

- `queued`
- `processing`
- `ready`
- `failed`
- `low_quality`
- `retry_pending`
- `cancelled`

Transiciones validas:

- `queued -> processing`
- `retry_pending -> processing`
- `processing -> ready`
- `processing -> low_quality`
- `processing -> failed`
- `failed -> retry_pending` solo con solicitud explicita de retry.
- `low_quality -> retry_pending` solo con solicitud explicita de retry.
- `ready -> retry_pending` solo con solicitud explicita, permiso operativo y evento auditable.
- `queued -> cancelled`
- `retry_pending -> cancelled`

Transiciones prohibidas:

- `ready -> processing` automatico.
- `cancelled -> processing` automatico.
- `failed -> processing` sin pasar por `retry_pending`.
- reprocesar cualquier job finalizado sin solicitud explicita.

## CONCURRENCIA E IDEMPOTENCIA

El worker debe tomar jobs de forma atomica para evitar doble procesamiento.

Estrategia minima compatible con MySQL 5.1:

```sql
UPDATE ra_ocr_job
SET status = 'processing',
    started_at = NOW(),
    attempt_count = attempt_count + 1,
    updated_at = NOW()
WHERE id = @id
  AND status IN ('queued', 'retry_pending');
```

Regla: si filas afectadas es `0`, el job no fue tomado y el worker debe omitirlo sin error fatal.

No hardcodear concurrencia. Usar configuracion para:

- `Enabled`
- `PollingIntervalSeconds`
- `MaxBatchSize`
- `MaxConcurrentJobs`
- `RetryDelaySeconds`
- `MaxAttempts`
## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Componentes sugeridos:

- `IOcrJobQueueService`
- `IOcrJobWorker`
- `IOcrOperationalReportService`
- `OcrWorkerHostedService` si el repo usa hosted services.

## REPOSITORIOS

Repo principal:

- `D:\imagenesda\GestorDocumental\DocuArchiCore`

## FLUJO OFICIAL

1. Document Processing crea `ra_docproc_job`.
2. OCR crea o recibe `ra_ocr_job` en `queued`.
3. Worker toma jobs `queued` o `retry_pending` respetando concurrencia.
4. Cambia estado a `processing`.
5. Ejecuta OCR.
6. Persiste resultado en `ra_ocr_job` y artefactos.
7. Notifica o deja disponible resultado para que Document Processing actualice `ra_docproc_job`.
8. Reportes operativos consultan estados por rango, perfil, provider y error.

## OBSERVABILIDAD OBLIGATORIA

Eventos/logs:

- `ocr_job_queued`
- `ocr_job_started`
- `ocr_job_completed`
- `ocr_job_failed`
- `ocr_job_retry_scheduled`
- `ocr_job_cancelled`

Metricas/reportes minimos:

- total OCR.
- listos.
- fallidos.
- low quality.
- pending/retry.
- PDF/A exitosos/fallidos.
- tiempo promedio.
- errores por `error_code`.
- documentos grandes.

## PRUEBAS OBLIGATORIAS

- Unit tests de seleccion de jobs.
- Unit tests de transiciones de estado.
- Tests de retry.
- Tests de cancelacion.
- Tests de reporte operativo por estado y rango.
- Tests de idempotencia: no reprocesar `ready` sin retry explicito.

## E2E

E2E real:

- Crear job OCR `queued`.
- Ejecutar worker o metodo equivalente.
- Verificar estado final.
- Verificar artefactos.
- Verificar reporte operativo.

Debe incluir al menos un caso de fallo controlado y uno exitoso.


## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Este prompt debe crear y mantener su propia carpeta de documentacion tecnica. La implementacion no puede cerrarse si esta carpeta no existe y no contiene evidencia coherente con el codigo ejecutado.

Ruta obligatoria enterprise esperada por el validador:

Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/04-worker-asincrono-reportes-operativos/

Para esta implementacion OCR, si el SCRUM real ya define dominio/componente, reemplazar placeholders por la ruta real del SCRUM. Si no existe ruta SCRUM aun, crear la carpeta bajo el arbol tecnico real acordado y dejar referencia cruzada en:

Docs/Architecture/SevicioOCR/README.md

Archivos minimos obligatorios dentro de la carpeta propia del prompt:

- 1-Resumen.md
- 2-Cambios-Tecnicos.md
- 3-Funciones.md
- 4-Contratos.md
- 5-Pruebas.md
- 6-Observabilidad.md
- 2-Modelo-De-Requerimientos.md
- 5-Contratos-Api.md
- 6-Documento-Tecnico-Frontend.md
- Diagramas/01-Casos-De-Uso.md
- Diagramas/02-Secuencia.md
- Diagramas/03-Estados.md
- Diagramas/04-Clases.md

Los diagramas deben usar Mermaid cuando aplique. Si algun archivo no aplica por ser servicio interno sin UI o sin API publica directa, el archivo igualmente debe existir y explicar explicitamente No aplica, con justificacion tecnica.

La documentacion debe incluir funciones, parametros, retorno y errores para cada clase/interface publica creada o modificada.

Si este prompt actualiza codigo existente, debe ubicar documentacion existente, actualizarla y solicitar ruta al usuario si no se encuentra.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar:

- `Docs/Architecture/SevicioOCR/README.md`
- `Docs/Architecture/ServicioDocumentProcessing/README.md` si cambia contrato comun.

Documentar:

- Worker elegido.
- Estados asincronos.
- Politica de retry.
- Reportes operativos.
- Relacion con `ra_docproc_job`.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO

Actualizar documentos donde se afirme que OCR es sincronico exclusivamente.

## CRITERIOS DE ACEPTACION

- Worker procesa jobs OCR asincronos.
- Estados son trazables.
- Reportes operativos funcionan.
- No se duplica la orquestacion de Document Processing.
- Tests y E2E pasan.




