## Context

- Jira issue key: SCRUM-354
- Jira summary: API-RELACIONAR-RADICADO-CONSULTA-PREVIA
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-354

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Consulta Previa Radicado BE-06 - Anexar expediente y relacionar radicados ROL ESPERADO Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Implementa mutaciones controladas para anexar un nuevo radicado a expediente y relacionar radicados desde Consulta Previa, con transacciones, validaciones, permisos, auditoria, AppResponses<T> , DapperCrudEngine , QueryOptions , errores sanitizados, Swagger/OpenAPI, pruebas unit/focal, E2E real y documentacion enterprise. CONTEXTO ARQUITECTONICO Este prompt migra acciones legacy de asignacion/relacion del panel Panel_Val_Radicacion . Contexto obligatorio: Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-00-GUIA-IMPLEMENTACION-CONSULTA-PREVIA-RADICADO.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-01-ESTRUCTURA-CAMPOS-CONSULTA-PREVIA.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-02-QUERY-RADICADOS-CONSULTA-PREVIA-APPTABLE.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-03-DETALLE-RADICADO-CONSULTA-PREVIA.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-05-COPIAR-DATOS-RADICADO-CONSULTA-PREVIA.md
D:\imagenesda\GestorDocumental\DocuArchiCore.react\docs\Architecture\radicacion ConsultaPreviaRadicado\PROMPT-FRONTEND\PROMPT-FE-06-INTEGRACION-FORMULARIO-PRUEBAS.md Evidencia legacy: tip_event="a_asig_dat_expe"
title="Anexa el nuevo radicado al expediente del radicado seleccionado"
Button_Asignar_relacionado_expediente
Button_Asignar_radicado_relacionado
retorna_check_radicados_gred()
CheckBox_val_remplaza
CheckBox_val_agrega
Hidden_resultado_asignacion_radicado La migracion moderna no debe usar checkboxes de grilla ni botones ocultos. El frontend ejecuta acciones desde DynamicUiTableDto.CellActions/MenuActions o desde detalle; backend recibe request tipado. No migrar CheckBox_* , Button_* , Hidden_* , ids DOM, estado WebForms, FindControl , UpdatePanel , __doPostBack , HTML ni JavaScript legacy como contrato backend. OBJETIVO Crear APIs para las acciones dinamicas: anexar_expediente
relacionar_radicado Endpoints objetivo: POST /api/radicacion/consulta-previa/anexar-expediente
POST /api/radicacion/consulta-previa/relacionar Estas APIs pueden persistir relacion de expediente/radicados solo cuando el request identifica un radicado destino real o una radicacion temporal soportada por el flujo moderno. Deben ser transaccionales y no deben borrar documentos ni expedientes. RUTAS CANONICAS ESPERADAS Implementar exclusivamente en estas rutas fisicas canonicas por repo. Si alguna ruta real difiere, documentar la decision en 00-Contexto-Del-Ticket/06-Decision-De-Implementacion.md antes de continuar. Patron canonico enterprise obligatorio para componentes nuevos: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/ Controller: DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs DTOs: MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs Services: MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/IConsultaPreviaRadicadoActionService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorCatalog.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorDescriptor.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorResponseFactory.cs Repositories: MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/IConsultaPreviaRadicadoRepository.cs
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/ConsultaPreviaRadicadoRepository.cs Models: MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs DI: DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs Tests backend: tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoControllerTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoActionServiceTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoRepositoryTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoErrorCatalogTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoTransactionTests.cs E2E real: Tools/e2e-agent/test/consultaPreviaRadicadoAcciones.live.e2e.test.js
Tools/e2e-agent/reports/consulta-previa-radicado-acciones/ REGLA ANTI-DEUDA SERVICES Prohibido crear archivos .cs directamente en: MiApp.Services/Service/Radicacion/ConsultaPrevia/ Usar: MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/IConsultaPreviaRadicadoActionService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ La raiz solo puede contener subcarpetas. Core/ contiene la fachada/orquestador; Acciones/ contiene mutaciones de anexar expediente y relacionar radicados. Si se necesita mapping o validacion dedicada, crear Mapping/ o Validation/ y documentarlo. INVENTARIO EXPLICITO DE CLASES Y FUNCIONES Controller Ruta: DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs Acciones publicas esperadas: Task<ActionResult<AppResponses<ConsultaPreviaRadicadoAnexarExpedienteResponseDto>>> AnexarExpedienteAsync(
    ConsultaPreviaRadicadoAnexarExpedienteRequestDto request,
    CancellationToken cancellationToken)

Task<ActionResult<AppResponses<ConsultaPreviaRadicadoRelacionResponseDto>>> RelacionarAsync(
    ConsultaPreviaRadicadoRelacionRequestDto request,
    CancellationToken cancellationToken) Responsabilidad: usar [ApiController] ; usar [Authorize] ; validar body no null; validar claim defaulalias ; validar claim usuarioid ; validar permisos backend; resolver requestId desde HttpContext.TraceIdentifier ; no SQL; no acceso directo a repositories; delegar a service/use case; no contener SQL; no acceder directo a repositories; no construir errores manuales fuera de ConsultaPreviaRadicadoErrorResponseFactory ; exponer Swagger/OpenAPI con request, response, codigos HTTP y AppResponses<T> . DTOs Ruta: MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs DTOs publicos obligatorios: ConsultaPreviaRadicadoAnexarExpedienteRequestDto
ConsultaPreviaRadicadoAnexarExpedienteResponseDto
ConsultaPreviaRadicadoRelacionRequestDto
ConsultaPreviaRadicadoRelacionResponseDto
ConsultaPreviaRadicadoRelacionOperacionDto Contrato anexar expediente: type ConsultaPreviaRadicadoAnexarExpedienteRequestDto = {
  radicadoOrigen: string;
  radicadoDestino?: string | null;
  idRadicacionTemporal?: number | null;
  expedienteOrigen?: string | null;
  modo: 'remplaza' | 'agrega';
  confirmar?: boolean;
};

type ConsultaPreviaRadicadoAnexarExpedienteResponseDto = {
  radicadoOrigen: string;
  radicadoDestino?: string | null;
  idRadicacionTemporal?: number | null;
  expedienteRelacionado: string;
  modo: 'remplaza' | 'agrega';
  aplicado: boolean;
  requiereConfirmacion: boolean;
  totalExpedientesRelacionados: number;
  requestId: string;
}; Contrato relacionar: type ConsultaPreviaRadicadoRelacionRequestDto = {
  radicadoOrigen: string;
  radicadoDestino?: string | null;
  idRadicacionTemporal?: number | null;
  modo: 'remplaza' | 'agrega';
  tipoRelacion: 'relacionado' | 'antecedente' | 'respuesta' | 'otro';
  confirmar?: boolean;
};

type ConsultaPreviaRadicadoRelacionResponseDto = {
  radicadoOrigen: string;
  radicadoDestino?: string | null;
  idRadicacionTemporal?: number | null;
  modo: 'remplaza' | 'agrega';
  tipoRelacion: string;
  totalRelaciones: number;
  aplicado: boolean;
  duplicadoEvitado: boolean;
  requestId: string;
}; Ambas respuestas deben estar envueltas en: AppResponses<ConsultaPreviaRadicadoAnexarExpedienteResponseDto>
AppResponses<ConsultaPreviaRadicadoRelacionResponseDto> Reglas: No aceptar payload basado en controles HTML. No aceptar lista de ids tomada de grilla legacy sin validacion. confirmar=false o ausente puede devolver requiereConfirmacion=true cuando aplique sin persistir. Models internos Ruta: MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs Modelos esperados: ConsultaPreviaRadicadoAnexarExpedienteCommand
ConsultaPreviaRadicadoRelacionCommand
ConsultaPreviaRadicadoRelacionOperacionModel
ConsultaPreviaRadicadoRelacionResult Service Rutas: MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/IConsultaPreviaRadicadoActionService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionService.cs Firmas publicas esperadas: Task<AppResponses<ConsultaPreviaRadicadoAnexarExpedienteResponseDto>> AnexarExpedienteAsync(
    ConsultaPreviaRadicadoAnexarExpedienteRequestDto request,
    string defaultDbAlias,
    long usuarioId,
    IReadOnlyCollection<string> permisos,
    string requestId,
    CancellationToken cancellationToken)

Task<AppResponses<ConsultaPreviaRadicadoRelacionResponseDto>> RelacionarAsync(
    ConsultaPreviaRadicadoRelacionRequestDto request,
    string defaultDbAlias,
    long usuarioId,
    IReadOnlyCollection<string> permisos,
    string requestId,
    CancellationToken cancellationToken) Funciones privadas o internas esperadas: ValidateAnexarExpedienteRequest
ValidateRelacionRequest
ValidatePermissions
NormalizeRadicado
NormalizeModo
NormalizeTipoRelacion
ResolveDestino
ValidateOrigenExists
ValidateExpedienteOrigen
BuildAnexarCommand
BuildRelacionCommand
MapAnexarResponse
MapRelacionResponse Responsabilidad: validar radicado origen; validar existencia de radicado origen; validar radicado destino o radicacion temporal segun flujo moderno disponible; validar permisos reales en backend; coordinar transaccion en repository o unit of work existente; evitar duplicados en modo agrega ; aplicar remplaza solo al alcance del mismo tipo de relacion; no borrar documentos ni expedientes; construir AppResponses<T> ; usar ConsultaPreviaRadicadoErrorResponseFactory para errores. Repository Rutas: MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/IConsultaPreviaRadicadoRepository.cs
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/ConsultaPreviaRadicadoRepository.cs Firmas publicas esperadas: Task<bool> RadicadoExistsAsync(string radicado, string defaultDbAlias, string requestId, CancellationToken cancellationToken)

Task<ConsultaPreviaRadicadoRelacionResult> AnexarExpedienteAsync(
    ConsultaPreviaRadicadoAnexarExpedienteCommand command,
    string defaultDbAlias,
    string requestId,
    CancellationToken cancellationToken)

Task<ConsultaPreviaRadicadoRelacionResult> RelacionarRadicadosAsync(
    ConsultaPreviaRadicadoRelacionCommand command,
    string defaultDbAlias,
    string requestId,
    CancellationToken cancellationToken) Responsabilidad: usar DapperCrudEngine + QueryOptions para lecturas; usar mecanismo transaccional existente para escrituras; parametrizar radicados e ids; no concatenar SQL; no aceptar nombres de tablas o columnas desde frontend; registrar cambios con auditoria funcional si el modulo la tiene; garantizar rollback ante error; no borrar documentos ni expedientes; no construir AppResponses<T> si el patron local permite retornar modelos internos. Permisos Definir claims modernos si no existen: DocuArchiRAClaims.ConsultaPreviaAnexarExpediente
DocuArchiRAClaims.ConsultaPreviaRelacionarRadicado Si el dominio ya tiene permisos equivalentes para radicacion, reutilizarlos y documentar la equivalencia en 00-Contexto-Del-Ticket/06-Decision-De-Implementacion.md . La seguridad real debe estar en backend. El frontend solo oculta o muestra acciones. Errores Rutas: MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorCatalog.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorDescriptor.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorResponseFactory.cs Funciones esperadas: ConsultaPreviaRadicadoErrorCatalog.Get
ConsultaPreviaRadicadoErrorCatalog.All
ConsultaPreviaRadicadoErrorResponseFactory.Validation
ConsultaPreviaRadicadoErrorResponseFactory.Forbidden
ConsultaPreviaRadicadoErrorResponseFactory.Conflict
ConsultaPreviaRadicadoErrorResponseFactory.Repository
ConsultaPreviaRadicadoErrorResponseFactory.Unexpected
ConsultaPreviaRadicadoErrorResponseFactory.FromDescriptor Codigos funcionales minimos: CONSULTA_PREVIA_RELACION_REQUEST_INVALIDO
CONSULTA_PREVIA_RELACION_RADICADO_ORIGEN_INVALIDO
CONSULTA_PREVIA_RELACION_RADICADO_ORIGEN_NOT_FOUND
CONSULTA_PREVIA_RELACION_DESTINO_INVALIDO
CONSULTA_PREVIA_RELACION_EXPEDIENTE_NO_EXISTE
CONSULTA_PREVIA_RELACION_MODO_INVALIDO
CONSULTA_PREVIA_RELACION_TIPO_INVALIDO
CONSULTA_PREVIA_RELACION_DUPLICADA
CONSULTA_PREVIA_RELACION_FORBIDDEN
CONSULTA_PREVIA_RELACION_CLAIM_REQUIRED
CONSULTA_PREVIA_RELACION_REPOSITORY_ERROR
CONSULTA_PREVIA_RELACION_UNEXPECTED Errores publicos deben incluir requestId , Code , UserMessage y metaStatus . Implementar y usar ErrorCatalog , ErrorDescriptor , ErrorResponseFactory y Sanitizacion. No exponer excepciones internas, SQL, nombres de tabla sensibles, rutas fisicas, connection strings ni payloads internos. DI Ruta: DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs Registros minimos: builder.Services.Add<Modulo>(builder.Configuration)
builder.Services.AddConsultaPreviaRadicado(builder.Configuration)
IConsultaPreviaRadicadoService -> ConsultaPreviaRadicadoService
IConsultaPreviaRadicadoActionService -> ConsultaPreviaRadicadoActionService
IConsultaPreviaRadicadoRepository -> ConsultaPreviaRadicadoRepository
ConsultaPreviaRadicadoErrorResponseFactory si aplica segun patron local Program.cs solo puede contener la llamada de alto nivel al extension method: builder.Services.AddConsultaPreviaRadicado(builder.Configuration) . No registrar repositories, services, factories ni options sueltos directamente en Program.cs . DOCUMENTACION TECNICA Crear o modificar la documentacion tecnica del ticket en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/ConsultaPrevia/Core/<SCRUM>-anexar-expediente-relacionar-radicados/ Antes de crear o modificar documentacion, el agente debe ubicar documentacion existente, actualizar documentacion existente cuando aplique y solicitar ruta al usuario si no encuentra una fuente tecnica vigente del modulo. Archivos minimos obligatorios: 00-Contexto-Del-Ticket/01-Jira.md
00-Contexto-Del-Ticket/02-Alcance.md
00-Contexto-Del-Ticket/03-Componentes-Existentes.md
00-Contexto-Del-Ticket/04-Reglas-Criticas.md
00-Contexto-Del-Ticket/05-Criterios-De-Aceptacion.md
00-Contexto-Del-Ticket/06-Decision-De-Implementacion.md
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
05-Pruebas.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md 03-Funciones.md debe documentar funciones, parametros, retorno, errores funcionales, errores tecnicos, tablas/columnas relevantes, dependencias, transacciones y pruebas que cubren cada funcion. CONTRATO DEL CONTROLLER El controller debe: usar [ApiController] ; usar [Authorize] ; retornar ActionResult<AppResponses<ConsultaPreviaRadicadoAnexarExpedienteResponseDto>> ; retornar ActionResult<AppResponses<ConsultaPreviaRadicadoRelacionResponseDto>> ; validar request; validar claim defaulalias ; validar claim usuarioid para observabilidad; resolver requestId ; validar permisos backend; no SQL; no acceso directo a repositories; delegar a service/use case; no contener SQL; no acceder directo a repositories; exponer Swagger/OpenAPI con request, response, codigos HTTP y AppResponses<T> . Codigos HTTP esperados: 200 OK : operacion aplicada o validada sin persistir cuando requiere confirmacion. 400 BadRequest : request invalido. 401 Unauthorized : token ausente o invalido. 403 Forbidden : permiso insuficiente. 404 NotFound : radicado origen/destino no existe. 409 Conflict : duplicado, expediente inexistente o confirmacion requerida segun regla. 500 InternalServerError : error tecnico sanitizado. REGLAS FUNCIONALES Validar radicado origen. Validar existencia de radicado origen. Validar radicado destino o radicacion temporal segun el flujo moderno disponible. remplaza : sustituye relacion previa del mismo tipo y alcance. agrega : conserva relaciones previas y adiciona la nueva. Anexar expediente requiere expediente origen valido. Si radicado origen no tiene expediente, retornar error funcional controlado. Evitar duplicados en modo agrega . Usar transaccion cuando se persistan relaciones. No depender de seleccion multiple por checkbox. No aceptar lista de ids tomada de grilla legacy sin validacion. No borrar documentos. No borrar expedientes. No mezclar esta fase con query de resultados. OBSERVABILIDAD Y SANITIZACION Agregar logs estructurados con: requestId
usuarioId
defaultDbAlias
radicadoOrigenHash
radicadoDestinoHash
idRadicacionTemporal
expedienteOrigenHash
modo
tipoRelacion
fase/stage
durationMs
errorCode
metaStatus
aplicado
duplicadoEvitado Prohibido registrar: tokens
passwords
connection strings
contenido documental
SQL sensible
rutas fisicas
valores completos de identificacion personal Los logs deben diagnosticar validacion, permisos, transaccion, auditoria, rollback y errores sin filtrar datos sensibles. PRUEBAS OBLIGATORIAS Cubrir con pruebas build, unit y focal: anexar expediente exitoso; origen sin expediente; relacionar modo remplaza ; relacionar modo agrega ; evitar duplicado; permiso insuficiente; claim faltante; destino invalido; tipo relacion invalido; modo invalido; confirmacion requerida sin persistir; transaccion falla y no deja estado parcial; rollback ante error repository; auditoria funcional si el modulo la tiene; no usa checkboxes ni nombres legacy en codigo productivo; no borra documentos ni expedientes; errores con requestId , Code , UserMessage , metaStatus ; catalogo de errores con codigos unicos; repository usa DapperCrudEngine + QueryOptions para lecturas; repository usa mecanismo transaccional existente para escrituras; repository no acepta tabla, columna, alias ni SQL desde request; controller sin repository directo; controller exige [Authorize] ; Swagger/OpenAPI; DI modular. Comandos minimos a ejecutar y reportar en 05-Pruebas.md : dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicadoAction"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado" PRUEBA E2E REAL OBLIGATORIA Debe quedar prueba E2E real en: Tools/e2e-agent/test/consultaPreviaRadicadoAcciones.live.e2e.test.js La prueba debe ejecutarse contra API real con JWT real o fixture de autenticacion real del agente E2E. No basta mockear controller/service. Escenarios E2E obligatorios: POST /api/radicacion/consulta-previa/anexar-expediente valida request real; POST /api/radicacion/consulta-previa/relacionar valida request real; permiso insuficiente retorna 403 ; modo invalido retorna 400 ; origen inexistente retorna 404 o error catalogado; duplicado retorna 409 o respuesta controlada con duplicadoEvitado=true ; si falta token, retorna 401 ; si falta defaulalias , retorna error catalogado y sanitizado; no aparece CheckBox_ , Button_ , Hidden_ , FindControl , UpdatePanel , __doPostBack ni HTML WebForms en payload; no aparece SQL, tabla fisica, ruta fisica ni connection string en payload o errores. Evidencia obligatoria: Tools/e2e-agent/reports/consulta-previa-radicado-acciones/evidence-<timestamp>.json La evidencia debe incluir: endpoint
baseUrl
radicadoOrigen
radicadoDestino
idRadicacionTemporal
modo
tipoRelacion
statusCode
success
aplicado
duplicadoEvitado
requestId
resultadoValidacionesNegativas Si no existe ambiente para E2E real, no marcar el ticket como cerrado. Debe quedar en 05-Pruebas.md razon tecnica concreta, comandos intentados, evidencia del fallo de ambiente, riesgo residual y plan de reejecucion. CRITERIOS DE ACEPTACION Existen endpoints POST /api/radicacion/consulta-previa/anexar-expediente y POST /api/radicacion/consulta-previa/relacionar . Retornan AppResponses<ConsultaPreviaRadicadoAnexarExpedienteResponseDto> y AppResponses<ConsultaPreviaRadicadoRelacionResponseDto> . No dependen de grilla legacy ni checkboxes. Modo remplaza/agrega esta tipado. Mutaciones son transaccionales. Permisos se validan en backend. No se borran documentos ni expedientes. Usa [ApiController] , [Authorize] , claims defaulalias y usuarioid . Repository usa acceso parametrizado con DapperCrudEngine + QueryOptions y mecanismo transaccional existente. Retorna errores con requestId , Code , UserMessage y metaStatus . Documentacion tecnica queda creada o modificada con contratos, funciones, pruebas, observabilidad y diagramas. 05-Contratos-Api.md y 06-Documento-Tecnico-Frontend.md quedan completos para consumo frontend. RESTRICCIONES CRITICAS No usar CheckBox_val_remplaza ni CheckBox_val_agrega en codigo productivo. No ejecutar postbacks. No aceptar payload de controles HTML. No mezclar esta fase con query de resultados. No borrar documentos. No borrar expedientes. No aceptar SQL dinamico. No concatenar SQL. No aceptar tabla, columna, alias, where ni order by desde frontend. No omitir AppResponses<T> . No omitir [Authorize] . No omitir Swagger/OpenAPI. No omitir ErrorCatalog , ErrorDescriptor , ErrorResponseFactory ni Sanitizacion. No omitir requestId , Code , UserMessage ni metaStatus en errores. No omitir documentacion tecnica ni diagramas cuando se cree o modifique API. No registrar tokens, passwords, connection strings, contenido documental, SQL sensible ni rutas fisicas. No migrar CheckBox_* , Button_* , Hidden_* , FindControl , UpdatePanel , __doPostBack , ids DOM legacy ni SQL concatenado. ENTREGABLE FINAL El agente implementador debe entregar: listado de archivos creados/modificados por repo; resumen de cambios tecnicos; contrato de los endpoints POST /api/radicacion/consulta-previa/anexar-expediente y POST /api/radicacion/consulta-previa/relacionar ; detalle de DTOs, services, repositories, permisos, transacciones, errores y DI implementados; evidencia de build, pruebas unit/focal y E2E real; ruta de documentacion tecnica creada o modificada; riesgos residuales y decisiones tomadas; confirmacion explicita de que no se migraron CheckBox_* , Button_* , Hidden_* , FindControl , UpdatePanel , __doPostBack , ids DOM legacy ni SQL concatenado.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-354-api-relacionar-radicado-consulta-previa.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | full_reconstruct | none | DTO contract compiles |
| 2 | MiApp.Models | implementation | full_reconstruct | MiApp.DTOs | models compile |
| 3 | MiApp.Repository | implementation | full_reconstruct | MiApp.Models | repository uses QueryOptions reads and transaction writes |
| 4 | MiApp.Services | implementation | full_reconstruct | MiApp.DTOs, MiApp.Models, MiApp.Repository | service/error/claims pass |
| 5 | DocuArchi.Api | implementation | full_reconstruct | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services | endpoints and DI pass |
| 6 | DocuArchiCore | final_integration | full_reconstruct | all satellites | OpenSpec strict, docs, build, focal tests, E2E real and architecture review evidence complete |
