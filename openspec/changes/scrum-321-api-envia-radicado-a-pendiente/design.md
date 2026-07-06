## Context

- Jira issue key: SCRUM-321
- Jira summary: API-ENVIA-RADICADO-A-PENDIENTE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-321

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Radicacion Core API 04 - Enviar radicado activo a pendiente ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ESPERADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actua como Arquitecto Backend .NET senior especializado en: migracion legacy VB/WebForms hacia API .NET moderna; mutaciones transaccionales de bajo riesgo; arquitectura Controller -> Service -> Repository; DapperCrudEngine y QueryOptions; contratos AppResponses<T> ; claims de usuario ( defaulalias , usuarioid ); validacion de pertenencia funcional; errores funcionales sanitizados; compatibilidad con frontend React; paridad funcional legacy sin copiar implementacion insegura. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear la API: POST /api/radicacion/pendientes/{idEstadoRadicado}/enviar-pendiente Debe subir un radicado activo de gestion documental a pendiente: estado 0 -> estado 1 La transicion valida es estricta. No actualizar registros que no esten actualmente en estado = 0 . Relacion con prompts previos: PROMPT-01-BE-LISTADO-PENDIENTES-APPTABLE.md gobierna el listado y no cambia estados; PROMPT-02-BE-ESTADO-ACTIVO-CONTEXTO-DOCUMENTAL.md detecta/restaura activo y no cambia estados; PROMPT-03-BE-CONTADOR-PENDIENTES.md cuenta pendientes y no cambia estados; este prompt gobierna solo enviar-pendiente ; PROMPT-05-BE-TOMAR-PENDIENTE-CONTEXTO-WORKFLOW.md gobierna tomar y workflow. Esta API desbloquea PROMPT-FE-07-Enviar-Tramite-Activo-A-Pendiente.md . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RESTRICCIONES CRITICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Estas restricciones son obligatorias y bloqueantes: SQL concatenado: prohibido; SQL con valores dinamicos: siempre parametrizado; no interpolar valores de usuario, claims, ids, alias ni filtros dentro de SQL; todo valor dinamico debe viajar por QueryOptions.Filters , parametros Dapper o mecanismo parametrizado equivalente; no consumir .asmx , Session legacy ni WebForms; no aceptar usuarioid , alias, plantilla ni radicador desde body/query; no permitir cambio de estado si el registro no pertenece al usuario radicador relacionado; no permitir cambio de estado si el registro no esta en estado = 0 ; no exigir id_tarea_workflow ; no borrar documentos; no borrar gabinete; no ejecutar logica frontend como eliminar_gestion_soporte_documental ; no activar Documentos despues de enviar a pendiente; no crear workflow; no registrar tokens, passwords, connection strings, contenido documental ni SQL sensible en logs; no exponer excepciones crudas al frontend. Controller boundary: los controllers no deben ejecutar SQL; los controllers no deben acceder directo a repositories; los controllers deben validar claims y delegar a service/use case; todo endpoint nuevo debe declarar [ApiController] ; todo endpoint nuevo debe declarar [Authorize] ; todo endpoint nuevo debe documentarse para Swagger/OpenAPI con XML comments y ProducesResponseType . Patron de errores obligatorio para API critica: usar ErrorCatalog cuando exista en el dominio; usar ErrorDescriptor cuando exista en el dominio; usar ErrorResponseFactory cuando exista en el dominio; exigir Sanitizacion de errores antes de retornar respuesta publica; si el modulo aun no tiene esos helpers, crear/adaptar un patron equivalente sin romper contratos existentes; errores y metadata deben incluir requestId ; errores y metadata deben incluir Code ; errores y metadata deben incluir UserMessage ; errores tecnicos internos deben quedar en logs sanitizados, no en el contrato publico. Observabilidad minima: registrar requestId ; registrar durationMs ; registrar errorCode ; registrar metaStatus ; registrar operacion RadicacionPendientes.EnviarPendiente ; registrar idEstadoRadicado ; registrar estadoAnterior y estadoActual cuando la mutacion sea exitosa; no registrar JWT, Authorization , password, connection strings, contenido documental ni SQL sensible. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RUTAS CANONICAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Rutas fisicas canonicas esperadas: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
DocuArchi.Api\Controllers\Radicacion\Tramite\RadicacionPendientesController.cs
MiApp.Services\Service\Radicacion\Tramite\EnviarRadicadoPendienteService.cs
MiApp.Repository\Repositorio\Radicador\Tramite\EnviarRadicadoPendienteRepository.cs
MiApp.DTOs\DTOs\Radicacion\Tramite\EnviarRadicadoPendienteDtos.cs Rutas API canonicas: POST /api/radicacion/pendientes/{idEstadoRadicado}/enviar-pendiente DI canonico: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api\Infrastructure\DependencyInjection\ Regla DI: preferir extension method modular, por ejemplo AddRadicacionPendientes(...) o extender el modulo de DI de Radicacion si ya existe; Program.cs debe quedar limitado a llamada de alto nivel del tipo builder.Services.Add<Modulo>(builder.Configuration) ; evitar seguir creciendo Program.cs con registros individuales salvo que la convencion actual no tenga alternativa y quede documentado. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DOCUMENTACION TECNICA OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear o actualizar documentacion tecnica en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs\Architecture\Radicacion\Core\BE-API-04-enviar-radicado-pendiente\ Archivos obligatorios: 01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md La documentacion debe: ubicar y actualizar documentacion existente relacionada si ya existe; si no se encuentra documentacion previa, dejarlo indicado en 01-Resumen.md ; documentar funciones, parametros, retorno y errores; documentar contrato API completo; documentar validaciones de claims; documentar regla estricta estado 0 -> 1 ; documentar politica para registro ya pendiente; documentar impacto frontend: limpiar contexto y desactivar Documentos solo con respuesta exitosa; documentar pruebas ejecutadas y evidencia; cada archivo en Diagramas/ debe contener Mermaid o representacion renderizable. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO OBLIGATORIO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Prompt frontend relacionado: D:\imagenesda\GestorDocumental\DocuArchiCore.react\docs\Architecture\RadicacionSimplificadaMigration\PROMPT-FE-07-Enviar-Tramite-Activo-A-Pendiente.md Prompt backend origen: D:\imagenesda\GestorDocumental\DocuArchiCore.react\docs\Architecture\RadicacionSimplificadaMigration\PROMPT-BE-API-04-Enviar-Radicado-Pendiente.md Backend moderno relacionado: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\Radicacion\Tramite\RadicacionPendientesController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\Radicador\PlantillaRadicado\RaRadEstadosModuloRadicacionR.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\Radicacion\Tramite\
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\Radicador\Tramite\ Legacy origen: envia_tarea_pendiente_radicado(id_registro_estado)
Service_actualiza_estado_registro_radicado_pendiente(id_registro_estado, 1)
Actualiza_estado_registro_modulo_radicacion(id_registro_estado, 1) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ SEMANTICA DE ESTADOS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ estado = 0
  Radicado activo/asignado para gestion documental.
  Habilita Documentos.
  Es el unico estado permitido como origen de esta API.

estado = 1
  Radicado pendiente.
  Se muestra en lista de pendientes.
  No habilita Documentos.
  Es el estado destino de esta API. No invertir esta semantica. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTRATO OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Request: public sealed class EnviarRadicadoPendienteRequestDto
{
    public string? Motivo { get; set; }
} Response: public sealed class EnviarRadicadoPendienteResponseDto
{
    public long IdEstadoRadicado { get; set; }
    public string? ConsecutivoRadicado { get; set; }
    public int EstadoAnterior { get; set; } = 0;
    public int EstadoActual { get; set; } = 1;
    public bool TieneTramiteDocumentalActivoEstado0 { get; set; } = false;
    public string DestinoPostRegistro { get; set; } = "resumen";
    public string Mensaje { get; set; } = string.Empty;
} Contrato: AppResponses<EnviarRadicadoPendienteResponseDto> Politica obligatoria para estado = 1 antes de llamar: Error funcional controlado, sin update. Justificacion: la transicion de esta API es estricta estado 0 -> 1 ; responder idempotente puede ocultar doble ejecucion o estado local desactualizado; frontend debe conservar contexto si backend rechaza la mutacion. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ SERVICE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Responsabilidades: validar idEstadoRadicado > 0 ; validar idUsuarioGestion > 0 ; validar defaultDbAlias ; resolver usuario radicador relacionado desde usuario gestion; resolver plantilla default si el patron de pertenencia lo exige; consultar registro por id_estado_radicado ; validar que el registro exista; validar que pertenezca al usuario radicador relacionado; validar que este actualmente en estado = 0 ; rechazar estado = 1 con error funcional controlado; rechazar cualquier estado distinto de 0 con error funcional controlado; ejecutar update estricto estado 0 -> 1 ; validar rowsAffected = 1 ; retornar DestinoPostRegistro = "resumen" ; retornar TieneTramiteDocumentalActivoEstado0 = false ; no exigir id_tarea_workflow ; no consumir ASMX; no usar HttpContext.Session . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REPOSITORY ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Responsabilidades: consultar registro minimo por id_estado_radicado ; validar pertenencia con id_usuario_radicado ; actualizar solo cuando el estado actual sea 0 ; usar QueryOptions o repositorio parametrizado equivalente; retornar rowsAffected ; no actualizar id_tarea_workflow ; no actualizar datos documentales. Update objetivo funcional: UPDATE ra_rad_estados_modulo_radicacion
SET estado = 1
WHERE id_estado_radicado = @idEstadoRadicado
  AND estado = 0
  AND id_usuario_radicado = @idUsuarioRadicador Si el repository requiere filtrar por plantilla default, agregar: AND system_plantilla_radicado_id_Plantilla = @idPlantilla Los nombres de parametros son ilustrativos. Deben ajustarse al patron del repository sin perder parametrizacion. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTROLLER ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Ruta base recomendada: api/radicacion Endpoint: [HttpPost("pendientes/{idEstadoRadicado:long}/enviar-pendiente")] Debe: validar claim defaulalias ; validar claim usuarioid ; retornar BadRequest si falta claim; retornar error controlado si usuarioid no es entero; delegar reglas al service; retornar Ok(result) si success=true ; retornar BadRequest(result) si success=false ; no contener SQL; no contener logica de transicion. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RELACION CON FRONTEND ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Frontend FE-07 debe: llamar esta API solo cuando hay contexto activo estado = 0 ; no limpiar contexto ni desactivar Documentos hasta respuesta exitosa; con estadoActual = 1 , limpiar contexto documental activo; con estadoActual = 1 , desactivar Documentos ; refrescar contador/listado si estan montados; navegar a resumen o ruta base de radicacion; si backend retorna error, conservar contexto activo. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PRUEBAS OBLIGATORIAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear o actualizar pruebas focales: tests\TramiteDiasVencimiento.Tests\EnviarRadicadoPendienteServiceTests.cs
tests\TramiteDiasVencimiento.Tests\EnviarRadicadoPendienteRepositoryTests.cs
tests\TramiteDiasVencimiento.Tests\RadicacionPendientesControllerTests.cs Casos minimos: success cambia estado 0 -> 1 ; id invalido retorna error funcional; registro no encontrado retorna error funcional; registro de otro usuario no se actualiza; registro en estado = 1 retorna error funcional controlado sin update; registro en estado distinto de 0 o 1 retorna error funcional controlado sin update; no exige id_tarea_workflow ; repository error retorna success=false ; claim defaulalias faltante retorna BadRequest ; claim usuarioid faltante retorna BadRequest ; usuarioid no numerico retorna error controlado; errores sanitizados incluyen requestId , Code y UserMessage ; logs no contienen tokens, passwords, connection strings, contenido documental ni SQL sensible. Comandos esperados: dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~EnviarRadicadoPendiente|FullyQualifiedName~RadicacionPendientesController"
dotnet build DocuArchiCore.sln --configuration Debug --no-restore E2E obligatoria en Tools/e2e-agent/ pruebas reales. toma datos de contexto de pruebas existentes. si no tienes datos solicita. adiciona pruebas de concurrencia. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CRITERIOS DE ACEPTACION ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Existe POST /api/radicacion/pendientes/{idEstadoRadicado}/enviar-pendiente . Retorna AppResponses<EnviarRadicadoPendienteResponseDto> . Cambia exclusivamente estado 0 -> 1 . Rechaza registros que no esten en estado = 0 . Rechaza estado = 1 con error funcional controlado sin update. No exige id_tarea_workflow . No borra documentos. No borra gabinete. No consume ASMX. No usa Session legacy. SQL concatenado queda prohibido y no debe introducirse. La respuesta exitosa retorna DestinoPostRegistro = "resumen" . La respuesta exitosa retorna TieneTramiteDocumentalActivoEstado0 = false . Tests focales cubren success, id invalido, no encontrado, usuario no autorizado, estado distinto de 0, ya pendiente y error repository. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ FUERA DE ALCANCE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ No implementar en esta fase: listado de pendientes; contador de pendientes; estado activo; tomar pendiente; creacion de workflow; cambio de estado 1 -> 0 ; carga documental; digitalizacion; visor PDF; integracion frontend; endpoints ASMX; cambios de esquema de base de datos. APIs relacionadas: GET  /api/tramite/tramites/apListaRadicadosPendientes
POST /api/tramite/tramites/apListaRadicadosPendientes
GET  /api/radicacion/pendientes/estado-activo
GET  /api/radicacion/pendientes/contador
POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ENTREGABLE FINAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ El cierre debe entregar: resumen tecnico de archivos modificados; ruta API implementada; contrato AppResponses<EnviarRadicadoPendienteResponseDto> documentado; evidencia de tests unitarios/build; evidencia de Swagger/OpenAPI o XML comments; documentacion tecnica creada/actualizada; evidencia de update estricto estado 0 -> 1 ; riesgos residuales; confirmacion de que no se exigio id_tarea_workflow ; confirmacion de que no se borro documento ni gabinete; confirmacion de que no se consumio legacy; confirmacion de que SQL concatenado queda prohibido y no se introdujo; confirmacion de logs sanitizados.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-321-api-envia-radicado-a-pendiente.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/419

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO contract compiles |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs | repository tests pass |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | service tests pass |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services, MiApp.Repository | controller/DI tests pass |
| 5 | DocuArchiCore | final_integration | full_reconstruct | all satellite PRs merged | full build, OpenSpec, E2E and validation evidence pass |
