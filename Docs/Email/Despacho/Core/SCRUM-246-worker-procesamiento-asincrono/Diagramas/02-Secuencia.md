# Secuencia real de consumo y envío

El callback procesa una entrega con timeout y un scope de DI. El manifiesto falla como conjunto; no hay envío parcial de adjuntos.

Convención: `[CODE]` símbolo resuelto contra código; `[EXTERNAL]` actor/sistema externo; `[CONCEPT]` estado o regla, nunca método inventado. Las llamadas CODE incluyen tipos totalmente cualificados. Flechas discontinuas son resultados.

```mermaid
sequenceDiagram
  participant external_broker as [EXTERNAL] Azure Service Bus y callback SDK
  participant code_consumer as [CODE] MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer
  participant code_processor as [CODE] MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo
  participant code_repo as [CODE] MiApp.Repository.Repositorio.Email.IRepositorioCorreo
  participant code_store as [CODE] MiApp.Services.Service.Email.Attachments.IEmailAttachmentStore
  participant code_resolver as [CODE] MiApp.Services.Service.Email.IEmailProviderResolver
  participant code_provider as [CODE] MiApp.Services.Service.Email.IEmailProvider
  participant code_acs as [CODE] MiApp.Services.Service.Email.Attachments.IEmailAttachmentProvider
  external_broker->>code_consumer: ProcessMessageAsync(args: Azure.Messaging.ServiceBus.ProcessMessageEventArgs): System.Threading.Tasks.Task
  alt JSON inválido o IDs del sobre no coinciden
    code_consumer-->>external_broker: [EXTERNAL] DeadLetter, invalid_payload
  else Sobre válido
  code_consumer->>code_processor: ProcesarAsync(mensaje: MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1, entrega: int, alias: string, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.Queue.ResultadoMensajeCorreo>
  code_processor->>code_repo: ObtenerOutboxPorIdAsync(idEmailOutbox: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Email.RaEmailOutbox?>>
  alt ENVIADO
    code_processor-->>code_consumer: [CONCEPT] Confirmar=true, already_sent
  else FALLIDO o ENVIO_INCIERTO
    code_processor-->>code_consumer: [CONCEPT] EnviarDlq=true, manual_review_required
  else ENVIANDO observado
    code_processor-->>code_consumer: [CONCEPT] Reintento sin invocar proveedor
  else Estado y presupuesto permiten enviar
  code_processor->>code_repo: ActualizarEstadoOutboxCondicionalAsync(entity: MiApp.Models.Models.Email.RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>>
    alt CAS obtenido
    opt Manifiesto de adjuntos persistido
  code_processor->>code_repo: ObtenerAdjuntosAsync(idEmailOutbox: int, defaultDbAlias: string, ct: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.List<MiApp.Models.Models.Email.RaEmailOutboxAdjunto>>>
  code_processor->>code_store: ReadVerifiedAsync(metadata: MiApp.Models.Models.Email.RaEmailOutboxAdjunto, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.Attachments.EmailAttachmentContent>
    end
    alt Preparación válida sin adjuntos
  code_processor->>code_provider: SendAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.EmailProviderResult>
    else Preparación válida con adjuntos
  code_processor->>code_acs: SendWithAttachmentsAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, attachments: System.Collections.Generic.IReadOnlyList<MiApp.Services.Service.Email.Attachments.EmailAttachmentContent>, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.EmailProviderResult>
    else Preparación fallida
      Note over code_processor: [CONCEPT] No se llama al proveedor
    end
    alt Aceptado y guardado
  code_processor->>code_repo: ActualizarEstadoOutboxCondicionalAsync(entity: MiApp.Models.Models.Email.RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>>
      code_processor-->>code_consumer: [CONCEPT] Confirmar=true
    else Excepción del proveedor o aceptación sin persistencia confirmada
      Note over code_processor: [CONCEPT] ENVIO_INCIERTO, nunca reenvío automático
    else Rechazo confirmado
      Note over code_processor: [CONCEPT] REINTENTO o FALLIDO según permanencia y presupuesto
    end
    else CAS no obtenido
      code_processor-->>code_consumer: [CONCEPT] outbox_claim_lost, sin proveedor
    end
  end
  end
  code_consumer-->>external_broker: [EXTERNAL] Complete, DeadLetter o Abandon según ResultadoMensajeCorreo, un settlement
  Note over code_consumer: [CONCEPT] Cancelación se propaga, fallo de settlement no dispara otro settlement
```

## Trazabilidad

| Repositorio | Ruta relativa | Símbolo CODE | Firma exacta |
|---|---|---|---|
| MiApp.Services | Service/Email/Queue/AzureServiceBusEmailConsumer.cs | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer | ProcessMessageAsync(args: Azure.Messaging.ServiceBus.ProcessMessageEventArgs): System.Threading.Tasks.Task |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | ProcesarAsync(mensaje: MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1, entrega: int, alias: string, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.Queue.ResultadoMensajeCorreo> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | ObtenerOutboxPorIdAsync(idEmailOutbox: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Email.RaEmailOutbox?>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | ActualizarEstadoOutboxCondicionalAsync(entity: MiApp.Models.Models.Email.RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | ObtenerAdjuntosAsync(idEmailOutbox: int, defaultDbAlias: string, ct: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.List<MiApp.Models.Models.Email.RaEmailOutboxAdjunto>>> |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentStore | ReadVerifiedAsync(metadata: MiApp.Models.Models.Email.RaEmailOutboxAdjunto, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.Attachments.EmailAttachmentContent> |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProvider | SendAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.EmailProviderResult> |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentProvider | SendWithAttachmentsAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, attachments: System.Collections.Generic.IReadOnlyList<MiApp.Services.Service.Email.Attachments.EmailAttachmentContent>, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.EmailProviderResult> |
| MiApp.Services | Service/Email/Queue/AzureServiceBusEmailConsumer.cs | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | MiApp.Repository.Repositorio.Email.IRepositorioCorreo |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentStore | MiApp.Services.Service.Email.Attachments.IEmailAttachmentStore |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProviderResolver | MiApp.Services.Service.Email.IEmailProviderResolver |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProvider | MiApp.Services.Service.Email.IEmailProvider |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentProvider | MiApp.Services.Service.Email.Attachments.IEmailAttachmentProvider |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | ProcesarAsync(mensaje: EmailQueueMessageV1, entrega: int, alias: string, ct: CancellationToken): Task<ResultadoMensajeCorreo> |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProvider | SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<EmailProviderResult> |
