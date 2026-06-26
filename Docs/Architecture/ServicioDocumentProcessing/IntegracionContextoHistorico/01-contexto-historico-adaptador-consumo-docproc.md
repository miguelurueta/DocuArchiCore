# Prompt 01 - Contexto Historico adaptador de consumo Document Processing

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

Si crea/modifica API/controller debe exigir `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, controller sin SQL, no acceso directo a repositories desde controller, delegar a service/use case, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, sanitizacion, `requestId`, `usuarioId`, `errorCode`, `metaStatus`, `Code`, `UserMessage`.

Repository: usar `DapperCrudEngine`, `QueryOptions`, prohibir Entity Framework y SQL concatenado.

DI: usar extension method modular. Program.cs debe limitarse a una llamada de alto nivel, por ejemplo `builder.Services.Add<Modulo>(builder.Configuration)`. Prohibido registrar servicios uno a uno en Program.cs.

Documentacion tecnica obligatoria en:

`Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-000-resumen-del-asunto/01-integracion-contexto-historico-docproc/`

Archivos minimos:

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

## ROL ESPERADO

Arquitecto senior backend especializado en integracion incremental de servicios legados con un orquestador documental reutilizable.

## CONTEXTO

Existe un flujo actual de Contexto Historico en:

`MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/`

En esa ruta existen servicios dedicados actuales, entre ellos:

- `IRespuestaHistoricalDocumentExtractionService`
- `IRespuestaHistoricalDocumentExtractionAdminService`
- subcarpeta `Ocr/`
- subcarpeta `Office/`

La nueva arquitectura define `IDocumentProcessingService` como punto unico de consumo para OCR, Office, PDF_TEXT y UNSUPPORTED. Los servicios OCR/Office existentes no deben duplicarse; deben reutilizarse como motores internos o quedar detras de adapters.

## OBJETIVO

Adaptar el servicio de extraccion documental de Contexto Historico para consumir `IDocumentProcessingService` sin romper el contrato funcional actual de indexacion historica.

El resultado esperado es que Contexto Historico resuelva documentos de su dominio, construya solicitudes `stored-document` o `physical-path` internas, invoque Document Processing y reciba un resultado normalizado.

## RESTRICCIONES CRITICAS

- No crear un segundo OCR ni un segundo Office extractor paralelo.
- No eliminar los servicios actuales hasta tener compatibilidad y pruebas E2E reales.
- No invocar OCR/Office directamente desde nuevos flujos de Contexto Historico.
- No obligar a subir nuevamente documentos ya almacenados.
- No exponer rutas fisicas por API publica.
- No usar permisos hardcodeados.
- No indexar texto corrupto.
- No cambiar el flujo funcional de descubrimiento de documentos de Contexto Historico sin evidencia.
- No crear nuevos archivos sueltos en la raiz de `DocumentExtraction/`; usar subcarpeta especializada `DocumentProcessing/` o equivalente.

## ESTRUCTURA AFECTADA

Servicios actuales:

- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/IRespuestaHistoricalDocumentExtractionService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/IRespuestaHistoricalDocumentExtractionAdminService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/Ocr/`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/Office/`

Nueva subestructura esperada:

- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/DocumentProcessing/`
- `DocumentExtraction/DocumentProcessing/Adapters/`
- `DocumentExtraction/DocumentProcessing/Mappers/`
- `DocumentExtraction/DocumentProcessing/Requests/`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Crear o adaptar componentes con nombres equivalentes a:

- `IRespuestaHistoricalDocumentProcessingAdapter`
- `RespuestaHistoricalDocumentProcessingAdapter`
- `RespuestaHistoricalDocumentProcessingRequestFactory`
- `RespuestaHistoricalDocumentProcessingResultMapper`

Estos componentes deben depender de `IDocumentProcessingService`, no de OCR/Office directamente.

## CONTRATOS INTERNOS ESPERADOS

Este prompt debe implementar una capa adaptadora incremental. Los nombres pueden ajustarse al patron real del repo, pero no se debe omitir la separacion entre factory, adapter y mapper.

### `IRespuestaHistoricalDocumentProcessingAdapter`

Responsabilidad: enviar documentos descubiertos por Contexto Historico hacia `IDocumentProcessingService` y devolver un resultado normalizado para el flujo historico.

Metodo esperado, ajustable al patron async real:

```csharp
Task<RespuestaHistoricalDocumentProcessingResult> ProcessAsync(RespuestaHistoricalDocumentProcessingRequest request, CancellationToken cancellationToken);
```

### `RespuestaHistoricalDocumentProcessingRequest`

Campos minimos:

- `long IdRespuestaRadicado`
- `long? IdAnexoRespuesta`
- `string OperationId`
- `string StableSourceId`
- `string SourceType`
- `string? Gabinete`
- `long? IdDocumento`
- `string? DefaultAlias`
- `string? SafePhysicalPath`
- `string? SourceKind`
- `int UsuarioId`
- `string RequestId`
- `Dictionary<string, string>? Metadata`

### `RespuestaHistoricalDocumentProcessingResult`

Campos minimos:

- `bool Success`
- `long IdRespuestaRadicado`
- `long? IdAnexoRespuesta`
- `string StableSourceId`
- `long? DocprocJobId`
- `string? ProcessorType`
- `long? ProcessorJobId`
- `string NormalizedStatus`
- `string? ErrorCode`
- `string? UserMessage`
- `IReadOnlyList<RespuestaHistoricalDocumentProcessingArtifactRef> Artifacts`

### `RespuestaHistoricalDocumentProcessingArtifactRef`

Campos minimos:

- `long? DocprocArtifactId`
- `string ArtifactType`
- `string? LogicalRef`
- `string? ArtifactHash`
- `ulong? SizeBytes`

## REQUEST FACTORY

`RespuestaHistoricalDocumentProcessingRequestFactory` debe construir requests desde el documento funcional descubierto por Contexto Historico.

Mapeo esperado:

- Documento en gabinete -> `sourceType = stored-document`.
- Documento con ruta interna validada -> `sourceType = physical-path`.
- `id_respuesta_radicado` siempre debe viajar en metadata.
- `id_anexo_respuesta` debe viajar cuando aplique.
- `gabinete`, `idDocumento` y `defaultAlias` deben viajar para `stored-document`.
- `stableSourceId` debe mantenerse compatible con el usado por Contexto Historico para deduplicacion.

Regla: Contexto Historico no debe decidir `processorType`; esa decision queda en Document Processing.

## MAPPER DE RESULTADOS

`RespuestaHistoricalDocumentProcessingResultMapper` debe mapear estados comunes hacia estados de Contexto Historico sin crear fragmentos falsos.

Mapeo minimo:

- `ready` -> `ready`
- `pending_dependency` -> `pending_ocr`
- `pending_ocr` -> `pending_ocr` si Document Processing conserva ese estado por compatibilidad
- `warning` -> `low_quality`
- `low_quality` -> `low_quality`
- `unsupported` -> `unsupported`
- `failed` -> `failed`
- `cancelled` -> `failed` o `cancelled` solo si el modelo historico lo soporta
- `skipped_duplicate` -> `skipped_duplicate`

Reglas:

- No indexar texto corrupto.
- No crear `ra_context_history_document_fragment` si el estado no es `ready` con texto util.
- No marcar contexto como totalmente indexado si existen documentos `pending_ocr`, `low_quality`, `unsupported` o `failed` sin politica documentada.
- Preservar `errorCode`, `UserMessage`, `docprocJobId`, `processorType`, `processorJobId` y `stableSourceId` para diagnostico.

## REFERENCIA CRUZADA Y PERSISTENCIA

La implementacion debe dejar trazabilidad entre Contexto Historico y Document Processing.

Opciones permitidas, en orden de preferencia:

1. Usar columnas existentes si ya hay lugar para metadata operativa.
2. Usar `metadata_json` existente si existe y es patron del repo.
3. Crear columna o tabla puente solo si no existe forma segura de persistir la referencia, con DDL MySQL 5.1 documentado.

Datos minimos a persistir o reportar:

- `id_respuesta_radicado`
- `id_anexo_respuesta` cuando aplique
- `stableSourceId`
- `docprocJobId`
- `processorType`
- `processorJobId`
- `operationId`
- `normalizedStatus`
- `errorCode`

Regla: no duplicar contenido documental ni almacenar texto completo en metadata de diagnostico.

## MODO COMPATIBILIDAD Y ROLLBACK

Esta integracion debe ser incremental.

Requisitos:

- Mantener contratos existentes de `IRespuestaHistoricalDocumentExtractionService`.
- No eliminar servicios actuales `Ocr/` ni `Office/` en este prompt.
- Permitir fallback operativo al flujo anterior si Document Processing no esta habilitado, solo si el repo ya maneja patron de feature flag/configuracion.
- Si se agrega feature flag, documentar nombre, default y riesgo.
- Rollback debe consistir en desactivar el adapter o volver al consumo anterior sin perder datos ya registrados.

No se permite borrar codigo historico probado como parte de este prompt.

## EVIDENCIA SQL OBLIGATORIA

El E2E debe documentar queries reales o equivalentes segun schema final:

```sql
SELECT *
FROM ra_docproc_job
WHERE operation_id = @operationId;
```

```sql
SELECT *
FROM ra_docproc_event
WHERE operation_id = @operationId
ORDER BY created_at;
```

```sql
SELECT *
FROM ra_docproc_artifact
WHERE docproc_job_id = @docprocJobId;
```

```sql
SELECT *
FROM ra_context_history_document_index
WHERE id_respuesta_radicado = @idRespuestaRadicado;
```

Si existen fragmentos listos:

```sql
SELECT *
FROM ra_context_history_document_fragment
WHERE document_context_id = @documentContextId
ORDER BY sequence;
```

Si el procesador especializado aplica, incluir query a `ra_ocr_job` o `ra_office_job` por `operationId` o relacion equivalente.
## REPOSITORIOS

Repos afectados esperados:

- `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services`
- `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs` si requiere DTOs internos compartidos.
- `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models` si requiere modelos de resultado.
- `D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore` para documentacion y OpenSpec.

## FLUJO OFICIAL

1. Contexto Historico recibe una operacion por `id_respuesta_radicado`, rango o reproceso.
2. El servicio actual conserva el descubrimiento funcional de documentos.
3. Por cada documento detectado construye `stableSourceId` estable.
4. Si el documento esta en gabinete, crea solicitud Document Processing `source=stored-document` con `gabinete`, `idDocumento`, `alias` y metadata funcional.
5. Si el flujo ya tiene ruta segura interna, crea solicitud `source=physical-path` solo para consumo interno.
6. Invoca `IDocumentProcessingService`.
7. Recibe estado normalizado: `ready`, `pending_ocr`, `low_quality`, `unsupported`, `failed`, `skipped_duplicate`.
8. Entrega el resultado al mapper de persistencia de Contexto Historico.
9. No decide OCR vs Office en Contexto Historico; esa decision queda en Document Processing.

## OBSERVABILIDAD OBLIGATORIA

Toda invocacion debe registrar, sin contenido documental:

- `requestId`
- `usuarioId`
- `operationId`
- `idRespuestaRadicado`
- `stableSourceId`
- `sourceType`
- `gabinete`
- `idDocumento`
- `processorType`
- `docprocJobId`
- `durationMs`
- `status`
- `errorCode`
- `metaStatus`
- `UserMessage`

Eventos minimos:

- `ctx_hist_docproc_request_created`
- `ctx_hist_docproc_submitted`
- `ctx_hist_docproc_completed`
- `ctx_hist_docproc_failed`
- `ctx_hist_docproc_mapping_started`

## PRUEBAS OBLIGATORIAS

- Build completo.
- Tests unitarios de `RequestFactory`.
- Tests de mapper de resultado Document Processing hacia modelo Contexto Historico.
- Tests de DI para validar `IDocumentProcessingService` y adapter.
- Tests focales para que Contexto Historico no invoque OCR/Office directamente en nuevo flujo.
- Tests de compatibilidad para los contratos existentes de `IRespuestaHistoricalDocumentExtractionService`.

## E2E

E2E real obligatorio con documento existente:

- `id_respuesta_radicado=615` como fixture principal si existe en el entorno.
- Debe procesar documentos de `CORRESPO` e `IMP03GESTIONTMP` si estan presentes.
- Debe validar que se crea job en `ra_docproc_job`.
- Debe validar que se crean eventos en `ra_docproc_event`.
- Debe validar que se reflejan artefactos en `ra_docproc_artifact` cuando aplique.
- Debe validar que el procesador especializado seleccionado sea OCR, OFFICE, PDF_TEXT o UNSUPPORTED segun tipo real.
- Debe validar tabla especializada `ra_ocr_job` o `ra_office_job` cuando aplique.
- Debe validar que Contexto Historico recibe resultado normalizado sin llamar OCR/Office directamente desde el nuevo flujo.
- Debe validar que documentos `low_quality`, `pending_ocr`, `unsupported` o `failed` no generan fragmentos falsos.
- Debe anexar evidencia SQL de Contexto Historico y Document Processing.

Si `615` no existe, usar otro `id_respuesta_radicado` real documentado en evidencia.

No cerrar la tarea si el E2E usa mocks, permisos hardcodeados o no pasa por `IDocumentProcessingService`.
## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar o crear:

- Carpeta tecnica del SCRUM en `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-000-resumen-del-asunto/01-integracion-contexto-historico-docproc/`.
- `Docs/Architecture/ServicioDocumentProcessing/README.md` con seccion de consumo interno Contexto Historico.
- `Docs/Architecture/ServicioDocumentProcessing/IntegracionContextoHistorico/README.md` si cambia la estrategia.

Documentar:

- Servicios modificados.
- Contrato interno usado con `IDocumentProcessingService`.
- Flujo anterior vs flujo nuevo.
- Riesgos de compatibilidad.
- Estrategia de rollback.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO

Buscar y actualizar documentos que indiquen que Contexto Historico invoca OCR u Office directamente como responsabilidad principal. Debe quedar claro que los servicios existentes son motores internos/adapters y que el consumidor funcional entra por Document Processing.

## CRITERIOS DE ACEPTACION

- Contexto Historico consume `IDocumentProcessingService`.
- No se duplican motores OCR/Office.
- Los contratos existentes no se rompen.
- Hay pruebas focales y DI.
- E2E real ejecutado o bloqueo documentado con causa tecnica concreta.