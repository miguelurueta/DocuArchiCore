# Prompt 03 - Contexto Historico E2E real, permisos y cierre documental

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

Pruebas obligatorias: build, unit, focal, contract si hay API/DTO, DI si hay registros, repository si hay repositorios, E2E real en `Tools/e2e-agent/`.

Observabilidad: incluir `requestId`, `usuarioId`, `operationId`, `stableSourceId`, `durationMs`, `errorCode`, `metaStatus`, `Code`, `UserMessage`. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

Documentacion tecnica obligatoria en:

`Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-000-resumen-del-asunto/03-e2e-real-cierre-contexto-historico-docproc/`

## ROL ESPERADO

Arquitecto senior de validacion E2E, seguridad por permisos reales y cierre documental enterprise.

## CONTEXTO

Depende de los prompts:

- `01-contexto-historico-adaptador-consumo-docproc.md`
- `02-contexto-historico-persistencia-estados-fragmentos.md`

El sistema debe demostrar que Contexto Historico procesa documentos reales usando `IDocumentProcessingService`, no mocks ni permisos hardcodeados.

## OBJETIVO

Ejecutar y documentar una prueba E2E real del flujo completo Contexto Historico -> Document Processing -> OCR/Office/PDF_TEXT -> persistencia `ra_context_history_*`.

Debe dejar evidencia operativa suficiente para diagnosticar documentos listos, pendientes OCR, baja calidad, no soportados, fallidos y duplicados.

## RESTRICCIONES CRITICAS

- No marcar E2E como exitoso sin evidencia SQL.
- No usar permisos hardcodeados.
- No modificar JWT manualmente para simular claims inexistentes.
- No ocultar documentos fallidos.
- No borrar datos productivos sin autorizacion explicita.
- No registrar contenido documental completo en logs o documentacion.
- No cerrar si el flujo no valida al menos un documento real almacenado.

## ESTRUCTURA AFECTADA

- `Tools/e2e-agent/` para prueba E2E real.
- Servicios Contexto Historico de extraccion documental.
- `IDocumentProcessingService`.
- Tablas `ra_docproc_*`, `ra_ocr_*`, `ra_office_*`, `ra_context_history_*`.
- Documentacion tecnica del SCRUM.

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

No crear nuevos servicios salvo ajustes de cierre. Usar los componentes implementados por prompts 01 y 02.

Si se requiere helper de prueba, ubicarlo bajo ruta de pruebas o fixtures, no en servicios productivos.

## REPOSITORIOS

Repos esperados:

- `D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api`
- `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services`
- `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs`
- `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models`
- `D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore`

## FLUJO OFICIAL

1. Iniciar API con configuracion real.
2. Obtener JWT por inicio de sesion real ya usado por pruebas existentes.
3. Validar claims/permisos reales requeridos para Contexto Historico y Document Processing.
4. Ejecutar flujo para `id_respuesta_radicado=615` si existe.
5. Si `615` no existe, seleccionar un `id_respuesta_radicado` real y documentar criterio.
6. Procesar documentos principales y anexos.
7. Verificar routing a OCR/Office/PDF_TEXT/UNSUPPORTED.
8. Verificar persistencia especializada y persistencia Contexto Historico.
9. Generar reporte operativo de estados.
10. Documentar comandos, SQL, resultados y riesgos.

## PERMISOS REALES OBLIGATORIOS

La prueba debe usar JWT real y claims configurados en el sistema. Debe documentar:

- Usuario usado.
- Claims presentes relevantes.
- Permisos requeridos.
- Resultado cuando falta permiso.

No se permite bypass por bandera temporal ni claim inventado. Si faltan permisos, el resultado correcto es documentar bloqueo y SQL/configuracion requerida.

Permisos esperados a validar segun implementacion:

- permiso de consumo Document Processing.
- permiso de consulta estado/artefactos.
- permiso funcional de Contexto Historico.
- permiso operativo si se ejecuta reproceso/rango.

## OBSERVABILIDAD OBLIGATORIA

La evidencia debe correlacionar:

- `operationId`
- `requestId`
- `usuarioId`
- `idRespuestaRadicado`
- `stableSourceId`
- `docprocJobId`
- `ocrJobId` si aplica
- `officeJobId` si aplica
- `documentContextId`
- estado final.

Eventos esperados:

- `ctx_hist_docproc_request_created`
- `docproc_processor_selected`
- `docproc_processor_completed` o `docproc_processor_failed`
- `ctx_hist_status_updated`
- `ctx_hist_fragment_persisted` cuando aplique
- `ctx_hist_doc_quality_rejected` cuando aplique

## PRUEBAS OBLIGATORIAS

Ejecutar y reportar comandos exactos:

- `dotnet build` del API.
- Tests focales de Contexto Historico y Document Processing.
- Tests DI.
- Contract tests si se exponen o cambian DTO/API.
- E2E real con `Tools/e2e-agent/`.
- Consultas SQL de evidencia.

## E2E

Casos minimos:

1. `stored-document` real desde Contexto Historico con `id_respuesta_radicado=615` o fixture real documentado.
2. Documento PDF/imagen que vaya a OCR o quede `pending_ocr/low_quality` con causa real.
3. Documento Office que vaya a Office Extraction si existe en el fixture.
4. Documento `unsupported` si existe o fixture controlado.
5. Duplicado fisico con `skipped_duplicate` si el conjunto lo presenta.
6. Caso de permiso insuficiente con JWT real si el ambiente permite usuario sin permiso.

Evidencia SQL minima:

```sql
SELECT * FROM ra_docproc_job WHERE operation_id = '<operationId>';
SELECT * FROM ra_docproc_artifact WHERE docproc_job_id IN (...);
SELECT * FROM ra_ocr_job WHERE operation_id = '<operationId>';
SELECT * FROM ra_office_job WHERE operation_id = '<operationId>';
SELECT * FROM ra_context_history_document_index WHERE id_respuesta_radicado = 615;
SELECT * FROM ra_context_history_document_fragment WHERE document_context_id IN (...);
SELECT * FROM ra_context_history_context_event WHERE operation_id = '<operationId>';
```

Ajustar nombres de columnas si el esquema final difiere; documentar el ajuste.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Crear carpeta tecnica:

`Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-000-resumen-del-asunto/03-e2e-real-cierre-contexto-historico-docproc/`

Debe incluir:

- Resumen ejecutivo.
- Alcance probado.
- Datos de prueba.
- Usuario/JWT/claims sin exponer token.
- Comandos ejecutados.
- SQL de evidencia.
- Resultados por documento.
- Matriz de estados.
- Logs relevantes sanitizados.
- Riesgos residuales.
- Pendientes reales.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO

Actualizar:

- Documentacion vigente de Contexto Historico.
- `Docs/Architecture/ServicioDocumentProcessing/README.md`.
- `Docs/Architecture/ServicioDocumentProcessing/IntegracionContextoHistorico/README.md`.
- Documentos de OCR/Office si el E2E evidencia decisiones nuevas de routing o estados.

## CRITERIOS DE ACEPTACION

- E2E real ejecutado con JWT real.
- Evidencia SQL completa.
- Tablas `ra_docproc_*` y `ra_context_history_*` correlacionadas.
- Estados fallidos/no soportados se reportan, no se ocultan.
- Documentacion tecnica completa.
- No quedan llamadas nuevas directas desde Contexto Historico a OCR/Office como orquestacion principal.