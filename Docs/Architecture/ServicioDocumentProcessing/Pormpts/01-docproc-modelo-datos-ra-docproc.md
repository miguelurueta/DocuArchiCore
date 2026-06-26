# Prompt 01 - Modelo de datos comun ra_docproc_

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

Este prompt implementa unicamente el modelo comun `ra_docproc_*`, repositorios, factory y DI base de Document Processing. No debe procesar documentos reales ni implementar routing completo hacia OCR/Office en esta fase.

Reglas obligatorias:

- No mezclar detalle OCR en `ra_docproc_*`.
- No mezclar detalle Office en `ra_docproc_*`.
- No crear upload chunk nuevo.
- No obligar a re-subir `stored-document`.
- No crear API publica si el alcance real del SCRUM solo exige persistencia base.
- No crear nuevos servicios, DTOs, helpers, repositories ni clases extensas sueltas en la raiz de un directorio que ya tiene subcarpetas especializadas.
- Si se modifica un archivo existente en raiz, debe ser por fachada, compatibilidad o wiring minimo; no agregar ahi responsabilidades extensas.
- MySQL 5.1: no usar JSON nativo, `CHECK`, generated columns, CTEs, window functions ni features modernas.

Organizacion esperada para componentes nuevos, ajustable al patron real del repo:

- `DocumentProcessing/Core/`
- `DocumentProcessing/Jobs/`
- `DocumentProcessing/Artifacts/`
- `DocumentProcessing/Events/`
- `DocumentProcessing/Configuration/`

Regla equivalente para documentacion:

- Cada prompt debe crear su propia carpeta tecnica.
- Dentro de esa carpeta, usar subcarpetas especializadas cuando aplique: `Sql/`, `Diagramas/`, `Evidencias/`, `Contratos/`, `Pruebas/`.
- La documentacion raiz del servicio `Docs/Architecture/ServicioDocumentProcessing/README.md` solo debe actuar como indice/arquitectura viva, no como contenedor unico de evidencia del prompt.
## ENTREGABLE FINAL

Reportar archivos modificados, SQL/migraciones, carpeta tecnica creada, documentacion actualizada, pruebas con comandos exactos, E2E o razon si no aplica, riesgos residuales y evidencia de `opsxj prompt-review` sin blockers.

## ROL ESPERADO
Arquitecto senior .NET/MySQL especializado en orquestacion documental, trazabilidad comun, jobs asincronos y MySQL 5.1.

## CONTEXTO
Document Processing es la capa superior aprobada sobre OCR y Office. Documentos base:
- Docs/Architecture/ServicioDocumentProcessing/README.md
- Docs/Architecture/SevicioOCR/README.md
- Docs/Architecture/ServicioOfficeExtraction/README.md

## OBJETIVO
Implementar modelo comun ra_docproc_* para job padre, artefactos comunes y eventos de orquestacion.

## RESTRICCIONES CRITICAS
- No mezclar detalle OCR en ra_docproc_*.
- No mezclar detalle Office en ra_docproc_*.
- No crear upload chunk nuevo.
- No obligar a re-subir stored-document.
- MySQL 5.1: no JSON nativo, no CHECK, no features modernas.

## ESTRUCTURA AFECTADA
- MiApp.Models/Models/.../DocumentProcessing/
- MiApp.Repository/Repositorio/.../DocumentProcessing/
- MiApp.Services/Service/.../DocumentProcessing/
- DocuArchi.Api/Infrastructure/DependencyInjection/

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS
- IDocumentProcessingJobRepository
- IDocumentProcessingArtifactRepository
- IDocumentProcessingEventRepository
- IDocumentProcessingJobFactory

## MODELO DE DATOS ESPERADO

Tablas minimas:

- `ra_docproc_job`
- `ra_docproc_artifact`
- `ra_docproc_event`

No crear tablas adicionales salvo que exista una necesidad tecnica documentada y probada.

### `ra_docproc_job`

Responsabilidad: job padre comun del procesamiento documental.

Campos minimos esperados, ajustables a convenciones reales del repo:

- `id` bigint autoincrement
- `operation_id` varchar(100) not null
- `stable_source_id` varchar(300) not null
- `source_type` varchar(50) not null
- `source_ref` varchar(500) null
- `source_hash` char(64) null
- `source_size_bytes` bigint unsigned null
- `file_extension` varchar(20) null
- `mime_type` varchar(120) null
- `processor_type` varchar(50) null
- `processor_job_id` bigint null
- `status` varchar(40) not null
- `priority` int not null default 0
- `request_id` varchar(100) null
- `usuario_id` int null
- `default_alias` varchar(50) null si el patron real lo requiere
- `error_code` varchar(100) null
- `error_message` varchar(1000) null
- `metadata_json` longtext null
- `created_at` datetime not null
- `queued_at` datetime null
- `started_at` datetime null
- `finished_at` datetime null
- `updated_at` datetime null

Indices minimos:

- `operation_id`
- `stable_source_id`
- `status`
- `processor_type`
- `created_at`

### `ra_docproc_artifact`

Responsabilidad: artefactos comunes visibles para Document Processing sin acoplarse a OCR/Office.

Campos minimos esperados:

- `id` bigint autoincrement
- `docproc_job_id` bigint not null
- `processor_type` varchar(50) not null
- `specialized_artifact_id` bigint null
- `artifact_type` varchar(80) not null
- `logical_path` varchar(500) null
- `artifact_hash` char(64) null
- `size_bytes` bigint unsigned null
- `mime_type` varchar(120) null
- `retention_policy` varchar(80) null
- `metadata_json` longtext null
- `created_at` datetime not null

Indices minimos:

- `docproc_job_id`
- `artifact_type`
- `artifact_hash`

### `ra_docproc_event`

Responsabilidad: timeline operativo comun del job sin contenido documental.

Campos minimos esperados:

- `id` bigint autoincrement
- `docproc_job_id` bigint not null
- `operation_id` varchar(100) not null
- `event_type` varchar(80) not null
- `event_status` varchar(40) not null
- `processor_type` varchar(50) null
- `processor_job_id` bigint null
- `error_code` varchar(100) null
- `error_message` varchar(1000) null
- `metadata_json` longtext null
- `created_at` datetime not null

Indices minimos:

- `docproc_job_id`
- `operation_id`
- `event_type`
- `created_at`

## ESTADOS Y TIPOS CONTROLADOS

Estados comunes minimos de `ra_docproc_job.status`:

- `created`
- `source_resolved`
- `queued`
- `processing`
- `ready`
- `failed`
- `unsupported`
- `retry_pending`
- `cancelled`
- `pending_dependency`
- `warning`

Tipos minimos de `processor_type`:

- `OCR`
- `OFFICE`
- `PDF_TEXT`
- `UNSUPPORTED`

Tipos minimos de artefacto comun:

- `text`
- `ocr_pdf`
- `office_pdf`
- `office_pdfa`
- `diagnostic_log`
- `diagnostic_manifest`
- `quality_report`

Eventos minimos:

- `job_created`
- `source_resolved`
- `processor_selected`
- `processor_job_created`
- `artifact_registered`
- `processing_completed`
- `processing_failed`

## MODELOS Y CONTRATOS INTERNOS ESPERADOS

Modelos de persistencia en `MiApp.Models` o ruta equivalente:

- `DocumentProcessingJob`
- `DocumentProcessingArtifact`
- `DocumentProcessingEvent`

Contratos internos de servicio, si el patron del repo los usa:

- `DocumentProcessingJobCreateRequest`
- `DocumentProcessingJobCreateResult`
- `DocumentProcessingArtifactRegisterRequest`
- `DocumentProcessingArtifactRegisterResult`
- `DocumentProcessingEventRegisterRequest`
- `DocumentProcessingEventRegisterResult`

Repositorios esperados:

- `IDocumentProcessingJobRepository`
- `IDocumentProcessingArtifactRepository`
- `IDocumentProcessingEventRepository`

Factory esperada:

- `IDocumentProcessingJobFactory`

Responsabilidades minimas:

- crear job comun;
- actualizar estado comun;
- enlazar `processor_type` y `processor_job_id`;
- registrar artefactos comunes;
- registrar eventos operativos;
- consultar por `operation_id`, `stable_source_id`, estado y rango de fechas.

## DDL Y COMPATIBILIDAD MYSQL 5.1

El SQL debe quedar en archivo versionable dentro de la carpeta tecnica del prompt, por ejemplo `Sql/01-create-ra-docproc.sql`.

Reglas:

- usar `InnoDB`;
- evitar `utf8mb4` si el ambiente MySQL 5.1 no lo soporta;
- usar `longtext` para `metadata_json`;
- no usar columnas JSON nativas;
- no usar `CHECK`;
- no usar `ON UPDATE CURRENT_TIMESTAMP` si el estandar del repo no lo permite;
- crear indices explicitos para consultas operativas;
- incluir rollback documentado si aplica.
## REPOSITORIOS
- D:\imagenesda\GestorDocumental\DocuArchiCore

## FLUJO OFICIAL
Document Processing crea ra_docproc_job, luego selecciona procesador interno OCR/Office/PDF_TEXT/UNSUPPORTED y guarda processor_type + processor_job_id.

## OBSERVABILIDAD OBLIGATORIA
Eventos job_created, source_resolved, processor_selected, processor_job_created, artifact_registered, processing_completed, processing_failed.

## PRUEBAS OBLIGATORIAS

Pruebas unitarias/focales minimas:

- crear `ra_docproc_job` con `operation_id` y `stable_source_id`.
- registrar evento `job_created`.
- registrar evento `source_resolved`.
- registrar evento `processor_selected`.
- enlazar `processor_type` + `processor_job_id`.
- actualizar estado comun.
- registrar `artifact_registered` en `ra_docproc_event`.
- registrar artefacto comun en `ra_docproc_artifact`.
- consultar job por `operation_id`.
- consultar job por `stable_source_id`.
- consultar jobs por estado/rango.
- validar que metadata se persiste en `longtext` sin JSON nativo.
- DI registra repositorios y factory mediante extension modular.
- repository usa `DapperCrudEngine`, `QueryOptions` y SQL parametrizado.
- build completo del proyecto afectado.

## E2E

No procesa documentos reales en este prompt. El E2E de esta fase es persistencia comun controlada con base de datos real o entorno equivalente del repo.

Validaciones minimas:

1. Crear job comun con datos controlados.
2. Registrar eventos `job_created`, `source_resolved`, `processor_selected`.
3. Enlazar `processor_type = OFFICE` o `OCR` con `processor_job_id` ficticio/controlado.
4. Registrar artefacto comun `text` o `diagnostic_log`.
5. Consultar `ra_docproc_job`, `ra_docproc_event`, `ra_docproc_artifact` por `operation_id`.
6. Validar indices/consultas operativas usadas por repositorios.
7. Validar que no se invoque OCR, Office, upload chunk ni lectura real de documentos.

No cerrar la tarea si solo compila pero no demuestra insercion/consulta real de job, evento y artefacto comun.
## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Cada prompt debe crear su propia carpeta de documentacion tecnica bajo:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Para Document Processing, mapear el placeholder corporativo a la carpeta concreta del servicio de arquitectura: `Docs/Architecture/ServicioDocumentProcessing/SCRUM-000-modelo-datos-ra-docproc/`. Esta ruta documental no autoriza crear una carpeta `Core/` dentro del codigo del servicio ni mover archivos por deuda tecnica. Mantener referencia cruzada en:

`Docs/Architecture/ServicioDocumentProcessing/README.md`

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO
Actualizar Docs/Architecture/ServicioDocumentProcessing/README.md con DDL final, tablas, relaciones, indices, consultas operativas, rollback y compatibilidad.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO
Actualizar documentos que no mencionen ra_docproc_* como capa comun.

## CRITERIOS DE ACEPTACION
SQL, repositorios, modelos, DI y pruebas pasan.
