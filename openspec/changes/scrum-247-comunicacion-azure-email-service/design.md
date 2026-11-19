## Context

- Jira issue key: SCRUM-247
- Jira summary: COMUNICACION-AZURE-EMAIL-SERVICE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-247

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTÓNICO — Ticket BE SCRUMCORE-EMAIL-07 — Implementar RemitenteCorreoAzure para Azure Communication Services (Enterprise Hardened) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ESPERADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Arquitecto de software senior backend (.NET 10, C#, Core, Azure Communication Services, Clean Architecture, proveedores externos, OpenTelemetry, Circuit Breaker, Retry Policies, Health Checks, Seguridad, Resiliencia, Testing y Documentación técnica enterprise). ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Implementar el adaptador de envío de correos normales mediante Azure Communication Services Email. Este ticket debe crear: RemitenteCorreoAzure AzureCommunicationOptions AzureCommunicationEmailMapper AzureCommunicationHealthCheck mapeo Outbox → EmailMessage clasificación de errores resiliencia Azure observabilidad distribuida integración DI pruebas documentación Este componente será utilizado por: TrabajadorCorreo mediante: IProveedorCorreoFactory e interfaz: IRemitenteCorreo ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO EXISTENTE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Implementado previamente: ✔ SCRUMCORE-EMAIL-01 ✔ SCRUMCORE-EMAIL-02 ✔ SCRUMCORE-EMAIL-05 ✔ SCRUMCORE-EMAIL-06 Compatible con: ✔ SCRUMCORE-EMAIL-08 ✔ SCRUMCORE-EMAIL-09 ✔ SCRUMCORE-EMAIL-10 Proveedor: AZURE_ACS Tipo: NORMAL Regla: Azure ACS NO debe utilizarse para: correo certificado evidencias certificadas acuses jurídicos Eso corresponde a: CERTIMAIL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ SEMÁNTICA DISTRIBUIDA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ El proveedor debe asumir: at-least-once delivery retries posibles ACK perdido posible múltiples workers múltiples instancias no exactly-once assumptions Reglas: MessageId obligatorio CorrelationId obligatorio ProviderMessageId obligatorio si Azure responde correctamente No asumir: procesamiento único envío único respuesta única ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ COMPATIBILIDAD OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Compatible con: ✔ SCRUMCORE-EMAIL-05 ✔ SCRUMCORE-EMAIL-06 ✔ SCRUMCORE-EMAIL-08 ✔ SCRUMCORE-EMAIL-09 ✔ SCRUMCORE-EMAIL-10 No romper: EmailQueueMessageV1 ResultadoEnvioCorreo IRemitenteCorreo Worker Queue Webhooks futuros ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RUTAS OFICIALES DEL PROYECTO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Proveedor Azure: GestorDocumental/DocuArchiCore/MiApp.Services/Service/Email/Providers/Azure/ Archivos: RemitenteCorreoAzure.cs AzureCommunicationOptions.cs AzureCommunicationEmailMapper.cs AzureCommunicationHealthCheck.cs Documentación: GestorDocumental/DocuArchiCore/Docs/EmailDispatch/SCRUMCORE-EMAIL-07/ ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PROCESOS SOPORTADOS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Proveedor: AZURE_ACS Tipo: NORMAL Procesos: LOGIN_OTP RECUPERACION_CLAVE NOTIFICACION_TAREA_WORKFLOW ALERTA_VENCIMIENTO RADICACION_ENTRADA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTRATO A IMPLEMENTAR ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ public sealed class RemitenteCorreoAzure : IRemitenteCorreo Contrato: public interface IRemitenteCorreo { Task<ResultadoEnvioCorreo> EnviarAsync( EmailQueueMessageV1 mensaje, CancellationToken ct ); } ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RESULTADO DE ENVÍO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ public sealed class ResultadoEnvioCorreo { public bool Success { get; set; } public string ProviderMessageId { get; set; } = string.Empty;

public string ErrorCode { get; set; } = string.Empty;

public string ErrorMessage { get; set; } = string.Empty;

public bool EsErrorTransitorio { get; set; } } ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONFIGURACIÓN OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ public sealed class AzureCommunicationOptions { public string ConnectionString { get; set; } = string.Empty; public string SenderAddress { get; set; } = string.Empty;

public string SenderName { get; set; } = string.Empty;

public int TimeoutSeconds { get; set; } = 30;

public int MaxBodyLength { get; set; } = 500000;

public int MaxSubjectLength { get; set; } = 500; } Reglas: No hardcodear secretos. No loggear ConnectionString. No loggear AccessKey. Preferir KeyVault. Preferir variables de entorno. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DEPENDENCIAS OBLIGATORIAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ private readonly EmailClient _client; private readonly AzureCommunicationOptions _options; private readonly IRepositorioCorreo _repositorio; private readonly ILogger<RemitenteCorreoAzure> _logger; private static readonly ActivitySource ActivitySource = new("MiApp.Email.Azure"); ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PROPAGACIÓN DE CANCELLATION TOKEN ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CancellationToken obligatorio. Propagación: Worker ↓ Provider ↓ Azure SDK Reglas: No ignorar ct. No crear nuevos CancellationToken. No usar .Wait(). No usar .Result. Si: ct.IsCancellationRequested ↓ cancelar operación registrar observabilidad retornar error controlado ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ FLUJO PRINCIPAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Método: EnviarAsync( EmailQueueMessageV1 mensaje, CancellationToken ct) Flujo: Validar mensaje. Validar MessageId. Validar CorrelationId. Validar proveedor AZURE_ACS. Validar tipo NORMAL. Validar configuración. Consultar Outbox. Validar destinatarios. Validar Subject. Validar tamaño body. Construir EmailMessage. Ejecutar Azure ACS. Procesar respuesta. Retornar ResultadoEnvioCorreo. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONSULTA DE DATOS DEL CORREO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Consultar: ra_email_outbox usando: IRepositorioCorreo.ObtenerOutboxPorMessageIdAsync() Regla: No construir correo usando solo QueueMessage. QueueMessage contiene: metadatos trazabilidad El contenido real proviene de Outbox. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ MAPPER ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Clase: AzureCommunicationEmailMapper Responsabilidad: Outbox ↓ EmailMessage Mapear: To Cc Bcc Subject HtmlBody TextBody From: usar: _options.SenderAddress No confiar libremente en: from_email ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ VALIDACIONES DE CONTENIDO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ No permitir: To vacío Subject vacío HtmlBody vacío y TextBody vacío Body > MaxBodyLength Subject > MaxSubjectLength Retornar: ResultadoEnvioCorreo Success=false ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ TRAZABILIDAD OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Mantener: MessageId CorrelationId CodigoProceso EntidadNegocio IdEntidadNegocio NumeroRadicado ReferenciaFuncional ProviderMessageId ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CLASIFICACIÓN DE ERRORES ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ TRANSITORIOS Timeout TooManyRequests ServiceUnavailable InternalServerError NetworkError OperationCanceledException por timeout Resultado: EsErrorTransitorio = true ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DEFINITIVOS InvalidRecipient InvalidSender AuthenticationFailed AuthorizationFailed BadRequest DomainNotVerified ConfigurationMissing Resultado: EsErrorTransitorio = false ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RETRY POLICY READY ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Preparado para: Polly Retry Estrategia: Exponential Backoff Ejemplos: TooManyRequests ServiceUnavailable Timeout No implementar retry complejo en este ticket. Solo preparar integración. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CIRCUIT BREAKER READY ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Preparado para: Polly Circuit Breaker Escenarios: Azure caído Azure degradado errores repetitivos No implementar breaker completo. Documentar preparación. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ THREAD SAFETY ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Preparado para: múltiples workers múltiples envíos paralelos múltiples instancias No usar: estado compartido mutable variables estáticas inseguras ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OPEN TELEMETRY ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ActivitySource: private static readonly ActivitySource ActivitySource = new("MiApp.Email.Azure"); Operación: AzureEmailProvider.Send Tags mínimos: email.message_id email.correlation_id email.provider_message_id email.codigo_proceso email.numero_radicado provider send_result ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBSERVABILIDAD DISTRIBUIDA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Propagar: MessageId CorrelationId Desde: Controller ↓ Service ↓ Queue ↓ Worker ↓ Azure Provider ↓ Webhook ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RATE LIMIT READY ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Preparado para: 429 TooManyRequests Aplicar: clasificación transitoria retry policy futura métricas ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ HEALTH CHECK ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear: AzureCommunicationHealthCheck Validar: configuración válida sender configurado EmailClient operativo conectividad Azure ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ SEGURIDAD ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Reglas: No hardcodear ConnectionString. No loggear secretos. No loggear cuerpos completos. No loggear HTML completo. No loggear destinatarios completos. SenderAddress debe estar verificado. TLS gestionado por Azure SDK. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ LOGGING OBLIGATORIO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Registrar: MessageId CorrelationId CodigoProceso NumeroRadicado ProviderMessageId ErrorCode EsErrorTransitorio duraciónMs Prohibido: ConnectionString AccessKey HtmlBody TextBody ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PROHIBIDO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ✘ Correo certificado ✘ Certimail ✘ Event Grid ✘ Webhooks ✘ SQL directo ✘ Dapper ✘ HttpContext ✘ Claims ✘ Cola ✘ Registrar DLQ ✘ Registrar estados ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DEPENDENCY INJECTION ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ services.Configure<AzureCommunicationOptions>( configuration.GetSection( "AzureCommunicationServices")); services.AddScoped< RemitenteCorreoAzure>(); services.AddHealthChecks() .AddCheck<AzureCommunicationHealthCheck>( "azure_email"); Factory: AZURE_ACS ↓ RemitenteCorreoAzure ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PRUEBAS OBLIGATORIAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ UNITARIAS configuración vacía sender vacío MessageId vacío CorrelationId vacío Outbox inexistente Subject vacío Body vacío TooManyRequests ServiceUnavailable Timeout AuthenticationFailed Success INTEGRACIÓN Azure sandbox sender verificado provider_message_id OPEN TELEMETRY ActivitySource CorrelationId MessageId SEGURIDAD no log secretos no log body REGRESIÓN Worker Factory Queue ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DOCUMENTACIÓN OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Debe incluir: Azure ACS Retry Circuit Breaker OpenTelemetry HealthCheck ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CRITERIOS DE ACEPTACIÓN ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ✔ Existe RemitenteCorreoAzure ✔ Implementa IRemitenteCorreo ✔ Existe AzureCommunicationOptions ✔ Existe Mapper ✔ Existe HealthCheck ✔ Soporta OpenTelemetry ✔ Soporta Retry Ready ✔ Soporta Circuit Breaker Ready ✔ Soporta Thread Safety ✔ Valida configuración ✔ Clasifica errores ✔ Retorna ProviderMessageId ✔ No ejecuta SQL ✔ No usa Dapper ✔ No usa HttpContext ✔ No valida claims ✔ No registra estados ✔ No registra DLQ ✔ Pruebas completas ✔ Documentación completa ✔ Sin deuda técnica crítica

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-247-comunicacion-azure-email-service.

## PR Composition Strategy

Strategy: pending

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

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |