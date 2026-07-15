# Prompt 15 - Auditoria de snapshots y drift de configuracion de Contexto Historico

## ROL ESPERADO

Actua como arquitecto senior backend, especializado en auditoria, trazabilidad, drift de configuracion, diagnostico post mortem y APIs administrativas seguras.

## CONTEXTO

Cada job OCR u Office puede conservar un snapshot de configuracion seleccionada (`SelectedConfigJson`) con `UsedFallback`, `FallbackReason`, perfil, engine y parametros efectivos. Esto permite auditar con que configuracion se proceso un documento. Falta una API administrativa para consultar snapshots, detectar drift entre configuracion historica y actual, y explicar fallos por cambios de perfil o fallback.

## OBJETIVO

Implementar APIs administrativas de auditoria de snapshots de configuracion, fallback y drift entre configuracion actual, configuracion DB y configuracion historica aplicada a jobs.

## ENDPOINTS PROPUESTOS

```text
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/snapshots
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/snapshots/{processorType}/{jobId}
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/drift
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/drift/operation/{operationId}
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/fallbacks
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/auditoria
```

## CASOS DE USO

Responder:

- que configuracion se uso para un `operationId`;
- que perfil OCR/Office se aplico a un job;
- si se uso fallback;
- por que se uso fallback;
- que cambio entre el snapshot historico y la configuracion actual;
- si un fallo coincide con cambio de engine/perfil;
- que documentos fueron procesados con configuracion obsoleta;
- que jobs deben revisarse luego de corregir una configuracion.

## DATOS A CONSULTAR

Cubrir:

- `ra_ocr_job.SelectedConfigJson`;
- `ra_office_job.SelectedConfigJson`;
- `ra_docproc_job`;
- `ra_docproc_event`;
- `ra_context_history_document_index`;
- `ra_context_history_context_events`;
- perfiles/motores OCR actuales;
- perfiles/motores Office actuales.

## RESPUESTA SANITIZADA

El snapshot debe normalizarse antes de responder:

- incluir perfil, engine, provider, extension, limites, flags y fallback;
- enmascarar rutas;
- omitir secrets;
- no devolver JSON raw si contiene datos sensibles;
- incluir hash/fingerprint del snapshot;
- incluir diferencias contra configuracion actual.

## CONTRATOS DTO

Crear:

- `RespuestaHistoricalConfigSnapshotSearchRequestDto`;
- `RespuestaHistoricalConfigSnapshotSummaryDto`;
- `RespuestaHistoricalConfigSnapshotDetailDto`;
- `RespuestaHistoricalConfigDriftDto`;
- `RespuestaHistoricalConfigDriftFieldDto`;
- `RespuestaHistoricalConfigFallbackSummaryDto`;
- `RespuestaHistoricalConfigAuditTrailDto`.

## VALIDACIONES

Detectar:

- snapshot ausente;
- snapshot invalido o no parseable;
- snapshot con campos sensibles;
- fallback recurrente;
- drift critico en provider, timeout, extension soportada, policy de artefactos o umbral de calidad;
- jobs fallidos con configuracion actualmente corregida;
- jobs exitosos con configuracion obsoleta.

## CRITERIOS DE ACEPTACION

- Se puede auditar por `operationId`, `jobId`, `processorType`, `profileKey`, `usedFallback`, fechas y estado.
- La comparacion de drift es deterministica.
- No retorna rutas fisicas ni secrets.
- Incluye severidad de drift.
- Incluye recomendaciones operativas sanitizadas.
- Permite E2E real con datos de SCRUM usando JWT y DB reales.

## ANEXO OPSXJ OBLIGATORIO

Rutas canonicas por repo:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`

DI obligatorio:

- Usar extension method modular.
- `Program.cs` debe limitarse a `builder.Services.Add<Modulo>(builder.Configuration)`.
- Prohibido registrar servicios uno a uno en `Program.cs`.

Documentacion tecnica obligatoria:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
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
```

Documentar funciones, parametros, retorno y errores. Si el cambio es FIX, actualizacion, refactor o deuda tecnica, ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra.

## PRUEBAS OBLIGATORIAS

Ejecutar y reportar comandos exactos de build, unit tests, pruebas focales, contract tests, DI tests, repository tests y E2E real en `Tools/e2e-agent/` o justificacion formal si no aplica.

Observabilidad y sanitizacion obligatorias:

- Incluir `requestId`, `usuarioId`, `durationMs`, `errorCode`, `metaStatus`, `Code` y `UserMessage`.
- No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

## ENTREGABLE FINAL

Reportar archivos modificados, contratos API, documentacion tecnica, pruebas ejecutadas, evidencia E2E, riesgos residuales y estado de `opsxj prompt-review`.

## RESTRICCIONES CRITICAS COMPLEMENTARIAS

- Todo controller nuevo debe usar `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI con request, response success/error y codigos HTTP.
- Controller sin SQL, no acceso directo a repositories desde controller y delegar a service/use case.
- API critica debe usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, Tests y `Sanitizacion`.
- Repository debe usar `DapperCrudEngine` + `QueryOptions`.
