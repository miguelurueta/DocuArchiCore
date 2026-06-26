# Prompt 02 - Contexto Historico persistencia de estados, fragmentos y eventos

## ESTANDAR ENTERPRISE OPSXJ OBLIGATORIO COMPLETO

Este prompt debe cumplir `opsxj prompt-review` sin blockers antes de montarse en Jira.

### Rutas canonicas

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`

### Controller/API si aplica

Si crea o modifica API/controller debe exigir obligatoriamente:

- `[ApiController]`.
- `[Authorize]`.
- `AppResponses<T>`.
- Swagger/OpenAPI documentando request, response success/error y codigos HTTP.
- Controller sin SQL.
- Controller sin acceso directo a repositories.
- Delegar a service/use case.
- Patron de errores con `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Errores con `requestId`, `usuarioId`, `errorCode`, `metaStatus`, `Code` y `UserMessage`.

Si no crea API publica, debe documentar explicitamente `No aplica API publica` y justificar que el consumo entra por `IDocumentProcessingService` o por servicios internos.

### Repository y datos

Todo repository nuevo o modificado debe:

- Usar `DapperCrudEngine`.
- Usar `QueryOptions`.
- Prohibir Entity Framework.
- Prohibir SQL concatenado.
- No ser invocado directamente desde controller.
- Tener pruebas focales de repository cuando aplique.

### DI

La inyeccion de dependencias debe usar extension method modular en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`. Program.cs debe limitarse a una llamada de alto nivel, por ejemplo `builder.Services.Add<Modulo>(builder.Configuration)`. Prohibido registrar servicios uno a uno en Program.cs.

### Documentacion tecnica obligatoria

Crear carpeta tecnica propia del prompt en:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Para esta integracion, usar la ruta real:

`Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-000-resumen-del-asunto/`

Dentro de la carpeta propia del prompt crear o actualizar como minimo:

- `01-Resumen.md`
- `02-Cambios-Tecnicos.md`
- `03-Funciones.md`
- `04-Contratos.md`
- `05-Pruebas.md`
- `06-Observabilidad.md`
- `02-Modelo-De-Requerimientos.md`
- `05-Contratos-Api.md`
- `06-Documento-Tecnico-Frontend.md`
- `Diagramas/01-Casos-De-Uso.md`
- `Diagramas/02-Secuencia.md`
- `Diagramas/03-Estados.md`
- `Diagramas/04-Clases.md`

Los archivos que no apliquen deben existir y explicar `No aplica` con justificacion tecnica. Documentar funciones, parametros, retorno y errores.

Si es FIX, actualizacion, refactor o deuda tecnica, debe ubicar y actualizar documentacion existente; si no se encuentra, debe solicitar ruta al usuario antes de cerrar.

### Pruebas obligatorias enterprise

Ejecutar y reportar comandos exactos de:

- build.
- unit tests.
- prueba focal segun impacto.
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

## ESTANDAR ENTERPRISE OPSXJ OBLIGATORIO

Este prompt debe cumplir `opsxj prompt-review`.

Rutas canonicas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`

Repository: usar `DapperCrudEngine`, `QueryOptions`, prohibir Entity Framework y SQL concatenado.

DI: usar extension method modular. Prohibido registrar servicios uno a uno en Program.cs.

Documentacion tecnica obligatoria en:

`Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-000-resumen-del-asunto/02-persistencia-estados-fragmentos-docproc/`

Debe crear los archivos minimos enterprise y diagramas Mermaid. Los archivos que no apliquen deben existir y explicar `No aplica`.

## ROL ESPERADO

Arquitecto senior de persistencia operativa y trazabilidad de indexacion documental historica.

## CONTEXTO

El Prompt 01 adapta el consumo de Contexto Historico hacia Document Processing. Este prompt define como persistir los resultados normalizados en las tablas actuales de contexto historico, sin perder trazabilidad ni degradar calidad.

Tablas actuales relevantes:

- `ra_context_history_document_index`
- `ra_context_history_document_fragment`
- `ra_context_history_context_index`
- `ra_context_history_context_event` o tabla equivalente de eventos existente.

Tablas superiores/especializadas relacionadas:

- `ra_docproc_job`
- `ra_docproc_artifact`
- `ra_docproc_event`
- `ra_ocr_job`
- `ra_ocr_artifact`
- `ra_office_job`
- `ra_office_artifact`

## OBJETIVO

Implementar el mapper de persistencia que toma resultados de Document Processing y actualiza las tablas `ra_context_history_*` de forma coherente.

Debe conservar el comportamiento funcional de indexacion historica, agregando trazabilidad hacia `ra_docproc_job` y evitando persistir fragmentos corruptos o no aptos.

## RESTRICCIONES CRITICAS

- No indexar fragmentos corruptos.
- No crear fragmentos cuando el estado sea `pending_ocr`, `low_quality`, `unsupported`, `failed` o `skipped_duplicate`.
- No marcar `context_status=indexed` si no hay fragmentos validos o texto util cuando el documento lo requiere.
- No borrar evidencia de fallos.
- No sobrescribir estados utiles sin registrar evento.
- No concatenar SQL.
- No depender de contenido documental en logs.
- No romper reintentos ni reprocesos existentes.

## ESTRUCTURA AFECTADA

Servicios/mappers esperados:

- `DocumentExtraction/DocumentProcessing/Mappers/`
- `DocumentExtraction/DocumentProcessing/Persistence/`
- repositorios actuales de contexto historico si existen.
- modelos internos de resultado de extraccion historica.

Tablas afectadas:

- `ra_context_history_document_index`
- `ra_context_history_document_fragment`
- `ra_context_history_context_index`
- `ra_context_history_context_event`
- `ra_docproc_job` solo como referencia cruzada, no como reemplazo.

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Crear o adaptar componentes con nombres equivalentes a:

- `IRespuestaHistoricalDocumentProcessingPersistenceService`
- `RespuestaHistoricalDocumentProcessingPersistenceService`
- `RespuestaHistoricalDocumentProcessingStatusMapper`
- `RespuestaHistoricalDocumentFragmentQualityGuard`

## REPOSITORIOS

Repos afectados esperados:

- `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services`
- `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models`
- `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository` si la persistencia requiere repositorios nuevos o modificados.
- `D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore` para documentacion y OpenSpec.

## FLUJO OFICIAL

1. Adapter de Contexto Historico recibe resultado Document Processing.
2. Mapper valida `status`, `processorType`, `quality`, artefactos y texto.
3. Si `status=ready` y calidad valida, crea o actualiza `ra_context_history_document_index`.
4. Si hay texto fragmentable y no corrupto, persiste en `ra_context_history_document_fragment` con hashes obligatorios.
5. Si el resultado requiere OCR o baja calidad, marca `pending_ocr` o `low_quality` sin fragmentos.
6. Si es duplicado, marca `skipped_duplicate` sin fragmentos nuevos.
7. Registra evento operativo con `operationId`, `stableSourceId`, `docprocJobId`, `processorType`, `status` y `errorCode`.
8. Actualiza resumen `ra_context_history_context_index` solo cuando el conjunto de documentos tenga estado coherente.

## MAPEO DE ESTADOS OBLIGATORIO

- `DocumentProcessing.ready` -> `ra_context_history_document_index.extraction_status=ready` y fragmentos si calidad valida.
- `DocumentProcessing.pending_ocr` -> `extraction_status=pending_ocr`, sin fragmentos.
- `DocumentProcessing.low_quality` -> `extraction_status=low_quality`, sin fragmentos por defecto.
- `DocumentProcessing.unsupported` -> `extraction_status=unsupported`, sin fragmentos.
- `DocumentProcessing.failed` -> `extraction_status=failed`, sin fragmentos.
- `DocumentProcessing.skipped_duplicate` -> `extraction_status=skipped_duplicate`, sin fragmentos.

## OBSERVABILIDAD OBLIGATORIA

Eventos minimos:

- `ctx_hist_docproc_result_received`
- `ctx_hist_doc_quality_rejected`
- `ctx_hist_fragment_persisted`
- `ctx_hist_fragment_skipped`
- `ctx_hist_status_updated`
- `ctx_hist_context_summary_updated`

Campos obligatorios:

- `requestId`
- `usuarioId`
- `operationId`
- `idRespuestaRadicado`
- `documentContextId`
- `docprocJobId`
- `ocrJobId` si aplica
- `officeJobId` si aplica
- `stableSourceId`
- `fragmentHash`
- `status`
- `errorCode`
- `durationMs`

## PRUEBAS OBLIGATORIAS

- Unit tests de mapper de estados.
- Unit tests de quality guard.
- Tests de persistencia de fragmentos con `stable_source_hash` y `fragment_hash` obligatorios.
- Tests de que no se persisten fragmentos corruptos.
- Tests de `pending_ocr`, `low_quality`, `unsupported`, `failed`, `skipped_duplicate`.
- Tests de eventos operativos.
- Build completo.
- Repository tests si se crean repositorios.

## E2E

E2E real con `id_respuesta_radicado=615` si esta disponible:

1. Ejecutar procesamiento completo desde Contexto Historico.
2. Verificar `ra_docproc_job`.
3. Verificar tabla especializada `ra_ocr_job` o `ra_office_job` segun documentos.
4. Verificar `ra_context_history_document_index`.
5. Verificar `ra_context_history_document_fragment` solo para documentos `ready` con texto valido.
6. Verificar que documentos `pending_ocr`, `low_quality`, `unsupported`, `failed` o `skipped_duplicate` no tengan fragmentos nuevos.
7. Verificar eventos.

Consultas SQL de evidencia deben quedar en documentacion.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Crear carpeta tecnica:

`Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-000-resumen-del-asunto/02-persistencia-estados-fragmentos-docproc/`

Documentar:

- Tablas afectadas.
- Mapeo de estados.
- Politica de calidad textual.
- Politica de fragmentos.
- Eventos.
- Consultas SQL para validar resultados.
- Riesgos residuales.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO

Actualizar documentos de SCRUM-297/SCRUM-299 o documentacion vigente de Contexto Historico que describa persistencia directa desde OCR/Office sin Document Processing.

## CRITERIOS DE ACEPTACION

- Estados mapeados correctamente.
- Fragmentos corruptos no se indexan.
- Hashes obligatorios se generan.
- Eventos quedan registrados.
- E2E real deja evidencia SQL.