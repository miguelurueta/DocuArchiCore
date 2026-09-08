## Context

- Jira issue key: SCRUM-322
- Jira summary: API-TOMAR-RADICADO-DE-PENDIENTE-CONTEXTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-322

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Radicacion Core API 05 - Tomar radicado pendiente para gestion documental ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ESPERADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actua como Arquitecto Backend .NET senior especializado en: migracion legacy VB/WebForms hacia API .NET moderna; transacciones de negocio; workflow documental; arquitectura Controller -> Service -> Repository; DapperCrudEngine y QueryOptions; contratos AppResponses<T> ; claims de usuario ( defaulalias , defaulaliaswf , usuarioid ); restauracion de contexto documental; observabilidad y errores funcionales; paridad funcional legacy sin copiar implementacion insegura. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear la API: POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar Debe tomar un radicado pendiente y dejarlo activo para gestion documental: estado 1 -> estado 0 Si id_tarea_workflow = 0 , backend debe crear/relacionar workflow antes de activar documentos. Relacion con prompts previos: PROMPT-01-BE-LISTADO-PENDIENTES-APPTABLE.md gobierna el listado y no toma radicados; PROMPT-02-BE-ESTADO-ACTIVO-CONTEXTO-DOCUMENTAL.md gobierna restauracion de activo y no cambia estados; PROMPT-03-BE-CONTADOR-PENDIENTES.md cuenta pendientes y no cambia estados; PROMPT-04-BE-ENVIAR-ACTIVO-A-PENDIENTE.md gobierna estado 0 -> 1 ; este prompt gobierna solo estado 1 -> 0 y workflow cuando falte id_tarea_workflow . Esta API desbloquea PROMPT-FE-05-Modal-Pendientes-AppTable-Asignacion-Radicado.md . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RESTRICCIONES CRITICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Estas restricciones son obligatorias y bloqueantes: SQL concatenado: prohibido; SQL con valores dinamicos: siempre parametrizado; no interpolar valores de usuario, claims, ids, alias ni filtros dentro de SQL; todo valor dinamico debe viajar por QueryOptions.Filters , parametros Dapper o mecanismo parametrizado equivalente; no consumir .asmx , Session legacy ni WebForms; no aceptar usuarioid , alias, plantilla ni radicador desde body/query; no permitir que frontend cree workflow; no activar Documentos si no queda estado = 0 ; no cambiar estado sin verificar pertenencia del radicado al usuario radicador relacionado; no permitir tomar si el usuario ya tiene otro activo estado = 0 ; no dejar estado = 0 si falla workflow; no prometer atomicidad fuerte entre bases/aliases distintos sin comprobar que comparten conexion transaccional; no actualizar estado = 0 antes de tener id_tarea_workflow final cuando el registro no lo tenga; no registrar tokens, passwords, connection strings, contenido documental ni SQL sensible en logs; no exponer excepciones crudas al frontend. Controller boundary: los controllers no deben ejecutar SQL; los controllers no deben acceder directo a repositories; los controllers deben validar claims y delegar a service/use case; todo endpoint nuevo debe declarar [ApiController] ; todo endpoint nuevo debe declarar [Authorize] ; todo endpoint nuevo debe documentarse para Swagger/OpenAPI con XML comments y ProducesResponseType . Patron de errores obligatorio para API critica: usar ErrorCatalog cuando exista en el dominio; usar ErrorDescriptor cuando exista en el dominio; usar ErrorResponseFactory cuando exista en el dominio; exigir Sanitizacion de errores antes de retornar respuesta publica; si el modulo aun no tiene esos helpers, crear/adaptar un patron equivalente sin romper contratos existentes; errores y metadata deben incluir requestId ; errores y metadata deben incluir Code ; errores y metadata deben incluir UserMessage ; errores tecnicos internos deben quedar en logs sanitizados, no en el contrato publico. Observabilidad minima: registrar requestId ; registrar durationMs ; registrar errorCode ; registrar metaStatus ; registrar operacion RadicacionPendientes.Tomar ; registrar idEstadoRadicado ; registrar si workflowFueCreado ; registrar idTareaWorkflow final cuando exista; no registrar JWT, Authorization , password, connection strings, contenido documental ni SQL sensible. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RUTAS CANONICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Rutas fisicas canonicas esperadas: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
DocuArchi.Api\Controllers\Radicacion\Tramite\RadicacionPendientesController.cs
MiApp.Services\Service\Radicacion\Tramite\TomarRadicadoPendienteService.cs
MiApp.Repository\Repositorio\Radicador\Tramite\TomarRadicadoPendienteRepository.cs
MiApp.DTOs\DTOs\Radicacion\Tramite\TomarRadicadoPendienteDtos.cs Rutas API canonicas: POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar DI canonico: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api\Infrastructure\DependencyInjection\ Regla DI: preferir extension method modular, por ejemplo AddRadicacionPendientes(...) o extender el modulo de DI de Radicacion si ya existe; Program.cs debe quedar limitado a llamada de alto nivel del tipo builder.Services.Add<Modulo>(builder.Configuration) ; evitar seguir creciendo Program.cs con registros individuales salvo que la convencion actual no tenga alternativa y quede documentado. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DOCUMENTACION TECNICA OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear o actualizar documentacion tecnica en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs\Architecture\Radicacion\Core\BE-API-05-tomar-radicado-pendiente\ Archivos obligatorios: 01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md La documentacion debe: ubicar y actualizar documentacion existente relacionada si ya existe; si no se encuentra documentacion previa, dejarlo indicado en 01-Resumen.md ; documentar funciones, parametros, retorno y errores; documentar contrato API completo; documentar validaciones de claims; documentar regla estricta estado 1 -> 0 ; documentar bloqueo por activo existente; documentar orquestacion workflow cuando id_tarea_workflow = 0 ; documentar estrategia transaccional o compensatoria; documentar compatibilidad con contexto documental de BE-01B; documentar pruebas ejecutadas y evidencia; cada archivo en Diagramas/ debe contener Mermaid o representacion renderizable. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO OBLIGATORIO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Prompt frontend relacionado: D:\imagenesda\GestorDocumental\DocuArchiCore.react\docs\Architecture\RadicacionSimplificadaMigration\PROMPT-FE-05-Modal-Pendientes-AppTable-Asignacion-Radicado.md Prompt backend origen: D:\imagenesda\GestorDocumental\DocuArchiCore.react\docs\Architecture\RadicacionSimplificadaMigration\PROMPT-BE-API-05-Tomar-Radicado-Pendiente.md Backend moderno relacionado: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\Radicacion\Tramite\RadicacionPendientesController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\Radicador\PlantillaRadicado\RaRadEstadosModuloRadicacionR.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\Workflow\RutaTrabajo\RegistroRadicadoTareaWorkflowRepository.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\Workflow\RutaTrabajo\ Legacy origen: asigna_tarea_pendiente_radicado(id_tarea_workflow, id_registro_estado)
Service_solicita_estado_radicado_asignado_usuario_gestion_documentos(...)
Service_registra_flujo_tarea_workflow_radicado_simple(id_registro_estado)
Service_actualiza_estado_registro_radicado_pendiente(id_registro_estado, 0)
ClassWorkflow.Registra_flujo_tarea_workflow_radicado_simple(...) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ SEMANTICA DE ESTADOS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ estado = 1
  Radicado pendiente.
  Se muestra en lista de pendientes.
  Es el unico estado permitido como origen de esta API.

estado = 0
  Radicado activo/asignado para gestion documental.
  Habilita Documentos.
  Bloquea que el usuario tome otro pendiente.
  Es el estado destino de esta API. No invertir esta semantica. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTRATO OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Request: public sealed class TomarRadicadoPendienteRequestDto
{
    public long? IdTareaWorkflow { get; set; }
} Response: public sealed class TomarRadicadoPendienteResponseDto
{
    public long IdEstadoRadicado { get; set; }
    public long? IdRadicado { get; set; }
    public string ConsecutivoRadicado { get; set; } = string.Empty;
    public long IdTareaWorkflow { get; set; }
    public int EstadoAnterior { get; set; } = 1;
    public int EstadoActual { get; set; } = 0;
    public bool RequiereGestionDocumental { get; set; } = true;
    public bool TieneTramiteDocumentalActivoEstado0 { get; set; } = true;
    public string DestinoPostRegistro { get; set; } = "documentos";
    public TomarRadicadoPendienteContextoDocumentalDto? ContextoDocumental { get; set; }
    public TomarRadicadoPendienteMetadataOperativaDto MetadataOperativa { get; set; } = new();
} Contrato: AppResponses<TomarRadicadoPendienteResponseDto> El response debe ser compatible con GET /api/radicacion/pendientes/estado-activo para que FE-05 y FE-06 alimenten el mismo contexto documental. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ SERVICE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Responsabilidades: validar idEstadoRadicado > 0 ; validar idUsuarioGestion > 0 ; validar defaultDbAlias ; validar defaulaliaswf si la orquestacion workflow lo requiere; resolver usuario radicador relacionado desde usuario gestion; resolver plantilla default; consultar registro por id_estado_radicado ; validar que el registro exista; validar que pertenezca al usuario radicador relacionado; validar que este actualmente en estado = 1 ; validar que el usuario no tenga otro activo estado = 0 ; si ya tiene activo, bloquear con mensaje funcional: Tarea asignada para gestion y asignacion, debe terminar la tarea actual o subirla a estado pendiente para continuar con la asignacion. si id_tarea_workflow > 0 , actualizar estado = 0 ; si id_tarea_workflow = 0 , crear/relacionar workflow y luego actualizar estado = 0 ; retornar idTareaWorkflow final; retornar DestinoPostRegistro = "documentos" ; retornar TieneTramiteDocumentalActivoEstado0 = true ; retornar contexto documental compatible con BE-01B; no permitir activar Documentos si no se pudo dejar estado = 0 ; no consumir ASMX; no usar HttpContext.Session . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ORQUESTACION WORKFLOW ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Secuencia legacy de referencia: consulta estructura del estado radicado; resuelve flujo por tipo de tramite; resuelve actividad inicial; resuelve tipo de modulo soporte documental; calcula fecha; registra flujo documento; relaciona id_tarea_workflow en ra_rad_estados_modulo_radicacion ; actualiza estado = 0 . Regla moderna: reutilizar servicios/repositories de workflow existentes si ya cubren registro de tarea; preferir RegistroRadicadoTareaWorkflowRepository o servicio moderno equivalente; si falta una pieza de workflow, crear service de orquestacion backend, no pasar responsabilidad al frontend; si workflow y update de estado comparten conexion/base, usar transaccion real; si workflow y update cruzan aliases/bases, documentar compensacion y no prometer atomicidad fuerte; si falla workflow, no actualizar estado = 0 ; si falla update despues de crear workflow, registrar inconsistencia controlada y estrategia de compensacion; registrar error funcional si no hay actividad inicial de flujo. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REPOSITORY ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Responsabilidades: consultar registro minimo por id_estado_radicado ; validar pertenencia con id_usuario_radicado ; consultar activo existente estado = 0 para el mismo usuario/plantilla; actualizar solo cuando el estado actual sea 1 ; relacionar id_tarea_workflow cuando se cree workflow; usar QueryOptions o repositorio parametrizado equivalente; retornar rowsAffected ; no cargar documentos; no modificar gabinete. Update objetivo funcional con tarea existente: UPDATE ra_rad_estados_modulo_radicacion
SET estado = 0
WHERE id_estado_radicado = @idEstadoRadicado
  AND estado = 1
  AND id_usuario_radicado = @idUsuarioRadicador Update objetivo funcional con tarea creada: UPDATE ra_rad_estados_modulo_radicacion
SET estado = 0,
    id_tarea_workflow = @idTareaWorkflow
WHERE id_estado_radicado = @idEstadoRadicado
  AND estado = 1
  AND id_usuario_radicado = @idUsuarioRadicador Si el repository requiere filtrar por plantilla default, agregar: AND system_plantilla_radicado_id_Plantilla = @idPlantilla Los nombres de parametros son ilustrativos. Deben ajustarse al patron del repository sin perder parametrizacion. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTROLLER ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Ruta base recomendada: api/radicacion Endpoint: [HttpPost("pendientes/{idEstadoRadicado:long}/tomar")] Debe: validar claim defaulalias ; validar claim usuarioid ; validar defaulaliaswf si workflow lo requiere; retornar BadRequest si falta claim obligatorio; retornar error controlado si usuarioid no es entero; delegar reglas al service; retornar Ok(result) si success=true ; retornar BadRequest(result) si success=false ; no contener SQL; no contener logica de workflow. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RELACION CON FRONTEND ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Frontend FE-05 debe: ejecutar esta API al disparar accion asignacion-tarea ; enviar idTareaWorkflow cuando venga en payload de fila; validar que backend retorne estadoActual = 0 ; guardar contexto post-radicacion compatible con FE-06; activar Documentos solo si estadoActual = 0 ; navegar a /dashboard/radicacion/registro/{idEstadoRadicado}/documentos ; refrescar contador/listado; si backend bloquea por activo existente, mostrar mensaje y no navegar. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PRUEBAS OBLIGATORIAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear o actualizar pruebas focales: tests\TramiteDiasVencimiento.Tests\TomarRadicadoPendienteServiceTests.cs
tests\TramiteDiasVencimiento.Tests\TomarRadicadoPendienteRepositoryTests.cs
tests\TramiteDiasVencimiento.Tests\RadicacionPendientesControllerTests.cs Casos minimos: success con id_tarea_workflow > 0 cambia estado 1 -> 0 ; success con id_tarea_workflow = 0 crea/relaciona workflow y cambia estado 1 -> 0 ; bloquea si ya hay activo estado = 0 ; id invalido retorna error funcional; registro no encontrado retorna error funcional; registro de otro usuario no se actualiza; registro en estado distinto de 1 retorna error funcional controlado sin update; falla workflow y no deja estado = 0 ; falla update despues de workflow queda registrada/controlada; claim defaulalias faltante retorna BadRequest ; claim usuarioid faltante retorna BadRequest ; claim defaulaliaswf faltante retorna BadRequest si workflow lo requiere; usuarioid no numerico retorna error controlado; errores sanitizados incluyen requestId , Code y UserMessage ; logs no contienen tokens, passwords, connection strings, contenido documental ni SQL sensible. Comandos esperados: dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~TomarRadicadoPendiente|FullyQualifiedName~RadicacionPendientesController"
dotnet build DocuArchiCore.sln --configuration Debug --no-restore E2E obligatorio en Tools/e2e-agent/ . tomar datos del contexto de pruebas anteriores. si necesitas datos solicitar. las pruebas deben ser reales y generar detalle de tablas  y registros y consultas. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CRITERIOS DE ACEPTACION ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Existe POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar . Retorna AppResponses<TomarRadicadoPendienteResponseDto> . Cambia exclusivamente estado 1 -> 0 . Bloquea si el usuario ya tiene activo estado = 0 . Con id_tarea_workflow > 0 , actualiza estado y retorna la tarea. Con id_tarea_workflow = 0 , crea/relaciona workflow antes de activar. Si falla workflow, no queda activo estado = 0 . Response retorna DestinoPostRegistro = "documentos" . Response retorna TieneTramiteDocumentalActivoEstado0 = true . Response es compatible con contexto documental de estado-activo . No consume ASMX. No usa Session legacy. SQL concatenado queda prohibido y no debe introducirse. Tests focales cubren success con tarea, success creando workflow, activo existente, no encontrado, usuario no autorizado y rollback/compensacion por error workflow. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ FUERA DE ALCANCE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ No implementar en esta fase: listado de pendientes; contador de pendientes; estado activo; enviar a pendiente; cambio de estado 0 -> 1 ; upload documental; visor PDF; digitalizacion; integracion frontend; endpoints ASMX; cambios de esquema de base de datos. APIs relacionadas: GET  /api/tramite/tramites/apListaRadicadosPendientes
POST /api/tramite/tramites/apListaRadicadosPendientes
GET  /api/radicacion/pendientes/estado-activo
GET  /api/radicacion/pendientes/contador
POST /api/radicacion/pendientes/{idEstadoRadicado}/enviar-pendiente ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ENTREGABLE FINAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ El cierre debe entregar: resumen tecnico de archivos modificados; ruta API implementada; contrato AppResponses<TomarRadicadoPendienteResponseDto> documentado; evidencia de tests unitarios/build; evidencia de Swagger/OpenAPI o XML comments; documentacion tecnica creada/actualizada; evidencia de update estricto estado 1 -> 0 ; evidencia de bloqueo por activo existente; evidencia de workflow creado/relacionado cuando aplica; riesgos residuales; confirmacion de que no se activo Documentos sin estado = 0 ; confirmacion de que no se consumio legacy; confirmacion de que SQL concatenado queda prohibido y no se introdujo; confirmacion de logs sanitizados.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-322-api-tomar-radicado-de-pendiente-contexto.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/420

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | contracts compile |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs | repository tests/build |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | service tests/build |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Repository, MiApp.Services | API/controller tests/build |
| 5 | DocuArchiCore | final_integration | full_reconstruct | all satellites | OpenSpec, docs, E2E evidence |
