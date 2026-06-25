## Context

- Jira issue key: SCRUM-297
- Jira summary: AGENTE-RESP-CONTEXT-HISTORY-EXTRACCION-DOCUMENTAL
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-297

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 12 - Operacion de extraccion documental y E2E full pipeline del contexto historico ROL ESPERADO Actua como arquitecto senior .NET/C# especializado en APIs administrativas internas, workers batch, procesamiento documental, observabilidad operacional, seguridad de archivos y pruebas E2E reales para componentes usados por agentes de IA. Debes cerrar la brecha entre la indexacion documental ya existente y la disponibilidad real de fragmentos consumibles por el agente. No redisenes el componente completo: implementa la pieza operativa que toma documentos historicos pendientes, ejecuta extraccion documental controlada y deja evidencia verificable en BD. CONTEXTO El contexto historico de respuestas ya tiene piezas implementadas o documentadas: Persistencia/read model en tablas ra_context_history_* . Backfill/reindex/reconciliacion administrativa bajo contexto-historico/indexacion/* . Servicio interno IRespuestaHistoricalDocumentExtractionService para extraer texto, fragmentar y persistir estados. Pruebas unitarias del extractor. E2E live de indexacion que ya deja documentos en ra_context_history_document_index con extraction_status = pending . La brecha actual es operativa: ra_context_history_document_index.pending
  -> no hay endpoint/job operativo que invoque extraccion documental
  -> no se llenan ra_context_history_document_fragment
  -> fragment_count queda NULL/0
  -> el agente no recibe fragmentos historicos reales El caso real usado para validacion es ID_RESPUESTA_RADICADO = 615 , donde la indexacion detecta: documentos principales por IMP03GESTIONTMP.IDREGISTRORESP = 615 ; documentos relacionados por CORRESPO.ENLASE = RADICADO ; anexos de respuesta existentes; filas pendientes en ra_context_history_document_index . La extraccion documental debe operar sobre stable_source_id , no sobre paths fisicos ni URLs. OBJETIVO Implementar una operacion administrativa interna, invocable por API o worker, que ejecute la extraccion documental para documentos historicos pendientes y permita correr una E2E real de todas las fases: backfill/reindex de una respuesta; descubrimiento documental; extraccion de documentos pendientes; fragmentacion; persistencia de fragmentos; consulta de contexto para el agente con trazabilidad por stableSourceId y fragmentId ; evidencia SQL y logs sin exponer contenido sensible. La implementacion debe reutilizar IRespuestaHistoricalDocumentExtractionService ; no debe duplicar logica de extraccion en controllers ni repositorios. FUERA DE ALCANCE No implementar OCR. No implementar embeddings ni busqueda vectorial. No cambiar el contrato publico de consulta del agente salvo que exista defecto bloqueante. No cambiar el diseno base de tablas, salvo que falte un indice o campo estrictamente necesario y se documente SQL. No redisenar permisos globales. No exponer paths fisicos, bytes, URLs temporales ni texto documental completo en respuestas administrativas. No convertir esta API administrativa en tool del agente redactor. RESTRICCIONES CRITICAS [Authorize] obligatorio en toda API administrativa nueva. Permiso tecnico obligatorio: gcor.ctxhist.index.operar . Compatibilidad local/E2E: solo en pruebas controladas puede aceptarse el claim legacy ctx-hist-index-admin si el flujo actual del repo aun lo usa, pero la implementacion productiva debe quedar alineada con gcor.ctxhist.index.operar . Validar defaulalias /alias operativo y usuario autenticado. force=true exige reason . No hacer procesamiento masivo sin limites. No ejecutar scans completos sin rango, limite o lista explicita. No procesar documentos sin stable_source_id . No loguear contenido documental, texto extraido completo, bytes, paths fisicos, URLs, tokens, passwords, connection strings ni SQL sensible. No SQL en controllers. No acceso directo a repositorios desde controllers. No Entity Framework. No bloquear la API online de consulta del agente. La API administrativa debe ejecutar sincronico solo lotes pequenos y acotados. Si existe infraestructura de worker/cola en el repo, los lotes grandes deben encolarse y retornar accepted . Si no existe infraestructura de worker/cola, los lotes que superen el limite sincronico deben rechazarse con error funcional claro; no implementar una cola nueva salvo autorizacion explicita. El limite sincronico debe estar documentado y validado en request. Los errores por documento no deben detener el lote completo. Si dryRun=true , no persistir estados, fragmentos, eventos ni operaciones. Debe ser idempotente: si un documento esta ready y force=false , debe omitirse como skipped . Si un documento fisico aparece como anexo y principal con el mismo gabinete + id_documento , aplicar deduplicacion funcional obligatoria dentro del lote: no extraer dos veces el mismo archivo fisico; procesar una sola lectura/extraccion por gabinete + id_documento ; actualizar o reflejar estado para todos los stable_source_id asociados; si no se comparte resultado por limitacion tecnica, marcar los duplicados como skipped_duplicate o skipped con warning auditable; no generar fragmentos duplicados que contaminen el contexto del agente. Despues de una ejecucion real ( dryRun=false ), ningun documento seleccionado debe permanecer en extraction_status = pending ; debe terminar en ready , pending_ocr , unsupported , failed , skipped o skipped_duplicate . ESTRUCTURA AFECTADA Respetar rutas canonicas enterprise: DocuArchi.Api/Controllers/<Dominio>/<Componente>/ MiApp.DTOs/DTOs/<Dominio>/<Componente>/ MiApp.Models/Models/<Dominio>/<Componente>/ MiApp.Services/Service/<Dominio>/<Componente>/ MiApp.Repository/Repositorio/<Dominio>/<Componente>/ DocuArchiCore/Tools/e2e-agent/ DocuArchiCore/Docs/<Dominio>/<Componente>/AgentContext/ContextoHistorico/ DocuArchiCore/Docs/GestionCorrespondencia/Respuestas/AgentContext/ContextoHistorico/ Para este cambio: <Dominio> : GestionCorrespondencia <Componente> : GestionRespuesta/AgentContext RUTA ESPERADA DE LOS NUEVOS SERVICIOS Si ya existen rutas equivalentes en el repo, extenderlas manteniendo nombres y patrones locales. Si no existen, crear: MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/
  IRespuestaHistoricalDocumentExtractionAdminService.cs
  RespuestaHistoricalDocumentExtractionAdminService.cs Responsabilidad: Validar request operativo. Resolver documentos pendientes por criterios administrativos. Construir RespuestaHistoricalDocumentExtractionOptions . Invocar IRespuestaHistoricalDocumentExtractionService . Consolidar conteos y respuesta administrativa sanitizada. Registrar operacion/eventos si el patron existente lo requiere. No mover ni duplicar el extractor existente: MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/IRespuestaHistoricalDocumentExtractionService.cs REPOSITORIOS Reutilizar repositorios existentes cuando sea posible: MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/
  IRespuestaHistoricalDocumentIndexRepository
  IRespuestaHistoricalContextEventRepository
  IRespuestaHistoricalIndexOperationRepository Si hace falta busqueda de documentos pendientes, agregar metodos focales en el repositorio documental, sin SQL en services: SearchPendingExtractionAsync(...) SearchByIdRespuestaRadicadoAsync(...) si ya existe, reutilizarlo. GetByStableSourceIdAsync(...) si ya existe, reutilizarlo. Reglas repository: Usar IDapperCrudEngine , DapperCrudEngine y QueryOptions . Consultas parametrizadas. No Entity Framework. No concatenar filtros inseguros. No retornar paths fisicos ni texto completo desde repositorio operativo. DTOs Y MODELOS ESPERADOS Crear o extender DTOs bajo: MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/ DTO request sugerido: public sealed class RespuestaHistoricalDocumentExtractionRunRequestDto
{
    public long? IdRespuestaRadicado { get; set; }
    public long? DesdeIdRespuestaRadicado { get; set; }
    public long? HastaIdRespuestaRadicado { get; set; }
    public List<string> StableSourceIds { get; set; } = [];
    public List<string> Estados { get; set; } = [];
    public int MaxDocumentos { get; set; } = 20;
    public int BatchSize { get; set; } = 20;
    public long MaxFileBytes { get; set; } = 10 * 1024 * 1024;
    public int MaxExtractedChars { get; set; } = 120000;
    public int FragmentMaxChars { get; set; } = 2000;
    public int MaxFragments { get; set; } = 80;
    public bool DryRun { get; set; }
    public bool Force { get; set; }
    public string? Reason { get; set; }
} DTO response sugerido: public sealed class RespuestaHistoricalDocumentExtractionRunResponseDto
{
    public string RequestId { get; set; } = string.Empty;
    public string OperationId { get; set; } = string.Empty;
    public string Status { get; set; } = "completed";
    public string Mode { get; set; } = "document_extraction";
    public bool DryRun { get; set; }
    public bool Force { get; set; }
    public int Requested { get; set; }
    public int Processed { get; set; }
    public int Ready { get; set; }
    public int PendingOcr { get; set; }
    public int Unsupported { get; set; }
    public int Failed { get; set; }
    public int Skipped { get; set; }
    public int FragmentCount { get; set; }
    public long DurationMs { get; set; }
    public List<RespuestaHistoricalDocumentExtractionRunItemDto> Items { get; set; } = [];
    public List<string> Warnings { get; set; } = [];
} Item response: public sealed class RespuestaHistoricalDocumentExtractionRunItemDto
{
    public string StableSourceId { get; set; } = string.Empty;
    public long? IdRespuestaRadicado { get; set; }
    public long IdDocumento { get; set; }
    public string Gabinete { get; set; } = string.Empty;
    public string? Extension { get; set; }
    public string ExtractionStatus { get; set; } = string.Empty;
    public string? ErrorCode { get; set; }
    public int FragmentCount { get; set; }
} No incluir: texto de fragmentos; paths fisicos; bytes; URLs; SQL; contenido documental. API ADMINISTRATIVA ESPERADA Crear endpoint bajo el controller administrativo existente si aplica: DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextIndexacionController.cs Endpoint: POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos Request: {
  "idRespuestaRadicado": 615,
  "desdeIdRespuestaRadicado": null,
  "hastaIdRespuestaRadicado": null,
  "stableSourceIds": [],
  "estados": ["pending", "failed"],
  "maxDocumentos": 20,
  "batchSize": 20,
  "maxFileBytes": 10485760,
  "maxExtractedChars": 120000,
  "fragmentMaxChars": 2000,
  "maxFragments": 80,
  "dryRun": false,
  "force": false,
  "reason": "E2E flujo completo contexto historico SCRUM-293"
} Reglas: Debe aceptar una de estas formas de seleccion: idRespuestaRadicado ; lista de stableSourceIds ; rango desdeIdRespuestaRadicado + hastaIdRespuestaRadicado . Si no viene ninguna forma de seleccion, rechazar. Si vienen varias formas de seleccion, priorizar stableSourceIds por ser seleccion explicita y documentar la decision en warnings . Si viene rango, hastaIdRespuestaRadicado debe ser mayor o igual a desdeIdRespuestaRadicado . El rango debe respetar limite interno de amplitud para evitar scans masivos. estados permite filtrar documentos a procesar. Valores admitidos: pending , failed , unsupported , pending_ocr , ready . Por defecto, si force=false , procesar solo pending y failed recuperables. Si force=true , permitir reprocesar ready , unsupported , pending_ocr o failed , siempre con reason . maxDocumentos debe tener maximo interno. Para ejecucion sincronica el maximo recomendado es 20 , salvo configuracion local existente mas restrictiva. batchSize debe tener maximo interno. Para ejecucion sincronica el maximo recomendado es 20 , salvo configuracion local existente mas restrictiva. force=true exige reason . dryRun=true no persiste. Debe retornar AppResponses<RespuestaHistoricalDocumentExtractionRunResponseDto> . Debe usar Swagger/OpenAPI con ejemplos sanitizados. Debe validar permisos y claims con el mismo patron de las APIs de indexacion. Debe exigir permiso productivo gcor.ctxhist.index.operar ; solo las pruebas locales pueden emular ctx-hist-index-admin mientras el JWT real no incluya el permiso. FLUJO OFICIAL RespuestaHistoricalContextIndexacionController.extraer-documentos
  -> valida [Authorize]
  -> valida permiso tecnico `gcor.ctxhist.index.operar`
  -> valida default alias y usuario
  -> valida request, limites, force/reason
  -> genera requestId y operationId
  -> delega a RespuestaHistoricalDocumentExtractionAdminService
      -> resuelve lista de stable_source_id:
        -> por idRespuestaRadicado busca documentos pending/failed/unsupported segun force
        -> por rango desde/hasta busca documentos segun filtro de estados y limites
        -> por stableSourceIds valida existencia y pertenencia si aplica
     -> aplica limites sincronicos y deduplicacion operativa por `gabinete + id_documento`
     -> construye RespuestaHistoricalDocumentExtractionOptions
     -> invoca IRespuestaHistoricalDocumentExtractionService.RunBatchAsync
     -> consolida conteos
     -> registra operacion/evento si no dryRun
     -> devuelve respuesta sanitizada
  -> retorna AppResponses<T> El extractor interno: IRespuestaHistoricalDocumentExtractionService
  -> obtiene record por stable_source_id
  -> resuelve ubicacion fisica con repositorios internos
  -> valida extension y tamano
  -> TXT/PDF: extrae texto
  -> imagen: pending_ocr
  -> extension no soportada: unsupported
  -> error ruta/lector: failed
  -> fragmenta si hay texto
  -> inserta ra_context_history_document_fragment
  -> actualiza ra_context_history_document_index
  -> registra evento document_extraction OBSERVABILIDAD OBLIGATORIA Logs por operacion: operationId requestId usuarioId defaultDbAlias endpoint extraer-documentos idRespuestaRadicado cantidad solicitada cantidad procesada ready pendingOcr unsupported failed skipped total de fragmentos dryRun force reason sanitizado durationMs metaStatus Logs por documento: operationId requestId stableSourceId sourceType idRespuestaRadicado idDocumento gabinete extension estado final fragmentCount durationMs errorCode Prohibido loguear: texto documental completo; fragmentos completos; bytes; paths fisicos; URLs temporales; tokens; passwords; connection strings; SQL sensible. Eventos: Insertar evento document_extraction por documento procesado si no dryRun . Insertar evento de lote document_extraction_batch si el patron de eventos lo permite. Relacionar eventos con operation_id . Registrar warning/evento cuando se detecte duplicidad fisica gabinete + id_documento entre anexo y principal . EXTENSION DE ESTADO OPERATIVO Extender o reutilizar el endpoint existente: GET api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/estado Debe aceptar filtros opcionales: desdeIdRespuestaRadicado
hastaIdRespuestaRadicado
idRespuestaRadicado
incluirDocumentos
incluirFallidos Ejemplo: GET api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/estado?desdeIdRespuestaRadicado=600&hastaIdRespuestaRadicado=700&incluirDocumentos=true&incluirFallidos=true El reporte debe incluir, sin texto documental ni paths: total de respuestas indexadas; total de documentos; conteo por extraction_status ; total de fragmentos; cantidad de documentos aun pending ; cantidad de fallidos; muestra limitada de fallidos con stableSourceId , idRespuestaRadicado , idDocumento , gabinete , errorCode , lastAttemptAt ; advertencia si existen documentos pending despues de una operacion real. El endpoint de estado no debe ejecutar extraccion ni mutaciones. INTEGRACION CON REINTENTO DE FALLIDOS Extender o reutilizar: POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reintentar-fallidos Debe poder reintentar fallidos de extraccion documental delegando a la misma logica de extraer-documentos cuando el error sea recuperable. Request extendido sugerido: {
  "desdeIdRespuestaRadicado": 600,
  "hastaIdRespuestaRadicado": 700,
  "stableSourceIds": [],
  "maxRegistros": 20,
  "errorCode": "CTX_HIST_DOC_FILE_NOT_FOUND",
  "scope": "document_extraction",
  "force": false,
  "reason": "Reintento controlado de extraccion documental rango 600-700"
} Reglas: scope=document_extraction reintenta documentos en ra_context_history_document_index . Si stableSourceIds viene informado, priorizar esa seleccion. Si viene rango, limitar por maxRegistros . Reintentar solo errores recuperables salvo force=true . force=true exige reason . Registrar evento auditable por cada documento reintentado. No borrar historial de errores anteriores. PRUEBAS OBLIGATORIAS Unit tests Controller: rechaza sin autenticacion; rechaza sin permiso tecnico; rechaza sin alias; rechaza request sin idRespuestaRadicado y sin stableSourceIds ; rechaza force=true sin reason ; valida limites de maxDocumentos , batchSize , maxFileBytes , fragmentMaxChars , maxFragments ; no retorna texto documental, bytes, paths ni URLs; retorna AppResponses<T> . Service admin: selecciona documentos pendientes por idRespuestaRadicado ; selecciona documentos por rango desdeIdRespuestaRadicado/hastaIdRespuestaRadicado ; selecciona documentos por lista de stableSourceIds ; filtra por estados ; respeta dryRun ; respeta force=false y omite ready ; force=true reprocesa con reason ; consolida conteos ready , pendingOcr , unsupported , failed , skipped ; no falla todo el lote si falla un documento; limita lote segun maxDocumentos ; preserva operationId y requestId . deduplica por gabinete + id_documento dentro del lote; no deja documentos seleccionados en pending cuando dryRun=false ; rechaza lotes por encima del limite sincronico si no existe worker/cola. Repository: busqueda de pendientes usa QueryOptions ; filtros parametrizados por id_respuesta_radicado , rango de IDs, stable_source_id , extraction_status ; no usa SQL en controller; no introduce Entity Framework. Estado/reporte: estado por rango retorna conteos por extraction_status . estado por rango retorna fallidos limitados cuando incluirFallidos=true . estado no retorna texto documental, fragmentos completos, bytes, paths ni URLs. estado no ejecuta mutaciones. Retry: reintentar-fallidos con scope=document_extraction selecciona fallidos del indice documental. reintentar-fallidos delega a la logica de extraccion. respeta maxRegistros , force/reason y errores recuperables. Extractor existente: documento inexistente -> failed ; extension no soportada -> unsupported ; TXT real -> ready y fragmentos; PDF real si repo soporta lectura -> ready y fragmentos; imagen -> pending_ocr ; texto grande -> fragmenta y limita; genera fragment_id estable; hash igual y force=false -> skipped . Build y pruebas focales Ejecutar: dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~RespuestaHistorical" Si el sandbox bloquea escritura en D: , ejecutar fuera del sandbox y reportar que el fallo era de permisos de filesystem, no de compilacion. E2E OBLIGATORIA Extender Tools/e2e-agent con una prueba live controlada: DocuArchiCore/Tools/e2e-agent/test/scrum293ContextHistoryFullPipeline.live.e2e.test.js La E2E debe ser opt-in: $env:RUN_SCRUM293_FULL_PIPELINE_E2E='1'
$env:SCRUM293_EMULATE_PERMISSION='1'
$env:E2E_DEFAULT_ALIAS='DA'
$env:SCRUM293_RESPONSE_ID='615'
$env:SCRUM293_REQUIRED_PERMISSION='gcor.ctxhist.index.operar'
$env:E2E_BASE_URL='http://localhost:5000'
node .\test\scrum293ContextHistoryFullPipeline.live.e2e.test.js Fases de la E2E: Login real. Token real o permiso emulado localmente si el JWT aun no trae el permiso. Llamar estado . Llamar reindexar para idRespuestaRadicado = 615 . Verificar que ra_context_history_document_index tiene documentos pendientes para la respuesta. Llamar extraer-documentos . Verificar respuesta administrativa: operationId ; processed > 0 ; conteos por estado; no contiene texto documental completo; no contiene paths, bytes ni URLs. no deja documentos seleccionados en pending cuando dryRun=false . si hay duplicados por gabinete + id_documento , no genera fragmentos duplicados. Consultar API de contexto del agente. Verificar: schema estable; stableSourceId ; fragmentId cuando haya fragmentos; missingData /warnings si todos los documentos quedan pending_ocr , unsupported o failed . Verificar SQL mediante consultas manuales documentadas. Escenario E2E adicional por rango: Ejecutar backfill o reindexar para un rango pequeno. Ejecutar extraer-documentos con desdeIdRespuestaRadicado y hastaIdRespuestaRadicado . Consultar estado por el mismo rango con incluirDocumentos=true e incluirFallidos=true . Verificar conteos por estado. Si existen fallidos recuperables, ejecutar reintentar-fallidos con scope=document_extraction . Volver a consultar estado y verificar que no aumentan los pending . La E2E debe aceptar que el resultado documental dependa de archivos reales: Si al menos un TXT/PDF extraible existe: debe haber ready y fragment_count > 0 . Si todos son imagen o formatos no soportados: debe pasar validando pending_ocr / unsupported y que no hay fragmentos, pero debe reportar riesgo residual. Si falla ubicacion fisica: debe quedar failed con error_code sanitizado y evento auditable. Si algun documento seleccionado permanece en pending despues de extraer-documentos con dryRun=false , la E2E debe fallar. Consultas SQL de evidencia: SELECT
  id,
  id_respuesta_radicado,
  id_anexo_respuesta,
  source_type,
  stable_source_id,
  id_documento,
  gabinete,
  extraction_status,
  extraction_error_code,
  fragment_count,
  last_attempt_at,
  updated_at
FROM ra_context_history_document_index
WHERE id_respuesta_radicado = 615
ORDER BY id; SELECT
  document_context_id,
  stable_source_id,
  fragment_id,
  sequence,
  LEFT(fragment_text, 300) AS preview
FROM ra_context_history_document_fragment
WHERE stable_source_id IN (
  SELECT stable_source_id
  FROM ra_context_history_document_index
  WHERE id_respuesta_radicado = 615
)
ORDER BY stable_source_id, sequence; SELECT
  operation_id,
  event_type,
  event_status,
  id_respuesta_radicado,
  id_documento,
  gabinete,
  error_code,
  error_message,
  created_at
FROM ra_context_history_context_events
WHERE id_respuesta_radicado = 615
ORDER BY created_at DESC; DOCUMENTACION TECNICA OBLIGATORIA Actualizar documentacion existente; no crear documentacion duplicada si ya existe ruta canonica. Ruta canonica obligatoria del ticket SCRUM-293: DocuArchiCore/Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/ No crear documentacion SCRUM-293 bajo Docs/GestionCorrespondencia/Respuestas/... salvo documentos transversales ya existentes del diseno general. Rutas obligatorias para SCRUM-293: DocuArchiCore/Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-293-agente-resp-context-history-api-index/
  01-Resumen.md
  02-Cambios-Tecnicos.md
  05-Pruebas.md
  05-Contratos-Api.md
  06-Documento-Tecnico-Frontend.md
  Diagramas/01-Casos-De-Uso.md
  Diagramas/02-Secuencia.md
  Diagramas/03-Estados.md
  Diagramas/04-Clases.md Tambien actualizar documentacion transversal si existe: DocuArchiCore/Docs/GestionCorrespondencia/Respuestas/AgentContext/ContextoHistorico/API-Operativa-Indexacion-Contexto-Historico.md
DocuArchiCore/Docs/GestionCorrespondencia/Respuestas/AgentContext/ContextoHistorico/Extraccion-Documental-Contexto-Historico.md
DocuArchiCore/Docs/GestionCorrespondencia/Respuestas/AgentContext/ContextoHistorico/Pruebas-E2E-Observabilidad-Contexto-Historico.md Actualizar tambien el manual operativo E2E: DocuArchiCore/Tools/e2e-agent/docs/SCRUM-293-E2E-MANUAL.md Corregir rutas historicas de documentacion si aparecen como: Docs/<Dominio>/<Componente>/Core Para este cambio la ruta esperada debe ser: Docs/<Dominio>/<Componente>/AgentContext/ContextoHistorico La documentacion debe incluir: objetivo del cambio; endpoints nuevos o modificados; request/response; permisos y claims; limites; estados de extraccion; parametros de operacion por respuesta, por rango y por stableSourceIds ; reporte operativo por rango; reintento de fallidos de extraccion documental; formatos soportados; deduplicacion funcional si aplica; funciones, parametros, retornos y errores de controller/service/repository; SQL de evidencia; tablas afectadas; observabilidad; pruebas ejecutadas; E2E full-pipeline; riesgos residuales; comandos exactos usados. TABLAS AFECTADAS Documentar impacto minimo: ra_respuesta_radicado : fuente de respuesta historica. IMP03GESTIONTMP : fuente documental principal por IDREGISTRORESP . CORRESPO : fuente documental relacionada por ENLASE = RADICADO . ra_anexos_respuesta : anexos de respuesta si aplica al flujo existente. ra_context_history_context_index : indice de contexto por respuesta. ra_context_history_document_index : indice documental y estado de extraccion. ra_context_history_document_fragment : fragmentos consumibles por agente. ra_context_history_context_events : eventos auditables. ra_context_history_index_operation : resumen de operacion si existe/esta habilitada. ra_context_history_context_checkpoint : checkpoints si aplica. CRITERIOS DE ACEPTACION Existe endpoint o worker operativo para extraccion documental de contexto historico. El endpoint/worker invoca IRespuestaHistoricalDocumentExtractionService . Se puede ejecutar por idRespuestaRadicado , rango desdeIdRespuestaRadicado/hastaIdRespuestaRadicado y/o stableSourceIds . Se puede filtrar por estados de extraccion. El estado operativo puede reportar conteos por rango. El reintento de fallidos puede cubrir errores recuperables de extraccion documental. Se valida permiso productivo gcor.ctxhist.index.operar , alias, usuario, limites y force/reason . No hay SQL ni acceso directo a repositorios en controller. No se exponen paths, bytes, URLs ni texto documental completo. Documentos pending pasan a ready , pending_ocr , unsupported , failed o skipped . TXT/PDF extraibles generan fragmentos en ra_context_history_document_fragment . fragment_count queda actualizado. Ningun documento seleccionado queda en pending despues de extraer-documentos con dryRun=false . Los duplicados fisicos por gabinete + id_documento no generan fragmentos duplicados. Eventos quedan auditados con operation_id , stable_source_id , id_documento , gabinete , estado y error sanitizado. La API de consulta del agente puede devolver trazabilidad por stableSourceId y fragmentId cuando hay fragmentos. La E2E full-pipeline corre contra API y BD reales de forma opt-in. La documentacion tecnica SCRUM-293 queda actualizada con evidencias. Pasan build, unit tests focales y E2E o se reportan bloqueos no relacionados con evidencia. ENTREGABLE FINAL Entregar: Archivos creados/modificados. Endpoint/worker final y contrato. Servicios y repositorios modificados. Permiso/claim requerido. Tablas afectadas. Comandos ejecutados. Resultado de dotnet build . Resultado de unit tests focales. Resultado de E2E full-pipeline. SQL de verificacion. Documentacion tecnica actualizada. Riesgos residuales, especialmente documentos sin archivo fisico, formatos no soportados, OCR pendiente y duplicidad anexo/principal.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-297-agente-resp-context-history-extraccion-d.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR https://github.com/miguelurueta/DocuArchiCore/pull/388

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | backend_contract | repo_build | none | Model diff reviewed; extraction states and persistence fields compile |
| 2 | MiApp.DTOs | api_contract | repo_build | MiApp.Models | Administrative request/response contracts compile and do not expose content, paths, bytes or URLs |
| 3 | MiApp.Repository | backend_persistence | repo_build | MiApp.Models, MiApp.DTOs | Parameterized document index, fragment and status queries compile |
| 4 | MiApp.Services | backend_service | repo_build | MiApp.Models, MiApp.DTOs, MiApp.Repository | Extraction admin orchestration, quality alerts, deduplication and retry/status behavior compile and pass focused tests |
| 5 | DocuArchi.Api | api_integration | repo_build | MiApp.Models, MiApp.DTOs, MiApp.Repository, MiApp.Services | Controller authorization, DI and administrative endpoints compile |
| 6 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | OpenSpec validation, backend architecture review, documentation review, focused build/tests and live E2E evidence |
