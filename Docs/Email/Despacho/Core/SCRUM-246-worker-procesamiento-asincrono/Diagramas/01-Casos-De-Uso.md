# Casos de uso implementados y fronteras

Catálogo detallado y límites de activación: [04-Funciones.md](../04-Funciones.md). Las capacidades internas no implican endpoints públicos.

Convención: `[CODE]` símbolo resuelto contra código; `[EXTERNAL]` actor/sistema externo; `[CONCEPT]` estado o regla, nunca método inventado. Las llamadas CODE incluyen tipos totalmente cualificados. Flechas discontinuas son resultados.

```mermaid
flowchart TD
  external_cliente["[EXTERNAL] Cliente HTTP autenticado"]
  concept_solicitud["[CONCEPT] UC01 Solicitar despacho y UC02 replay/conflicto"]
  concept_contexto["[CONCEPT] UC03 Alias y remitente de empresa"]
  concept_adjuntos["[CONCEPT] UC04 Preparar y UC05 referenciar adjuntos"]
  concept_worker["[CONCEPT] UC06 Consumir y UC07 adjuntar en ACS"]
  concept_fallos["[CONCEPT] UC08 reintento / UC09 incertidumbre / UC10 DLQ"]
  concept_recovery["[CONCEPT] UC11 Recuperar Outbox"]
  concept_host["[CONCEPT] UC12 ciclo de vida / UC13 salud"]
  concept_interno["[CONCEPT] UC14 registro legado / UC15 repositorio / UC16 broker local / UC17 Certimail bloqueado"]
  code_service["[CODE] MiApp.Services.Service.Email.ServicioDespachoCorreo"]
  code_consumer["[CODE] MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer"]
  external_cliente --> code_service
  code_service --> concept_solicitud
  code_service --> concept_contexto
  code_service --> concept_adjuntos
  code_consumer --> concept_worker
  code_consumer --> concept_fallos
  concept_recovery --> code_consumer
  concept_host --> code_consumer
  concept_interno --> concept_solicitud
```

## Trazabilidad

| Repositorio | Ruta relativa | Símbolo CODE | Firma exacta |
|---|---|---|---|
| MiApp.Services | Service/Email/ServicioDespachoCorreo.cs | MiApp.Services.Service.Email.ServicioDespachoCorreo | MiApp.Services.Service.Email.ServicioDespachoCorreo |
| MiApp.Services | Service/Email/Queue/AzureServiceBusEmailConsumer.cs | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer |
| MiApp.Services | Service/Email/Queue/AzureServiceBusEmailConsumer.cs | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer | ConsumirAsync(ct: CancellationToken): Task |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | ProcesarAsync(mensaje: EmailQueueMessageV1, entrega: int, alias: string, ct: CancellationToken): Task<ResultadoMensajeCorreo> |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProvider | SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<EmailProviderResult> |
| MiApp.Services | Service/Email/Queue/EmailOutboxRecoveryService.cs | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService | RecuperarAsync(defaultDbAlias: string, ct: CancellationToken): Task<int> |
