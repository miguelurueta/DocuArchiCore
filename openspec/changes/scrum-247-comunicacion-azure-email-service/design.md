## Context
SCRUM-247 / COMUNICACION-AZURE-EMAIL-SERVICE.
El texto original de Jira permanece en el historial inicial del PR #787. prompt-validado.txt incorpora las correcciones aprobadas por el usuario al archivo PROMPT247_7. Se implementa el delta respecto a la composicion publicada de SCRUM-246, no sus nombres propuestos obsoletos.

## Context Reference
<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- AGENTS.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08)
- Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08)
- Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/43-Revision-Arquitectura-Email.md

## Existing implementation
MiApp.Services/Service/Email/AzureCommunicationServicesEmailProvider.cs implementa IEmailProvider.SendAsync(RaEmailOutbox, CancellationToken) y IEmailAttachmentProvider.SendWithAttachmentsAsync(RaEmailOutbox, IReadOnlyList<EmailAttachmentContent>, CancellationToken), ambos Task<EmailProviderResult>. EmailAcsOptions permanece compatible en su archivo actual. ProcesadorMensajeCorreo consulta Outbox y controla estados; las excepciones remotas siguen el flujo ENVIO_INCIERTO existente.
AddEmailDispatchEngine en DocuArchi.Api/Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs conserva la composicion. No se modifica el Controller ni contratos HTTP.

## Confirmed delta and routes
- MiApp.Services/Service/Email/AzureCommunicationServicesEmailProvider.cs: opciones aditivas, mapeo delegado, timeout vinculado, trazas y XML de miembros afectados.
- MiApp.Services/Service/Email/Providers/Azure/AzureCommunicationEmailMapper.cs: interfaz IAzureCommunicationEmailMapper y clase homonima, metodos nuevos en espanol y XML.
- MiApp.Services/Service/Email/Providers/Azure/AzureCommunicationHealthCheck.cs: IHealthCheck pasivo; CheckHealthAsync conserva nombre impuesto por framework y XML.
- DocuArchi.Api/Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs: registros del modulo existente. Program.cs permanece con su llamada de alto nivel.
- DocuArchiCore/tests/EmailRepository.Tests/: pruebas ACS, DI y regresion.
- DocuArchiCore/Docs/Email/Despacho/Core/SCRUM-247-proveedor-azure-acs/: documentacion propia, enlazada a SCRUM-246.
No se crean Controllers, DTOs, modelos persistentes ni funciones de repositorio; no se solicita DDL porque no aplica.

## Decisions
1. Preservar las firmas publicas y el constructor de tres parametros. Cualquier overload nuevo mantiene compatibilidad de llamadas con client=null.
2. El mapper recibe Outbox y adjuntos previamente autorizados. Conserva FromEmail persistido, formatos de destinatarios actuales y bytes de adjuntos. Rechaza tipo certificado, trazabilidad ausente, contenido invalido y limites locales antes del SDK.
3. MaxSubjectLength=500 y MaxBodyLength=500000 por cada cuerpo (HTML/texto) conservan los valores existentes del despacho. Son caracteres .NET, no una promesa de limite remoto. TimeoutSeconds=30 acota la operacion con token vinculado; Cancelacion del llamador se conserva. No usar CancellationToken.None ni ejecutar sends paralelos para timeout.
4. Error local comprobado devuelve EmailProviderResult con PermanentFailure. Error de construccion del cliente se clasifica antes de enviar. Las excepciones de la llamada remota se propagan con su tipo y HTTP para el diagnostico/cuarentena existentes; no inferir rechazo confirmado de un timeout/429/5xx. No cambiar estados ni introducir retries SDK/Polly: MaxRetries=0.
5. WaitUntil.Started significa inicio/aceptacion de operacion, no entrega final. ProviderMessageId conserva operation.Id. Id ausente tras llamada se trata como resultado desconocido.
6. ActivitySource MiApp.Email.Azure / AzureEmailProvider.Send. Metadatos acotados y seguros; no bodies, destinatarios, tokens, claves, excepciones crudas o valores de configuracion en logs.
7. Salud pasiva: Worker deshabilitado -> Healthy con codigo de deshabilitado; opciones invalidas y habilitado -> Unhealthy; configuracion local valida -> Degraded con conectividad remota explicitamente no comprobada. No enviar ni realizar sondeos remotos no soportados.
8. Nombres de contratos existentes se conservan por compatibilidad; metodos nuevos/privados modificados se describen en espanol. Constructor y metodos afectados documentan summary/param/returns. Registrar excepciones y revision semantica por hash; no renombrar codigo historico ajeno.
9. DOC-01..08 se valida localmente, sin trabajos nuevos en CI. Conservar diagramas historicos de SCRUM-246 y documentar el delta en el espacio propio. Actualizar solo los enlaces/contratos de fuentes compartidas necesarios para mantener su validacion existente.

## PR Composition Strategy
Strategy: multi_repo_compatible_sequence
Topology template: none
Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/787
Full reconstruct policy: final_pr_only
PR Plan:
| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Services | implementation | repo_build | none | Proveedor, mapper, opciones, salud y compatibilidad |
| 2 | DocuArchi.Api | implementation | repo_build | MiApp.Services | DI modular y regresion |
| 3 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Services, DocuArchi.Api | Pruebas, LEG, DOC local y revision vigente |

## API error applicability
ERR-01..08: not_applicable al delta HTTP, pues no se crean endpoints ni se modifica su contrato de errores. Los errores internos del proveedor conservan sanitizacion y causa; cubrir propagacion con regresion Worker y pruebas existentes de frontera.

## Verification and risks
Pruebas unitarias/focales con EmailClient simulado: cero correos externos. Inventariar E2E antes de decidir ejecucion externa. No certificar dominio remoto, conectividad, recepcion ni produccion por pruebas locales. Preservar configuracion privada, DA/WF, retencion y cancelaciones anteriores.
Documentacion oficial consultada: https://learn.microsoft.com/en-us/dotnet/api/azure.communication.email.emailclient.sendasync?view=azure-dotnet y https://learn.microsoft.com/en-us/azure/communication-services/concepts/service-limits . La version instalada es Azure.Communication.Email 1.1.0; no se actualiza el SDK por este cambio.
