## Context

- Jira issue key: SCRUM-304
- Jira summary: IMPLEMENTACION-RESOLVER-CONTEXTO-TIPOLOGIA
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-304

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt de implementacion - Resolver de contexto para tipologias documentales externas Rol esperado Actua como arquitecto senior y agente implementador full-stack .NET para DocuArchi. Debes trabajar con criterio quirurgico sobre un sistema legacy migrado parcialmente a arquitectura por capas. Tu prioridad es preservar compatibilidad funcional con el legado, reutilizar componentes existentes, evitar duplicidad y dejar evidencia tecnica suficiente para revision por opsxj prompt-review . Debes leer el codigo antes de modificarlo. No asumas nombres de clases, namespaces, rutas o contratos si el repo ya tiene una convencion. Toda decision debe seguir los patrones existentes en DocuArchi.Api , MiApp.DTOs , MiApp.Services , MiApp.Repository , DocuArchiCore/tests y Tools/e2e-agent . Contexto El endpoint actual de tipologias documentales cubre contextos como: PRODUCCION RADICACION WORKFLOW TRD_SERIE TRD_SUBSERIE MIGRACION El problema funcional detectado es que algunos tramites no nacen en la plantilla de radicacion. Existen radicados externos y casos de integracion donde el tramite se resuelve desde workflow, desde tablas dinamicas dat_adic_tar{NombreRuta} , desde cache SII o desde una relacion de radicado externo con expediente. El repo antiguo resolvia estos casos con esta cadena: idTareaWorkflow + idRutaWorkflow + nombreRutaWorkflow
-> configuracion_listado_ruta.campo_tramite = 1
-> dat_adic_tar{nombreRuta}.{Nombre_Campo}
-> tipo_doc_entrante.id_Tipo_Doc_Entrante
-> ra_dig_tipos_docum_lista_chequeo / tipo_doc_series Para tramites externos/SII usaba: SELECT id_Tipo_Doc_Entrante
FROM tipo_doc_entrante
WHERE nombre_tramite = @nombreTramite
  AND tipo_tramite = 2 Y cuando el radicado externo ya estaba asociado a expediente: SELECT expediente_archivo_ID_EXPEDIENTE
FROM ra_relacion_radicado_externo_expediente
WHERE RadicadoExterno = @radicadoExterno El nuevo flujo no debe depender exclusivamente de idTipoTramite explicito ni de la plantilla de radicacion. Objetivo Implementar un resolver de contexto documental para tipologias que permita resolver automaticamente el contexto final antes de consultar tipologias. El cambio debe soportar: Consulta directa por idTipoTramite . Resolucion por workflow usando idTareaWf , idRutaWf y nombreRutaWorkflow . Resolucion de tramite externo por tipo_doc_entrante.nombre_tramite y tipo_tramite = 2 . Resolucion por radicadoExterno hacia idExpediente . Resolucion SII por matricula y nombreGabinete si existe cache de expediente. Fallback a PRODUCCION cuando se resuelve idExpediente y no se puede resolver idTipoTramite . Errores funcionales claros cuando no se pueda resolver contexto. Restricciones criticas No usar idTipoTramite = 0 como valor valido ni como fallback silencioso. No devolver lista vacia si el problema real es que no se pudo resolver el contexto. Debe retornar error funcional trazable. No romper los contratos existentes de SCRUM-303. Los requests actuales con idTipoTramite , idSerie , idSubSerie o idExpediente deben seguir funcionando. No cambiar IDs canonicos de salida. La tipologia debe seguir exponiendo tipo_doc_series.Id_Tipo_Doc_Series como Id . No exponer ID_TIPO_DOCUMENTAL_CHEQUEO ni IdTipoDocumentalChequeo en DTO publico. No concatenar valores de usuario directamente en SQL. DapperCrudEngine + QueryOptions es estandar obligatorio sin negociacion para repositories nuevos o modificados. La tabla dinamica dat_adic_tar{nombreRutaWorkflow} no habilita Dapper directo ni SQL ad hoc. El nombre de ruta debe validarse contra whitelist de formato y resolverse mediante infraestructura existente o una extension compatible con DapperCrudEngine + QueryOptions . No registrar dependencias nuevas directamente en Program.cs si existe extension modular de DI. No crear un modulo paralelo si ya existe TipologiasDocumentales o providers de AlmacenamientoDocumental . No duplicar SQL ya existente en providers si hay repositorios o servicios reutilizables. No agregar mocks como prueba E2E. Las pruebas E2E deben hacer login real, consultar API real y traer datos reales. No cerrar el cambio sin actualizar documentacion tecnica de todo codigo tocado. Estructura afectada esperada DocuArchi.Api Revisar y adaptar, si aplica: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/
DocuArchi.Api/Infrastructure/DependencyInjection/
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs Responsabilidades esperadas: Mantener controller del endpoint de tipologias como boundary HTTP. Mantener [ApiController] . Mantener [Authorize] . Leer claims defaulalias , usuarioid y TraceIdentifier . Delegar resolucion a service/use case. No ejecutar SQL en controller. No SQL, no acceso directo a repositorios desde controller. Mantener respuestas AppResponses<T> . Mantener Swagger/OpenAPI actualizado si cambia el contrato HTTP. Documentar codigos HTTP, request, response y AppResponses<T> . MiApp.DTOs Ruta esperada: MiApp.DTOs/DTOs/GestorDocumental/TipologiasDocumentales/ Ampliar el request existente si es compatible, o crear DTO complementario si el patron del repo lo exige. Campos esperados: public string? Contexto { get; set; }
public long? IdExpediente { get; set; }
public long? IdTipoTramite { get; set; }
public string? TipoPlantillaTramite { get; set; }
public long? IdSerie { get; set; }
public long? IdSubSerie { get; set; }
public long? IdTareaWf { get; set; }
public int? IdRutaWf { get; set; }
public string? NombreRutaWorkflow { get; set; }
public string? Radicado { get; set; }
public string? RadicadoExterno { get; set; }
public string? Matricula { get; set; }
public string? NombreGabinete { get; set; } No agregar campos legacy de lista de chequeo al contrato publico. MiApp.Services Ruta esperada de nuevos servicios: MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/ Servicios esperados: IContextoTipologiaResolverService
ContextoTipologiaResolverService
ContextoTipologiaResuelto
TipologiasDocumentalesErrorCatalog
TipologiasDocumentalesErrorResponseFactory Si ya existen catalogos/factories de error, extenderlos y no duplicarlos. Patron obligatorio de errores: ErrorCatalog . ErrorDescriptor . ErrorResponseFactory . Sanitizacion . Todo error funcional debe exponer requestId , Code y UserMessage en metadata o contrato equivalente. Responsabilidades: Normalizar contexto. Resolver contexto final. Decidir si la consulta va por tramite, workflow, expediente, serie o subserie. Registrar logs estructurados. Retornar errores funcionales sanitizados. Mantener compatibilidad con ServiceSolicitaListaTipologiasDocumentales . Modelo interno sugerido: public sealed class ContextoTipologiaResuelto
{
    public string ContextoSolicitado { get; init; } = "";
    public string ContextoFinal { get; init; } = "";
    public long? IdTipoTramite { get; init; }
    public long? IdExpediente { get; init; }
    public long? IdSerie { get; init; }
    public long? IdSubSerie { get; init; }
    public string? NombreTramite { get; init; }
    public string FuenteResolucion { get; init; } = "";
} MiApp.Repository Ruta esperada de repositorios: MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/ Crear repositorio nuevo solo si no existe una pieza reusable. Regla no negociable: Todo acceso a datos nuevo o modificado debe usar DapperCrudEngine + QueryOptions . No se permite Dapper directo como excepcion. SQL parametrizado obligatorio mediante QueryOptions . Si una consulta legacy requiere tabla dinamica o agrupacion compleja, primero se debe buscar una pieza existente en el repo; si no existe, crear una extension reutilizable del patron DapperCrudEngine + QueryOptions y documentarla. Cualquier limitacion encontrada en QueryOptions debe resolverse dentro del estandar, no rodearlo. Contrato obligatorio para tablas dinamicas: Antes de consultar dat_adic_tar{NombreRutaWorkflow} debe existir una pieza reusable, por ejemplo DynamicTableQueryOptions o equivalente del repo, integrada con DapperCrudEngine + QueryOptions . Esa pieza debe recibir el nombre logico de ruta, validarlo con regex estricta ^[A-Za-z0-9_]+$ , resolver el nombre fisico final y rechazar cualquier caracter fuera de whitelist. La resolucion de tabla dinamica debe quedar centralizada; no puede repetirse como interpolacion local en cada repository. Los nombres de columna dinamica como Nombre_Campo deben provenir de configuracion_listado_ruta , pasar validacion de identificador y usarse solo como identificadores validados, nunca como valores de usuario. Deben existir pruebas unitarias para tabla valida, tabla invalida, columna valida, columna invalida y rechazo de caracteres como espacio, punto y coma, comillas, guion, slash y comentario SQL. La documentacion tecnica debe explicar como esta extension preserva el estandar DapperCrudEngine + QueryOptions . Interfaz sugerida: public interface IContextoTipologiaResolverRepository
{
    Task<string?> SolicitaNombreCampoTramiteRutaAsync(int idRutaWf, string alias, CancellationToken cancellationToken = default);
    Task<string?> SolicitaNombreTramiteWorkflowAsync(long idTareaWf, string nombreRutaWorkflow, string nombreCampoTramite, string alias, CancellationToken cancellationToken = default);
    Task<long?> SolicitaIdTipoTramitePorDescripcionAsync(string nombreTramite, string alias, CancellationToken cancellationToken = default);
    Task<long?> SolicitaIdTipoTramiteExternoPorNombreAsync(string nombreTramite, string alias, CancellationToken cancellationToken = default);
    Task<long?> SolicitaIdExpedientePorRadicadoExternoAsync(string radicadoExterno, string alias, CancellationToken cancellationToken = default);
    Task<long?> SolicitaIdExpedienteSiiAsync(string matricula, string nombreGabinete, string alias, CancellationToken cancellationToken = default);
} Tablas esperadas: Tabla Uso configuracion_listado_ruta Resolver campo de tramite de la ruta workflow dat_adic_tar{NombreRutaWorkflow} Leer valor del tramite por tarea workflow tipo_doc_entrante Resolver id_Tipo_Doc_Entrante por descripcion o nombre externo ra_relacion_radicado_externo_expediente Resolver expediente por radicado externo ra_sii_cache_exepediente Resolver expediente por matricula y gabinete si aplica ra_dig_tipos_docum_lista_chequeo Tipologias por tramite tipo_doc_series Tipologia canonica expediente_archivo TRD de expediente Flujo oficial El flujo oficial del service debe ser: 1. Validar alias y request.
2. Normalizar contexto.
3. Si IdTipoTramite > 0:
   3.1 Contexto final = RADICACION o WORKFLOW segun request.
   3.2 FuenteResolucion = explicit-idTipoTramite.
4. Si no hay IdTipoTramite y hay IdTareaWf + IdRutaWf + NombreRutaWorkflow:
   4.1 Consultar configuracion_listado_ruta para obtener Nombre_Campo donde campo_tramite = 1.
   4.2 Consultar dat_adic_tar{NombreRutaWorkflow} por INICIO_TAREAS_WORKFLOW_ID_TAREA.
   4.3 Resolver tipo_doc_entrante por Descripcion_Doc.
   4.4 Si no existe, resolver externo por nombre_tramite y tipo_tramite = 2.
   4.5 Si resuelve, ContextoFinal = WORKFLOW y FuenteResolucion = workflow-dat-adic-tar.
5. Si no resolvio tramite y viene RadicadoExterno:
   5.1 Consultar ra_relacion_radicado_externo_expediente.
   5.2 Si resuelve expediente, ContextoFinal = PRODUCCION y FuenteResolucion = radicado-externo-expediente.
6. Si no resolvio y viene Matricula + NombreGabinete:
   6.1 Consultar ra_sii_cache_exepediente.
   6.2 Si resuelve expediente, ContextoFinal = PRODUCCION y FuenteResolucion = sii-cache-expediente.
7. Si viene IdExpediente > 0:
   7.1 ContextoFinal = PRODUCCION y FuenteResolucion = explicit-idExpediente.
8. Despachar consulta de tipologias usando el provider/repository existente de SCRUM-303.
9. Deduplicar, filtrar IDs invalidos y ordenar segun regla actual.
10. Retornar AppResponses exitoso o error funcional. Contrato de respuesta oficial El contrato publico actual debe conservar AppResponses<List<ResponseDropdownDto>> . No crear respuesta extendida ni DTO publico nuevo para metadata de resolucion en esta iteracion. La metadata de resolucion debe quedar en logs estructurados y, si el patron actual lo permite, en metadata interna no disruptiva de AppResponses<T> sin romper frontend ni Swagger existente. Ejemplo de payload exitoso esperado: {
  "success": true,
  "data": [
    {
      "id": 101,
      "descripcion": "Solicitud"
    }
  ],
  "message": "OK"
} Metadata obligatoria en logs, no en DTO publico: contextoSolicitado . contextoFinal . fuenteResolucion . idTipoTramite cuando aplique. idExpediente cuando aplique. nombreTramite sanitizado cuando aplique. Error funcional obligatorio: {
  "codigo": "TIPDOC-CTX-NOT-RESOLVED",
  "mensaje": "No fue posible resolver el contexto documental para consultar tipologias.",
  "requestId": "..."
} Observabilidad obligatoria Agregar logs estructurados con requestId , usuarioId , alias , contextoSolicitado , contextoFinal , fuenteResolucion , idTareaWf , idRutaWf , nombreRutaWorkflow , idTipoTramite , idExpediente , radicadoExterno , matriculaPresente . Eventos minimos: Evento Nivel Momento tipologias.context.resolve.start Information Inicio de resolucion tipologias.context.resolve.workflow.field Information Campo tramite encontrado tipologias.context.resolve.workflow.value Information Valor de tramite leido, sin datos sensibles tipologias.context.resolve.external.tramite Information Resolucion por tipo_tramite = 2 tipologias.context.resolve.external.expediente Information Resolucion por radicado externo tipologias.context.resolve.sii.cache Information Resolucion por cache SII tipologias.context.resolve.not_found Warning No se pudo resolver tipologias.context.resolve.error Error Excepcion sanitizada tipologias.query.dispatch Information Despacho final a provider/repository tipologias.query.result Information Conteo de filas retornadas Campos obligatorios de observabilidad: requestId . durationMs . errorCode . metaStatus . contextoSolicitado . contextoFinal . fuenteResolucion . No loguear SQL completo, tokens, connection strings, passwords, contenido documental ni SQL sensible. Cualquier error tecnico debe pasar por sanitizacion antes de exponerse en logs o respuesta. Pruebas obligatorias Agregar o extender pruebas en: DocuArchiCore/tests/TramiteDiasVencimiento.Tests/ Cobertura minima: Request con idTipoTramite conserva comportamiento actual. Request WORKFLOW sin idTipoTramite resuelve tramite desde campo dinamico. Si Descripcion_Doc no resuelve, intenta nombre_tramite con tipo_tramite = 2 . Si radicadoExterno resuelve idExpediente , despacha como PRODUCCION . Si matricula + nombreGabinete resuelve cache SII, despacha como PRODUCCION . Si no hay parametros suficientes, retorna error TIPDOC-CTX-NOT-RESOLVED o equivalente. No acepta idTipoTramite = 0 . Valida que el DTO publico no expone ID_TIPO_DOCUMENTAL_CHEQUEO . Valida que DI registra los nuevos services/repositories como scoped. Valida que Program.cs no registra manualmente dependencias del modulo. Valida sanitizacion de errores de repository. Valida que el nombre de tabla dinamica rechaza caracteres no permitidos. E2E obligatorio Agregar prueba viva en: Tools/e2e-agent/test/ Requisitos: Debe ser opt-in con variable de entorno. Debe hacer login real. Debe llamar API real. Debe traer datos reales de base. No usar mocks. No depender exclusivamente de IDs quemados si puede descubrir datos reales. Debe dejar summary.json en Tools/e2e-agent/reports/ . Escenarios E2E minimos: Escenario Datos Validacion Compatibilidad directa contexto=RADICACION&idTipoTramite=... HTTP 200, success=true , filas reales Workflow sin idTipoTramite contexto=WORKFLOW&idTareaWf=...&idRutaWf=...&nombreRutaWorkflow=... Resuelve tramite y retorna filas reales Externo por expediente radicadoExterno=... existente Despacha por expediente o retorna tipologias de expediente SII/cache expediente contexto=RADICACION o WORKFLOW con matricula=...&nombreGabinete=... Resuelve idExpediente desde cache SII y despacha como PRODUCCION Error controlado WORKFLOW sin datos suficientes HTTP 400, codigo funcional esperado Si no existen datos vivos para SII/cache en el ambiente, el E2E debe registrar una justificacion formal en el reporte y ejecutar una consulta diagnostica real que demuestre ausencia de datos. No se permite reemplazar este escenario con mock. El reporte debe incluir: URL llamada sin token. HTTP status. success . Conteo de filas. Parametros funcionales usados. Fuente de resolucion cuando este disponible. Documentacion tecnica obligatoria Actualizar o crear documentacion en: Docs/GestorDocumental/TipologiasDocumentales/Core/
Docs/GestorDocumental/AlmacenamientoDocumental/Core/ProviderRadicacion/ Documentos minimos del cambio: 01-Resumen.md 02-Cambios-Tecnicos.md 03-Modelo-De-Requerimientos.md 04-Flujo-Oficial.md 05-Contratos-Api.md 05-Pruebas.md 06-Documento-Tecnico-Frontend.md 07-Observabilidad.md 08-E2E.md 09-Riesgos-Y-Compatibilidad.md 10-Recopilacion-Legacy.md 11-ADR-DynamicTableQueryOptions.md Regla anti-deuda documental: No duplicar contenido entre 05-Pruebas.md y 08-E2E.md : 05-Pruebas.md cubre matriz, unitarias, integracion y criterios; 08-E2E.md contiene ejecucion viva, datos usados, reporte y evidencia. No crear documentos con numeracion duplicada adicional. La lista anterior es la fuente unica para este cambio. Ruta obligatoria de documentacion tecnica para nuevos cambios: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ Para este cambio, usar la ruta concreta: Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-[ID]-resolver-contexto-tipologias-externas/ Diagramas obligatorios: Diagramas/01-Casos-De-Uso.md Diagramas/02-Secuencia.md Diagramas/03-Estados.md Diagramas/04-Clases.md Actualizar documentacion existente tocada: SCRUM-303 tipologias: contratos, cambios tecnicos, pruebas, observabilidad y riesgos. SCRUM-282 provider RADICACION: fuentes legacy, estrategias de expediente externo, trazabilidad. Cualquier README o mapa documental afectado. Cada archivo de codigo nuevo o modificado debe quedar documentado en markdown con: Ruta exacta. Responsabilidad. Entradas. Salidas. Tablas consultadas. Errores funcionales. Logs emitidos. Pruebas que lo cubren. Codigo documentado Todo servicio, interfaz, DTO o metodo publico nuevo debe tener documentacion suficiente segun el estandar del repo. No llenar el codigo de comentarios obvios. Documentar: Proposito de clases publicas. Contratos de entrada/salida no evidentes. Validacion de tabla dinamica. Motivo de fallbacks. Uso obligatorio de DapperCrudEngine + QueryOptions en cada acceso a datos tocado. Si se requiere soporte adicional para tablas dinamicas o filtros complejos, documentar la extension al patron sin introducir Dapper directo. DI obligatoria El registro de dependencias debe quedar en extension modular: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs Program.cs solo puede invocar una llamada de alto nivel: builder.Services.Add<Modulo>(builder.Configuration) Program.cs debe quedar sin llamadas directas a AddScoped , AddTransient , AddSingleton ni AddHostedService . Criterios de aceptacion El endpoint actual sigue funcionando para SCRUM-303. WORKFLOW puede resolver tipologias sin idTipoTramite explicito cuando hay tarea, ruta y nombre de ruta. Casos externos pueden resolver por tipo_doc_entrante.nombre_tramite y tipo_tramite = 2 . Casos con radicadoExterno asociado a expediente pueden consultar por PRODUCCION . No se exponen IDs legacy de lista de chequeo. Los errores son funcionales, trazables y sanitizados. Logs permiten reconstruir la fuente de resolucion sin consultar SQL crudo. Pruebas unitarias/focales pasan. E2E vivo pasa y trae datos reales. Documentacion tecnica queda actualizada y lista para opsxj prompt-review . Entregable final El agente debe entregar: Resumen de archivos modificados por repo. Contrato API final, incluyendo Swagger/OpenAPI si aplica. Tabla de servicios/repositorios creados o reutilizados. Codigos de error Code , UserMessage , requestId , errorCode y metaStatus . Evidencia de build, pruebas focales y E2E real. Rutas de documentacion tecnica actualizada. Riesgos residuales y decisiones de compatibilidad. Comandos esperados de verificacion Adaptar rutas si el repo cambia, pero ejecutar como minimo: dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter TipologiasDocumentales
$env:RUN_TIPDOC_CONTEXT_LIVE_E2E='1'
npm.cmd --prefix Tools/e2e-agent run test -- test/tipologiasContextoResolver.live.e2e.test.js
.\Tools\jira-open\opsxj.ps1 prompt-review Docs\GestorDocumental\TipologiasDocumentales\Core\resolver-contexto-tipologias-externas\PROMPT-IMPLEMENTACION-Resolver-Contexto-Tipologias-Externas.md

## Decision Update 2026-06-29

- `NombreRutaWorkflow` no es parametro esperado del frontend. Se conserva en DTO solo por compatibilidad legacy.
- Para `WORKFLOW`, el consumidor debe enviar `contexto=WORKFLOW`, `idTareaWf` e `idRutaWf`.
- El backend resuelve `NombreRutaWorkflow` consultando `rutas_workflow.Nombre_Ruta` por `id_Ruta = idRutaWf`, valida el identificador y usa ese valor para `dat_adic_tar{NombreRutaWorkflow}`.
- Las pruebas E2E vivas deben consumir el endpoint sin `nombreRutaWorkflow`.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-304-implementacion-resolver-contexto-tipolog.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR after functional repos are merged and evidence is attached.

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | Request fields are additive and response is unchanged |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs merged | `DapperCrudEngine + QueryOptions` only, dynamic identifiers validated |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs and MiApp.Repository merged | Resolver returns functional errors and preserves SCRUM-303 behavior |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Repository and MiApp.Services merged | Modular DI only, no SQL in controller |
| 5 | DocuArchiCore | final_integration | full_reconstruct | functional PRs merged | OpenSpec validation, prompt-review, E2E evidence and full reconstruct pass |

## Debt Decisions

- `SolicitaListaTipologiasDocumentalesRepository` currently uses direct Dapper via `IDbConnectionFactory`. SCRUM-304 must not extend that pattern. Any touched query in this repository must be migrated to `IDapperCrudEngine.GetAllAsync` with `QueryOptions`.
- Dynamic workflow tables must be resolved through a centralized helper compatible with `QueryOptions`; local string interpolation of `dat_adic_tar{nombreRuta}` is not acceptable for new SCRUM-304 code.
- Provider RADICACION already has reusable lookups for `ra_sii_cache_exepediente` and `ra_relacion_radicado_externo_expediente`; reuse or adapt those sources before duplicating SQL.
- `MiApp.Models` remains conditional. Prefer private repository/service row classes unless the model is consumed across repositories.
