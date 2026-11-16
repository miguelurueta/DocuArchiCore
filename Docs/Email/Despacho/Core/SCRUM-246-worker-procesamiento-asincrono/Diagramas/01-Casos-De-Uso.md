# Casos de uso del Worker y adjuntos

```mermaid
flowchart TD
  Broker["Azure Service Bus EXTERNAL"] --> Consumer["AzureServiceBusEmailConsumer CODE"]
  Consumer --> Worker["ProcesadorMensajeCorreo CODE"]
  Worker --> Repository["IRepositorioCorreo CODE"]
  Worker --> Store["IEmailAttachmentStore CODE"]
  Worker --> Provider["IEmailProvider CODE"]
  Provider --> ACS["Azure ACS EXTERNAL"]
  Worker --> Review["Conciliacion operativa CONCEPT"]
```

CODE identifica símbolos reales; EXTERNAL identifica cliente/broker/proveedor remoto; CONCEPT identifica una decisión, no un método ficticio.

| Repositorio | Archivo | Propietario CODE | Firma |
|---|---|---|---|
| MiApp.Services | Service/Email/Queue/AzureServiceBusEmailConsumer.cs | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer | ConsumirAsync(ct: CancellationToken): Task |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | ProcesarAsync(mensaje: EmailQueueMessageV1, entrega: int, alias: string, ct: CancellationToken): Task<ResultadoMensajeCorreo> |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProvider | SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<EmailProviderResult> |
| MiApp.Services | Service/Email/Queue/EmailOutboxRecoveryService.cs | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService | RecuperarAsync(defaultDbAlias: string, ct: CancellationToken): Task<int> |
