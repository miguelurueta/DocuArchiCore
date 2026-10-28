# Casos de uso implementados

Convencion y limites: [alcance](../09-Alcance-y-Casos-De-Uso.md). Las flechas conceptuales describen decisiones; las llamadas de codigo usan firmas compiladas.

```mermaid
flowchart TD
    external_Cliente["Cliente autenticado [external]"]
    external_Host["Host .NET [external]"]
    external_Broker["Azure Service Bus [external]"]
    code_ControladorCorreo["ControladorCorreo [code]"]
    code_ServicioDespachoCorreo["ServicioDespachoCorreo [code]"]
    code_ServicioCorreo["ServicioCorreo [code]"]
    code_ServicioColaCorreo["ServicioColaCorreo [code]"]
    code_AzureServiceBusEmailConsumer["AzureServiceBusEmailConsumer [code]"]
    code_EmailOutboxRecoveryService["EmailOutboxRecoveryService [code]"]
    code_AzureCommunicationServicesEmailProvider["AzureCommunicationServicesEmailProvider [code]"]
    code_CertimailEmailProvider["CertimailEmailProvider [code]"]
    code_QueueHealthCheck["QueueHealthCheck [code]"]
    code_RepositorioCorreoHealthCheck["RepositorioCorreoHealthCheck [code]"]
    code_EmailServiceCollectionExtensions["EmailServiceCollectionExtensions [code]"]
    concept_UC1["UC-01 Solicitar despacho y seleccionar remitente [concept]"]
    concept_UC2["UC-02 Recuperar replay o rechazar conflicto [concept]"]
    concept_UC3["UC-03 Publicar referencia persistida [concept]"]
    concept_UC4["UC-04 Consumir y confirmar o reintentar o DLQ [concept]"]
    concept_UC5["UC-05 Recuperar pendientes vencidos [concept]"]
    concept_UC6["UC-06 Adaptar solicitud al proveedor [concept]"]
    concept_UC7["UC-07 Consultar estados internamente [concept]"]
    concept_UC8["UC-08 Registro legado sin cola [concept]"]
    concept_UC9["UC-09 Comprobar configuracion o repositorio [concept]"]
    concept_UC10["UC-10 Configurar y ejecutar Workers [concept]"]
    external_Cliente --> code_ControladorCorreo
    code_ControladorCorreo --> concept_UC1
    concept_UC1 --> code_ServicioDespachoCorreo
    code_ServicioDespachoCorreo --> concept_UC2
    code_ServicioColaCorreo --> concept_UC3
    external_Broker --> code_AzureServiceBusEmailConsumer
    code_AzureServiceBusEmailConsumer --> concept_UC4
    code_EmailOutboxRecoveryService --> concept_UC5
    code_AzureCommunicationServicesEmailProvider --> concept_UC6
    code_CertimailEmailProvider --> concept_UC6
    code_ServicioDespachoCorreo --> concept_UC7
    code_ServicioCorreo --> concept_UC8
    code_QueueHealthCheck --> concept_UC9
    code_RepositorioCorreoHealthCheck --> concept_UC9
    external_Host --> code_EmailServiceCollectionExtensions
    code_EmailServiceCollectionExtensions --> concept_UC10
```

## Trazabilidad

| Repositorio | Ruta relativa | Simbolo |
|---|---|---|
| DocuArchi.Api | [Controllers/Email/Despacho/ControladorCorreo.cs](https://github.com/miguelurueta/DocuArchi.Api/blob/fb817bed74e51fdb2d5ff2123fb177beb620e891/Controllers/Email/Despacho/ControladorCorreo.cs) | `DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo` |
| MiApp.Services | [Service/Email/ServicioDespachoCorreo.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/ServicioDespachoCorreo.cs) | `MiApp.Services.Service.Email.ServicioDespachoCorreo` |
| MiApp.Services | [Service/Email/ServicioCorreo.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/ServicioCorreo.cs) | `MiApp.Services.Service.Email.ServicioCorreo` |
| MiApp.Services | [Service/Email/Queue/ServicioColaCorreo.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/ServicioColaCorreo.cs) | `MiApp.Services.Service.Email.Queue.ServicioColaCorreo` |
| MiApp.Services | [Service/Email/Queue/AzureServiceBusEmailConsumer.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/AzureServiceBusEmailConsumer.cs) | `MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer` |
| MiApp.Services | [Service/Email/Queue/EmailOutboxRecoveryService.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/EmailOutboxRecoveryService.cs) | `MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService` |
| MiApp.Services | [Service/Email/AzureCommunicationServicesEmailProvider.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/AzureCommunicationServicesEmailProvider.cs) | `MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider` |
| MiApp.Services | [Service/Email/CertimailEmailProvider.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/CertimailEmailProvider.cs) | `MiApp.Services.Service.Email.CertimailEmailProvider` |
| MiApp.Services | [Service/Email/Queue/QueueHealthCheck.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/QueueHealthCheck.cs) | `MiApp.Services.Service.Email.Queue.QueueHealthCheck` |
| MiApp.Repository | [Repositorio/Email/RepositorioCorreoHealthCheck.cs](https://github.com/miguelurueta/MiApp.Repository/blob/fc6accf44d350b892ffd00cd7f3728ba3b6bc3a9/Repositorio/Email/RepositorioCorreoHealthCheck.cs) | `MiApp.Repository.Repositorio.Email.RepositorioCorreoHealthCheck` |
| DocuArchi.Api | [Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs](https://github.com/miguelurueta/DocuArchi.Api/blob/fb817bed74e51fdb2d5ff2123fb177beb620e891/Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs) | `DocuArchi.Api.Infrastructure.DependencyInjection.EmailServiceCollectionExtensions` |
