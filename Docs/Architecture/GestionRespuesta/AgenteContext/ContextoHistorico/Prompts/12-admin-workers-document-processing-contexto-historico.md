# Prompt 12 - Administracion de workers DocumentProcessing de Contexto Historico

## ROL ESPERADO

Actua como arquitecto senior backend, especializado en workers, colas internas, procesamiento asincrono, observabilidad y control operacional seguro.

## CONTEXTO

Contexto Historico usa `DocumentProcessing` para procesar OCR y Office de forma asincrona. Los workers tienen configuracion administrativa en entorno: `Enabled`, `DefaultDbAlias`, `WorkerUser`, `PollIntervalSeconds` y `MaxBatchSize`. Actualmente se puede consultar estado de indexacion, pero no existe una API clara para consultar salud, configuracion efectiva y backlog de workers OCR/Office.

## OBJETIVO

Implementar APIs administrativas de consulta para health, configuracion efectiva y capacidad de workers. La mutacion runtime de workers debe quedar fuera del alcance inicial salvo aprobacion explicita.

## ENDPOINTS PROPUESTOS

```text
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/workers
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/workers/ocr
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/workers/office
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/workers/backlog
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/workers/health
```

## CAMPOS ADMINISTRATIVOS

Cubrir para cada worker:

- `enabled`;
- `defaultDbAlias`;
- `workerUser`;
- `pollIntervalSeconds`;
- `maxBatchSize`;
- `processorType`;
- `lastObservedJobAt`;
- `queuedCount`;
- `processingCount`;
- `failedCount`;
- `retryPendingCount`;
- `oldestQueuedAgeSeconds`;
- `capacityStatus`;
- `configurationSource`;
- `warnings`.

## REGLAS

- No exponer connection strings.
- No exponer token ni credenciales de worker.
- `workerUser` debe sanitizarse si contiene dominio o identificador sensible.
- `defaultDbAlias` puede exponerse solo si ya es claim/alias operacional permitido.
- No crear endpoint de activar/desactivar workers en esta fase.
- Si se propone mutacion futura, debe requerir feature flag, auditoria, `reason`, `force` y validacion de impacto.

## DIAGNOSTICOS OBLIGATORIOS

Reportar:

- worker deshabilitado con jobs pendientes;
- worker habilitado sin alias;
- `MaxBatchSize` fuera de rango recomendado;
- `PollIntervalSeconds` demasiado bajo o alto;
- backlog creciente;
- jobs en `processing` demasiado antiguos;
- mismatch entre perfil OCR/Office activo y jobs pendientes;
- fallback de configuracion activo.

## CONTRATOS DTO

Crear:

- `RespuestaHistoricalWorkersSummaryDto`;
- `RespuestaHistoricalWorkerStatusDto`;
- `RespuestaHistoricalWorkerBacklogDto`;
- `RespuestaHistoricalWorkerHealthDto`;
- `RespuestaHistoricalWorkerWarningDto`.

## CRITERIOS DE ACEPTACION

- Endpoints son solo lectura.
- Respuestas usan `AppResponses<T>`.
- Incluyen `requestId`, `usuarioId`, `durationMs`, `metaStatus`.
- Backlog se calcula con queries parametrizadas.
- No se retorna contenido documental ni paths internos.
- Se documenta matriz de estados y acciones recomendadas.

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
