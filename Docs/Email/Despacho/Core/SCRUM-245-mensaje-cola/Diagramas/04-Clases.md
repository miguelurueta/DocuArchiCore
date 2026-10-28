# Tipos y relaciones comprobables

Convencion y limites: [alcance](../09-Alcance-y-Casos-De-Uso.md). Las flechas conceptuales describen decisiones; las llamadas de codigo usan firmas compiladas.

```mermaid
classDiagram
    class code_ControladorCorreo["ControladorCorreo [code]"]
    class code_EmailServiceCollectionExtensions["EmailServiceCollectionExtensions [code]"]
    class code_IServiceDespachoCorreo["IServiceDespachoCorreo [code]"]
    class code_ServicioDespachoCorreo["ServicioDespachoCorreo [code]"]
    class code_IIdempotencyKeyFactory["IIdempotencyKeyFactory [code]"]
    class code_IdempotencyKeyFactory["IdempotencyKeyFactory [code]"]
    class code_EmailDispatchOptions["EmailDispatchOptions [code]"]
    class code_IEmailRecipientExistenceValidator["IEmailRecipientExistenceValidator [code]"]
    class code_DisabledEmailRecipientExistenceValidator["DisabledEmailRecipientExistenceValidator [code]"]
    class code_IServicioColaCorreo["IServicioColaCorreo [code]"]
    class code_ServicioColaCorreo["ServicioColaCorreo [code]"]
    class code_IMessageBus["IMessageBus [code]"]
    class code_MessageBus["MessageBus [code]"]
    class code_AzureServiceBusMessageBus["AzureServiceBusMessageBus [code]"]
    class code_IClaimValidationService["IClaimValidationService [code]"]
    class code_ClaimValidationService["ClaimValidationService [code]"]
    class code_IRepositorioCorreo["IRepositorioCorreo [code]"]
    class code_RepositorioCorreo["RepositorioCorreo [code]"]
    class code_SolicitudEnvioCorreoDto["SolicitudEnvioCorreoDto [code]"]
    class code_RespuestaEnvioCorreoDto["RespuestaEnvioCorreoDto [code]"]
    class code_CorreoDestinatarioDto["CorreoDestinatarioDto [code]"]
    class code_EmailQueueMessageV1["EmailQueueMessageV1 [code]"]
    class code_RaEmailOutbox["RaEmailOutbox [code]"]
    class code_RaEmailIdempotencia["RaEmailIdempotencia [code]"]
    class code_RaEmailEstado["RaEmailEstado [code]"]
    class code_RaEmailConfiguracionEmpresa["RaEmailConfiguracionEmpresa [code]"]
    class code_RaEmailProceso["RaEmailProceso [code]"]
    class code_RaEmailProveedor["RaEmailProveedor [code]"]
    class code_RaEmailTipoEnvio["RaEmailTipoEnvio [code]"]
    class code_AppResponses_1["AppResponses`1 [code]"]
    class code_AppMeta["AppMeta [code]"]
    class code_AppError["AppError [code]"]
    class code_ClaimValidationResult_1["ClaimValidationResult`1 [code]"]
    class code_ICurrentUserService["ICurrentUserService [code]"]
    class code_CurrentUserService["CurrentUserService [code]"]
    class code_EmailRecipientExistenceResult["EmailRecipientExistenceResult [code]"]
    class code_AzureServiceBusEmailConsumer["AzureServiceBusEmailConsumer [code]"]
    class code_ProcesadorMensajeCorreo["ProcesadorMensajeCorreo [code]"]
    class code_IProcesadorMensajeCorreo["IProcesadorMensajeCorreo [code]"]
    class code_ResultadoMensajeCorreo["ResultadoMensajeCorreo [code]"]
    class code_EmailOutboxRecoveryService["EmailOutboxRecoveryService [code]"]
    class code_EmailOutboxRecoveryWorker["EmailOutboxRecoveryWorker [code]"]
    class code_EmailDispatchWorkerHostedService["EmailDispatchWorkerHostedService [code]"]
    class code_ConsumidorMensajesBase["ConsumidorMensajesBase [code]"]
    class code_NoOpConsumidorMensajes["NoOpConsumidorMensajes [code]"]
    class code_IConsumidorMensajes["IConsumidorMensajes [code]"]
    class code_EmailQueueOptions["EmailQueueOptions [code]"]
    class code_QueueHealthCheck["QueueHealthCheck [code]"]
    class code_IEmailProvider["IEmailProvider [code]"]
    class code_IEmailProviderResolver["IEmailProviderResolver [code]"]
    class code_EmailProviderResult["EmailProviderResult [code]"]
    class code_AzureCommunicationServicesEmailProvider["AzureCommunicationServicesEmailProvider [code]"]
    class code_EmailAcsOptions["EmailAcsOptions [code]"]
    class code_CertimailEmailProvider["CertimailEmailProvider [code]"]
    class code_EmailProviderResolver["EmailProviderResolver [code]"]
    class code_IServicioCorreo["IServicioCorreo [code]"]
    class code_ServicioCorreo["ServicioCorreo [code]"]
    class code_RepositorioCorreoHealthCheck["RepositorioCorreoHealthCheck [code]"]
    class code_RaEmailEstadoCatalogo["RaEmailEstadoCatalogo [code]"]
    class code_RaEmailDlq["RaEmailDlq [code]"]
    class code_RaEmailEvidenciaCertificada["RaEmailEvidenciaCertificada [code]"]
    code_ServicioDespachoCorreo ..|> code_IServiceDespachoCorreo
    code_RepositorioCorreo ..|> code_IRepositorioCorreo
    code_ServicioColaCorreo ..|> code_IServicioColaCorreo
    code_MessageBus ..|> code_IMessageBus
    code_AzureServiceBusMessageBus ..|> code_IMessageBus
    code_IdempotencyKeyFactory ..|> code_IIdempotencyKeyFactory
    code_ClaimValidationService ..|> code_IClaimValidationService
    code_CurrentUserService ..|> code_ICurrentUserService
    code_DisabledEmailRecipientExistenceValidator ..|> code_IEmailRecipientExistenceValidator
    code_ProcesadorMensajeCorreo ..|> code_IProcesadorMensajeCorreo
    code_ConsumidorMensajesBase ..|> code_IConsumidorMensajes
    code_AzureCommunicationServicesEmailProvider ..|> code_IEmailProvider
    code_CertimailEmailProvider ..|> code_IEmailProvider
    code_EmailProviderResolver ..|> code_IEmailProviderResolver
    code_ServicioCorreo ..|> code_IServicioCorreo
    code_AzureServiceBusEmailConsumer --|> code_ConsumidorMensajesBase
    code_NoOpConsumidorMensajes --|> code_ConsumidorMensajesBase
    code_ControladorCorreo --> code_IServiceDespachoCorreo
    code_ControladorCorreo --> code_IClaimValidationService
    code_ServicioDespachoCorreo --> code_IRepositorioCorreo
    code_ServicioDespachoCorreo --> code_IServicioColaCorreo
    code_ServicioDespachoCorreo --> code_IIdempotencyKeyFactory
    code_ServicioDespachoCorreo --> code_IEmailRecipientExistenceValidator
    code_ServicioColaCorreo --> code_IMessageBus
    code_ClaimValidationService --> code_ICurrentUserService
    code_ProcesadorMensajeCorreo --> code_IRepositorioCorreo
    code_ProcesadorMensajeCorreo --> code_IEmailProviderResolver
    code_EmailOutboxRecoveryService --> code_IRepositorioCorreo
    code_EmailOutboxRecoveryService --> code_IServicioColaCorreo
    code_AzureServiceBusEmailConsumer --> code_IProcesadorMensajeCorreo
    code_ServicioCorreo --> code_IRepositorioCorreo
    code_RepositorioCorreoHealthCheck --> code_IRepositorioCorreo
    code_QueueHealthCheck --> code_IMessageBus
```

## Trazabilidad

| Repositorio | Ruta relativa | Simbolo |
|---|---|---|
| DocuArchi.Api | [Controllers/Email/Despacho/ControladorCorreo.cs](https://github.com/miguelurueta/DocuArchi.Api/blob/fb817bed74e51fdb2d5ff2123fb177beb620e891/Controllers/Email/Despacho/ControladorCorreo.cs) | `DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo` |
| DocuArchi.Api | [Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs](https://github.com/miguelurueta/DocuArchi.Api/blob/fb817bed74e51fdb2d5ff2123fb177beb620e891/Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs) | `DocuArchi.Api.Infrastructure.DependencyInjection.EmailServiceCollectionExtensions` |
| MiApp.Services | [Service/Email/IServiceDespachoCorreo.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/IServiceDespachoCorreo.cs) | `MiApp.Services.Service.Email.IServiceDespachoCorreo` |
| MiApp.Services | [Service/Email/ServicioDespachoCorreo.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/ServicioDespachoCorreo.cs) | `MiApp.Services.Service.Email.ServicioDespachoCorreo` |
| MiApp.Services | [Service/Email/IIdempotencyKeyFactory.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/IIdempotencyKeyFactory.cs) | `MiApp.Services.Service.Email.IIdempotencyKeyFactory` |
| MiApp.Services | [Service/Email/IdempotencyKeyFactory.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/IdempotencyKeyFactory.cs) | `MiApp.Services.Service.Email.IdempotencyKeyFactory` |
| MiApp.Services | [Service/Email/EmailDispatchOptions.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/EmailDispatchOptions.cs) | `MiApp.Services.Service.Email.EmailDispatchOptions` |
| MiApp.Services | [Service/Email/IEmailRecipientExistenceValidator.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/IEmailRecipientExistenceValidator.cs) | `MiApp.Services.Service.Email.IEmailRecipientExistenceValidator` |
| MiApp.Services | [Service/Email/IEmailRecipientExistenceValidator.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/IEmailRecipientExistenceValidator.cs) | `MiApp.Services.Service.Email.DisabledEmailRecipientExistenceValidator` |
| MiApp.Services | [Service/Email/Queue/IServicioColaCorreo.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/IServicioColaCorreo.cs) | `MiApp.Services.Service.Email.Queue.IServicioColaCorreo` |
| MiApp.Services | [Service/Email/Queue/ServicioColaCorreo.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/ServicioColaCorreo.cs) | `MiApp.Services.Service.Email.Queue.ServicioColaCorreo` |
| MiApp.Services | [Service/Email/Queue/IMessageBus.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/IMessageBus.cs) | `MiApp.Services.Service.Email.Queue.IMessageBus` |
| MiApp.Services | [Service/Email/Queue/MessageBus.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/MessageBus.cs) | `MiApp.Services.Service.Email.Queue.MessageBus` |
| MiApp.Services | [Service/Email/Queue/AzureServiceBusMessageBus.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/AzureServiceBusMessageBus.cs) | `MiApp.Services.Service.Email.Queue.AzureServiceBusMessageBus` |
| MiApp.Services | [Service/Seguridad/Autorizacion/CurrentClaim/ClaimValidationService.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Seguridad/Autorizacion/CurrentClaim/ClaimValidationService.cs) | `MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.IClaimValidationService` |
| MiApp.Services | [Service/Seguridad/Autorizacion/CurrentClaim/ClaimValidationService.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Seguridad/Autorizacion/CurrentClaim/ClaimValidationService.cs) | `MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ClaimValidationService` |
| MiApp.Repository | [Repositorio/Email/IRepositorioCorreo.cs](https://github.com/miguelurueta/MiApp.Repository/blob/fc6accf44d350b892ffd00cd7f3728ba3b6bc3a9/Repositorio/Email/IRepositorioCorreo.cs) | `MiApp.Repository.Repositorio.Email.IRepositorioCorreo` |
| MiApp.Repository | [Repositorio/Email/RepositorioCorreo.cs](https://github.com/miguelurueta/MiApp.Repository/blob/fc6accf44d350b892ffd00cd7f3728ba3b6bc3a9/Repositorio/Email/RepositorioCorreo.cs) | `MiApp.Repository.Repositorio.Email.RepositorioCorreo` |
| MiApp.DTOs | [DTOs/Email/Core/SolicitudEnvioCorreoDto.cs](https://github.com/miguelurueta/MiApp.DTOs/blob/0812bc5c22c6f07643b09cdaf531062e46862cd8/DTOs/Email/Core/SolicitudEnvioCorreoDto.cs) | `MiApp.DTOs.DTOs.Email.Core.SolicitudEnvioCorreoDto` |
| MiApp.DTOs | [DTOs/Email/Core/RespuestaEnvioCorreoDto.cs](https://github.com/miguelurueta/MiApp.DTOs/blob/0812bc5c22c6f07643b09cdaf531062e46862cd8/DTOs/Email/Core/RespuestaEnvioCorreoDto.cs) | `MiApp.DTOs.DTOs.Email.Core.RespuestaEnvioCorreoDto` |
| MiApp.DTOs | [DTOs/Email/Core/CorreoDestinatarioDto.cs](https://github.com/miguelurueta/MiApp.DTOs/blob/0812bc5c22c6f07643b09cdaf531062e46862cd8/DTOs/Email/Core/CorreoDestinatarioDto.cs) | `MiApp.DTOs.DTOs.Email.Core.CorreoDestinatarioDto` |
| MiApp.DTOs | [DTOs/Email/Queue/EmailQueueMessageV1.cs](https://github.com/miguelurueta/MiApp.DTOs/blob/0812bc5c22c6f07643b09cdaf531062e46862cd8/DTOs/Email/Queue/EmailQueueMessageV1.cs) | `MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1` |
| MiApp.Models | [Models/Email/RaEmailOutbox.cs](https://github.com/miguelurueta/MiApp.Models/blob/0e9d597283226063b0a78cc607a953beaac04341/Models/Email/RaEmailOutbox.cs) | `MiApp.Models.Models.Email.RaEmailOutbox` |
| MiApp.Models | [Models/Email/RaEmailIdempotencia.cs](https://github.com/miguelurueta/MiApp.Models/blob/0e9d597283226063b0a78cc607a953beaac04341/Models/Email/RaEmailIdempotencia.cs) | `MiApp.Models.Models.Email.RaEmailIdempotencia` |
| MiApp.Models | [Models/Email/RaEmailEstado.cs](https://github.com/miguelurueta/MiApp.Models/blob/0e9d597283226063b0a78cc607a953beaac04341/Models/Email/RaEmailEstado.cs) | `MiApp.Models.Models.Email.RaEmailEstado` |
| MiApp.Models | [Models/Email/RaEmailConfiguracionEmpresa.cs](https://github.com/miguelurueta/MiApp.Models/blob/0e9d597283226063b0a78cc607a953beaac04341/Models/Email/RaEmailConfiguracionEmpresa.cs) | `MiApp.Models.Models.Email.RaEmailConfiguracionEmpresa` |
| MiApp.Models | [Models/Email/RaEmailProceso.cs](https://github.com/miguelurueta/MiApp.Models/blob/0e9d597283226063b0a78cc607a953beaac04341/Models/Email/RaEmailProceso.cs) | `MiApp.Models.Models.Email.RaEmailProceso` |
| MiApp.Models | [Models/Email/RaEmailProveedor.cs](https://github.com/miguelurueta/MiApp.Models/blob/0e9d597283226063b0a78cc607a953beaac04341/Models/Email/RaEmailProveedor.cs) | `MiApp.Models.Models.Email.RaEmailProveedor` |
| MiApp.Models | [Models/Email/RaEmailTipoEnvio.cs](https://github.com/miguelurueta/MiApp.Models/blob/0e9d597283226063b0a78cc607a953beaac04341/Models/Email/RaEmailTipoEnvio.cs) | `MiApp.Models.Models.Email.RaEmailTipoEnvio` |
| MiApp.DTOs | [DTOs/Utilidades/AppResponses.cs](https://github.com/miguelurueta/MiApp.DTOs/blob/0812bc5c22c6f07643b09cdaf531062e46862cd8/DTOs/Utilidades/AppResponses.cs) | `MiApp.DTOs.DTOs.Utilidades.AppResponses`1` |
| MiApp.DTOs | [DTOs/Utilidades/AppResponses.cs](https://github.com/miguelurueta/MiApp.DTOs/blob/0812bc5c22c6f07643b09cdaf531062e46862cd8/DTOs/Utilidades/AppResponses.cs) | `MiApp.DTOs.DTOs.Utilidades.AppMeta` |
| MiApp.DTOs | [DTOs/Errors/AppError.cs](https://github.com/miguelurueta/MiApp.DTOs/blob/0812bc5c22c6f07643b09cdaf531062e46862cd8/DTOs/Errors/AppError.cs) | `MiApp.DTOs.DTOs.Errors.AppError` |
| MiApp.Services | [Service/Seguridad/Autorizacion/CurrentClaim/ClaimValidationService.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Seguridad/Autorizacion/CurrentClaim/ClaimValidationService.cs) | `MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ClaimValidationResult`1` |
| MiApp.Services | [Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs) | `MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService` |
| MiApp.Services | [Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs) | `MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.CurrentUserService` |
| MiApp.Services | [Service/Email/IEmailRecipientExistenceValidator.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/IEmailRecipientExistenceValidator.cs) | `MiApp.Services.Service.Email.EmailRecipientExistenceResult` |
| MiApp.Services | [Service/Email/Queue/AzureServiceBusEmailConsumer.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/AzureServiceBusEmailConsumer.cs) | `MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer` |
| MiApp.Services | [Service/Email/Queue/ProcesadorMensajeCorreo.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/ProcesadorMensajeCorreo.cs) | `MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo` |
| MiApp.Services | [Service/Email/Queue/ProcesadorMensajeCorreo.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/ProcesadorMensajeCorreo.cs) | `MiApp.Services.Service.Email.Queue.IProcesadorMensajeCorreo` |
| MiApp.Services | [Service/Email/Queue/ProcesadorMensajeCorreo.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/ProcesadorMensajeCorreo.cs) | `MiApp.Services.Service.Email.Queue.ResultadoMensajeCorreo` |
| MiApp.Services | [Service/Email/Queue/EmailOutboxRecoveryService.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/EmailOutboxRecoveryService.cs) | `MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService` |
| MiApp.Services | [Service/Email/Queue/EmailOutboxRecoveryWorker.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/EmailOutboxRecoveryWorker.cs) | `MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryWorker` |
| MiApp.Services | [Service/Email/Queue/EmailDispatchWorkerHostedService.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/EmailDispatchWorkerHostedService.cs) | `MiApp.Services.Service.Email.Queue.EmailDispatchWorkerHostedService` |
| MiApp.Services | [Service/Email/Queue/ConsumidorMensajesBase.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/ConsumidorMensajesBase.cs) | `MiApp.Services.Service.Email.Queue.ConsumidorMensajesBase` |
| MiApp.Services | [Service/Email/Queue/NoOpConsumidorMensajes.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/NoOpConsumidorMensajes.cs) | `MiApp.Services.Service.Email.Queue.NoOpConsumidorMensajes` |
| MiApp.Services | [Service/Email/Queue/IConsumidorMensajes.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/IConsumidorMensajes.cs) | `MiApp.Services.Service.Email.Queue.IConsumidorMensajes` |
| MiApp.Services | [Service/Email/Queue/EmailQueueOptions.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/EmailQueueOptions.cs) | `MiApp.Services.Service.Email.Queue.EmailQueueOptions` |
| MiApp.Services | [Service/Email/Queue/QueueHealthCheck.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/QueueHealthCheck.cs) | `MiApp.Services.Service.Email.Queue.QueueHealthCheck` |
| MiApp.Services | [Service/Email/IEmailProvider.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/IEmailProvider.cs) | `MiApp.Services.Service.Email.IEmailProvider` |
| MiApp.Services | [Service/Email/IEmailProvider.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/IEmailProvider.cs) | `MiApp.Services.Service.Email.IEmailProviderResolver` |
| MiApp.Services | [Service/Email/IEmailProvider.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/IEmailProvider.cs) | `MiApp.Services.Service.Email.EmailProviderResult` |
| MiApp.Services | [Service/Email/AzureCommunicationServicesEmailProvider.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/AzureCommunicationServicesEmailProvider.cs) | `MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider` |
| MiApp.Services | [Service/Email/AzureCommunicationServicesEmailProvider.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/AzureCommunicationServicesEmailProvider.cs) | `MiApp.Services.Service.Email.EmailAcsOptions` |
| MiApp.Services | [Service/Email/CertimailEmailProvider.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/CertimailEmailProvider.cs) | `MiApp.Services.Service.Email.CertimailEmailProvider` |
| MiApp.Services | [Service/Email/CertimailEmailProvider.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/CertimailEmailProvider.cs) | `MiApp.Services.Service.Email.EmailProviderResolver` |
| MiApp.Services | [Service/Email/ServicioCorreo.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/ServicioCorreo.cs) | `MiApp.Services.Service.Email.IServicioCorreo` |
| MiApp.Services | [Service/Email/ServicioCorreo.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/ServicioCorreo.cs) | `MiApp.Services.Service.Email.ServicioCorreo` |
| MiApp.Repository | [Repositorio/Email/RepositorioCorreoHealthCheck.cs](https://github.com/miguelurueta/MiApp.Repository/blob/fc6accf44d350b892ffd00cd7f3728ba3b6bc3a9/Repositorio/Email/RepositorioCorreoHealthCheck.cs) | `MiApp.Repository.Repositorio.Email.RepositorioCorreoHealthCheck` |
| MiApp.Models | [Models/Email/RaEmailEstadoCatalogo.cs](https://github.com/miguelurueta/MiApp.Models/blob/0e9d597283226063b0a78cc607a953beaac04341/Models/Email/RaEmailEstadoCatalogo.cs) | `MiApp.Models.Models.Email.RaEmailEstadoCatalogo` |
| MiApp.Models | [Models/Email/RaEmailDlq.cs](https://github.com/miguelurueta/MiApp.Models/blob/0e9d597283226063b0a78cc607a953beaac04341/Models/Email/RaEmailDlq.cs) | `MiApp.Models.Models.Email.RaEmailDlq` |
| MiApp.Models | [Models/Email/RaEmailEvidenciaCertificada.cs](https://github.com/miguelurueta/MiApp.Models/blob/0e9d597283226063b0a78cc607a953beaac04341/Models/Email/RaEmailEvidenciaCertificada.cs) | `MiApp.Models.Models.Email.RaEmailEvidenciaCertificada` |
