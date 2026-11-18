# Clases, contratos e implementaciones

Solo relaciones verificadas de herencia/interfaz. La base ConsumidorMensajesBase es abstracta; CertimailEmailProvider existe pero rechaza el envío de forma permanente.

Convención: `[CODE]` símbolo resuelto contra código; `[EXTERNAL]` actor/sistema externo; `[CONCEPT]` estado o regla, nunca método inventado. Las llamadas CODE incluyen tipos totalmente cualificados. Flechas discontinuas son resultados.

```mermaid
classDiagram
  class code_AzureCommunicationServicesEmailProvider["[CODE] MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider"]
  class code_AzureServiceBusEmailConsumer["[CODE] MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer"]
  class code_AzureServiceBusMessageBus["[CODE] MiApp.Services.Service.Email.Queue.AzureServiceBusMessageBus"]
  class code_CertimailEmailProvider["[CODE] MiApp.Services.Service.Email.CertimailEmailProvider"]
  class code_ClamAvEmailAttachmentScanner["[CODE] MiApp.Services.Service.Email.Attachments.ClamAvEmailAttachmentScanner"]
  class code_ConsumidorMensajesBase["[CODE] MiApp.Services.Service.Email.Queue.ConsumidorMensajesBase"]
  class code_CorreoDestinatarioDto["[CODE] MiApp.DTOs.DTOs.Email.Core.CorreoDestinatarioDto"]
  class code_DeniedEmailAttachmentSource["[CODE] MiApp.Services.Service.Email.Attachments.DeniedEmailAttachmentSource"]
  class code_EmailAttachmentContent["[CODE] MiApp.Services.Service.Email.Attachments.EmailAttachmentContent"]
  class code_EmailAttachmentContext["[CODE] MiApp.Services.Service.Email.Attachments.EmailAttachmentContext"]
  class code_EmailProviderResolver["[CODE] MiApp.Services.Service.Email.EmailProviderResolver"]
  class code_EmailQueueMessageV1["[CODE] MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1"]
  class code_FileEmailAttachmentStore["[CODE] MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore"]
  class code_HttpEmailAttachmentContextAccessor["[CODE] DocuArchi.Api.Infrastructure.DependencyInjection.HttpEmailAttachmentContextAccessor"]
  class code_IConsumidorMensajes["[CODE] MiApp.Services.Service.Email.Queue.IConsumidorMensajes"]
  class code_IEmailAttachmentContextAccessor["[CODE] MiApp.Services.Service.Email.Attachments.IEmailAttachmentContextAccessor"]
  class code_IEmailAttachmentProvider["[CODE] MiApp.Services.Service.Email.Attachments.IEmailAttachmentProvider"]
  class code_IEmailAttachmentScanner["[CODE] MiApp.Services.Service.Email.Attachments.IEmailAttachmentScanner"]
  class code_IEmailAttachmentSource["[CODE] MiApp.Services.Service.Email.Attachments.IEmailAttachmentSource"]
  class code_IEmailAttachmentStore["[CODE] MiApp.Services.Service.Email.Attachments.IEmailAttachmentStore"]
  class code_IEmailProvider["[CODE] MiApp.Services.Service.Email.IEmailProvider"]
  class code_IEmailProviderResolver["[CODE] MiApp.Services.Service.Email.IEmailProviderResolver"]
  class code_IMessageBus["[CODE] MiApp.Services.Service.Email.Queue.IMessageBus"]
  class code_IProcesadorMensajeCorreo["[CODE] MiApp.Services.Service.Email.Queue.IProcesadorMensajeCorreo"]
  class code_IRepositorioCorreo["[CODE] MiApp.Repository.Repositorio.Email.IRepositorioCorreo"]
  class code_IServiceDespachoCorreo["[CODE] MiApp.Services.Service.Email.IServiceDespachoCorreo"]
  class code_IServicioColaCorreo["[CODE] MiApp.Services.Service.Email.Queue.IServicioColaCorreo"]
  class code_MessageBus["[CODE] MiApp.Services.Service.Email.Queue.MessageBus"]
  class code_ProcesadorMensajeCorreo["[CODE] MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo"]
  class code_RaEmailOutbox["[CODE] MiApp.Models.Models.Email.RaEmailOutbox"]
  class code_RaEmailOutboxAdjunto["[CODE] MiApp.Models.Models.Email.RaEmailOutboxAdjunto"]
  class code_RepositorioCorreo["[CODE] MiApp.Repository.Repositorio.Email.RepositorioCorreo"]
  class code_RespuestaEnvioCorreoDto["[CODE] MiApp.DTOs.DTOs.Email.Core.RespuestaEnvioCorreoDto"]
  class code_ServicioColaCorreo["[CODE] MiApp.Services.Service.Email.Queue.ServicioColaCorreo"]
  class code_ServicioDespachoCorreo["[CODE] MiApp.Services.Service.Email.ServicioDespachoCorreo"]
  class code_SolicitudEnvioCorreoDto["[CODE] MiApp.DTOs.DTOs.Email.Core.SolicitudEnvioCorreoDto"]
  code_IServiceDespachoCorreo <|.. code_ServicioDespachoCorreo
  code_IRepositorioCorreo <|.. code_RepositorioCorreo
  code_IServicioColaCorreo <|.. code_ServicioColaCorreo
  code_IMessageBus <|.. code_AzureServiceBusMessageBus
  code_IMessageBus <|.. code_MessageBus
  code_IProcesadorMensajeCorreo <|.. code_ProcesadorMensajeCorreo
  code_ConsumidorMensajesBase <|.. code_AzureServiceBusEmailConsumer
  code_IConsumidorMensajes <|.. code_ConsumidorMensajesBase
  code_IEmailProvider <|.. code_AzureCommunicationServicesEmailProvider
  code_IEmailAttachmentProvider <|.. code_AzureCommunicationServicesEmailProvider
  code_IEmailProvider <|.. code_CertimailEmailProvider
  code_IEmailProviderResolver <|.. code_EmailProviderResolver
  code_IEmailAttachmentStore <|.. code_FileEmailAttachmentStore
  code_IEmailAttachmentContextAccessor <|.. code_HttpEmailAttachmentContextAccessor
  code_IEmailAttachmentSource <|.. code_DeniedEmailAttachmentSource
  code_IEmailAttachmentScanner <|.. code_ClamAvEmailAttachmentScanner
  code_SolicitudEnvioCorreoDto *-- code_CorreoDestinatarioDto : To Cc Bcc
  code_RaEmailOutbox o-- code_RaEmailOutboxAdjunto : id_email_outbox
  code_EmailQueueMessageV1 ..> code_RaEmailOutbox : IdEmailOutbox
```

## Trazabilidad

| Repositorio | Ruta relativa | Símbolo CODE | Firma exacta |
|---|---|---|---|
| MiApp.Services | Service/Email/AzureCommunicationServicesEmailProvider.cs | MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider | MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider |
| MiApp.Services | Service/Email/Queue/AzureServiceBusEmailConsumer.cs | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer |
| MiApp.Services | Service/Email/Queue/AzureServiceBusMessageBus.cs | MiApp.Services.Service.Email.Queue.AzureServiceBusMessageBus | MiApp.Services.Service.Email.Queue.AzureServiceBusMessageBus |
| MiApp.Services | Service/Email/CertimailEmailProvider.cs | MiApp.Services.Service.Email.CertimailEmailProvider | MiApp.Services.Service.Email.CertimailEmailProvider |
| MiApp.Services | Service/Email/Attachments/ClamAvEmailAttachmentScanner.cs | MiApp.Services.Service.Email.Attachments.ClamAvEmailAttachmentScanner | MiApp.Services.Service.Email.Attachments.ClamAvEmailAttachmentScanner |
| MiApp.Services | Service/Email/Queue/ConsumidorMensajesBase.cs | MiApp.Services.Service.Email.Queue.ConsumidorMensajesBase | MiApp.Services.Service.Email.Queue.ConsumidorMensajesBase |
| MiApp.DTOs | DTOs/Email/Core/CorreoDestinatarioDto.cs | MiApp.DTOs.DTOs.Email.Core.CorreoDestinatarioDto | MiApp.DTOs.DTOs.Email.Core.CorreoDestinatarioDto |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.DeniedEmailAttachmentSource | MiApp.Services.Service.Email.Attachments.DeniedEmailAttachmentSource |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentContent | MiApp.Services.Service.Email.Attachments.EmailAttachmentContent |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentContext | MiApp.Services.Service.Email.Attachments.EmailAttachmentContext |
| MiApp.Services | Service/Email/CertimailEmailProvider.cs | MiApp.Services.Service.Email.EmailProviderResolver | MiApp.Services.Service.Email.EmailProviderResolver |
| MiApp.DTOs | DTOs/Email/Queue/EmailQueueMessageV1.cs | MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 | MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 |
| MiApp.Services | Service/Email/Attachments/FileEmailAttachmentStore.cs | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore |
| DocuArchi.Api | Infrastructure/DependencyInjection/HttpEmailAttachmentContextAccessor.cs | DocuArchi.Api.Infrastructure.DependencyInjection.HttpEmailAttachmentContextAccessor | DocuArchi.Api.Infrastructure.DependencyInjection.HttpEmailAttachmentContextAccessor |
| MiApp.Services | Service/Email/Queue/IConsumidorMensajes.cs | MiApp.Services.Service.Email.Queue.IConsumidorMensajes | MiApp.Services.Service.Email.Queue.IConsumidorMensajes |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentContextAccessor | MiApp.Services.Service.Email.Attachments.IEmailAttachmentContextAccessor |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentProvider | MiApp.Services.Service.Email.Attachments.IEmailAttachmentProvider |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentScanner | MiApp.Services.Service.Email.Attachments.IEmailAttachmentScanner |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentSource | MiApp.Services.Service.Email.Attachments.IEmailAttachmentSource |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentStore | MiApp.Services.Service.Email.Attachments.IEmailAttachmentStore |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProvider | MiApp.Services.Service.Email.IEmailProvider |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProviderResolver | MiApp.Services.Service.Email.IEmailProviderResolver |
| MiApp.Services | Service/Email/Queue/IMessageBus.cs | MiApp.Services.Service.Email.Queue.IMessageBus | MiApp.Services.Service.Email.Queue.IMessageBus |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.IProcesadorMensajeCorreo | MiApp.Services.Service.Email.Queue.IProcesadorMensajeCorreo |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | MiApp.Repository.Repositorio.Email.IRepositorioCorreo |
| MiApp.Services | Service/Email/IServiceDespachoCorreo.cs | MiApp.Services.Service.Email.IServiceDespachoCorreo | MiApp.Services.Service.Email.IServiceDespachoCorreo |
| MiApp.Services | Service/Email/Queue/IServicioColaCorreo.cs | MiApp.Services.Service.Email.Queue.IServicioColaCorreo | MiApp.Services.Service.Email.Queue.IServicioColaCorreo |
| MiApp.Services | Service/Email/Queue/MessageBus.cs | MiApp.Services.Service.Email.Queue.MessageBus | MiApp.Services.Service.Email.Queue.MessageBus |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | MiApp.Models.Models.Email.RaEmailOutbox |
| MiApp.Models | Models/Email/RaEmailOutboxAdjunto.cs | MiApp.Models.Models.Email.RaEmailOutboxAdjunto | MiApp.Models.Models.Email.RaEmailOutboxAdjunto |
| MiApp.Repository | Repositorio/Email/RepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.RepositorioCorreo | MiApp.Repository.Repositorio.Email.RepositorioCorreo |
| MiApp.DTOs | DTOs/Email/Core/RespuestaEnvioCorreoDto.cs | MiApp.DTOs.DTOs.Email.Core.RespuestaEnvioCorreoDto | MiApp.DTOs.DTOs.Email.Core.RespuestaEnvioCorreoDto |
| MiApp.Services | Service/Email/Queue/ServicioColaCorreo.cs | MiApp.Services.Service.Email.Queue.ServicioColaCorreo | MiApp.Services.Service.Email.Queue.ServicioColaCorreo |
| MiApp.Services | Service/Email/ServicioDespachoCorreo.cs | MiApp.Services.Service.Email.ServicioDespachoCorreo | MiApp.Services.Service.Email.ServicioDespachoCorreo |
| MiApp.DTOs | DTOs/Email/Core/SolicitudEnvioCorreoDto.cs | MiApp.DTOs.DTOs.Email.Core.SolicitudEnvioCorreoDto | MiApp.DTOs.DTOs.Email.Core.SolicitudEnvioCorreoDto |
| MiApp.Services | Service/Email/Queue/AzureServiceBusEmailConsumer.cs | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.IProcesadorMensajeCorreo | MiApp.Services.Service.Email.Queue.IProcesadorMensajeCorreo |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProvider | MiApp.Services.Service.Email.IEmailProvider |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProviderResolver | MiApp.Services.Service.Email.IEmailProviderResolver |
