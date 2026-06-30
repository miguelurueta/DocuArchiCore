## Context

- Jira issue key: SCRUM-307
- Jira summary: SERVICIO-OCR-INTEGRACION-E2E-DOCUMENTACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-307

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 05 - Integracion OCR con Document Processing, E2E real y documentacion final ESTANDAR ENTERPRISE OPSXJ OBLIGATORIO Este prompt debe cumplir el estandar enterprise validado por opsxj prompt-review . Rutas canonicas esperadas Cuando cree o modifique componentes, debe usar rutas canonicas del repo y no rutas improvisadas: DocuArchi.Api/Controllers/<Dominio>/<Componente>/ MiApp.DTOs/DTOs/<Dominio>/<Componente>/ MiApp.Models/Models/<Dominio>/<Componente>/ MiApp.Services/Service/<Dominio>/<Componente>/ MiApp.Repository/Repositorio/<Dominio>/<Componente>/ DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs Para OCR interno, reemplazar <Dominio>/<Componente> por la ruta real acordada del modulo DocumentProcessing/Ocr o por la ruta existente equivalente del repo. Si una ruta canonica no existe, crearla siguiendo el patron del repo y documentar la decision. Controller/API si aplica Si el prompt crea o modifica API/controller, debe exigir obligatoriamente: Ruta fisica canonica en DocuArchi.Api/Controllers/<Dominio>/<Componente>/ . [ApiController] . [Authorize] . Respuestas AppResponses<T> . Swagger/OpenAPI documentando request, response success/error, codigos HTTP y OperationFilter si hay archivos. Controller sin SQL. r n- No acceso directo a repositories desde controller. r n- Delegar a service/use case. Controller sin acceso directo a repositories. Controller delegando a service/use case. Patron de errores con ErrorCatalog , ErrorDescriptor , ErrorResponseFactory y sanitizacion. Errores/metadata con requestId , usuarioId , errorCode , metaStatus , Code y UserMessage . Si este prompt no crea API publica, debe documentar explicitamente No aplica API publica y explicar que el consumo entra por IDocumentProcessingService o por la API Document Processing definida en Docs/Architecture/ServicioDocumentProcessing/README.md . Repository y datos Todo repository nuevo o modificado debe: Usar DapperCrudEngine . Usar QueryOptions . Prohibir Entity Framework. Prohibir SQL concatenado. No ser invocado directamente desde controller. Tener pruebas focales de repository cuando aplique. DI La inyeccion de dependencias debe: Usar extension method modular en DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs . Limitar Program.cs a una llamada de alto nivel, por ejemplo builder.Services.Add<Modulo>(builder.Configuration) . Prohibir multiples AddScoped directos en Program.cs . Documentacion tecnica obligatoria exacta Crear carpeta tecnica propia del prompt en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ Dentro de esa carpeta, este prompt debe crear o actualizar como minimo: 01-Resumen.md 02-Cambios-Tecnicos.md 03-Funciones.md 04-Contratos.md 05-Pruebas.md 06-Observabilidad.md 02-Modelo-De-Requerimientos.md 05-Contratos-Api.md 06-Documento-Tecnico-Frontend.md Diagramas/01-Casos-De-Uso.md Diagramas/02-Secuencia.md Diagramas/03-Estados.md Diagramas/04-Clases.md Los diagramas deben usar Mermaid cuando aplique. Si algun archivo no aplica por tratarse de servicio interno sin UI o sin API publica directa, el archivo debe existir y explicar No aplica con justificacion tecnica. Documentar funciones, parametros, retorno y errores. Si es FIX, actualizacion, refactor o deuda tecnica, debe ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra. Pruebas obligatorias enterprise Ejecutar y reportar comandos exactos de: build. unit tests. pruebas focales segun impacto. contract tests si hay API/DTO. DI tests si hay registros nuevos. repository tests si hay repositorios. E2E real en Tools/e2e-agent/ cuando el flujo sea end-to-end o toque procesamiento documental. Observabilidad y sanitizacion Toda observabilidad nueva debe incluir cuando aplique: requestId . usuarioId . operationId . stableSourceId . durationMs . errorCode . metaStatus . Code . UserMessage . No registrar en logs: tokens. passwords. connection strings. contenido documental. SQL sensible. ENTREGABLE FINAL El cierre del agente debe reportar: Archivos de codigo modificados. Archivos SQL/migraciones creados. Carpeta tecnica creada para este prompt. Archivos de documentacion actualizados. Pruebas ejecutadas con comandos exactos y resultado. E2E ejecutado o razon tecnica si no aplica. Riesgos residuales. Evidencia de que opsxj prompt-review del prompt no tiene blockers. LIMITE DE ALCANCE SOBRE ESTRUCTURA EXISTENTE Este prompt no corrige deuda tecnica estructural y no debe convertirse en un refactor de carpetas. Reglas obligatorias de alcance: No mover servicios existentes como objetivo principal. No reorganizar archivos raiz de DocumentExtraction/ . No tocar Office ni rutas Office/ salvo pruebas de routing Office -> no OCR . No implementar motor OCR base; debe consumir IOcrProcessingService ya existente. No implementar artefactos/PDF-A base; debe consumir el contrato de artefactos OCR ya existente. No implementar worker asincrono base; solo integrarlo si ya existe y el perfil/tamano lo requiere. No crear API publica OCR separada. No crear nueva API chunk ni recibir binarios desde OCR. No migrar componentes OCR reutilizables; eso pertenece al prompt de migracion/centralizacion OCR. No migrar consumidores funcionales de Contexto Historico; eso pertenece a los prompts de integracion Contexto Historico. Ubicacion permitida para codigo nuevo de este prompt: Subcarpetas de Document Processing para adapters/routing/reflection, por ejemplo DocumentProcessing/Orchestration/ , DocumentProcessing/Processors/Ocr/ , DocumentProcessing/Artifacts/ . Subcarpetas OCR solo para wiring minimo de adapter si el patron real del repo lo exige. Si se modifica un archivo existente en raiz, debe ser solo por compatibilidad minima, fachada o wiring necesario para integrar OCR con Document Processing. No agregar ahi nuevas responsabilidades extensas. Regla equivalente para documentacion: Cada prompt debe crear su propia carpeta tecnica. Dentro de esa carpeta, usar subcarpetas especializadas cuando aplique: Sql/ , Diagramas/ , Evidencias/ , Contratos/ , Pruebas/ . La documentacion raiz del servicio, por ejemplo Docs/Architecture/SevicioOCR/README.md , solo debe actuar como indice/arquitectura viva, no como contenedor unico de evidencia del prompt. ROL ESPERADO Actua como arquitecto senior de integracion backend y calidad enterprise. Debes conectar el servicio OCR interno con Document Processing, validar el flujo completo con E2E real y cerrar documentacion tecnica. CONTEXTO Depende de los Prompts 01 a 04 y del documento superior: Docs/Architecture/ServicioDocumentProcessing/README.md OCR no es API publica principal. Document Processing decide si invoca OCR. Fuentes oficiales de Document Processing: temporary-upload stored-document physical-path OBJETIVO Integrar OCR como procesador interno de Document Processing, soportando fuentes temporary-upload , stored-document y physical-path , con E2E real y documentacion final completa. RESTRICCIONES CRITICAS No crear endpoint publico OCR separado. No subir archivos por chunks desde OCR. No obligar a re-subir documentos ya almacenados. No invocar OCR para Office con texto valido. No ocultar fallos de OCR/PDF-A. No marcar E2E como exitoso sin validar tablas y artefactos reales. No usar permisos hardcodeados. ESTRUCTURA AFECTADA Document Processing API/servicio si ya existe. IDocumentProcessingService . Orquestador Document Processing. Servicio OCR interno. Repositorios ra_docproc_* y ra_ocr_* . Pruebas E2E existentes. MODELOS, ADAPTERS Y DTOS ESPERADOS Este prompt debe acotar solo los tipos de integracion OCR con Document Processing. No debe crear DTOs de motor OCR, Office, Contexto Historico ni API publica OCR. Componentes de integracion esperados Componentes sugeridos, ajustables al patron real del repo: IDocumentProcessorAdapter OcrDocumentProcessorAdapter OcrProcessorAdapterRequest OcrProcessorAdapterResult OcrArtifactReflectionRequest OcrArtifactReflectionResult OcrProcessorStatusMapper OcrProcessorErrorMapper OcrDocumentProcessorAdapter Responsabilidad: adaptar una solicitud ya resuelta por Document Processing hacia IOcrProcessingService . Reglas: Debe recibir ruta fisica segura ya validada. No debe resolver temporary-upload , stored-document ni physical-path . No debe decidir ownership/permisos; eso ocurre antes en source resolvers. No debe implementar OCR; debe invocar IOcrProcessingService . Debe devolver resultado normalizado para ra_docproc_job . OcrProcessorAdapterRequest Campos esperados: long DocprocJobId string OperationId string StableSourceId string SourceType string InputFilePath string FileExtension string? DetectedMimeType ulong? FileSizeBytes string? RequestedProfileKey IReadOnlyDictionary<string, string>? Metadata OcrProcessorAdapterResult Campos esperados: long DocprocJobId long? OcrJobId string ProcessorType string Status string? ErrorCode string? ErrorMessage decimal? MeanConfidence int? TextLength int? PageCount IReadOnlyList<OcrArtifactReflectionRequest> Artifacts IReadOnlyDictionary<string, string>? Metadata OcrArtifactReflectionRequest Campos esperados: long DocprocJobId long OcrArtifactId string ArtifactType string InternalArtifactPath string? ArtifactHash ulong? SizeBytes string? MimeType string AccessPolicy Regla: InternalArtifactPath no debe exponerse a cliente externo. Document Processing debe reflejarlo como artefacto comun o endpoint seguro. OcrArtifactReflectionResult Campos esperados: bool Success long? DocprocArtifactId string? ErrorCode string? ErrorMessage OcrProcessorStatusMapper Responsabilidad: mapear estados OCR hacia estados comunes Document Processing. Mapeo minimo esperado: ready -> ready low_quality -> low_quality failed -> failed unsupported -> unsupported pending_ocr -> retry_pending o estado comun equivalente, segun modelo final. queued -> queued processing -> processing cancelled -> cancelled OcrProcessorErrorMapper Responsabilidad: mapear errores especializados OCR hacia error comun Document Processing sin perder detalle tecnico. Debe conservar: ocrErrorCode docprocErrorCode userMessage sanitizado technicalMessage solo en logs internos si aplica Tipos que NO deben crearse en este prompt No crear: OcrProcessingRequestDto o DTOs de motor OCR si pertenecen al prompt 02. DTOs de PDF/A/retencion si pertenecen al prompt 03. DTOs de worker/cola si pertenecen al prompt 04. DTOs de Office. DTOs de Contexto Historico. API publica OCR. Nueva API de upload/chunks. CONTRATO DE INTEGRACION CON DOCUMENT PROCESSING Entrada esperada al adapter OCR: DocprocJob + fuente resuelta + ruta fisica segura + metadata normalizada Salida esperada del adapter OCR: processorType=OCR + processorJobId=ra_ocr_job.id + status comun + artefactos reflejables + errores normalizados Responsabilidades que permanecen fuera del adapter OCR: Source resolving. Validacion de ownership. Validacion de permisos JWT. Creacion de API publica Document Processing. Persistencia de fragmentos de Contexto Historico. RUTA ESPERADA DE LOS NUEVOS SERVICIOS Consumidor comun: IDocumentProcessingService DocumentProcessingOrchestrator Procesador OCR interno: IOcrProcessingService Resolvers requeridos: Temporary upload resolver usando IStorageUploadPathResolver . Stored document resolver reutilizando servicios/repositorios existentes de almacenamiento documental. Physical path resolver solo interno/controlado. REPOSITORIOS Repo principal: D:\\imagenesda\\GestorDocumental\\DocuArchiCore Docs: D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\DocuArchiCore\\Docs\\Architecture\\ServicioDocumentProcessing\\README.md D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\DocuArchiCore\\Docs\\Architecture\\SevicioOCR\\README.md FLUJO OFICIAL Cliente o modulo interno crea solicitud Document Processing. Document Processing resuelve fuente: temporary-upload : valida completed y ownership. stored-document : resuelve gabinete/idDocumento/alias. physical-path : valida ruta interna segura. Detecta extension/MIME/tamano. Si PDF escaneado/corrupto o imagen, selecciona OCR. Crea ra_docproc_job . Crea ra_ocr_job . Ejecuta OCR sincrono o asincrono segun perfil/tamano. Registra artefactos ra_ocr_artifact . Refleja artefactos comunes en ra_docproc_artifact . Actualiza estado ra_docproc_job . API/servicio devuelve estado y resultado normalizado. OBSERVABILIDAD OBLIGATORIA Debe quedar trazabilidad cruzada: ra_docproc_job.id ra_ocr_job.id operation_id stable_source_id source type. processor type OCR . status comun y status OCR. error code comun y especializado. Logs/eventos: docproc_processor_selected . docproc_ocr_job_created . docproc_ocr_completed . docproc_ocr_failed . docproc_artifact_reflected . PRUEBAS OBLIGATORIAS Unit tests de enrutamiento: PDF/imagen -> OCR. Office -> no OCR. unsupported -> unsupported. Tests de fuente: temporary-upload completed. stored-document resuelto. physical-path interno. Tests de reflejo de artefactos OCR en ra_docproc_artifact . Tests de permisos/ownership sin hardcodear permisos. Build completo. E2E E2E real obligatorio: physical-path con PDF o imagen real: crea ra_docproc_job . crea ra_ocr_job . genera texto. registra artefactos. stored-document con documento real existente: usar gabinete/idDocumento/alias valido del entorno. no volver a subir archivo. validar tablas ra_docproc_* y ra_ocr_* . temporary-upload : usar API chunk existente. completar upload. crear job Document Processing. validar OCR y artefactos. Caso negativo: archivo no soportado o corrupto. debe quedar unsupported , failed o low_quality con error code. Cada E2E debe dejar evidencia SQL de: ra_docproc_job . ra_ocr_job . ra_ocr_artifact . ra_docproc_artifact . CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA Este prompt debe crear y mantener su propia carpeta de documentacion tecnica. La implementacion no puede cerrarse si esta carpeta no existe y no contiene evidencia coherente con el codigo ejecutado. Ruta obligatoria enterprise esperada por el validador: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-integracion-document-processing-e2e-documentacion/ Para esta implementacion OCR, si el SCRUM real ya define dominio/componente, reemplazar placeholders por la ruta real del SCRUM. Si no existe ruta SCRUM aun, crear la carpeta bajo el arbol tecnico real acordado y dejar referencia cruzada en: Docs/Architecture/SevicioOCR/README.md Archivos minimos obligatorios dentro de la carpeta propia del prompt: 1-Resumen.md 2-Cambios-Tecnicos.md 3-Funciones.md 4-Contratos.md 5-Pruebas.md 6-Observabilidad.md 2-Modelo-De-Requerimientos.md 5-Contratos-Api.md 6-Documento-Tecnico-Frontend.md Diagramas/01-Casos-De-Uso.md Diagramas/02-Secuencia.md Diagramas/03-Estados.md Diagramas/04-Clases.md Los diagramas deben usar Mermaid cuando aplique. Si algun archivo no aplica por ser servicio interno sin UI o sin API publica directa, el archivo igualmente debe existir y explicar explicitamente No aplica, con justificacion tecnica. La documentacion debe incluir funciones, parametros, retorno y errores para cada clase/interface publica creada o modificada. Si este prompt actualiza codigo existente, debe ubicar documentacion existente, actualizarla y solicitar ruta al usuario si no se encuentra. DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO Actualizar: Docs/Architecture/ServicioDocumentProcessing/README.md Docs/Architecture/SevicioOCR/README.md Documentar: Flujo final OCR desde Document Processing. Parametros de API. Consumo interno. Fuentes soportadas. Evidencia E2E. Tablas afectadas. Permisos reales requeridos. Errores operativos. ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO Actualizar cualquier documento tecnico de Contexto Historico o DocumentExtraction que todavia indique que OCR se invoca directamente o que solo aplica a PDF. CRITERIOS DE ACEPTACION Document Processing invoca OCR internamente. stored-document esta soportado en alcance inicial. temporary-upload reutiliza chunk API existente. physical-path queda solo para consumo interno controlado. E2E real pasa y deja evidencia en tablas. Documentacion final esta actualizada.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-307-servicio-ocr-integracion-e2e-documentaci.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Rationale:

- SCRUM-307 integra Document Processing con OCR interno y por tanto cruza modelos, repositorios, servicios, DI/API, pruebas E2E y documentacion.
- No es `docs_only`: debe existir contrato ejecutable para `IDocumentProcessingService` y reflejo entre `ra_docproc_*` y `ra_ocr_*`.
- No es `single_repo`: el codigo productivo vive en repos satelite y el repo coordinador conserva OpenSpec, pruebas, E2E y documentacion.
- La secuencia es compatible porque cada repo puede compilar con contratos agregados antes de que el siguiente consuma la pieza nueva.

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | Models compile; no API exposure |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.Models | Uses DapperCrudEngine + QueryOptions for ra_docproc_* |
| 3 | MiApp.Services | implementation | repo_build | MiApp.Models, MiApp.Repository | Adds IDocumentProcessingService, OCR adapter, mappers and source routing without OCR public API |
| 4 | MiApp.DTOs | implementation | repo_build | none | Adds only Document Processing public DTOs if API contract is exposed |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services, MiApp.Repository | Adds/updates Document Processing API and modular DI only if public API is required |
| 6 | DocuArchiCore | final_integration | full_reconstruct | all implementation PRs | OpenSpec strict, build, focused tests, DI tests, contract tests when API applies, real E2E evidence and documentation |

## Scope Decisions

- API publica OCR separada: No aplica. OCR se consume internamente desde Document Processing.
- Motor OCR base: Fuera de alcance. Se reutilizan los contratos OCR existentes y el worker de SCRUM-306.
- Nueva API chunk: Fuera de alcance. `temporary-upload` reutiliza la API chunk de almacenamiento documental.
- Vectorizacion/embeddings: Fuera de alcance. SCRUM-307 solo persiste chunks consultables y deja el contrato listo para una futura tabla de embeddings.
- Office OCR: Fuera de alcance. Office con texto valido no debe invocar OCR.
- Repositorios: cualquier acceso nuevo a `ra_docproc_*` debe usar `DapperCrudEngine + QueryOptions`; no se autoriza SQL concatenado ni Entity Framework.
- Documentacion: se crea carpeta propia en `Docs/DocumentProcessing/Ocr/Core/SCRUM-307-servicio-ocr-integracion-e2e-documentacion/` y se actualizan los README vivos de Document Processing y OCR.

## OCR Artifact Storage Extension

SCRUM-307 debe reemplazar el uso operacional de rutas relativas bajo `DocuArchi.Api\App_Data` por un servicio de almacenamiento de artefactos OCR configurable. `App_Data` queda permitido solo como valor por defecto de desarrollo; despliegue debe poder mover el almacenamiento a disco externo, NAS o proveedor futuro sin reescribir filas historicas.

### Storage Contract

- Nuevo contrato esperado: `IOcrArtifactStorageService`.
- Configuracion esperada: `OcrArtifactStorageOptions` o extension equivalente bajo `RespuestaHistoricalContext:DocumentExtraction:Ocr:ArtifactStorage`.
- Proveedor inicial: `FileSystem`.
- Identidad portable del artefacto: `storage_provider`, `storage_root_key`, `relative_path`.
- Ruta absoluta: valor resuelto para compatibilidad operativa, no identidad canonica.
- Layout fisico: `OCR/{yyyy}/{MM}/{dd}/{context}/{ocrJobId}/`.
- Archivos minimos por job exitoso: `plain_text.txt` y `manifest.json`.

### Database Contract

`ra_ocr_artifact` debe soportar metadata portable:

- `storage_provider`
- `storage_root_key`
- `relative_path`

Se conserva `artifact_path` para compatibilidad y diagnostico, pero el consumo nuevo debe reconstruir desde `relative_path` y la configuracion.

### Chunking Contract

Nuevo repositorio esperado: `IOcrTextChunkRepository`, usando `DapperCrudEngine + QueryOptions`.

Nueva tabla esperada: `ra_ocr_text_chunk`.

Reglas:

- El archivo `plain_text.txt` sigue siendo la fuente canonica completa.
- Los chunks son una capa consultable para recuperacion rapida y futuro RAG.
- El chunking debe ser deterministico por `ocr_job_id` y `chunk_index`.
- No se implementan embeddings en este ticket.

### Recovery Strategy

Para millones de archivos, la recuperacion debe depender de:

1. Consulta por `ra_ocr_job` o `ra_docproc_job`.
2. Resolucion de `ra_ocr_artifact.relative_path`.
3. Lectura directa del archivo canonico si se requiere texto completo.
4. Consulta por `ra_ocr_text_chunk` si se requiere consumo parcial.
5. Reconciliacion con `manifest.json` si se requiere reconstruir indices.

## OCR Sync Execution Guard

Document Processing no debe permitir que un consumidor interno bloquee una solicitud de usuario con OCR pesado solo por enviar `metadata.executionMode=sync`.

Configuracion:

- `RespuestaHistoricalContext:DocumentExtraction:Ocr:SyncExecution:AllowSynchronousExecution`
- `RespuestaHistoricalContext:DocumentExtraction:Ocr:SyncExecution:MaxSyncFileBytes`
- `RespuestaHistoricalContext:DocumentExtraction:Ocr:SyncExecution:MaxSyncDurationSeconds`

Regla:

- Sin `executionMode=sync`: siempre queda `queued`.
- Con `executionMode=sync` y archivo dentro del limite: puede ejecutar worker inmediato.
- Con `executionMode=sync` y archivo mayor al limite: queda `queued`, no ejecuta worker y registra `docproc_ocr_sync_bypassed`.
- El PDF grande usado en E2E/performance no debe representar flujo funcional sincronico de usuario.

## OCR Hosted Worker Runner

SCRUM-306 implemento cola y `IOcrJobWorker`, pero SCRUM-307 necesita cerrar el flujo productivo de Document Processing para que un `queued` pueda avanzar sin bloquear la solicitud.

Decision:

- Agregar `OcrWorkerHostedService` en `DocuArchi.Api/Infrastructure/HostedServices/`.
- Registrar el hosted service desde `AddDocumentProcessing`; el servicio debe quedar inerte si `DocumentProcessing:OcrWorker:Enabled=false`.
- Mantener `Enabled=false` por defecto en `appsettings` para evitar OCR pesado accidental en ambientes no preparados.
- El hosted service no llama directamente a repositories; llama `IDocumentProcessingOcrWorkerCoordinator`.
- El coordinador invoca `IOcrJobWorker.ExecuteNextAsync`, luego sincroniza `ra_docproc_job` y refleja artefactos cuando OCR termina.

Configuracion:

- `DocumentProcessing:OcrWorker:Enabled`
- `DocumentProcessing:OcrWorker:DefaultDbAlias`
- `DocumentProcessing:OcrWorker:WorkerUser`
- `DocumentProcessing:OcrWorker:PollIntervalSeconds`
- `DocumentProcessing:OcrWorker:MaxBatchSize`

Regla de cierre:

- Si OCR termina `ready` o `low_quality`, reflejar `ra_ocr_artifact` en `ra_docproc_artifact`, completar `ra_docproc_job` y registrar `docproc_ocr_worker_completed`.
- Si OCR termina fallido, marcar `ra_docproc_job` fallido y registrar `docproc_ocr_worker_failed`.
- Si no hay job pendiente, no registrar ruido operativo.
