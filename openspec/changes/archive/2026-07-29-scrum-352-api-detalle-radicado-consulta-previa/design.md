## Context

- Jira issue key: SCRUM-352
- Jira summary: API-DETALLE-RADICADO-CONSULTA-PREVIA
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-352

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Consulta Previa Radicado BE-03 - Detalle vertical de radicado ROL ESPERADO Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Implementa el endpoint de detalle completo de un radicado consultado, con contrato tipado para vista vertical en React, respetando Controller -> Service -> Repository, AppResponses<T> , DapperCrudEngine , QueryOptions , seguridad por claims, errores sanitizados, Swagger/OpenAPI, pruebas unit/focal, E2E real y documentacion enterprise. CONTEXTO ARQUITECTONICO Este prompt complementa la grilla legacy GridView_val_radicacion . En legacy el usuario debia leer muchas columnas con scroll horizontal. En el modulo nuevo, el detalle debe entregarse como contrato vertical completo bajo demanda. Contexto obligatorio: Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-00-GUIA-IMPLEMENTACION-CONSULTA-PREVIA-RADICADO.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-01-ESTRUCTURA-CAMPOS-CONSULTA-PREVIA.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-02-QUERY-RADICADOS-CONSULTA-PREVIA-APPTABLE.md
D:\imagenesda\GestorDocumental\DocuArchiCore.react\docs\Architecture\radicacion ConsultaPreviaRadicado\PROMPT-FRONTEND\PROMPT-FE-05-DETALLE-DOCUMENTOS-VISOR.md Evidencia legacy: GridView_val_radicacion
GridviewScrollItem_line_cort_tr_flex
prevent_scrol(event,this) Rutas legacy revisadas para campos fijos vs dinamicos: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRadicador.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRaConsultaRadicados.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_ra_detalle_plantilla_radicado.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\ClassGaProducionDocumental.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion_correspondencia\WebForm_interface_gestion_tramite.aspx
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\js\java_general\ubicacion_code_java.js Hallazgo legacy obligatorio: ClassRadicador.vb::Lista_Campos_Adicionales_pre_consulta_radicacion inyecta Campos_estaticos antes de leer detalle_plantilla_radicado . Para consulta entrante el legacy incluye como estaticos Consecutivo_Rad , Consecutivo_CodBarra , Fecha_Radicado , REMITENTE_COR , Destinatario_Cor , CARGO_DESTINATARIO , Area_remit_dest_interno , ASUNTO , Expediente y Descripcion_Documento . Para consulta saliente cambia CARGO_DESTINATARIO por CARGO_REMITENTE y reetiqueta Area_remit_dest_interno como area remitente. Luego suma campos de detalle_plantilla_radicado ordenados por Orden_Campo . ClassRaConsultaRadicados.vb::Genera_Interface_consulta_radicados solo pinta campos con Estado_Campo = 1 . Class_ra_detalle_plantilla_radicado.vb::Lista_Campos_Adicionales_Plantilla tambien inyecta campos estaticos para registro/edicion antes de sumar dinamicos. ClassGaProducionDocumental.vb::Genera_Interface_Radicacion_Entrante pinta dinamicos cuando Estado_Campo = 1 , campo_sistema <> 1 y Campo_rad_interno = 1 . Ubicacion legacy ( pais , departamento , municipio ) aparece como controles HTML/JS fijos en gestion de tramite y cascada por ubicacion_code_java.js ; no asumir que siempre pertenece al detalle de consulta previa ni que siempre existe en todas las plantillas. No migrar scroll horizontal, HTML, ids DOM, estilos WebForms, GridView , UpdatePanel , Hidden , FindControl , __doPostBack ni funciones JavaScript legacy como contrato backend. OBJETIVO Crear API para obtener detalle completo de un radicado seleccionado desde la tabla dinamica de consulta previa. Endpoint objetivo: GET /api/radicacion/consulta-previa/{radicado}/detalle?idPlantilla={idPlantilla}&tipo=entrante|saliente El endpoint debe entregar informacion vertical completa del radicado para detalle_radicado . No debe devolver documentos ni ejecutar acciones de mutacion; documentos quedan para BE-04 y copiar/anexar/relacionar para BE-05/BE-06. RUTAS CANONICAS ESPERADAS Implementar exclusivamente en estas rutas fisicas canonicas por repo. Si alguna ruta real difiere, documentar la decision en 00-Contexto-Del-Ticket/06-Decision-De-Implementacion.md antes de continuar. Patron canonico enterprise obligatorio para componentes nuevos: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/ Controller: DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs DTOs: MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs Services: MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Detalle/IConsultaPreviaRadicadoDetalleService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Detalle/ConsultaPreviaRadicadoDetalleService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorCatalog.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorDescriptor.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorResponseFactory.cs Repositories: MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/IConsultaPreviaRadicadoRepository.cs
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/ConsultaPreviaRadicadoRepository.cs Models: MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs DI: DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs Tests backend: tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoControllerTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoDetalleServiceTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoRepositoryTests.cs
tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoErrorCatalogTests.cs E2E real: Tools/e2e-agent/test/consultaPreviaRadicadoDetalle.live.e2e.test.js
Tools/e2e-agent/reports/consulta-previa-radicado-detalle/ REGLA ANTI-DEUDA SERVICES Prohibido crear archivos .cs directamente en: MiApp.Services/Service/Radicacion/ConsultaPrevia/ Usar: MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Detalle/IConsultaPreviaRadicadoDetalleService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Detalle/ConsultaPreviaRadicadoDetalleService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ La raiz solo puede contener subcarpetas. Core/ contiene la fachada/orquestador; Detalle/ contiene la logica de este prompt. Si se necesita mapping o validacion dedicada, crear Mapping/ o Validation/ y documentarlo. INVENTARIO EXPLICITO DE CLASES Y FUNCIONES Controller Ruta: DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs Accion publica esperada: Task<ActionResult<AppResponses<ConsultaPreviaRadicadoDetalleDto>>> GetDetalleAsync(
    string radicado,
    int idPlantilla,
    string tipo,
    CancellationToken cancellationToken) Responsabilidad: usar [ApiController] ; usar [Authorize] ; validar route/query no vacios; validar claim defaulalias ; validar claim usuarioid ; resolver requestId desde HttpContext.TraceIdentifier ; delegar a IConsultaPreviaRadicadoService o IConsultaPreviaRadicadoDetalleService ; no SQL; no acceso directo a repositories; delegar a service/use case; no contener SQL; no acceder directo a repositories; no construir errores manuales fuera de ConsultaPreviaRadicadoErrorResponseFactory ; exponer Swagger/OpenAPI con request, response, codigos HTTP y AppResponses<T> . DTOs Ruta: MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs DTOs publicos obligatorios: ConsultaPreviaRadicadoDetalleDto
ConsultaPreviaRadicadoDetalleCampoDto
ConsultaPreviaRadicadoAccionesDto Contrato: type ConsultaPreviaRadicadoDetalleDto = {
  radicado: string;
  idRadicado?: number | null;
  idPlantilla: number;
  tipo: 'entrante' | 'saliente';
  nombrePlantilla: string;
  campos: ConsultaPreviaRadicadoDetalleCampoDto[];
  accionesDisponibles: ConsultaPreviaRadicadoAccionesDto;
  requestId: string;
};

type ConsultaPreviaRadicadoDetalleCampoDto = {
  nombreCampo: string;
  nombreCanonico: string;
  etiqueta: string;
  valor: string | number | boolean | null;
  tipoDato: 'text' | 'date' | 'number' | 'boolean';
  orden: number;
  destacado: boolean;
  visible: boolean;
};

type ConsultaPreviaRadicadoAccionesDto = {
  puedeVerDocumentos: boolean;
  puedeCopiarDatos: boolean;
  puedeAnexarExpediente: boolean;
  puedeRelacionar: boolean;
}; La respuesta debe estar envuelta en: AppResponses<ConsultaPreviaRadicadoDetalleDto> Reglas: campos debe retornar array vacio, no null . campos[] solo debe incluir campos visibles/consultables segun BE-01 y metadata real de la plantilla/tipo. Campos operativos para acciones ( idRadicado , idPlantilla , tipo , codigoBarras , idExpedienteActual , idEstadoRadicado , idTarea cuando existan) no deben forzar registros visibles en campos[] . Si el frontend necesita identificadores operativos para navegar o abrir documentos, exponerlos como propiedades tipadas del DTO o dentro de un subobjeto tecnico documentado, no como campos visibles simulados. accionesDisponibles no ejecuta acciones, solo informa capacidades. No incluir ids WebForms ni nombres de controles legacy como contrato publico. No devolver documentos ni contenido binario en este DTO. Models internos Ruta: MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs Modelos esperados: ConsultaPreviaRadicadoDetalleQuery
ConsultaPreviaRadicadoDetalleCampoModel
ConsultaPreviaRadicadoDetalleResult Service Rutas: MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Detalle/IConsultaPreviaRadicadoDetalleService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Detalle/ConsultaPreviaRadicadoDetalleService.cs Firma publica esperada en la fachada y servicio especifico: Task<AppResponses<ConsultaPreviaRadicadoDetalleDto>> GetDetalleAsync(
    string radicado,
    int idPlantilla,
    string tipo,
    string defaultDbAlias,
    long usuarioId,
    string requestId,
    CancellationToken cancellationToken) Funciones privadas o internas esperadas: ValidateDetalleRequest
NormalizeRadicado
NormalizeTipo
ValidateAgainstEstructura
BuildDetalleQuery
MapDetalleToDto
BuildAccionesDisponibles
BuildNotFound Responsabilidad: validar radicado , idPlantilla , tipo , defaultDbAlias , usuarioId y requestId ; reutilizar estructura de BE-01 para metadata de campos; consultar repository con modelo interno seguro; ordenar campos por metadata; marcar destacado=true para campos principales; construir AppResponses<ConsultaPreviaRadicadoDetalleDto> ; usar ConsultaPreviaRadicadoErrorResponseFactory para errores. Repository Rutas: MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/IConsultaPreviaRadicadoRepository.cs
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/ConsultaPreviaRadicadoRepository.cs Firma publica esperada: Task<ConsultaPreviaRadicadoDetalleResult> GetDetalleRadicadoAsync(
    ConsultaPreviaRadicadoDetalleQuery query,
    string defaultDbAlias,
    string requestId,
    CancellationToken cancellationToken) Responsabilidad: usar DapperCrudEngine + QueryOptions ; parametrizar radicado e idPlantilla ; validar columnas contra metadata permitida; no aceptar nombre de tabla, columna, alias SQL, where , order by ni SQL desde request; mapear campos legacy a nombres canonicos mediante whitelist dinamica derivada de BE-01; proyectar unicamente columnas resueltas por metadata visible/consultable mas identificadores operativos necesarios; no usar Campos_estaticos legacy como lista global del detalle; devolver campos adicionales como lista tipada, no como objeto dinamico sin control; no construir AppResponses<T> si el patron local permite retornar modelos internos. Errores Rutas: MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorCatalog.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorDescriptor.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorResponseFactory.cs Funciones esperadas: ConsultaPreviaRadicadoErrorCatalog.Get
ConsultaPreviaRadicadoErrorCatalog.All
ConsultaPreviaRadicadoErrorResponseFactory.Validation
ConsultaPreviaRadicadoErrorResponseFactory.NotFound
ConsultaPreviaRadicadoErrorResponseFactory.Repository
ConsultaPreviaRadicadoErrorResponseFactory.Unexpected
ConsultaPreviaRadicadoErrorResponseFactory.FromDescriptor Codigos funcionales minimos: CONSULTA_PREVIA_DETALLE_RADICADO_INVALIDO
CONSULTA_PREVIA_DETALLE_ID_PLANTILLA_INVALIDO
CONSULTA_PREVIA_DETALLE_TIPO_INVALIDO
CONSULTA_PREVIA_DETALLE_CLAIM_REQUIRED
CONSULTA_PREVIA_DETALLE_NOT_FOUND
CONSULTA_PREVIA_DETALLE_REPOSITORY_ERROR
CONSULTA_PREVIA_DETALLE_UNEXPECTED Errores publicos deben incluir requestId , Code , UserMessage y metaStatus . No exponer excepciones internas, SQL, nombres de tabla sensibles, rutas fisicas, connection strings ni payloads internos. DI Ruta: DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs Registros minimos: builder.Services.Add<Modulo>(builder.Configuration)
builder.Services.AddConsultaPreviaRadicado(builder.Configuration)
IConsultaPreviaRadicadoService -> ConsultaPreviaRadicadoService
IConsultaPreviaRadicadoDetalleService -> ConsultaPreviaRadicadoDetalleService
IConsultaPreviaRadicadoRepository -> ConsultaPreviaRadicadoRepository
ConsultaPreviaRadicadoErrorResponseFactory si aplica segun patron local Program.cs solo puede contener la llamada de alto nivel al extension method: builder.Services.AddConsultaPreviaRadicado(builder.Configuration) . No registrar repositories, services, factories ni options sueltos directamente en Program.cs . DOCUMENTACION TECNICA Crear o modificar la documentacion tecnica del ticket en: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/ConsultaPrevia/Core/<SCRUM>-detalle-radicado-consulta-previa/ Antes de crear o modificar documentacion, el agente debe ubicar documentacion existente, actualizar documentacion existente cuando aplique y solicitar ruta al usuario si no encuentra una fuente tecnica vigente del modulo. Archivos minimos obligatorios: 00-Contexto-Del-Ticket/01-Jira.md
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
Diagramas/04-Clases.md 03-Funciones.md debe documentar funciones, parametros, retorno, errores funcionales, errores tecnicos, tablas/columnas relevantes, dependencias y pruebas que cubren cada funcion. CONTRATO DEL CONTROLLER El controller debe: usar [ApiController] ; usar [Authorize] ; retornar ActionResult<AppResponses<ConsultaPreviaRadicadoDetalleDto>> ; validar radicado ; validar idPlantilla > 0 ; validar tipo en entrante|saliente ; validar claim defaulalias ; validar claim usuarioid para observabilidad; resolver requestId ; delegar toda la logica al service/use case; no contener SQL; no acceder directo a repositories; exponer Swagger/OpenAPI con request, response, codigos HTTP y AppResponses<T> . Codigos HTTP esperados: 200 OK : detalle encontrado. 400 BadRequest : request invalido. 401 Unauthorized : token ausente o invalido. 404 NotFound : radicado no existe para plantilla/tipo. 500 InternalServerError : error tecnico sanitizado. REGLAS FUNCIONALES Validar radicado no vacio y con formato permitido. Validar idPlantilla > 0 . Validar tipo solo entrante o saliente . Buscar el radicado en la plantilla indicada. Si no existe, retornar error funcional CONSULTA_PREVIA_DETALLE_NOT_FOUND . Entregar todos los campos visibles/consultables disponibles segun BE-01 y metadata real de plantilla/tipo, incluidos campos dinamicos adicionales. Excluir de campos[] todo campo con Estado_Campo /visibilidad apagada, aunque sea obligatorio en metadata historica. Aplicar Campo_rad_interno , Campo_rad_externo y Campo_rad_simple segun el tipo de plantilla/radicacion solicitado antes de construir el detalle. Campo_Obligatorio solo informa comportamiento/etiqueta cuando el campo esta visible; no convierte un campo invisible en campo visible ni en validacion requerida del detalle. Marcar como destacado=true campos principales solo si existen y estan visibles/consultables: radicado, fecha, remitente, destinatario, asunto, expediente. No crear campos vacios artificiales para completar destacados o aliases frecuentes. No incluir documentos en este endpoint; documentos son BE-04. No ejecutar acciones de copiar/anexar/relacionar en este endpoint. No depender de columnas ocultas no configuradas para mostrar detalle, salvo identificadores operativos internos documentados y no visibles. WHITELIST DE CAMPOS El service/repository debe mapear nombreCanonico a columnas permitidas mediante whitelist generada desde BE-01 y metadata real de la plantilla/tipo consultado. La whitelist no puede ser una lista hardcoded global. El legacy tiene listas Campos_estaticos , pero en el backend moderno no deben migrarse como campos visibles globales del detalle. Deben traducirse asi: campos de identidad/acciones: viajan como propiedades tecnicas tipadas o metadata documentada, no como filas visibles simuladas; campos canonicos frecuentes: solo se devuelven en campos[] si BE-01 y la metadata de plantilla/tipo los resuelven como visibles/consultables; campos dinamicos propios de plantilla: se proyectan desde detalle_plantilla_radicado y no desde arrays hardcoded; campos de ubicacion ( pais , departamento , municipio / ciudad ): solo existen si la configuracion moderna de ubicacion y la plantilla/tipo los habilitan; no son campos obligatorios globales del detalle. Aliases canonicos frecuentes, no obligatorios: radicado
codigoBarras
fechaRadicacion
remitente
destinatario
cargoDestinatario
areaDestinatario
asunto
expedienteRelacionado
descripcionTramite
identificacionRemitente
citaRadicado
fechaLimiteRespuesta
tipoPoblacion
tipoRecepcion
codigoCliente
placa Reglas: La fuente de verdad para campos visibles del detalle es BE-01: campos visibles/consultables, orden, etiqueta, tipoDato y nombreCanonico. Los aliases anteriores son nombres canonicos recomendados para campos frecuentes, no obligan a que todas las plantillas los tengan. Si una plantilla define campos dinamicos adicionales, el backend debe crear ConsultaPreviaRadicadoDetalleCampoDto para esos campos si son visibles/consultables. Si una plantilla no tiene un campo frecuente, no devolver campo vacio artificial. Sort no aplica al detalle, pero cualquier lookup de columna debe usar la misma whitelist dinamica que BE-02. No usar en codigo productivo nombres como GridView_val_radicacion , GridviewScrollItem_line_cort_tr_flex , prevent_scrol , Hidden_resultado_consulta_previa , REE_* , FindControl , UpdatePanel o __doPostBack . OBSERVABILIDAD Y SANITIZACION Agregar logs estructurados con: requestId
usuarioId
defaultDbAlias
radicadoHash
idPlantilla
tipo
fase/stage
durationMs
errorCode
metaStatus
camposCount
destacadosCount Prohibido registrar: tokens
passwords
connection strings
contenido documental
SQL sensible
rutas fisicas
valores completos de identificacion personal Los logs deben diagnosticar validacion, normalizacion, consulta, mapping y errores sin filtrar datos sensibles. PRUEBAS OBLIGATORIAS Cubrir con pruebas build, unit y focal: detalle exitoso; radicado invalido; idPlantilla invalido; tipo invalido; radicado inexistente retorna 404 o error catalogado CONSULTA_PREVIA_DETALLE_NOT_FOUND ; campos destacados; campos dinamicos adicionales; campo configurado como obligatorio pero no visible no aparece en campos[] ni bloquea el detalle; campos con Estado_Campo apagado no aparecen en campos[] ; flags Campo_rad_interno , Campo_rad_externo y Campo_rad_simple se aplican segun tipo ; campos de ubicacion ( pais , departamento , municipio / ciudad ) aparecen solo cuando la configuracion moderna y la plantilla/tipo los habilitan; campos=[] nunca null ; no devuelve documentos; no ejecuta mutaciones; errores sanitizados; catalogo de errores con codigos unicos; ErrorResponseFactory incluye requestId , Code , UserMessage y metaStatus ; repository usa QueryOptions y parametros; repository no acepta tabla, columna, alias ni SQL desde request; controller sin repository directo; controller exige [Authorize] ; contrato AppResponses<ConsultaPreviaRadicadoDetalleDto> ; Swagger/OpenAPI; DI modular. Comandos minimos a ejecutar y reportar en 05-Pruebas.md : dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicadoDetalle"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado" PRUEBA E2E REAL OBLIGATORIA Debe quedar prueba E2E real en: Tools/e2e-agent/test/consultaPreviaRadicadoDetalle.live.e2e.test.js La prueba debe ejecutarse contra API real con JWT real o fixture de autenticacion real del agente E2E. No basta mockear controller/service. Escenarios E2E obligatorios: 200 OK con success=true para radicado real valido; response contiene data.radicado , data.idPlantilla , data.tipo , data.campos[] , data.accionesDisponibles ; al menos un campo destacado existe cuando el ambiente tiene datos; un campo oculto/no visible de la plantilla no aparece en data.campos[] ; si el ambiente tiene plantilla con ubicacion deshabilitada, pais , departamento y municipio / ciudad no aparecen como campos artificiales; si el ambiente tiene plantilla con ubicacion habilitada, los campos de ubicacion aparecen solo como campos visibles/consultables configurados; radicado inexistente retorna 404 o error catalogado y sanitizado; idPlantilla invalido retorna 400 ; tipo invalido retorna 400 ; si falta token, retorna 401 ; si falta defaulalias , retorna error catalogado y sanitizado; no aparece GridView , UpdatePanel , Hidden , FindControl , __doPostBack ni HTML WebForms en payload; no aparece SQL, tabla fisica, ruta fisica ni connection string en payload o errores. Evidencia obligatoria: Tools/e2e-agent/reports/consulta-previa-radicado-detalle/evidence-<timestamp>.json La evidencia debe incluir: endpoint
baseUrl
radicado
idPlantilla
tipo
statusCode
success
camposCount
destacadosCount
requestId
resultadoValidacionesNegativas Si no existe ambiente para E2E real, no marcar el ticket como cerrado. Debe quedar en 05-Pruebas.md razon tecnica concreta, comandos intentados, evidencia del fallo de ambiente, riesgo residual y plan de reejecucion. CRITERIOS DE ACEPTACION Existe endpoint GET /api/radicacion/consulta-previa/{radicado}/detalle . El contrato permite vista vertical sin scroll horizontal obligatorio. Retorna AppResponses<ConsultaPreviaRadicadoDetalleDto> . Usa [ApiController] , [Authorize] , claims defaulalias y usuarioid . No expone ids DOM, estilos WebForms ni nombres de grilla. No mezcla documentos ni acciones de mutacion. Repository usa acceso parametrizado con DapperCrudEngine + QueryOptions . Retorna errores con requestId , Code , UserMessage y metaStatus . Documentacion tecnica queda creada o modificada con contratos, funciones, pruebas, observabilidad y diagramas. 05-Contratos-Api.md y 06-Documento-Tecnico-Frontend.md quedan completos para consumo frontend. RESTRICCIONES CRITICAS No devolver HTML. No devolver tabla WebForms. No aceptar SQL dinamico. No concatenar SQL. No aceptar tabla, columna, alias, where ni order by desde frontend. No omitir AppResponses<T> . No omitir [Authorize] . No omitir Swagger/OpenAPI. No omitir ErrorCatalog , ErrorDescriptor , ErrorResponseFactory ni Sanitizacion. No omitir requestId , Code , UserMessage ni metaStatus en errores. No omitir documentacion tecnica ni diagramas cuando se cree o modifique API. No registrar tokens, passwords, connection strings, contenido documental, SQL sensible ni rutas fisicas. No migrar GridView , UpdatePanel , Hidden , FindControl , __doPostBack , estilos de scroll legacy ni SQL concatenado. ENTREGABLE FINAL El agente implementador debe entregar: listado de archivos creados/modificados por repo; resumen de cambios tecnicos; contrato del endpoint GET /api/radicacion/consulta-previa/{radicado}/detalle ; detalle de DTOs, services, repositories, errores y DI implementados; evidencia de build, pruebas unit/focal y E2E real; ruta de documentacion tecnica creada o modificada; riesgos residuales y decisiones tomadas; confirmacion explicita de que no se migraron GridView , UpdatePanel , Hidden , FindControl , __doPostBack , estilos de scroll legacy ni SQL concatenado.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-352-api-detalle-radicado-consulta-previa.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Rationale: the endpoint adds compatible contracts/models/repository/service/API/docs without removing existing SCRUM-350/351 behavior. Merge order must place DTOs and Models before Repository/Services and API, with DocuArchiCore as final integration because it owns OpenSpec, tests, E2E and documentation.

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | build/test pass |
| 2 | MiApp.Models | implementation | repo_build | none | build/test pass |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models | build/test pass |
| 4 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository | build/test pass |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services, MiApp.Repository | build/test pass |
| 6 | DocuArchiCore | final_integration | full_reconstruct | all satellite PRs | OpenSpec validate, unit/focal tests, E2E real evidence, architecture review |
