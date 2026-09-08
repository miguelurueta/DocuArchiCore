# Prompt 04 - Orquestador y routing OCR/Office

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

Este prompt implementa el orquestador y routing interno de Document Processing hacia OCR, Office, PDF_TEXT o UNSUPPORTED. No debe crear APIs paralelas de OCR/Office ni mezclar detalle especializado dentro de `ra_docproc_*`.

Reglas obligatorias:

- El cliente no decide OCR/Office.
- No invocar OCR para Office con texto valido.
- No invocar Office para PDF/imagen.
- No duplicar logs/artefactos especializados.
- Mantener `ra_docproc_*` como capa comun.
- No crear upload chunk nuevo.
- No exponer rutas fisicas.
- No crear nuevos servicios, DTOs, helpers, repositories ni clases extensas sueltas en la raiz de un directorio que ya tiene subcarpetas especializadas.
- Si se modifica un archivo existente en raiz, debe ser por fachada, compatibilidad o wiring minimo; no agregar ahi responsabilidades extensas.

Organizacion esperada para componentes nuevos, ajustable al patron real del repo:

- `DocumentProcessing/Orchestration/`
- `DocumentProcessing/Routing/`
- `DocumentProcessing/Processors/`
- `DocumentProcessing/Processors/Ocr/`
- `DocumentProcessing/Processors/Office/`
- `DocumentProcessing/Artifacts/Reflection/`
- `DocumentProcessing/Status/`

Regla equivalente para documentacion:

- Cada prompt debe crear su propia carpeta tecnica.
- Dentro de esa carpeta, usar subcarpetas especializadas cuando aplique: `Sql/`, `Diagramas/`, `Evidencias/`, `Contratos/`, `Pruebas/`.
- La documentacion raiz del servicio `Docs/Architecture/ServicioDocumentProcessing/README.md` solo debe actuar como indice/arquitectura viva, no como contenedor unico de evidencia del prompt.
## ENTREGABLE FINAL

Reportar archivos modificados, SQL/migraciones, carpeta tecnica creada, documentacion actualizada, pruebas con comandos exactos, E2E o razon si no aplica, riesgos residuales y evidencia de `opsxj prompt-review` sin blockers.

## ROL ESPERADO
Arquitecto senior de orquestacion documental y boundaries entre servicios internos.

## CONTEXTO
Depende de Prompts 01-03 y servicios internos OCR/Office.

## OBJETIVO
Implementar DocumentProcessingOrchestrator para seleccionar OCR, Office, PDF_TEXT o UNSUPPORTED segun extension/MIME/tamano/perfil.

## RESTRICCIONES CRITICAS
- Cliente no decide OCR/Office.
- No invocar OCR para Office con texto valido.
- No invocar Office para PDF/imagen.
- No duplicar logs/artefactos especializados.
- Mantener ra_docproc_* como capa comun.

## ESTRUCTURA AFECTADA
- DocumentProcessing/Orchestration/
- Integracion IOcrProcessingService.
- Integracion IOfficeExtractionService.
- Repositorios ra_docproc_*.

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS
- IDocumentProcessingOrchestrator
- IDocumentProcessorRouter
- IDocumentProcessorAdapter
- OcrDocumentProcessorAdapter
- OfficeDocumentProcessorAdapter

## CONTRATOS DE ORQUESTACION ESPERADOS

Contratos minimos:

- `IDocumentProcessingOrchestrator`
- `IDocumentProcessorRouter`
- `IDocumentProcessorAdapter`
- `OcrDocumentProcessorAdapter`
- `OfficeDocumentProcessorAdapter`
- `IDocumentProcessingArtifactReflectionService`
- `IDocumentProcessingStatusMapper`

### `IDocumentProcessingOrchestrator`

Metodo esperado:

```csharp
Task<DocumentProcessingOrchestrationResult> ProcessAsync(DocumentProcessingOrchestrationRequest request, CancellationToken cancellationToken);
```

Entrada minima `DocumentProcessingOrchestrationRequest`:

- `long DocprocJobId`
- `string OperationId`
- `string StableSourceId`
- `string SafePhysicalPath`
- `string FileExtension`
- `string? MimeType`
- `ulong? SizeBytes`
- `int UsuarioId`
- `string RequestId`
- `Dictionary<string, string>? Metadata`

Salida minima `DocumentProcessingOrchestrationResult`:

- `bool Success`
- `long DocprocJobId`
- `string ProcessorType`
- `long? ProcessorJobId`
- `string CommonStatus`
- `string? SpecializedStatus`
- `IReadOnlyList<DocumentProcessorArtifactDescriptor> Artifacts`
- `string? ErrorCode`
- `string? UserMessage`

### `IDocumentProcessorAdapter`

Metodo esperado:

```csharp
Task<DocumentProcessorResult> ProcessAsync(DocumentProcessorRequest request, CancellationToken cancellationToken);
```

`DocumentProcessorRequest` minimo:

- `long DocprocJobId`
- `string OperationId`
- `string StableSourceId`
- `string SafePhysicalPath`
- `string FileExtension`
- `string? MimeType`
- `ulong? SizeBytes`
- `string ProcessorType`
- `int UsuarioId`
- `string RequestId`
- `Dictionary<string, string>? Metadata`

`DocumentProcessorResult` minimo:

- `bool Success`
- `string ProcessorType`
- `long? ProcessorJobId`
- `string SpecializedStatus`
- `string CommonStatus`
- `IReadOnlyList<DocumentProcessorArtifactDescriptor> Artifacts`
- `string? ErrorCode`
- `string? UserMessage`

## MATRIZ DE ROUTING

Routing minimo esperado:

- `.pdf` con texto extraible -> `PDF_TEXT` si existe implementacion; si no existe, documentar fallback a `OCR` o `UNSUPPORTED`.
- `.pdf` escaneado/sin texto -> `OCR`.
- `.png`, `.jpg`, `.jpeg`, `.tif`, `.tiff` -> `OCR`.
- `.docx`, `.docm`, `.dotx`, `.dotm` -> `OFFICE` sin ejecutar macros.
- `.xlsx`, `.xlsm` -> `OFFICE` sin ejecutar macros.
- `.txt`, `.csv`, `.tsv` -> `OFFICE` lectura directa o `PDF_TEXT/TEXT` si el repo define processor de texto; documentar decision.
- `.doc`, `.rtf`, `.xls`, `.ppt` -> `OFFICE` legacy si perfil/LibreOffice lo permite.
- extension desconocida -> `UNSUPPORTED`.

Reglas:

- `requestedProcessorType` del cliente no puede forzar OCR/Office si contradice el router.
- el router puede aceptar una preferencia solo si es compatible con extension/MIME y permisos.
- si no existe implementacion `PDF_TEXT`, no crearla de forma improvisada en este prompt; documentar decision y ruta posterior.

## MAPEO DE ESTADOS ESPECIALIZADOS A COMUNES

OCR -> Document Processing:

- `ready` -> `ready`
- `processing` -> `processing`
- `queued` -> `queued`
- `pending_ocr` -> `pending_dependency`
- `failed` -> `failed`
- `unsupported` -> `unsupported`

Office -> Document Processing:

- `ready` -> `ready`
- `processing` -> `processing`
- `queued` -> `queued`
- `retry_pending` -> `retry_pending`
- `low_quality` -> `warning` o `failed` segun politica documentada
- `converter_unavailable` -> `pending_dependency` o `failed` segun politica documentada
- `conversion_failed` -> `failed`
- `unsupported` -> `unsupported`
- `cancelled` -> `cancelled`

Regla: no marcar `ra_docproc_job.ready` si el procesador especializado termino con error, dependencia pendiente, baja calidad no aceptada o unsupported.

## ARTIFACT REFLECTION

Reflejar artefactos especializados en `ra_docproc_artifact` sin copiar contenido documental completo ni exponer rutas fisicas.

OCR:

- `ocr_pdf` -> `ocr_pdf`
- `plain_text` -> `text`
- `quality_report` -> `quality_report`
- `failure_log` -> `diagnostic_log`

Office:

- `plain_text` -> `text`
- `converted_pdf` -> `office_pdf`
- `converted_pdfa` -> `office_pdfa`
- `conversion_manifest` -> `diagnostic_manifest`
- `failure_log` -> `diagnostic_log`
- `quality_report` -> `quality_report`

Descriptor minimo:

- `docprocJobId`
- `processorType`
- `specializedArtifactId`
- `artifactType`
- `logicalPath` o referencia segura
- `artifactHash`
- `sizeBytes`
- `mimeType`
- `createdAt`

## EVENTOS Y ERRORES

Eventos minimos:

- `processor_selected`
- `processor_job_created`
- `processor_completed`
- `processor_failed`
- `artifact_reflected`

Errores minimos:

- `DOCPROC_PROCESSOR_UNSUPPORTED`
- `DOCPROC_ROUTING_FAILED`
- `DOCPROC_PROCESSOR_ADAPTER_NOT_FOUND`
- `DOCPROC_PROCESSOR_JOB_CREATE_FAILED`
- `DOCPROC_ARTIFACT_REFLECTION_FAILED`
- `DOCPROC_PROCESSOR_FAILED`
## REPOSITORIOS
- D:\imagenesda\GestorDocumental\DocuArchiCore

## FLUJO OFICIAL
Source resolver -> router -> processor adapter -> job especializado -> artifact reflection -> update docproc status.

## OBSERVABILIDAD OBLIGATORIA
processor_selected, processor_job_created, processor_completed/failed, artifact_reflected con requestId/usuarioId/operationId/stableSourceId.

## PRUEBAS OBLIGATORIAS

Pruebas unitarias/focales minimas:

- router selecciona `OCR` para imagen.
- router selecciona `OCR` para PDF escaneado/sin texto cuando aplique.
- router selecciona `PDF_TEXT` para PDF con texto si existe implementacion.
- router selecciona `OFFICE` para documentos Office soportados.
- router selecciona `UNSUPPORTED` para extension desconocida.
- cliente no puede forzar processor incompatible.
- Office con texto valido no invoca OCR.
- PDF/imagen no invoca Office.
- `OcrDocumentProcessorAdapter` crea/enlaza job especializado.
- `OfficeDocumentProcessorAdapter` crea/enlaza job especializado.
- mapeo de estados especializados a comunes.
- artifact reflection OCR.
- artifact reflection Office.
- propagacion de errores del adapter hacia `ra_docproc_job` y eventos.
- DI registra orchestrator/router/adapters/reflection/status mapper.
- build completo del proyecto afectado.

## E2E

E2E real obligatorio:

1. Procesar PDF o imagen real que enrute a OCR.
2. Procesar documento Office real que enrute a Office.
3. Procesar extension no soportada.
4. Validar `ra_docproc_job.processor_type`.
5. Validar `ra_docproc_job.processor_job_id`.
6. Validar tabla especializada correspondiente (`ra_ocr_*` o `ra_office_*`).
7. Validar `ra_docproc_artifact` con artefactos reflejados.
8. Validar eventos `processor_selected`, `processor_job_created`, `artifact_reflected`, `processor_completed` o `processor_failed`.
9. Validar que `operationId` y `stableSourceId` son consistentes entre job comun y especializado.
10. Validar que no hay contenido documental completo ni rutas fisicas sensibles en logs.

No cerrar la tarea si solo se prueban mocks sin inserciones reales en `ra_docproc_*` y tabla especializada.
## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Cada prompt debe crear su propia carpeta de documentacion tecnica bajo:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Para Document Processing, mapear el placeholder corporativo a la carpeta concreta del servicio de arquitectura: `Docs/Architecture/ServicioDocumentProcessing/SCRUM-000-orquestador-routing-ocr-office/`. Esta ruta documental no autoriza crear una carpeta `Core/` dentro del codigo del servicio ni mover archivos por deuda tecnica. Mantener referencia cruzada en:

`Docs/Architecture/ServicioDocumentProcessing/README.md`

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO
Documentar matriz de routing, adapters, estados y limites entre OCR/Office.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO
Actualizar docs que permitan invocar OCR/Office directamente desde consumidores funcionales.

## CRITERIOS DE ACEPTACION
Routing correcto, artifact reflection, pruebas y E2E pasan.
