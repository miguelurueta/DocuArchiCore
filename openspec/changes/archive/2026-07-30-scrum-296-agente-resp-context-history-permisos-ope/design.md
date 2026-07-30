## Context

- Jira issue key: SCRUM-296
- Jira summary: AGENTE-RESP-CONTEXT-HISTORY-PERMISOS-OPERATIVOS
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-296

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 11 - Permisos operativos para indexacion del contexto historico ROL ESPERADO Actua como arquitecto senior .NET/C# especializado en seguridad de APIs enterprise, autorizacion por claims JWT, permisos por perfil de produccion, migraciones MySQL/MariaDB, pruebas de contrato y E2E. Debes integrar permisos nuevos para la API operativa de indexacion del contexto historico usando el flujo real existente de permisos del sistema. No debes inventar claims que el login no emite. El claim canonico de permisos del sistema es perm , emitido desde GestionDocumentalClaimsBuilder a partir de columnas de remit_dest_interno_perfil_produccion . CONTEXTO La API administrativa de SCRUM-293 vive bajo: api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/* Endpoints existentes: GET  api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/estado
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/backfill
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reindexar
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reconciliar
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reintentar-fallidos
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos La primera E2E real contra DocuArchi.Api confirmo que el JWT local contiene usuarioid=141 , defaulalias=DA y multiples claims perm , pero no contiene permission , permissions , role , rol , esadmin ni isadmin . Por eso la validacion actual basada en claims inexistentes bloquea con CTX_HIST_INDEX_FORBIDDEN . El flujo de permisos existente: remit_dest_interno_perfil_produccion.<columna int 0/1>
  -> modelo RemitDestInternoPerfilProduccion
  -> GestionDocumentalClaimsBuilder.Add(flag, DocuArchiPermissionsGD.<const>)
  -> JWT claim type DocuArchiClaimTypes.permisos = "perm"
  -> CurrentUserService.Permisos / User.Claims(type="perm")
  -> Controller valida permiso OBJETIVO Implementar permisos nuevos y especificos para operar la indexacion del contexto historico: Columna BD Claim JWT perm Alcance UTIL_GCOR_CTX_HIST_INDEX_ESTADO gcor.ctxhist.index.estado Consulta de estado operativo. UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR gcor.ctxhist.index.reindexar Reindexacion puntual por idRespuestaRadicado . UTIL_GCOR_CTX_HIST_INDEX_OPERAR gcor.ctxhist.index.operar Backfill, reconciliacion, reintento de fallidos y extraccion documental operativa. Regla de autorizacion final: GET /estado
  requiere gcor.ctxhist.index.estado
  o gcor.ctxhist.index.operar

POST /reindexar
  requiere gcor.ctxhist.index.reindexar
  o gcor.ctxhist.index.operar

POST /backfill
POST /reconciliar
POST /reintentar-fallidos
POST /extraer-documentos
  requieren gcor.ctxhist.index.operar No crear un cuarto permiso para extraccion documental en esta tarea. La extraccion operativa de documentos historicos queda cubierta por gcor.ctxhist.index.operar , porque forma parte del pipeline administrativo de indexacion y no de la consulta del agente. RESTRICCIONES CRITICAS No usar gd.manager.configuracion , gd.manager.gestion , admin , role , permission o claims genericos como autorizacion final de esta API. No exigir un claim que el login actual no emite. No enviar permisos en body, query string ni headers custom. No relajar [Authorize] . No permitir operaciones mutables solo con defaulalias y usuarioid . No mezclar permisos de consulta tool-calling con permisos operativos de indexacion. No exponer estas APIs como tools del agente redactor. No introducir Entity Framework. No acceder a repositorios desde controller. No hacer cambios manuales en tokens ni hardcodear usuarios. No romper permisos historicos existentes. No cambiar nombres de columnas existentes. No cambiar comportamiento de otros endpoints de Gestion Documental, Workflow o Radicacion. No modificar remit_dest_interno_perfil_produccion sin SQL documentado. No registrar tokens ni claims completos en logs. No asumir que un JWT existente incorpora permisos recien creados. Despues de actualizar columnas/perfiles, el usuario debe iniciar sesion nuevamente o renovar token para que el claim perm sea emitido. ESTRUCTURA AFECTADA Repos impactados: Repo Responsabilidad DocuArchi.Api Controller y validacion por endpoint. MiApp.Models Agregar propiedades al modelo de perfil de produccion si existe mapeado. MiApp.Services Catalogo de permisos GD y builder de claims. DocuArchiCore SQL, docs, OpenSpec, tests y E2E. Rutas esperadas: DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextIndexacionController.cs

MiApp.Services/Service/Seguridad/Autorizacion/Permisos/DocuArchiPermissionsGD.cs
MiApp.Services/Service/Seguridad/Autorizacion/Constructoras/GestionDocumentalClaimsBuilder.cs
MiApp.Services/Service/Seguridad/Autorizacion/Claims/DocuArchiClaimTypes.cs
MiApp.Services/Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs

MiApp.Models/Models/GestorDocumental/usuario/RemitDestInternoPerfilProduccion.cs

DocuArchiCore/Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Sql/permisos-indexacion-contexto-historico.sql
DocuArchiCore/Tools/e2e-agent/test/scrum293ContextHistoryIndexacion.live.e2e.test.js
DocuArchiCore/Tools/e2e-agent/docs/SCRUM-293-E2E-MANUAL.md
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/ Si el modelo RemitDestInternoPerfilProduccion tiene otro nombre o ruta real, ubicarlo con: rg "class RemitDestInternoPerfilProduccion|UTIL_MIGRA_UPDATE_INDICE_BATCH|MANAGER_CONFIGURACION" MiApp.Models MiApp.Services -g "*.cs" RUTA ESPERADA DE SERVICIOS Y REPOSITORIOS No se requiere crear un nuevo repository para leer permisos. Los permisos deben seguir el flujo existente: Account/Login o AuthOrchestrator
  -> obtiene RemitDestInternoPerfilProduccion
  -> PermissionClaimsOrchestrator
  -> GestionDocumentalClaimsBuilder
  -> Claim(DocuArchiClaimTypes.permisos, "<perm>") Solo crear servicio/helper nuevo si evita duplicacion real en controller y queda bajo: MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Indexacion/ Nombre sugerido si se justifica: IRespuestaHistoricalIndexacionPermissionService.cs
RespuestaHistoricalIndexacionPermissionService.cs Pero la opcion preferida es mantener la autorizacion simple en el controller con constantes privadas o metodo privado, porque el alcance es pequeno y no debe introducir una abstraccion innecesaria. IMPLEMENTACION OBLIGATORIA 1. SQL Crear o actualizar: Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Sql/permisos-indexacion-contexto-historico.sql Debe agregar estas columnas a remit_dest_interno_perfil_produccion : UTIL_GCOR_CTX_HIST_INDEX_ESTADO
UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR
UTIL_GCOR_CTX_HIST_INDEX_OPERAR Cada columna: INT(10) NOT NULL DEFAULT 0 El SQL debe ser idempotente o incluir verificacion previa compatible con la version real de MySQL/MariaDB usada por el sistema. Reglas: Si la version soporta ADD COLUMN IF NOT EXISTS , puede usarse. Si la version no lo soporta, documentar ejecucion en dos pasos: verificar columnas con INFORMATION_SCHEMA.COLUMNS ; ejecutar ALTER TABLE ... ADD COLUMN ... solo para columnas faltantes. No asumir compatibilidad de sintaxis sin validarla. Debe incluir verificacion posterior con SHOW COLUMNS o consulta a INFORMATION_SCHEMA.COLUMNS . Debe incluir rollback documentado cuando sea posible, sin ejecutarlo automaticamente. 2. Modelo Agregar propiedades al modelo C# que representa remit_dest_interno_perfil_produccion : public int UTIL_GCOR_CTX_HIST_INDEX_ESTADO { get; set; }
public int UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR { get; set; }
public int UTIL_GCOR_CTX_HIST_INDEX_OPERAR { get; set; } Mantener estilo, nombres y nulabilidad existentes del modelo. 3. Catalogo de permisos Agregar constantes en: MiApp.Services/Service/Seguridad/Autorizacion/Permisos/DocuArchiPermissionsGD.cs Constantes esperadas: public const string GCOR_CTX_HIST_INDEX_ESTADO = "gcor.ctxhist.index.estado";
public const string GCOR_CTX_HIST_INDEX_REINDEXAR = "gcor.ctxhist.index.reindexar";
public const string GCOR_CTX_HIST_INDEX_OPERAR = "gcor.ctxhist.index.operar"; 4. Builder de claims Agregar en: MiApp.Services/Service/Seguridad/Autorizacion/Constructoras/GestionDocumentalClaimsBuilder.cs Mapeo obligatorio: Add(p.UTIL_GCOR_CTX_HIST_INDEX_ESTADO, DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_ESTADO);
Add(p.UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR, DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_REINDEXAR);
Add(p.UTIL_GCOR_CTX_HIST_INDEX_OPERAR, DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_OPERAR); Debe emitir claims con tipo: DocuArchiClaimTypes.permisos que actualmente equivale a: perm 5. Controller Actualizar: DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextIndexacionController.cs Reglas: Validar defaulalias . Validar usuarioid . Validar permiso por endpoint usando claims perm . Usar PermissionClaimNormalizer.Normalize(...) si aplica. Mantener [Authorize] . Mantener AppResponses<T> . Mantener error funcional CTX_HIST_INDEX_FORBIDDEN . El error debe seguir respondiendo HTTP 403 . No usar permisos genericos como sustituto final. Ejemplo de estructura: private static readonly HashSet<string> StatusPermissions = new(StringComparer.OrdinalIgnoreCase)
{
    DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_ESTADO,
    DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_OPERAR
};

private static readonly HashSet<string> ReindexPermissions = new(StringComparer.OrdinalIgnoreCase)
{
    DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_REINDEXAR,
    DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_OPERAR
};

private static readonly HashSet<string> OperationPermissions = new(StringComparer.OrdinalIgnoreCase)
{
    DocuArchiPermissionsGD.GCOR_CTX_HIST_INDEX_OPERAR
}; Cada accion debe llamar ValidateContext<T>(permisosRequeridos) . FLUJO OFICIAL Login
  -> consulta perfil `remit_dest_interno_perfil_produccion`
  -> si columna nueva = 1
  -> GestionDocumentalClaimsBuilder agrega Claim("perm", "gcor.ctxhist.index.*")
  -> JWT contiene claim `perm`

RespuestaHistoricalContextIndexacionController
  -> [Authorize]
  -> valida `defaulalias`
  -> valida `usuarioid`
  -> valida permiso por endpoint contra claims `perm`
  -> valida DTO, limites, `force/reason`, rango
  -> delega a IRespuestaHistoricalContextIndexacionAdminService
  -> retorna AppResponses<T> OBSERVABILIDAD OBLIGATORIA Logs permitidos: requestId endpoint usuarioId alias permiso requerido o categoria de permiso, sin imprimir todo el JWT operationId mode dryRun force success meta.Status Logs prohibidos: JWT completo Authorization header cookies passwords connection strings SQL sensible contenido documental rutas fisicas URLs temporales Para rechazo por permisos, loguear como maximo: endpoint, requestId, usuarioId, alias, requiredPermissionGroup, forbidden PRUEBAS OBLIGATORIAS Unit/controller tests Agregar o actualizar pruebas en: DocuArchiCore/tests/TramiteDiasVencimiento.Tests/ Casos obligatorios: GET estado devuelve 200 cuando JWT tiene perm=gcor.ctxhist.index.estado . GET estado devuelve 200 cuando JWT tiene perm=gcor.ctxhist.index.operar . GET estado devuelve 403 sin permisos de contexto historico. POST reindexar devuelve 200 con perm=gcor.ctxhist.index.reindexar . POST reindexar devuelve 200 con perm=gcor.ctxhist.index.operar . POST reindexar devuelve 403 con solo perm=gcor.ctxhist.index.estado . POST backfill devuelve 200 con perm=gcor.ctxhist.index.operar . POST backfill devuelve 403 con solo perm=gcor.ctxhist.index.estado . POST reconciliar devuelve 403 con solo perm=gcor.ctxhist.index.reindexar . POST reintentar-fallidos devuelve 403 con solo perm=gcor.ctxhist.index.reindexar . Falta defaulalias devuelve error de claim. Falta usuarioid devuelve error de claim. force=true sin reason sigue devolviendo 400 aunque el permiso sea valido. Claims builder tests Probar: Si UTIL_GCOR_CTX_HIST_INDEX_ESTADO=1 , el builder emite perm=gcor.ctxhist.index.estado . Si UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR=1 , emite perm=gcor.ctxhist.index.reindexar . Si UTIL_GCOR_CTX_HIST_INDEX_OPERAR=1 , emite perm=gcor.ctxhist.index.operar . Si las columnas estan en 0 , no emite esos claims. No duplica claims. SQL/schema tests Si existe harness de DB local: Verificar que el SQL agrega las tres columnas. Verificar default 0 . Verificar NOT NULL . Si no existe harness: Documentar validacion manual con INFORMATION_SCHEMA.COLUMNS . E2E Actualizar: Tools/e2e-agent/test/scrum293ContextHistoryIndexacion.live.e2e.test.js E2E real requerida: Login real con usuario que tenga UTIL_GCOR_CTX_HIST_INDEX_OPERAR=1 . Regenerar JWT mediante login nuevo despues de aplicar permisos; no reutilizar token anterior a la migracion. Decodificar claims solo para validar presencia de perm=gcor.ctxhist.index.operar ; no imprimir token. Ejecutar flujo real de permisos sobre defaulalias=DA , rango pequeno 1..14 . Ejecutar: GET estado POST backfill con dryRun=true POST reindexar POST reconciliar con dryRun=true POST reconciliar con dryRun=false GET estado POST reintentar-fallidos con maxRegistros=1 POST extraer-documentos con dryRun=true si el endpoint ya existe por Prompt 12. Verificar AppResponses<T> . Verificar operationId en operaciones mutables. Verificar que no hay bytes, paths, URLs temporales, SQL, tokens ni contenido documental completo en payloads. Separacion obligatoria de objetivos E2E: E2E de permisos: usa rango pequeno 1..14 y valida autorizacion por endpoint. E2E documental/full pipeline: usa ID_RESPUESTA_RADICADO = 615 y pertenece al Prompt 12. No mezclar fallos de extraccion documental con la validacion de permisos. E2E negativa: Usuario sin los permisos nuevos recibe HTTP 403 y CTX_HIST_INDEX_FORBIDDEN . Usuario con solo gcor.ctxhist.index.estado puede consultar estado, pero no puede mutar. Usuario con solo gcor.ctxhist.index.reindexar puede reindexar, pero no backfill/reconciliar/retry. Usuario con solo gcor.ctxhist.index.reindexar no puede ejecutar extraer-documentos . Usuario con gcor.ctxhist.index.operar puede ejecutar extraer-documentos si el endpoint ya fue implementado. DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO Actualizar documentacion existente, no solo crear documentos nuevos: Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/API-Operativa-Indexacion-Contexto-Historico.md
Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-293-agente-resp-context-history-api-index/05-Pruebas.md
Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-293-agente-resp-context-history-api-index/06-Documento-Tecnico-Frontend.md
Tools/e2e-agent/docs/SCRUM-293-E2E-MANUAL.md Agregar o actualizar: Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Sql/permisos-indexacion-contexto-historico.sql
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Permisos-Indexacion-Contexto-Historico.md El SQL transversal puede vivir en Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Sql/ , pero la documentacion SCRUM-293 en Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-293-agente-resp-context-history-api-index/ debe referenciarlo explicitamente. No dejar el cambio de permisos documentado solo en la ruta transversal. La documentacion debe incluir: Tabla columna BD -> claim perm -> endpoint permitido. SQL de migracion. Flujo de emision de claims. Cambios en controller. Pruebas unitarias. E2E real. Riesgos residuales. Procedimiento para habilitar usuario E2E. Necesidad de login nuevo/regeneracion de JWT despues de cambiar permisos en BD. CRITERIOS DE ACEPTACION La tabla remit_dest_interno_perfil_produccion tiene las tres columnas nuevas. El modelo C# compila con las tres propiedades. GestionDocumentalClaimsBuilder emite claims perm cuando las columnas valen 1 . RespuestaHistoricalContextIndexacionController valida perm por endpoint. GET estado no exige permisos mutables. POST reindexar no habilita backfill/reconciliacion/retry. POST backfill , POST reconciliar y POST reintentar-fallidos exigen permiso operativo. POST extraer-documentos exige permiso operativo si el endpoint existe. Sin permiso nuevo, la API devuelve HTTP 403 y CTX_HIST_INDEX_FORBIDDEN . El E2E real pasa con usuario que tiene UTIL_GCOR_CTX_HIST_INDEX_OPERAR=1 . El E2E documenta que se hizo login nuevo para emitir los claims actualizados. No se expone token ni contenido sensible. La documentacion existente queda actualizada. ENTREGABLE FINAL El agente debe entregar: Archivos modificados por repo. SQL creado. Contratos de permisos finales. Resultado de build. Resultado de tests unitarios/focales. Resultado de E2E real o bloqueo concreto con evidencia. Ruta de documentacion tecnica actualizada. Riesgos residuales.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-296-agente-resp-context-history-permisos-ope.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | model exposes the three profile columns |
| 2 | MiApp.Services | implementation | repo_build | MiApp.Models | permission constants and claims builder emit `perm` |
| 3 | DocuArchi.Api | implementation | repo_build | MiApp.Models, MiApp.Services | controller authorizes by endpoint using `perm` |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Services, DocuArchi.Api | SQL, docs, E2E runner and focused tests pass |
