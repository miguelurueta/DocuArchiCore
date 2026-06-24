## Context

- Jira issue key: SCRUM-293
- Jira summary: AGENTE-RESP-CONTEXT-HISTORY-API-INDEX
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-293

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 09 - API operativa de indexacion del contexto historico ROL ESPERADO Actua como arquitecto senior .NET/C# especializado en APIs administrativas, workers batch, consistencia eventual, seguridad operacional y observabilidad enterprise. Debes implementar una superficie HTTP interna para operar la construccion del contexto historico sin mezclarla con la API de consulta para agentes. CONTEXTO El contexto historico de respuestas se construye mediante: backfill inicial; indexacion incremental; reconciliacion de ventanas antiguas; reindexacion puntual; reintento de fallidos; monitoreo de estado/checkpoints. La API de consulta para tool-calling ya esta definida como: POST api/GestionCorrespondencia/respuestas/contexto-historico Esa API es solo lectura y no debe iniciar procesos de construccion. Las APIs de este prompt son administrativas internas: api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/* No son tools del agente redactor y no deben ser expuestas como herramientas de IA. OBJETIVO Implementar APIs administrativas internas para: iniciar o reanudar backfill; reindexar una respuesta especifica; reconciliar una ventana; consultar estado operativo de indexacion; reintentar registros fallidos. Estas APIs deben disparar o coordinar servicios/use cases existentes de backfill, incremental, reconciliacion y gobierno. No deben contener logica pesada en controller. RESTRICCIONES CRITICAS No exponer estas APIs como tools del agente. No invocarlas desde el agente redactor. No ejecutarlas desde la API de consulta POST api/GestionCorrespondencia/respuestas/contexto-historico . No hacer procesamiento masivo sin limites. No hacer scans completos sin rango, limite o autorizacion explicita. No devolver texto documental completo. No devolver bytes. No devolver paths fisicos. No devolver URLs temporales. No loguear contenido documental, SQL sensible, tokens, passwords ni connection strings. No poner SQL en controller. No acceder directo a repositorios desde controller. No introducir Entity Framework. No aceptar force=true sin reason . No avanzar checkpoint si falla un lote completo. No borrar contexto historico sin politica de retencion aprobada. ESTRUCTURA AFECTADA Rutas canonicas enterprise que deben respetarse: DocuArchi.Api/Controllers/<Dominio>/<Componente>/ MiApp.DTOs/DTOs/<Dominio>/<Componente>/ MiApp.Models/Models/<Dominio>/<Componente>/ MiApp.Services/Service/<Dominio>/<Componente>/ MiApp.Repository/Repositorio/<Dominio>/<Componente>/ Tools/e2e-agent/ Para este cambio: <Dominio> : GestionCorrespondencia <Componente> : GestionRespuesta/AgentContext Controller: DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextIndexacionController.cs Debe usar [ApiController] . Debe usar [Authorize] . Debe retornar AppResponses<T> . Debe tener Swagger/OpenAPI con request, response, codigos HTTP y ejemplos sanitizados. Debe validar claims, permisos, limites y shape del request. Debe delegar toda logica a service/use case. Regla obligatoria de frontera: no SQL, no acceso directo a repositorios y delegar a service/use case. Prohibido SQL en controller. Prohibido acceder directamente a repositorios desde controller. Prohibido ejecutar backfill, reindexacion o reconciliacion directamente en controller. Services/use cases esperados: MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/Indexacion/IRespuestaHistoricalContextIndexacionAdminService.cs MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/Indexacion/RespuestaHistoricalContextIndexacionAdminService.cs MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/Backfill/IRespuestaHistoricalBackfillService.cs MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/Incremental/IRespuestaHistoricalIncrementalService.cs MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/Governance/IRespuestaHistoricalContextGovernanceService.cs DTOs: RespuestaHistoricalBackfillRequestDto RespuestaHistoricalReindexRequestDto RespuestaHistoricalReconcileRequestDto RespuestaHistoricalRetryFailedRequestDto RespuestaHistoricalIndexacionOperationResponseDto RespuestaHistoricalIndexacionStatusResponseDto Repository: MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ usar IDapperCrudEngine , DapperCrudEngine y QueryOptions ; consultas parametrizadas; sin Entity Framework. Repositorio operativo obligatorio: IRespuestaHistoricalIndexOperationRepository RespuestaHistoricalIndexOperationRepository Tabla operativa obligatoria: ra_context_history_index_operation Relacion con eventos: ra_context_history_context_events.operation_id debe referenciar logicamente la ejecucion operativa. Los eventos detallan pasos/errores; ra_context_history_index_operation resume la ejecucion completa. ENDPOINTS OBLIGATORIOS 1. Backfill POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/backfill Request: {
  "desdeIdRespuestaRadicado": 0,
  "hastaIdRespuestaRadicado": 0,
  "batchSize": 500,
  "tramiteDocumento": "ACCION_TUTELA_SALUD",
  "force": false,
  "dryRun": false,
  "reason": "Backfill inicial controlado"
} Reglas: batchSize debe tener maximo interno. Si no se informa rango, debe usar checkpoint. force=true exige reason . dryRun=true no debe persistir cambios ni avanzar checkpoint. Debe retornar accepted si queda encolado o completed si se ejecuta sincronico con limite bajo aprobado. 2. Reindexar POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reindexar Request: {
  "idRespuestaRadicado": 88012,
  "force": true,
  "includeDocuments": true,
  "includeAttachments": true,
  "reason": "Cambio de documento o version de extractor"
} Reglas: idRespuestaRadicado es obligatorio. Debe invalidar o actualizar contexto previo de forma auditable. Debe recalcular source_hash y content_hash . Debe registrar evento reindexed . No debe borrar eventos anteriores. 3. Reconciliar POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reconciliar Request: {
  "desde": "2026-01-01T00:00:00Z",
  "hasta": "2026-06-21T23:59:59Z",
  "desdeIdRespuestaRadicado": 0,
  "hastaIdRespuestaRadicado": 0,
  "maxRegistros": 10000,
  "dryRun": true,
  "reason": "Reconciliacion programada"
} Reglas: Debe exigir ventana temporal o rango de IDs. maxRegistros debe tener maximo interno. dryRun=true debe reportar diferencias sin modificar read model. Debe marcar stale cuando detecte cambios confirmados y dryRun=false . Debe encolar o disparar reindexacion de diferencias segun configuracion. 4. Estado GET api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/estado Debe retornar: ultimo checkpoint; modo actual: by_id , by_updated_at , reconciliation ; capacidad: insert_only , updated_at_incremental , reconciliation ; operaciones recientes; pendientes; fallidos; stale ; lag de indexacion; errores recientes sanitizados; duracion promedio por lote. 5. Reintentar fallidos POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reintentar-fallidos Request: {
  "maxRegistros": 500,
  "errorCode": "DOCUMENT_EXTRACTION_FAILED",
  "force": false,
  "reason": "Reintento operativo controlado"
} Reglas: Debe reprocesar solo errores recuperables, salvo force=true . force=true exige reason . Debe respetar limite de reintentos por registro. Debe preservar historial de errores. Debe registrar evento retry_failed . CONTRATO DE RESPUESTA COMUN Todas las operaciones mutables deben retornar una estructura equivalente: {
  "requestId": "uuid",
  "operationId": "ctx-hist-index-20260621-0001",
  "status": "accepted|running|completed|failed|rejected",
  "mode": "backfill|reindex|reconciliation|retry_failed|status",
  "dryRun": false,
  "force": false,
  "processed": 0,
  "skipped": 0,
  "failed": 0,
  "stale": 0,
  "checkpoint": {
    "previous": "string",
    "current": "string"
  },
  "warnings": [],
  "errors": []
} No incluir texto documental completo ni fragmentos en estas respuestas. FLUJO OFICIAL RespuestaHistoricalContextIndexacionController
  -> valida [Authorize]
  -> valida rol/permiso tecnico
  -> valida claims defaulalias y usuarioid
  -> valida request, limites, force/reason y rangos
  -> genera requestId/operationId
  -> delega a IndexacionAdminService
     -> coordina BackfillService / IncrementalService / GovernanceService
     -> persiste ra_context_history_index_operation
     -> persiste eventos/checkpoints asociados
     -> retorna resultado operativo sanitizado
  -> responde AppResponses<T> FRONTERA DE CONTROLLER El controller administrativo solo puede: recibir request; validar autenticacion/autorizacion; validar claims requeridos; validar DTO y limites; construir requestId / operationId si el patron local lo permite; llamar service/use case; mapear respuesta a AppResponses<T> . El controller administrativo no puede: ejecutar SQL; instanciar repositorios; acceder a IDapperCrudEngine ; abrir documentos; extraer texto; manipular checkpoints directamente; decidir reglas de reintento; construir fragmentos/resumenes; ejecutar loops batch. Toda logica operativa debe vivir en services/use cases y toda lectura/escritura debe pasar por repositorios. SEGURIDAD OBLIGATORIA [Authorize] . Rol/permiso tecnico explicito. Validacion de defaulalias . Validacion de usuarioid . Auditoria de usuario, alias, endpoint, requestId, operationId y reason. Rate limit o throttle si la infraestructura lo soporta. Bloqueo o rechazo de operaciones concurrentes incompatibles. Sanitizacion de errores con ErrorCatalog , ErrorDescriptor , ErrorResponseFactory y Sanitizacion . OBSERVABILIDAD OBLIGATORIA Logs/eventos: operationId . persistencia de la operacion en ra_context_history_index_operation . requestId o correlationId . usuarioId . defaultDbAlias . endpoint operativo. modo. dryRun . force . reason . rango solicitado. registros solicitados/procesados/omitidos/fallidos. checkpoint anterior/nuevo. durationMs . errorCode . metaStatus . No loguear: contenido documental. texto extraido completo. bytes. paths fisicos. URLs temporales. tokens. passwords. connection strings. SQL sensible. PRUEBAS OBLIGATORIAS Controller: rechaza sin [Authorize] . rechaza sin rol/permiso tecnico. rechaza sin defaulalias . rechaza sin usuarioid . rechaza force=true sin reason . valida limites de batchSize y maxRegistros . no contiene SQL ni acceso directo a repositorios. retorna AppResponses<T> . Service: backfill usa checkpoint si no hay rango. backfill dryRun no persiste ni avanza checkpoint. reindexar exige idRespuestaRadicado . reindexar registra evento reindexed . reconciliar exige ventana o rango. reconciliar dryRun no marca stale . reconciliar dryRun=false marca stale cuando detecta cambio. estado retorna checkpoint, pendientes, fallidos, stale y lag. reintentar fallidos respeta limite y errores recuperables. no retorna texto documental completo. Repository: usa IDapperCrudEngine , DapperCrudEngine y QueryOptions . consultas parametrizadas. persiste y consulta ra_context_history_index_operation . asocia eventos detallados mediante operation_id . eventos/checkpoints persistidos correctamente. Pruebas de impacto obligatorias: Ejecutar dotnet build del proyecto/solucion impactada. Ejecutar pruebas unitarias relacionadas. Ejecutar prueba focal del controller/service/repository. Ejecutar prueba focal de seguridad/autorizacion. Si algun test existente falla por causa no relacionada, reportarlo con evidencia. E2E En Tools/e2e-agent crear o extender escenarios: Backfill administrativo: dataset simulado; llamar endpoint de backfill con limite bajo; verificar operationId , checkpoint y ausencia de contenido documental. Reindexacion puntual: preparar respuesta indexada; llamar reindexar; verificar evento reindexed . Reconciliacion: alterar fuente simulada; ejecutar dryRun ; verificar que reporta diferencia sin modificar; ejecutar sin dryRun ; verificar stale o reindexacion encolada. Estado: consultar estado; validar checkpoint, pendientes, fallidos y lag. Reintento de fallidos: preparar fallido recuperable; llamar reintentar; verificar intento auditado. Seguridad: usuario sin rol tecnico recibe rechazo. no hay bytes, paths, URLs temporales ni texto documental completo. DOCUMENTACION TECNICA OBLIGATORIA Ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra la documentacion canonica. Crear o actualizar: Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/01-Resumen.md Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/02-Cambios-Tecnicos.md Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/05-Pruebas.md Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/05-Contratos-Api.md Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/06-Documento-Tecnico-Frontend.md Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/Diagramas/01-Casos-De-Uso.md Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/Diagramas/02-Secuencia.md Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/Diagramas/03-Estados.md Docs/<Dominio>/<Componente>/ContextoHistorico/SCRUM-000-resumen-del-asunto/Diagramas/04-Clases.md Docs/GestionCorrespondencia/Respuestas/AgentContext/ContextoHistorico/API-Operativa-Indexacion-Contexto-Historico.md Debe incluir: endpoints administrativos; Swagger/OpenAPI esperado; auth/roles/claims; request/response; codigos HTTP; limites; errores; funciones, parametros, retorno y errores de cada controller/service/repository creado o modificado; operacion concurrente; auditoria; diferencia frente a API de consulta tool-calling; pruebas ejecutadas; riesgos residuales. CRITERIOS DE ACEPTACION Existen endpoints administrativos bajo contexto-historico/indexacion/* . La API de consulta POST api/GestionCorrespondencia/respuestas/contexto-historico sigue siendo solo lectura. Las APIs administrativas no son tools del agente. Los controllers usan [ApiController] , [Authorize] , Swagger/OpenAPI y AppResponses<T> . Los controllers cumplen la frontera: no SQL, no acceso directo a repositorios y delegar a service/use case. Se exige rol/permiso tecnico. Se validan defaulalias y usuarioid . force=true exige reason . Cada ejecucion administrativa crea o actualiza ra_context_history_index_operation . Backfill respeta checkpoint, rango y limites. Reindexacion puntual registra evento reindexed . Reconciliacion soporta dryRun y no modifica en ese modo. Estado operativo no expone contenido documental. Reintento de fallidos respeta limite y politica de recuperabilidad. No se devuelven bytes, paths fisicos, URLs temporales ni texto documental completo. No hay SQL ni acceso directo a repositorios en controllers. Los repositorios usan IDapperCrudEngine , DapperCrudEngine y QueryOptions . Las consultas quedan parametrizadas y no se introduce Entity Framework. Los errores usan ErrorCatalog , ErrorDescriptor , ErrorResponseFactory , Sanitizacion , requestId , Code y UserMessage . La observabilidad incluye operationId , requestId , usuarioId , durationMs , errorCode y metaStatus . Pasan build, unit tests, pruebas focales y E2E. ENTREGABLE FINAL Entregar: Archivos creados/modificados. Contratos finales de APIs administrativas. Resumen de seguridad/autorizacion. Resumen de observabilidad. Resultado de dotnet build . Resultado de pruebas unitarias, focales y E2E. Ruta de documentacion tecnica actualizada. Riesgos residuales.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-293-agente-resp-context-history-api-index.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/386

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO contracts build and focal tests pass |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs | DapperCrudEngine/QueryOptions boundary preserved |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | Admin orchestration tests pass |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services, MiApp.Repository | Controller and DI build pass |
| 5 | DocuArchiCore | final_integration | full_reconstruct | all implementation PRs | OpenSpec review approved, tasks complete, validation evidence recorded, PR merged manually |
