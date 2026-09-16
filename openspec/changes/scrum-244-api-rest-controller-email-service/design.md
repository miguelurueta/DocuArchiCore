## Context

- Jira issue key: SCRUM-244
- Jira summary: API-REST-CONTROLLER-EMAIL-SERVICE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-244

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTÃƒâ€œNICO Ã¢â‚¬â€ Ticket BE SCRUMCORE-EMAIL-04 Ã¢â‚¬â€ Crear ControladorCorreo para Email Dispatch Engine ROL ESPERADO Arquitecto senior backend .NET 10, Core, an open-source web development framework | .NET  Core, Clean Architecture, Controllers, OpenTelemetry, Seguridad, Observabilidad y Testing. OBJETIVO Implementar el Controller oficial del Email Dispatch Engine. Responsabilidades: Recibir solicitudes HTTP. Validar claim defaulalias. Validar request bÃƒÂ¡sico. Validar tamaÃƒÂ±o de request. Aplicar protecciÃƒÂ³n CRLF. Propagar CancellationToken. Generar requestId. Generar xRequestId. Invocar IServiceDespachoCorreo. Retornar AppResponses<T>. Registrar observabilidad. El Controller NO debe: Ejecutar SQL. Usar Dapper. Acceder Repository. Publicar cola. Enviar correos. Procesar Azure. Procesar Certimail. Procesar Webhooks. Procesar DLQ. Toda lÃƒÂ³gica de negocio pertenece a: SCRUMCORE-EMAIL-03 Ã¢â‚¬â€ ServicioDespachoCorreo. DEPENDENCIAS private readonly IServiceDespachoCorreo _service; private readonly IClaimValidationService _claimValidation; private readonly ILogger<ControladorCorreo> _logger; private static readonly ActivitySource ActivitySource = new("MiApp.Email.Controller"); ENDPOINT POST /api/correo/enviar Controller: [Authorize] [ApiController] [Route("api/correo")] public sealed class ControladorCorreo : ControllerBase FLUJO Validar claim defaulalias. Validar request. Validar tamaÃƒÂ±o. Validar CRLF injection. Generar requestId. Generar xRequestId. Crear Activity OpenTelemetry. Invocar Service. Retornar AppResponses<T>. VALIDACIONES Validar: request != null CodigoProceso EntidadNegocio IdEntidadNegocio Subject To Aplicar: null empty whitespace CRLF protection request size limit Si falla: AppResponses<T> Success = false AppError CANCELLATIONTOKEN Todos los endpoints deben recibir: CancellationToken ct Reglas: Propagar ct al Service. No ignorar ct. No usar .Wait(). No usar .Result(). OPEN TELEMETRY private static readonly ActivitySource ActivitySource = new("MiApp.Email.Controller"); OperaciÃƒÂ³n: EmailController.RequestDispatch Tags mÃƒÂ­nimos: request_id x_request_id correlation_id codigo_proceso numero_radicado LOGGING Registrar: requestId xRequestId correlationId codigo_proceso numero_radicado duraciÃƒÂ³nMs resultado No registrar: html_body completo text_body completo payload completo secretos tokens DEPENDENCY INJECTION services.AddScoped< IServiceDespachoCorreo, ServicioDespachoCorreo>(); services.AddScoped< IClaimValidationService, ClaimValidationService>(); PRUEBAS OBLIGATORIAS Unitarias: claim vÃƒÂ¡lido claim invÃƒÂ¡lido request null request invÃƒÂ¡lido CRLF injection request size excedido Service Success Service Error IntegraciÃƒÂ³n: POST /api/correo/enviar Claim vÃƒÂ¡lido Service invocado Response correcto Seguridad: alias solo desde claim alias no aceptado desde request payload sensible oculto RegresiÃƒÂ³n: no romper EMAIL-03 no romper Queue no romper Worker DOCUMENTACIÃƒâ€œN Archivos: SCRUMCORE-EMAIL-04-Arquitectura.md SCRUMCORE-EMAIL-04-Implementacion-Detallada.md SCRUMCORE-EMAIL-04-Pruebas.md SCRUMCORE-EMAIL-04-Observabilidad.md METADATA.md CRITERIOS DE ACEPTACIÃƒâ€œN Ã¢Å“â€ Existe ControladorCorreo Ã¢Å“â€ Existe POST /api/correo/enviar Ã¢Å“â€ Valida claim defaulalias Ã¢Å“â€ Alias solo desde claim Ã¢Å“â€ Valida request Ã¢Å“â€ Valida CRLF Ã¢Å“â€ Valida tamaÃƒÂ±o request Ã¢Å“â€ Usa IServiceDespachoCorreo Ã¢Å“â€ No usa Repository Ã¢Å“â€ No usa Dapper Ã¢Å“â€ Retorna AppResponses<T> Ã¢Å“â€ Soporta CancellationToken Ã¢Å“â€ Soporta OpenTelemetry Ã¢Å“â€ Genera requestId Ã¢Å“â€ Genera xRequestId Ã¢Å“â€ Logging implementado Ã¢Å“â€ Pruebas completas Ã¢Å“â€ DocumentaciÃƒÂ³n completa ANEXO DE PRECISIONES PARA IMPLEMENTACION Y REVISION CONTEXTO Este ticket corresponde a SCRUMCORE-EMAIL-04 y agrega el Controller del despacho. Reutilizar los contratos de EMAIL-01, el servicio IServiceDespachoCorreo de EMAIL-03 y la infraestructura de cola de EMAIL-05. Inspeccionar primero el codigo existente y adaptar nombres y firmas reales; no crear duplicados. RUTAS CANONICAS Controller: DocuArchi.Api/Controllers/<Dominio>/<Componente>/ControladorCorreo.cs DI: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs Service consumidor: MiApp.Services/Service/Email/IServiceDespachoCorreo.cs DTOs existentes: MiApp.DTOs/DTOs/Email/Core/ y MiApp.DTOs/DTOs/Email/Queue/ Repository existente: MiApp.Repository/Repositorio/Email/ Documentacion: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ Para este ticket: Docs/Email/Despacho/Core/SCRUM-244-controlador-correo/ CONTRATO API Y CONTROLLER Usar [ApiController], [Authorize], ControllerBase y la ruta completa POST /api/correo/enviar. El Controller debe recibir CancellationToken, obtener defaultDbAlias exclusivamente del claim confiable, validar request y delegar a IServiceDespachoCorreo. Debe retornar AppResponses<T> con requestId, Code y UserMessage en errores y metadata. No debe ejecutar SQL, usar Dapper, acceder directamente a Repository, publicar cola ni enviar correos. No debe devolver ex.Message crudo al frontend. La API debe documentarse con Swagger/OpenAPI, codigos HTTP, request, response, autorizacion y manejo de errores. RESTRICCIONES CRITICAS No inventar clases, endpoints, DTOs, tablas, claims o firmas que no existan sin documentar el cambio y actualizar contratos. No usar SQL, Dapper ni acceso directo a Repository desde Controller. No registrar passwords, tokens, access keys, connection strings, payload completo, html_body, text_body ni ex.Message crudo. Aplicar sanitizacion de errores tecnicos mediante ErrorCatalog, ErrorDescriptor, ErrorResponseFactory y Sanitizacion. Propagar CancellationToken y no usar .Wait() ni .Result. Program.cs solo puede invocar builder.Services.Add<Modulo>(builder.Configuration); los registros viven en la extension modular. No modificar la logica de EMAIL-03, Queue o Worker salvo ajustes contractuales justificados y probados. OPEN TELEMETRY Y LOGGING ActivitySource: new("MiApp.Email.Controller"). Operacion: EmailController.RequestDispatch. Registrar de forma sanitizada requestId, usuarioId cuando exista contexto confiable, xRequestId, correlationId, codigo_proceso, numero_radicado, durationMs, errorCode, metaStatus y resultado. PRUEBAS OBLIGATORIAS Ejecutar dotnet build segun el impacto y pruebas unitarias/focales del Controller, contrato AppResponses<T>, claim, request null, limites, CRLF, cancelacion y errores del Service. Ejecutar prueba de integracion POST /api/correo/enviar con autorizacion y propagacion de defaultDbAlias. Ejecutar regresion de EMAIL-03, Repository, Queue y Worker cuando existan en el repositorio. Si aplica flujo end to end, ejecutar el inventario local con Tools/e2e-agent y e2e:inventory; si no puede ejecutarse, registrar una justificacion formal y no afirmar cobertura E2E. DOCUMENTACION TECNICA Crear o actualizar 01-Resumen.md, 02-Cambios-Tecnicos.md, 05-Pruebas.md, 05-Contratos-Api.md, 06-Documento-Tecnico-Frontend.md, 08-Observabilidad.md, 09-Riesgos-Y-Compatibilidad.md y METADATA.md en la ruta canonica. Crear Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md y Diagramas/04-Clases.md con Mermaid. Documentar funciones, parametros, retornos, errores, actores, precondiciones, flujos alternativos y dependencias reales. Ubicar y actualizar documentacion existente antes de crear duplicados; solicitar ruta si no se encuentra. ENTREGABLE FINAL Codigo del Controller y pruebas aplicables, documentacion tecnica completa, diagramas trazables al codigo, inventario de APIs/clases/metodos/DTOs, evidencia de build y pruebas, riesgos y componentes no verificables. CRITERIOS DE ACEPTACION Existe Controller en la ruta canonica y POST /api/correo/enviar con [Authorize] y [ApiController]. El alias proviene solo del claim; requestId, xRequestId y CancellationToken se propagan correctamente. El Controller delega a IServiceDespachoCorreo y retorna AppResponses<T> sin SQL, Dapper, Repository directo ni envio de correo. Los errores contienen Code, UserMessage y requestId, estan sanitizados y no exponen ex.Message crudo. Swagger/OpenAPI, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory y Sanitizacion estan documentados y probados cuando aplican. Compila, pasa build y pruebas focales/regresion, y la documentacion incluye los cinco documentos tecnicos, METADATA y cuatro diagramas. No declarar cobertura completa si EMAIL-05, Queue, Worker u otro componente externo al ticket no esta implementado o no puede verificarse. PRECISIONES DE VALIDACION El Controller debe cumplir: no SQL, no acceso directo a repositorios, delegar a service/use case. Cuando exista persistencia, el Repository debe usar DapperCrudEngine y QueryOptions; queda prohibido SQL manual o acceso directo desde Controller. En logging queda prohibido registrar contenido documental y queda prohibido registrar SQL sensible.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-244-api-rest-controller-email-service.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/601 (merged)

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Services | implementation | repo_build | none | PR #282 merged |
| 2 | DocuArchi.Api | implementation | repo_build | MiApp.Services | PR #220 merged |
| 3 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Services, DocuArchi.Api | PR #601 merged; E2E pass 1 |


