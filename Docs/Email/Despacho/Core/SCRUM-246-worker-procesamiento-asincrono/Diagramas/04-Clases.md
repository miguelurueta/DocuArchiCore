# Clases e interfaces del procesamiento

```mermaid
classDiagram
  class AzureServiceBusEmailConsumer
  class IProcesadorMensajeCorreo
  class ProcesadorMensajeCorreo
  class IRepositorioCorreo
  class IEmailProvider
  class AzureCommunicationServicesEmailProvider
  class CertimailEmailProvider
  class IEmailProviderResolver
  class EmailProviderResolver
  ProcesadorMensajeCorreo ..|> IProcesadorMensajeCorreo
  AzureCommunicationServicesEmailProvider ..|> IEmailProvider
  CertimailEmailProvider ..|> IEmailProvider
  EmailProviderResolver ..|> IEmailProviderResolver
  AzureServiceBusEmailConsumer --> IProcesadorMensajeCorreo
  ProcesadorMensajeCorreo --> IRepositorioCorreo
  ProcesadorMensajeCorreo --> IEmailProviderResolver
```

CODE identifica símbolos reales; EXTERNAL identifica cliente/broker/proveedor remoto; CONCEPT identifica una decisión, no un método ficticio.

| Repositorio | Archivo | Propietario CODE | Firma |
|---|---|---|---|
| MiApp.Services | Service/Email/Queue/AzureServiceBusEmailConsumer.cs | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.IProcesadorMensajeCorreo | MiApp.Services.Service.Email.Queue.IProcesadorMensajeCorreo |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProvider | MiApp.Services.Service.Email.IEmailProvider |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProviderResolver | MiApp.Services.Service.Email.IEmailProviderResolver |
