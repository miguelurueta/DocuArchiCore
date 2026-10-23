# Contrato común obligatorio

Actúa como arquitecto senior ASP.NET Core y responsable de consistencia documental. Leer este archivo, el README y el prompt concreto. Trabajar sobre los repos hermanos reales, respetando sus AGENTS. Revalidar HEAD y registrar commits; esta exploración es evidencia de código leído, no prueba de producción.

## Fuentes obligatorias

Rutas relativas al repositorio coordinador:
- ../MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/: AlmacenarDocumentoUseCase, DocumentStorageOrchestrator, Transaction/StorageTransactionCoordinator, Physical/StoragePhysicalPhaseExecutor, Physical/StorageFileWriter.
- ../MiApp.Services/Service/DocumentProcessing/Core/DocumentProcessingServices.cs: CreateJobAsync, StoredDocumentDocumentProcessingResolver y selección de archivo.
- ../MiApp.Services/Service/DocumentProcessing/Ocr/Artifacts/DocumentProcessingOcrTextReadService.cs.
- ../MiApp.Services/Service/DocumentProcessing/Ocr/Configuration/OcrConfigurationResolver.cs.
- ../MiApp.Repository/Repositorio/DocumentProcessing/Ocr/Configuration/OcrConfigurationRepository.cs.
- ../MiApp.Models/Models/DocumentProcessing/Ocr/OcrPersistenceModels.cs.
- ../DocuArchi.Api/Infrastructure/HostedServices/OcrWorkerHostedService.cs y controlador DocumentProcessing real.
- Docs/Architecture/ServicioDocumentProcessing/Sql/01-create-ra-docproc-mysql51.sql.
- Docs/Architecture/SevicioOCR/README.md y documentación existente Docs/DocumentProcessing/Ocr/Core/SCRUM-300, 305, 306, 307, 308 (localizar nombres completos).
- Docs/Architecture/Almacenamiento/PdfA-Metadatos-StoragePipeline/Prompts/README.md.
- Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/01–06 y Sql/estructura-tablas-contexto-documental-solicitud.sql.

Inspeccionar consumidores reales React en D:/imagenesda/React/DocuArchiCore.react al afectar un contrato. No deducir contrato HTTP por nombres internos.

## Evidencia y límites conocidos

- ra_docproc_job conserva stored_alias, stored_gabinete, stored_id_documento, stable_source_id y processor_job_id. ra_ocr_text_chunk almacena fragmentos; el texto completo se obtiene mediante artefactos.
- Motor/perfil tienen IsActive; worker tiene Enabled leído al arranque. Ninguno demuestra una política dinámica por gabinete.
- No se encontró disparo DocumentProcessing dentro del almacenamiento revisado.
- Guardado tiene transacción y fase física separadas; hay compensaciones. Completed en memoria no demuestra confirmación durable.
- Un documento puede tener varios archivos. El resolver revisado selecciona un archivo principal: no garantiza extracción completa del conjunto.
- La resolución de archivo no garantiza hash de entrada calculado.
- Los modelos ra_contex_solic_* son propuesta; comprobar qué está implementado antes de migrar.
- No reutilizar el polling de hasta 120 segundos del adaptador histórico dentro de HTTP de almacenamiento/consulta/generación.

## Invariantes

Identidad autorizada = ámbito de organización/base resuelto por servidor + gabinete canónico + idDocumento. Versión = manifiesto determinista del conjunto completo de archivos confirmados con hashes, orden y perfil/versiones del extractor. No usar solo nombre, ruta, fecha o idDocumento para deduplicar. No asumir que alias equivale automáticamente a tenant autorizado.

Núcleo reutilizable sin dependencia de Solicitud. Usar DocumentProcessing y OCR/Office existentes. No duplicar motores, workers, extractores ni catálogos técnicos. Ampliar abstracciones existentes con evidencia cuando no cubran el caso. Reutilizar Dapper/infraestructura real, SQL parametrizado y compatibilidad del motor desplegado (scripts actuales MySQL 5.1); no introducir EF ni tecnología externa sin necesidad aprobada.

Procesamiento con entrega al menos una vez y operaciones idempotentes; no prometer exactamente una vez. Nunca lanzar tareas olvidadas, Task.Run desde requests ni guardar un pendiente solo en memoria. No esperar OCR en HTTP. Índice de consulta no es fuente de autorización.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipos concretos declarados en cada prompt. Norma obligatoria para APIs nuevas o cambios explícitos de contrato/errores:
[ERR-01 a ERR-08](../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md).
Incluir este enlace y obligaciones en cada traspaso a DocuArchi.Api, MiApp.DTOs, MiApp.Services, MiApp.Repository y MiApp.Models; AGENTS del coordinador no se hereda allí.

- ERR-01: conservar códigos públicos, significado de message, errors[].Code, errors[].UserMessage y meta.RequestId; separar mensaje funcional y diagnóstico.
- ERR-02: diagnóstico disponible en meta.Metadata.Stage, Operation, TechnicalCode y TechnicalDetail, aditivo y sanitizado; no inventar causas. Si existe contrato equivalente conservarlo con evidencia.
- ERR-03: propagar causas conocidas y resultados fallidos sin excepción entre capas. Separar causa principal de rollback/compensación.
- ERR-04: sanitizar antes de truncar; no publicar ni registrar ex.Message crudo, ex.ToString(), SQL, secretos, paths absolutos, stack traces ni contenido documental/personal.
- ERR-05: correlacionar requestId y operation/job identificadores entre respuesta y logs; stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando pertinente.
- ERR-06: diagnóstico público seguro disponible en Production; no depender de consola, stdout ni Development.
- ERR-07: inspeccionar serializador, consumidores y resolución HTTP real; preservar message, Code, HTTP status y comportamiento existentes. No migración general.
- ERR-08: pruebas reales HTTP serializadas de causa conocida/desconocida, fallo sin excepción, compensación secundaria, sanitización antes del truncado, correlación y Production; regresión de consumidores afectados.

Estados asíncronos fallidos no convierten retrospectivamente una respuesta exitosa de almacenamiento en error. No presentar OCR pendiente/deshabilitado como fallo del guardado.

## Documentación de cada implementación

Cada fase tendrá su SCRUM real y carpeta propia bajo Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-<ID>-<resumen>/; no inventar IDs ni mezclar evidencias de tickets distintos. Antes de cerrar, resolver el ID real. Enlazar documentación previa; actualizar sus índices sin reescribir evidencia histórica. Aplicar la estructura interna o ampliada de DOCUMENTACIÓN TÉCNICA incluida expresamente en cada prompt 01–06; no duplicar numeraciones.

Entregar README, arquitectura/decisiones, contratos/OpenAPI cuando corresponda, modelo/migraciones, secuencias/estados, pruebas/resultados sanitizados, operación/rollback y architecture-review.json. Registrar commits de todos los repos, comandos ejecutados y hashes finales de código, pruebas y resultados.

architecture-review.json.apiErrorReview declara scope new_api, existing_api_errors o not_applicable y reason. En los dos primeros registrar exactamente ERR-01..08 con explicación, evidencia, comando y resultado observado según la norma; solo ERR-07 puede no aplicar en API nueva. No declarar passed sin ejecutar. Un prompt-review o compilación no certifica cumplimiento.

## Cierre por fase

Entregar archivos cambiados, contratos y consumidores inspeccionados, migraciones compatibles, pruebas ejecutadas y resultados, limitaciones pendientes y enlace a documentación por SCRUM. No cerrar como terminado con mocks únicamente si el objetivo implica almacenamiento físico, worker, DB o HTTP.
