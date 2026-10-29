# Clases, interfaces e implementaciones

Las relaciones implements y dependencias de constructor se comprueban con metadatos compilados. Se muestran las dependencias de negocio; ILogger, IOptions, ASP.NET y SDK de Azure se mantienen como infraestructura externa. Firmas completas, constructores y funciones privadas en el inventario.

Convención y alcance: [01-Resumen](../01-Resumen.md). Firmas y propiedades: [inventario](../07-Inventario-Tecnico.md).

```mermaid
classDiagram
  class code_ControladorCorreo["ControladorCorreo [code]"]
  class code_IClaimValidationService["IClaimValidationService [code]"]
  class code_ClaimValidationService["ClaimValidationService [code]"]
  class code_ICurrentUserService["ICurrentUserService [code]"]
  class code_IServiceDespachoCorreo["IServiceDespachoCorreo [code]"]
  class code_ServicioDespachoCorreo["ServicioDespachoCorreo [code]"]
  class code_IRepositorioCorreo["IRepositorioCorreo [code]"]
  class code_RepositorioCorreo["RepositorioCorreo [code]"]
  class code_IServicioColaCorreo["IServicioColaCorreo [code]"]
  class code_ServicioColaCorreo["ServicioColaCorreo [code]"]
  class code_IMessageBus["IMessageBus [code]"]
  class code_MessageBus["MessageBus [code]"]
  class code_AzureServiceBusMessageBus["AzureServiceBusMessageBus [code]"]
  class code_IIdempotencyKeyFactory["IIdempotencyKeyFactory [code]"]
  class code_IdempotencyKeyFactory["IdempotencyKeyFactory [code]"]
  class code_SolicitudEnvioCorreoDto["SolicitudEnvioCorreoDto [code]"]
  class code_RespuestaEnvioCorreoDto["RespuestaEnvioCorreoDto [code]"]
  class code_CorreoDestinatarioDto["CorreoDestinatarioDto [code]"]
  class code_EmailQueueMessageV1["EmailQueueMessageV1 [code]"]
code_ServicioDespachoCorreo ..|> code_IServiceDespachoCorreo
code_RepositorioCorreo ..|> code_IRepositorioCorreo
code_ServicioColaCorreo ..|> code_IServicioColaCorreo
code_MessageBus ..|> code_IMessageBus
code_AzureServiceBusMessageBus ..|> code_IMessageBus
code_IdempotencyKeyFactory ..|> code_IIdempotencyKeyFactory
code_ClaimValidationService ..|> code_IClaimValidationService
code_ControladorCorreo --> code_IServiceDespachoCorreo
code_ControladorCorreo --> code_IClaimValidationService
code_ServicioDespachoCorreo --> code_IRepositorioCorreo
code_ServicioDespachoCorreo --> code_IServicioColaCorreo
code_ServicioDespachoCorreo --> code_IIdempotencyKeyFactory
code_ServicioColaCorreo --> code_IMessageBus
code_ClaimValidationService --> code_ICurrentUserService
code_ControladorCorreo --> code_SolicitudEnvioCorreoDto
code_ControladorCorreo --> code_RespuestaEnvioCorreoDto
code_SolicitudEnvioCorreoDto --> code_CorreoDestinatarioDto
code_ServicioColaCorreo --> code_EmailQueueMessageV1
```

## Trazabilidad

| Símbolo del diagrama | Repositorio | Archivo relativo | Clase o interfaz |
|---|---|---|---|
| code_ControladorCorreo | DocuArchi.Api | `Controllers/Email/Despacho/ControladorCorreo.cs` | `DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo` |
| code_IClaimValidationService | MiApp.Services | `Service/Seguridad/Autorizacion/CurrentClaim/ClaimValidationService.cs` | `MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.IClaimValidationService` |
| code_ClaimValidationService | MiApp.Services | `Service/Seguridad/Autorizacion/CurrentClaim/ClaimValidationService.cs` | `MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ClaimValidationService` |
| code_ICurrentUserService | MiApp.Services | `Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs` | `MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService` |
| code_IServiceDespachoCorreo | MiApp.Services | `Service/Email/IServiceDespachoCorreo.cs` | `MiApp.Services.Service.Email.IServiceDespachoCorreo` |
| code_ServicioDespachoCorreo | MiApp.Services | `Service/Email/ServicioDespachoCorreo.cs` | `MiApp.Services.Service.Email.ServicioDespachoCorreo` |
| code_IRepositorioCorreo | MiApp.Repository | `Repositorio/Email/IRepositorioCorreo.cs` | `MiApp.Repository.Repositorio.Email.IRepositorioCorreo` |
| code_RepositorioCorreo | MiApp.Repository | `Repositorio/Email/RepositorioCorreo.cs` | `MiApp.Repository.Repositorio.Email.RepositorioCorreo` |
| code_IServicioColaCorreo | MiApp.Services | `Service/Email/Queue/IServicioColaCorreo.cs` | `MiApp.Services.Service.Email.Queue.IServicioColaCorreo` |
| code_ServicioColaCorreo | MiApp.Services | `Service/Email/Queue/ServicioColaCorreo.cs` | `MiApp.Services.Service.Email.Queue.ServicioColaCorreo` |
| code_IMessageBus | MiApp.Services | `Service/Email/Queue/IMessageBus.cs` | `MiApp.Services.Service.Email.Queue.IMessageBus` |
| code_MessageBus | MiApp.Services | `Service/Email/Queue/MessageBus.cs` | `MiApp.Services.Service.Email.Queue.MessageBus` |
| code_AzureServiceBusMessageBus | MiApp.Services | `Service/Email/Queue/AzureServiceBusMessageBus.cs` | `MiApp.Services.Service.Email.Queue.AzureServiceBusMessageBus` |
| code_IIdempotencyKeyFactory | MiApp.Services | `Service/Email/IIdempotencyKeyFactory.cs` | `MiApp.Services.Service.Email.IIdempotencyKeyFactory` |
| code_IdempotencyKeyFactory | MiApp.Services | `Service/Email/IdempotencyKeyFactory.cs` | `MiApp.Services.Service.Email.IdempotencyKeyFactory` |
| code_SolicitudEnvioCorreoDto | MiApp.DTOs | `DTOs/Email/Core/SolicitudEnvioCorreoDto.cs` | `MiApp.DTOs.DTOs.Email.Core.SolicitudEnvioCorreoDto` |
| code_RespuestaEnvioCorreoDto | MiApp.DTOs | `DTOs/Email/Core/RespuestaEnvioCorreoDto.cs` | `MiApp.DTOs.DTOs.Email.Core.RespuestaEnvioCorreoDto` |
| code_CorreoDestinatarioDto | MiApp.DTOs | `DTOs/Email/Core/CorreoDestinatarioDto.cs` | `MiApp.DTOs.DTOs.Email.Core.CorreoDestinatarioDto` |
| code_EmailQueueMessageV1 | MiApp.DTOs | `DTOs/Email/Queue/EmailQueueMessageV1.cs` | `MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1` |
