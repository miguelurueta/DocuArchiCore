# SCRUM-247: adaptador Azure Communication Services Email

Este cambio endurece el adaptador existente. No crea un proveedor distinto, un endpoint HTTP, tablas, DTOs HTTP ni integracion Certimail. Conserva los contratos IEmailProvider, IEmailAttachmentProvider, EmailProviderResult, el remitente Outbox.FromEmail y el manejo de incertidumbre del Worker.

## Alcance verificable

Repositorios de implementacion: MiApp.Services (proveedor, opciones en su mismo archivo, mapper y health check) y DocuArchi.Api (extension DI). DocuArchiCore coordina documentacion y pruebas. Los contratos de proveedor y de adjuntos se incluyen como soporte del inventario; no se afirma revisar todo el backend. Los restantes repositorios son contexto historico sin modificaciones productivas para este delta.

La lista exacta de archivos y referencias semanticas esta en documentation-local.json. Inventario de todos los miembros declarados del alcance: 07-Inventario-Tecnico.md. Los diagramas previos de SCRUM-246 se conservan; su inventario estructural compartido se actualiza cuando cambia la composicion actual. Flujo integral anterior: ../SCRUM-246-worker-procesamiento-asincrono/Esquemas-Texto/01-Flujo-Tecnico-Email-Completo.txt.

Convencion: [code] identifica un simbolo real resuelto por Roslyn, [external] un actor/SDK fuera del alcance fuente declarado y [concept] una decision o resultado conceptual. Cada nodo tiene motivo y trazabilidad en diagram-contract.json. Los metodos de secuencia usan nombres, tipos de parametros y retornos exactos, incluidas sobrecargas en el inventario.

## Reglas y errores

EmailDispatch:AzureAcs conserva ConnectionString o Endpoint/AccessKey. SenderAddress es compatibilidad, nunca sustituye al remitente persistido. Se agregan TimeoutSeconds=30 (1..300), MaxSubjectLength=500 (1..500), MaxBodyLength=500000 (positivo, cada cuerpo por separado). Son caracteres .NET, no un presupuesto remoto de bytes. No se documentan credenciales reales.

El mapper exige NORMAL, AZURE_ACS y RequiereCertificado=0; MessageId 1..80 y CorrelationId 1..120 sin controles; FromEmail simple maximo 255; destinatarios simples maximo 320 en JSON arreglo de cadenas u objetos Email/email; To no vacio. Cc/Bcc invalidos rechazan toda la lista. Asunto presente, sin controles y dentro del limite; HTML o texto presente, cada uno dentro del limite. No hay rama por manager/rol ni filtro SQL en el adaptador.

Los rechazos permanentes anteriores al SDK usan EMAIL_ATTACHMENT_REQUIRED, EMAIL_ATTACHMENT_INVALID, EMAIL_PROVIDER_CONFIGURATION_MISSING/INVALID, EMAIL_PROVIDER_TYPE_UNSUPPORTED, EMAIL_PROVIDER_TRACE_INVALID, EMAIL_PROVIDER_SENDER_INVALID, EMAIL_PROVIDER_RECIPIENTS_INVALID, EMAIL_RECIPIENTS_EMPTY o EMAIL_PROVIDER_CONTENT_INVALID segun la condicion. El Worker traduce el resultado a sus estados existentes. No son codigos HTTP del frontend.

La llamada usa WaitUntil.Started, un token vinculado al llamador y timeout, y MaxRetries=0 al construir el cliente. Un cliente SDK inyectado conserva su propia configuracion; el adaptador no puede acreditar sus retries internos. Excepciones remotas/cancelacion se relanzan conservando tipo y HTTP; no se convierten a un fallo seguro para reintento. El Id de operacion debe estar presente, sin controles, maximo 150; si falla despues de llamar al SDK se conserva incertidumbre. No se agrega una llamada a GetSendStatus ni polling de entrega.

La telemetria utiliza ActivitySource MiApp.Email.Azure, requestId W3C, usuario numerico positivo cuando existe, identificadores validados, operacion, duracion y codigos controlados. No registra cuerpos, destinatarios, credenciales ni excepciones crudas. CodigoProceso/NumeroRadicado se incluyen solo acotados y sin controles. Las validaciones tempranas de manifiesto no crean una operacion SDK.

azure-email se registra como health check, sin publicar un endpoint nuevo: Healthy si broker deshabilitado; Unhealthy si credenciales ausentes o limites invalidos; Degraded si opciones presentes porque no se probo Azure remoto. IsValid solo comprueba presencia, no sintaxis, dominio o conectividad. El estado Degraded es intencional y debe interpretarse con esa limitacion.

## Validacion y limites

Reutiliza pruebas xUnit existentes y el validador documental local; no agrega tareas a CI. Exportar simbolos no equivale a aprobar documentacion. El comando final y resultados se registran en 10-Pruebas.md. La prueba documental verifica existencia y correspondencia estructural; no demuestra por si sola fidelidad completa del comportamiento ni totalidad de casos de uso.

Pendientes de validacion externa: configuracion real del dominio, salud remota de ACS y entrega real de esta version. Las pruebas historicas SCRUM-246 no se cuentan como una nueva prueba Azure SCRUM-247. El inventario E2E local no encontro escenario especifico de este ticket; se usan mocks de SDK, cancelacion, concurrencia y regresiones de Worker/adjuntos sin enviar correos. No se revisan funcionalmente todos los modulos ajenos de la solucion ni Certimail.

Fuentes SDK: https://learn.microsoft.com/en-us/dotnet/api/azure.communication.email.emailclient.sendasync?view=azure-dotnet ; https://learn.microsoft.com/en-us/azure/communication-services/concepts/service-limits . La aceptacion de operacion no prueba entrega; el limite remoto incluye el mensaje y adjuntos codificados.
