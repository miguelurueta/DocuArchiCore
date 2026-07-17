## Context

- Jira issue key: SCRUM-340
- Jira summary: ACTUALIZACION-API-FECHA-LIMITE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-340

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT-09-BE-FECHA-LIMITE-FECHA-BASE-TIPO-TRAMITE Objetivo Extender el endpoint existente de fecha limite de respuesta para soportar el caso legacy de cambio de tipo de tramite sobre un radicado existente, permitiendo enviar una fechaBase opcional sin romper el contrato actual usado para radicacion nueva. Endpoint actual compatible: GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite={id} Endpoint extendido compatible: GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite={id}&fechaBase={yyyy-MM-dd} fechaBase debe ser opcional. Si no se envia, el resultado debe ser identico al comportamiento actual. Rol Esperado Actua como arquitecto backend senior .NET del ecosistema DocuArchiCore, especialista en: Core Web API. Arquitectura por capas Controller -> Service -> Repository -> DTO . DapperCrudEngine y QueryOptions del proyecto. Migracion quirurgica de reglas legacy . Compatibilidad de contratos con frontend React. Pruebas unitarias, focales y de contrato. Contexto Tecnico Actual Archivos existentes: DocuArchi.Api/Controllers/Radicacion/Tramite/TramiteController.cs
MiApp.Services/Service/Radicacion/Tramite/FechaLimiteRespuestaService.cs
MiApp.DTOs/DTOs/Radicacion/Tramite/FechaLimiteRespuestaDto.cs
MiApp.Repository/Repositorio/Radicador/Tramite/TotalDiasVencimientoTramiteRepository.cs
MiApp.Repository/Repositorio/Radicador/Tramite/ListaDiasFeriadosTramiteRepository.cs
MiApp.Services/Service/Mapping/Radicacion/Tramite/FechaLimiteRespuestaMapping.cs
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/ Rutas Canonicas Esperadas Este prompt actualiza componentes existentes. No debe crear arquitectura paralela. Rutas por repo o ruta de tooling explicita: DocuArchi.Api/Controllers/<Dominio>/<Componente>/<Nombre>Controller.cs
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
Tools/jira-open/ Rutas fisicas canonicas: DocuArchi.Api/Controllers/Radicacion/Tramite/TramiteController.cs
MiApp.Services/Service/Radicacion/Tramite/FechaLimiteRespuestaService.cs
MiApp.DTOs/DTOs/Radicacion/Tramite/FechaLimiteRespuestaDto.cs
MiApp.Services/Service/Mapping/Radicacion/Tramite/FechaLimiteRespuestaMapping.cs
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/FechaLimiteRespuestaServiceTests.cs
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/TramiteControllerContractTests.cs Rutas solo lectura salvo brecha demostrada por pruebas: MiApp.Repository/Repositorio/Radicador/Tramite/TotalDiasVencimientoTramiteRepository.cs
MiApp.Repository/Repositorio/Radicador/Tramite/ListaDiasFeriadosTramiteRepository.cs Ruta obligatoria de documentacion tecnica: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/ Documentos tecnicos esperados: Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/01-Resumen.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/02-Cambios-Tecnicos.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/03-Funciones.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/04-Reglas-Legacy.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/05-Contratos-Api.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/05-Pruebas.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/06-Documento-Tecnico-Frontend.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/Diagramas/01-Casos-De-Uso.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/Diagramas/02-Secuencia.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/Diagramas/03-Estados.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/Diagramas/04-Clases.md El codigo actual ya: expone GET api/tramite/tramites/solicitaFechaLimiteRespuesta ; valida el claim defaulalias ; resuelve la plantilla default de radicacion desde ISystemPlantillaRadicadoR ; consulta tipo_doc_entrante.numero_dias_vence por plantilla y tipo de tramite; consulta feriados activos de rea_001_feriados con ESTADO_DIA = 1 ; calcula dias habiles en FechaLimiteRespuestaService ; usa DapperCrudEngine + QueryOptions en repositories. Regla Legacy A Preservar Referencia legacy: Gestion/ClassGestionFechas.vb
radicador/ClassRadicador.vb Comportamiento requerido: Resolver plantilla default de radicacion desde el alias de BD del claim defaulalias . Consultar tipo_doc_entrante.numero_dias_vence por: tipo_doc_entrante.id_Tipo_Doc_Entrante = @idTipoTramite
tipo_doc_entrante.system_plantilla_radicado_id_plantilla = @idPlantilla Si no hay registro o numero_dias_vence <= 0 , retornar success = true y data = null . Consultar feriados activos en rea_001_feriados con ESTADO_DIA = 1 . Calcular fecha limite sumando dias habiles. Excluir sabados, domingos y feriados. Retornar FechaLimiteRespuesta en formato yyyy-MM-dd . Semantica De Fecha Base La fecha base no se cuenta como dia habil inicial. El primer dia potencialmente contado es el dia calendario siguiente a startDate . var startDate = (fechaBase ?? _todayProvider()).Date; Ejemplo conceptual: fechaBase = 2026-07-16 numero_dias_vence = 1 si 2026-07-17 es habil y no feriado, la fecha limite es 2026-07-17 . Esta semantica debe preservar exactamente el comportamiento actual para radicacion nueva, donde no se envia fechaBase y se usa _todayProvider().Date . Cambio Requerido Controller Todo controller debe estar bajo: DocuArchi.Api/Controllers/<Dominio>/<Componente>/<Nombre>Controller.cs Ruta fisica canonica de este cambio: DocuArchi.Api/Controllers/Radicacion/Tramite/TramiteController.cs Actualizar solo el endpoint existente: [HttpGet("tramites/solicitaFechaLimiteRespuesta")]
public async Task<ActionResult<AppResponses<FechaLimiteRespuestaDto>>> SolicitaFechaLimiteRespuesta(
    int idTipoTramite,
    [FromQuery] DateTime? fechaBase = null) Mantener la validacion existente: _claimValidationService.ValidateClaim<string>("defaulalias") Delegar al servicio con: await _fechaLimiteRespuestaService.SolicitaFechaLimiteRespuesta(
    idTipoTramite,
    validation.ClaimValue,
    fechaBase); No crear controller nuevo. No cambiar la ruta base api/tramite . Contrato obligatorio del controller existente: Mantener [ApiController] . Mantener [Authorize] . Mantener el wrapper generico AppResponses<T> . Mantener respuesta AppResponses<FechaLimiteRespuestaDto> . Controller sin SQL; no SQL en controller. Controller sin acceso directo a repositories; no acceso directo a repositories desde controller. Controller solo valida entrada/claims y debe delegar a service/use case. Mantener o actualizar Swagger/OpenAPI del endpoint si el proyecto expone metadatos del controller. Service Extender la interfaz existente de forma compatible: Task<AppResponses<FechaLimiteRespuestaDto>> SolicitaFechaLimiteRespuesta(
    int idTipoTramite,
    string defaultDbAlias,
    DateTime? fechaBase = null); Implementar la fecha inicial asi: var startDate = (fechaBase ?? _todayProvider()).Date;
var fechaLimite = CalculateBusinessDueDate(startDate, diasResult.data, feriados); Mantener la logica de dias habiles centralizada en FechaLimiteRespuestaService . DTO Agregar solo si se acepta el cambio aditivo en respuesta: public DateTime? FechaBase { get; set; } No agregar UsaDiasHabiles en este cambio. Ese campo no es necesario para el caso funcional y modifica el contrato sin aportar comportamiento. Si se agrega FechaBase , actualizar tambien el modelo interno FechaLimiteRespuestaModel y FechaLimiteRespuestaMapping . Repository No modificar repositories salvo que una prueba demuestre una brecha real. Los repositories actuales ya cumplen: TotalDiasVencimientoTramiteRepository : consulta tipo_doc_entrante por plantilla y tipo de tramite usando DapperCrudEngine + QueryOptions . ListaDiasFeriadosTramiteRepository : consulta feriados activos con ESTADO_DIA = 1 usando DapperCrudEngine + QueryOptions . Queda prohibido: crear repositorios nuevos; usar SQL string concatenado; saltarse DapperCrudEngine + QueryOptions ; duplicar consultas ya existentes. Validaciones Defensivas Agregar validacion en el service: idTipoTramite <= 0 debe responder success = false con error de validacion. defaultDbAlias vacio mantiene el comportamiento actual de error controlado. fechaBase = null es valido. No exponer stack traces ni mensajes tecnicos de excepcion al usuario final. Si ocurre excepcion no controlada, retornar mensaje sanitizado, por ejemplo: Error calculando fecha limite de respuesta El detalle tecnico no debe enviarse en AppError.Message ni UserMessage . Si se introduce o modifica patron de errores para esta API critica, debe respetar el estandar enterprise del proyecto: ErrorCatalog . ErrorDescriptor . ErrorResponseFactory . Sanitizacion de mensajes. requestId en errores o metadata. Code / errorCode en errores o metadata. metaStatus consistente con el resultado. No introducir un patron paralelo de errores si el flujo existente ya tiene un estandar local suficiente; en ese caso documentar la decision y mantener compatibilidad. Observabilidad Y Logs Mantener observabilidad existente si el flujo ya la maneja: requestId . usuarioId . durationMs . errorCode . metaStatus . No agregar logs con datos sensibles. Queda prohibido registrar: tokens; passwords; connection strings; contenido documental; SQL sensible; valores de campos del usuario si pueden contener datos personales; stack traces completos en respuesta al usuario final. Pruebas Obligatorias Actualizar o agregar pruebas en: DocuArchiCore/tests/TramiteDiasVencimiento.Tests/ Casos minimos: Sin fechaBase , usa _todayProvider().Date y conserva comportamiento actual. Con fechaBase , calcula desde esa fecha base. El calculo empieza en el dia siguiente a fechaBase . Omite sabados y domingos. Omite feriados devueltos por ListaDiasFeriadosTramiteRepository . numero_dias_vence = 0 retorna success = true y data = null . idTipoTramite <= 0 retorna success = false y error de validacion. Controller acepta query fechaBase=yyyy-MM-dd . Controller conserva compatibilidad cuando no se envia fechaBase . No se expone ex.Message en errores controlados. Ejecutar build segun impacto: dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore Ejecutar pruebas focales: dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~FechaLimiteRespuestaServiceTests|FullyQualifiedName~TramiteControllerContractTests" Pruebas objetivo: FechaLimiteRespuestaServiceTests.cs
TramiteControllerContractTests.cs
FechaLimiteRespuestaServiceIntegrationTests.cs si aplica Documentacion Tecnica Como es una actualizacion/FIX de un endpoint existente, antes de crear documentacion nueva se debe ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra una ruta vigente. Ruta obligatoria de documentacion tecnica: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ Crear o actualizar documentacion tecnica separada en: Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/ La documentacion debe explicar: objetivo funcional; contrato API antes/despues; compatibilidad del endpoint sin fechaBase ; semantica de conteo desde el dia siguiente; funciones modificadas, parametros, retorno y errores; reglas legacy preservadas; pruebas ejecutadas; riesgos residuales; impacto frontend. Documentar funciones, parametros, retorno y errores para: TramiteController.SolicitaFechaLimiteRespuesta . IFechaLimiteRespuestaService.SolicitaFechaLimiteRespuesta . FechaLimiteRespuestaService.SolicitaFechaLimiteRespuesta . FechaLimiteRespuestaModel si se agrega FechaBase . FechaLimiteRespuestaDto si se agrega FechaBase . El documento 05-Contratos-Api.md debe incluir ejemplos: GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=1
GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=1&fechaBase=2026-07-16 El documento 06-Documento-Tecnico-Frontend.md debe aclarar que el frontend no calcula feriados y solo envia fechaBase cuando cambia el tipo de tramite sobre un radicado existente. Criterios De Aceptacion GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=1 sigue funcionando igual. GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=1&fechaBase=2026-07-16 calcula desde 2026-07-16 . La respuesta mantiene AppResponses<FechaLimiteRespuestaDto> . No se crean controllers, repositories ni servicios paralelos. No se cambia la ruta base api/tramite . No se calculan feriados en frontend. La logica de dias habiles permanece centralizada en FechaLimiteRespuestaService . Repositories existentes se conservan salvo brecha demostrada por prueba. Errores tecnicos quedan sanitizados. No Hacer No crear un endpoint nuevo. No crear controller nuevo. No cambiar nombres usados por frontend sin compatibilidad. No calcular feriados en frontend. No agregar UsaDiasHabiles en este cambio. No modificar repositories si no hay brecha demostrada. No usar SQL string concatenado. No exponer stack traces ni mensajes tecnicos de excepcion. No alterar el comportamiento de radicacion nueva cuando fechaBase no viene. Restricciones Criticas Este prompt es una actualizacion de endpoint existente, no una API nueva. No crear controller nuevo. No crear repository nuevo. No crear service paralelo. No crear tablas ni migraciones SQL. No cambiar la ruta base api/tramite . No cambiar el wrapper de respuesta AppResponses<FechaLimiteRespuestaDto> . No romper el contrato actual sin fechaBase . No mover la logica de dias habiles fuera de FechaLimiteRespuestaService . No calcular feriados en frontend. No duplicar consultas existentes. No usar SQL manual concatenado ni SQL interpolado con datos del usuario. No saltarse DapperCrudEngine + QueryOptions si se llegara a tocar repository por brecha demostrada. No agregar UsaDiasHabiles en este cambio. No exponer datos sensibles ni mensajes tecnicos en errores. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. Si el DTO agrega FechaBase , debe ser cambio aditivo y documentado como riesgo para clientes con validacion estricta del shape JSON. ENTREGABLE FINAL El cierre debe incluir: archivos modificados; pruebas ejecutadas y resultado; resultado de build; confirmacion de compatibilidad del endpoint sin fechaBase ; ejemplo del endpoint con fechaBase ; confirmacion de que no se crearon repositories ni controller nuevo; documentacion tecnica creada; diagramas creados; riesgo residual si el frontend espera shape exacto del DTO y se decide agregar FechaBase .

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-340-actualizacion-api-fecha-limite.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Decision:

- `MiApp.Services` debe publicarse primero porque cambia la firma de `IFechaLimiteRespuestaService` y la implementacion de calculo.
- `DocuArchi.Api` debe publicarse despues porque consume la nueva firma con `fechaBase` opcional.
- `DocuArchiCore` queda como PR final de integracion con OpenSpec, pruebas y documentacion tecnica.
- `MiApp.Repository`, `MiApp.DTOs` y `MiApp.Models` no requieren PR funcional: los repositories existentes ya consultan `numero_dias_vence` y feriados, no se cambia el shape JSON del DTO y no se agregan modelos de persistencia.

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Services | implementation | repo_build | none | Build/test focal de `FechaLimiteRespuestaServiceTests` sin exponer `ex.Message` |
| 2 | DocuArchi.Api | implementation | repo_build | MiApp.Services | Contract test de controller acepta `fechaBase` y conserva compatibilidad sin `fechaBase` |
| 3 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Services, DocuArchi.Api | OpenSpec validate, prompt/architecture review, documentacion tecnica, evidencia de pruebas |
