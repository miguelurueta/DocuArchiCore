## Context

- Jira issue key: SCRUM-353
- Jira summary: API-COPIAR-DATOS-CONSULTA-PREVIA
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-353

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Consulta Previa Radicado BE-05 - Copiar datos de radicado consultado ROL ESPERADO Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Implementa la preparacion segura de datos para copiar un radicado consultado hacia el formulario activo de radicacion, sin guardar automaticamente el nuevo radicado y sin arrastrar controles legacy. Debes respetar Controller -> Service -> Repository, AppResponses<T> , DapperCrudEngine , QueryOptions , seguridad por claims, errores sanitizados, Swagger/OpenAPI, pruebas unit/focal, E2E real y documentacion enterprise. CONTEXTO ARQUITECTONICO Este prompt migra la accion legacy de fila a_nuevo_radic y botones ocultos relacionados. Contexto obligatorio: Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-00-GUIA-IMPLEMENTACION-CONSULTA-PREVIA-RADICADO.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-01-ESTRUCTURA-CAMPOS-CONSULTA-PREVIA.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-02-QUERY-RADICADOS-CONSULTA-PREVIA-APPTABLE.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-03-DETALLE-RADICADO-CONSULTA-PREVIA.md
D:\imagenesda\GestorDocumental\DocuArchiCore.react\docs\Architecture\radicacion ConsultaPreviaRadicado\PROMPT-FRONTEND\PROMPT-FE-06-INTEGRACION-FORMULARIO-PRUEBAS.md Evidencia legacy: tip_event="a_nuevo_radic"
title="Copiar datos del radicado"
Button_Asignar_nuevo_radicado
Button_cerrar_ventana_date
Hidden_selecion_radicado El legacy copiaba datos del radicado seleccionado al formulario de un nuevo radicado. La API moderna debe entregar un payload tipado para que React lo aplique con confirmacion y sin guardar automaticamente. No migrar Button_* , Hidden_* , ids DOM, estado WebForms, FindControl , UpdatePanel , __doPostBack , HTML ni JavaScript legacy como contrato backend. OBJETIVO Crear API para preparar el payload de copia de datos asociado a la accion dinamica copiar_datos_radicado . Endpoint objetivo: POST /api/radicacion/consulta-previa/copiar-datos Esta API solo prepara campos copiables y advertencias de mapeo. No inserta radicados, no actualiza formularios, no modifica tablas de radicacion y no decide sobrescritura final; frontend confirma y aplica. RUTAS CANONICAS ESPERADAS Implementar exclusivamente en estas rutas fisicas canonicas por repo. Si alguna ruta real difiere, documentar la decision en 00-Contexto-Del-Ticket/06-Decision-De-Implementacion.md antes de continuar. Patron canonico enterprise obligatorio para componentes nuevos: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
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
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoErrorCatalogTests.cs E2E real: Tools/e2e-agent/test/consultaPreviaRadicadoCopiarDatos.live.e2e.test.js
Tools/e2e-agent/reports/consulta-previa-radicado-copiar-datos/ REGLA ANTI-DEUDA SERVICES Prohibido crear archivos .cs directamente en: MiApp.Services/Service/Radicacion/ConsultaPrevia/ Usar: MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/IConsultaPreviaRadicadoActionService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ La raiz solo puede contener subcarpetas. Core/ contiene la fachada/orquestador; Acciones/ contiene la preparacion de copia y acciones posteriores. Si se necesita mapping o validacion dedicada, crear Mapping/ o Validation/ y documentarlo. INVENTARIO EXPLICITO DE CLASES Y FUNCIONES Controller Ruta: DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs Accion publica esperada: Task<ActionResult<AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto>>> CopiarDatosAsync(
    ConsultaPreviaRadicadoCopiarDatosRequestDto request,
    CancellationToken cancellationToken) Responsabilidad: usar [ApiController] ; usar [Authorize] ; validar body no null; validar claim defaulalias ; validar claim usuarioid ; resolver requestId desde HttpContext.TraceIdentifier ; no SQL; no acceso directo a repositories; delegar a service/use case; no contener SQL; no acceder directo a repositories; no construir errores manuales fuera de ConsultaPreviaRadicadoErrorResponseFactory ; exponer Swagger/OpenAPI con request, response, codigos HTTP y AppResponses<T> . DTOs Ruta: MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs DTOs publicos obligatorios: ConsultaPreviaRadicadoCopiarDatosRequestDto
ConsultaPreviaRadicadoCopiarDatosResponseDto
ConsultaPreviaRadicadoCampoCopiableDto
ConsultaPreviaRadicadoCampoNoMapeadoDto Contrato: type ConsultaPreviaRadicadoCopiarDatosRequestDto = {
  radicadoOrigen: string;
  idPlantillaOrigen: number;
  idPlantillaDestino: number;
  tipoDestino: 'entrante' | 'saliente';
  modo: 'remplaza' | 'agrega';
  camposDestinoActuales?: Record<string, string | number | boolean | null> | null;
};

type ConsultaPreviaRadicadoCopiarDatosResponseDto = {
  radicadoOrigen: string;
  idPlantillaOrigen: number;
  idPlantillaDestino: number;
  tipoDestino: 'entrante' | 'saliente';
  modo: 'remplaza' | 'agrega';
  campos: ConsultaPreviaRadicadoCampoCopiableDto[];
  camposNoMapeados: ConsultaPreviaRadicadoCampoNoMapeadoDto[];
  requiereConfirmacionSobrescritura: boolean;
  requestId: string;
};

type ConsultaPreviaRadicadoCampoCopiableDto = {
  nombreCampoOrigen: string;
  nombreCampoDestino: string;
  nombreCanonico: string;
  etiqueta: string;
  valor: string | number | boolean | null;
  estrategia: 'copiar' | 'sugerir' | 'ignorar';
  sobrescribeValorExistente: boolean;
};

type ConsultaPreviaRadicadoCampoNoMapeadoDto = {
  nombreCampoOrigen: string;
  nombreCanonico?: string | null;
  etiqueta: string;
  motivo: string;
}; La respuesta debe estar envuelta en: AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto> Reglas: campos y camposNoMapeados deben retornar arrays vacios, no null . camposDestinoActuales solo se usa para calcular riesgo de sobrescritura, no para persistir. No incluir ids WebForms ni nombres de controles legacy como contrato publico. Models internos Ruta: MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs Modelos esperados: ConsultaPreviaRadicadoCopiarDatosCommand
ConsultaPreviaRadicadoCampoCopiableModel
ConsultaPreviaRadicadoCampoNoMapeadoModel
ConsultaPreviaRadicadoCopiarDatosResult Service Rutas: MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/IConsultaPreviaRadicadoActionService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionService.cs Firma publica esperada en la fachada y servicio especifico: Task<AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto>> CopiarDatosAsync(
    ConsultaPreviaRadicadoCopiarDatosRequestDto request,
    string defaultDbAlias,
    long usuarioId,
    string requestId,
    CancellationToken cancellationToken) Funciones privadas o internas esperadas: ValidateCopiarDatosRequest
NormalizeRadicado
NormalizeTipo
NormalizeModo
LoadOrigenDetalle
LoadPlantillaDestino
BuildCampoMapping
DetectSobrescritura
BuildCopiarDatosResponse Responsabilidad: validar radicadoOrigen , plantillas origen/destino, tipoDestino , modo , defaultDbAlias , usuarioId y requestId ; consultar detalle del radicado origen usando reglas de BE-03; consultar metadata de plantilla destino usando reglas de BE-01; mapear solo campos compatibles; reportar campos no mapeados con motivo; marcar campos que sobrescriben valores actuales cuando camposDestinoActuales venga informado; construir AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto> ; usar ConsultaPreviaRadicadoErrorResponseFactory para errores; no ejecutar inserts, updates, deletes ni mutaciones. Repository Rutas: MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/IConsultaPreviaRadicadoRepository.cs
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/ConsultaPreviaRadicadoRepository.cs Firmas publicas esperadas: Task<ConsultaPreviaRadicadoDetalleResult> GetDetalleRadicadoAsync(
    ConsultaPreviaRadicadoDetalleQuery query,
    string defaultDbAlias,
    string requestId,
    CancellationToken cancellationToken)

Task<ConsultaPreviaRadicadoEstructuraResult> GetEstructuraPlantillaAsync(
    ConsultaPreviaRadicadoEstructuraQuery query,
    string defaultDbAlias,
    string requestId,
    CancellationToken cancellationToken) Responsabilidad: usar DapperCrudEngine + QueryOptions ; consultar detalle del radicado origen con mecanismos de BE-03; consultar metadata de plantilla destino con mecanismos de BE-01; parametrizar ids y radicado; no ejecutar inserts/updates/deletes; no concatenar SQL; no aceptar nombres de tablas o columnas desde frontend; no construir AppResponses<T> si el patron local permite retornar modelos internos. Errores Rutas: MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorCatalog.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorDescriptor.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorResponseFactory.cs Funciones esperadas: ConsultaPreviaRadicadoErrorCatalog.Get
ConsultaPreviaRadicadoErrorCatalog.All
ConsultaPreviaRadicadoErrorResponseFactory.Validation
ConsultaPreviaRadicadoErrorResponseFactory.NotFound
ConsultaPreviaRadicadoErrorResponseFactory.Repository
ConsultaPreviaRadicadoErrorResponseFactory.Unexpected
ConsultaPreviaRadicadoErrorResponseFactory.FromDescriptor Codigos funcionales minimos: CONSULTA_PREVIA_COPIAR_REQUEST_INVALIDO
CONSULTA_PREVIA_COPIAR_RADICADO_ORIGEN_INVALIDO
CONSULTA_PREVIA_COPIAR_RADICADO_ORIGEN_NOT_FOUND
CONSULTA_PREVIA_COPIAR_PLANTILLA_ORIGEN_INVALIDA
CONSULTA_PREVIA_COPIAR_PLANTILLA_DESTINO_INVALIDA
CONSULTA_PREVIA_COPIAR_TIPO_DESTINO_INVALIDO
CONSULTA_PREVIA_COPIAR_MODO_INVALIDO
CONSULTA_PREVIA_COPIAR_SIN_CAMPOS_COMPATIBLES
CONSULTA_PREVIA_COPIAR_CLAIM_REQUIRED
CONSULTA_PREVIA_COPIAR_REPOSITORY_ERROR
CONSULTA_PREVIA_COPIAR_UNEXPECTED Errores publicos deben incluir requestId , Code , UserMessage y metaStatus . Implementar y usar ErrorCatalog , ErrorDescriptor , ErrorResponseFactory y Sanitizacion. No exponer excepciones internas, SQL, nombres de tabla sensibles, rutas fisicas, connection strings ni payloads internos. DI Ruta: DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs Registros minimos: builder.Services.Add<Modulo>(builder.Configuration)
builder.Services.AddConsultaPreviaRadicado(builder.Configuration)
IConsultaPreviaRadicadoService -> ConsultaPreviaRadicadoService
IConsultaPreviaRadicadoActionService -> ConsultaPreviaRadicadoActionService
IConsultaPreviaRadicadoRepository -> ConsultaPreviaRadicadoRepository
ConsultaPreviaRadicadoErrorResponseFactory si aplica segun patron local Program.cs solo puede contener la llamada de alto nivel al extension method: builder.Services.AddConsultaPreviaRadicado(builder.Configuration) . No registrar repositories, services, factories ni options sueltos directamente en Program.cs . DOCUMENTACION TECNICA Crear o modificar la documentacion tecnica del ticket en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/ConsultaPrevia/Core/<SCRUM>-copiar-datos-radicado-consulta-previa/ Antes de crear o modificar documentacion, el agente debe ubicar documentacion existente, actualizar documentacion existente cuando aplique y solicitar ruta al usuario si no encuentra una fuente tecnica vigente del modulo. Archivos minimos obligatorios: 00-Contexto-Del-Ticket/01-Jira.md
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
Diagramas/04-Clases.md 03-Funciones.md debe documentar funciones, parametros, retorno, errores funcionales, errores tecnicos, tablas/columnas relevantes, dependencias y pruebas que cubren cada funcion. CONTRATO DEL CONTROLLER El controller debe: usar [ApiController] ; usar [Authorize] ; retornar ActionResult<AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto>> ; validar request; validar claim defaulalias ; validar claim usuarioid para observabilidad; resolver requestId ; no SQL; no acceso directo a repositories; delegar a service/use case; no contener SQL; no acceder directo a repositories; exponer Swagger/OpenAPI con request, response, codigos HTTP y AppResponses<T> . Codigos HTTP esperados: 200 OK : payload de copia preparado, incluso con campos no mapeados. 400 BadRequest : request invalido, plantilla invalida, modo invalido. 401 Unauthorized : token ausente o invalido. 404 NotFound : radicado origen no existe. 409 Conflict : sin campos compatibles si el negocio decide tratarlo como conflicto funcional. 500 InternalServerError : error tecnico sanitizado. REGLAS FUNCIONALES Validar radicado origen. Validar plantillas origen/destino. Validar tipoDestino en entrante|saliente . Validar modo en remplaza|agrega . No guardar nuevo radicado. No modificar tablas de radicacion en esta fase. Mapear solo campos compatibles entre origen y destino. Reportar campos no mapeados. No copiar identificadores internos que puedan corromper el nuevo radicado. No copiar consecutivo de radicado como nuevo consecutivo; puede enviarse como referencia solo si el formulario lo requiere. No decidir sobrescritura final en backend; backend informa riesgos y frontend confirma/aplica. Si no hay campos compatibles, retornar error funcional controlado o respuesta con campos=[] y advertencia documentada. NORMALIZACION Usar nombres modernos: CopiarDatosAsync
PrepararCopiaDatosAsync
ConsultaPreviaRadicadoCopiarDatosRequestDto
ConsultaPreviaRadicadoCopiarDatosResponseDto
ConsultaPreviaRadicadoCampoCopiableDto
ConsultaPreviaRadicadoCampoNoMapeadoDto No usar Button_Asignar_nuevo_radicado , Hidden_selecion_radicado , row_tom , ids DOM ni estado WebForms. OBSERVABILIDAD Y SANITIZACION Agregar logs estructurados con: requestId
usuarioId
defaultDbAlias
radicadoOrigenHash
idPlantillaOrigen
idPlantillaDestino
tipoDestino
modo
fase/stage
durationMs
errorCode
metaStatus
camposMapeadosCount
camposNoMapeadosCount
requiereConfirmacionSobrescritura Prohibido registrar: tokens
passwords
connection strings
contenido documental
SQL sensible
rutas fisicas
valores completos de identificacion personal Los logs deben diagnosticar validacion, normalizacion, consulta, mapping y errores sin filtrar datos sensibles. PRUEBAS OBLIGATORIAS Cubrir con pruebas build, unit y focal: copia exitosa; radicado origen invalido; radicado inexistente; plantilla origen invalida; plantilla destino invalida; modo invalido; campos no mapeados; sin campos compatibles retorna error/advertencia controlada; no copia consecutivo como nuevo radicado; no copia claves internas peligrosas; detecta sobrescritura cuando vienen valores actuales; no ejecuta persistencia; errores sanitizados; catalogo de errores con codigos unicos; ErrorResponseFactory incluye requestId , Code , UserMessage y metaStatus ; repository usa DapperCrudEngine + QueryOptions ; repository no acepta tabla, columna, alias ni SQL desde request; controller sin repository directo; controller exige [Authorize] ; contrato AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto> ; Swagger/OpenAPI; DI modular. Comandos minimos a ejecutar y reportar en 05-Pruebas.md : dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicadoAction"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado" PRUEBA E2E REAL OBLIGATORIA Debe quedar prueba E2E real en: Tools/e2e-agent/test/consultaPreviaRadicadoCopiarDatos.live.e2e.test.js La prueba debe ejecutarse contra API real con JWT real o fixture de autenticacion real del agente E2E. No basta mockear controller/service. Escenarios E2E obligatorios: 200 OK con success=true para radicado real valido y plantillas reales compatibles; response contiene data.radicadoOrigen , data.idPlantillaDestino , data.modo , data.campos[] , data.camposNoMapeados[] ; no guarda automaticamente el radicado nuevo; request con modo invalido retorna 400 ; radicado inexistente retorna 404 o error catalogado y sanitizado; plantilla destino invalida retorna 400 ; si falta token, retorna 401 ; si falta defaulalias , retorna error catalogado y sanitizado; no aparece Button_ , Hidden_ , FindControl , UpdatePanel , __doPostBack ni HTML WebForms en payload; no aparece SQL, tabla fisica, ruta fisica ni connection string en payload o errores. Evidencia obligatoria: Tools/e2e-agent/reports/consulta-previa-radicado-copiar-datos/evidence-<timestamp>.json La evidencia debe incluir: endpoint
baseUrl
radicadoOrigen
idPlantillaOrigen
idPlantillaDestino
tipoDestino
modo
statusCode
success
camposMapeadosCount
camposNoMapeadosCount
requiereConfirmacionSobrescritura
requestId
resultadoValidacionesNegativas Si no existe ambiente para E2E real, no marcar el ticket como cerrado. Debe quedar en 05-Pruebas.md razon tecnica concreta, comandos intentados, evidencia del fallo de ambiente, riesgo residual y plan de reejecucion. CRITERIOS DE ACEPTACION Existe endpoint POST /api/radicacion/consulta-previa/copiar-datos . Retorna AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto> . No guarda automaticamente. No ejecuta inserts, updates ni deletes. Entrega campos mapeados y no mapeados. Informa riesgo de sobrescritura para confirmacion frontend. No arrastra botones ocultos ni UI legacy. Usa [ApiController] , [Authorize] , claims defaulalias y usuarioid . Repository usa acceso parametrizado con DapperCrudEngine + QueryOptions . Retorna errores con requestId , Code , UserMessage y metaStatus . Documentacion tecnica queda creada o modificada con contratos, funciones, pruebas, observabilidad y diagramas. 05-Contratos-Api.md y 06-Documento-Tecnico-Frontend.md quedan completos para consumo frontend. RESTRICCIONES CRITICAS No insertar nuevo radicado. No actualizar formulario desde backend. No modificar tablas de radicacion en esta fase. No copiar claves internas peligrosas. No copiar consecutivo como nuevo consecutivo. No devolver HTML ni scripts. No aceptar SQL dinamico. No concatenar SQL. No aceptar tabla, columna, alias, where ni order by desde frontend. No omitir AppResponses<T> . No omitir [Authorize] . No omitir Swagger/OpenAPI. No omitir ErrorCatalog , ErrorDescriptor , ErrorResponseFactory ni Sanitizacion. No omitir requestId , Code , UserMessage ni metaStatus en errores. No omitir documentacion tecnica ni diagramas cuando se cree o modifique API. No registrar tokens, passwords, connection strings, contenido documental, SQL sensible ni rutas fisicas. No migrar Button_* , Hidden_* , FindControl , UpdatePanel , __doPostBack , ids DOM legacy ni SQL concatenado. ENTREGABLE FINAL El agente implementador debe entregar: listado de archivos creados/modificados por repo; resumen de cambios tecnicos; contrato del endpoint POST /api/radicacion/consulta-previa/copiar-datos ; detalle de DTOs, services, repositories, errores y DI implementados; evidencia de build, pruebas unit/focal y E2E real; ruta de documentacion tecnica creada o modificada; riesgos residuales y decisiones tomadas; confirmacion explicita de que no se migraron Button_* , Hidden_* , FindControl , UpdatePanel , __doPostBack , ids DOM legacy ni SQL concatenado.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-353-api-copiar-datos-consulta-previa.

## Implementation Decision

La implementacion se realiza como API nueva no mutante sobre el modulo existente de Consulta Previa. No se crea SQL nuevo ni metodo nuevo en `MiApp.Repository`; el caso de uso reutiliza los servicios ya implementados para BE-03 detalle y BE-01 estructura, que a su vez usan el repository con `DapperCrudEngine + QueryOptions`.

El nuevo servicio queda en `MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/` para evitar archivos planos en la raiz de `ConsultaPrevia` y separar acciones posteriores de consultas base.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Final integration PR: DocuArchiCore

Full reconstruct policy: required before coordinator publish.

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation_required | build + contract tests | none | DTOs compilan y contrato documentado |
| 2 | MiApp.Models | implementation_required | build | none | modelos internos compilan |
| 3 | MiApp.Services | implementation_required | build + focal tests | MiApp.DTOs, MiApp.Models | servicio de acciones pasa pruebas |
| 4 | DocuArchi.Api | implementation_required | build + controller/DI tests | MiApp.Services | endpoint y DI compilan |
| 5 | MiApp.Repository | traceability_only | no code change | none | se confirma reutilizacion BE-01/BE-03 |
| 6 | DocuArchiCore | final_reconstruct | build + tests + E2E + docs | todos | evidencia E2E y documentacion completa |

## Validation Evidence

- Build: `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore` exitoso.
- Focal tests: `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build --filter ConsultaPreviaRadicado` exitoso, 28/28.
- E2E real: `RUN_CONSULTA_PREVIA_COPIAR_DATOS_LIVE_E2E=1` contra `http://localhost:5000`, exitoso.
- Evidencia: `Tools/e2e-agent/reports/consulta-previa-radicado-copiar-datos/evidence-2026-07-29T16-54-58-366Z.json`.
