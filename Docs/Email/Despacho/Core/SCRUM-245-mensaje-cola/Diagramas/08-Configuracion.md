# Registro condicional y ciclo de vida

Convencion y limites: [alcance](../09-Alcance-y-Casos-De-Uso.md). Las flechas conceptuales describen decisiones; las llamadas de codigo usan firmas compiladas.

```mermaid
flowchart TD
    external_Host["Host .NET [external]"]
    code_EmailServiceCollectionExtensions["EmailServiceCollectionExtensions [code]"]
    code_EmailDispatchOptions["EmailDispatchOptions [code]"]
    code_EmailQueueOptions["EmailQueueOptions [code]"]
    code_MessageBus["MessageBus [code]"]
    code_AzureServiceBusMessageBus["AzureServiceBusMessageBus [code]"]
    code_NoOpConsumidorMensajes["NoOpConsumidorMensajes [code]"]
    code_AzureServiceBusEmailConsumer["AzureServiceBusEmailConsumer [code]"]
    code_EmailDispatchWorkerHostedService["EmailDispatchWorkerHostedService [code]"]
    code_EmailOutboxRecoveryWorker["EmailOutboxRecoveryWorker [code]"]
    code_QueueHealthCheck["QueueHealthCheck [code]"]
    code_RepositorioCorreoHealthCheck["RepositorioCorreoHealthCheck [code]"]
    concept_Local["UseAzureServiceBus false [concept]"]
    concept_Azure["UseAzureServiceBus true [concept]"]
    concept_Scope["Scope asincrono por Worker; dispose cliente y processor [concept]"]
    concept_Alias["Una base por cola; DefaultDbAlias compartido via IOptions [concept]"]
    concept_Gate["Revision de tres EN_COLA historicos antes de habilitar Workers [concept]"]
    concept_Health["Health checks son clases; sin endpoint registrado dentro del alcance [concept]"]
    external_Host --> code_EmailServiceCollectionExtensions
    code_EmailServiceCollectionExtensions --> code_EmailDispatchOptions
    code_EmailServiceCollectionExtensions --> code_EmailQueueOptions
    code_EmailDispatchOptions --> concept_Alias
    code_EmailServiceCollectionExtensions --> concept_Local
    code_EmailServiceCollectionExtensions --> concept_Azure
    concept_Local --> code_MessageBus
    concept_Local --> code_NoOpConsumidorMensajes
    concept_Azure --> code_AzureServiceBusMessageBus
    concept_Azure --> code_AzureServiceBusEmailConsumer
    concept_Azure --> code_EmailDispatchWorkerHostedService
    concept_Azure --> code_EmailOutboxRecoveryWorker
    code_EmailDispatchWorkerHostedService --> concept_Scope
    code_EmailOutboxRecoveryWorker --> concept_Scope
    concept_Gate --> concept_Azure
    code_QueueHealthCheck --> concept_Health
    code_RepositorioCorreoHealthCheck --> concept_Health
```

## Trazabilidad

| Repositorio | Ruta relativa | Simbolo |
|---|---|---|
| DocuArchi.Api | [Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs](https://github.com/miguelurueta/DocuArchi.Api/blob/fb817bed74e51fdb2d5ff2123fb177beb620e891/Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs) | `DocuArchi.Api.Infrastructure.DependencyInjection.EmailServiceCollectionExtensions` |
| MiApp.Services | [Service/Email/EmailDispatchOptions.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/EmailDispatchOptions.cs) | `MiApp.Services.Service.Email.EmailDispatchOptions` |
| MiApp.Services | [Service/Email/Queue/EmailQueueOptions.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/EmailQueueOptions.cs) | `MiApp.Services.Service.Email.Queue.EmailQueueOptions` |
| MiApp.Services | [Service/Email/Queue/MessageBus.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/MessageBus.cs) | `MiApp.Services.Service.Email.Queue.MessageBus` |
| MiApp.Services | [Service/Email/Queue/AzureServiceBusMessageBus.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/AzureServiceBusMessageBus.cs) | `MiApp.Services.Service.Email.Queue.AzureServiceBusMessageBus` |
| MiApp.Services | [Service/Email/Queue/NoOpConsumidorMensajes.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/NoOpConsumidorMensajes.cs) | `MiApp.Services.Service.Email.Queue.NoOpConsumidorMensajes` |
| MiApp.Services | [Service/Email/Queue/AzureServiceBusEmailConsumer.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/AzureServiceBusEmailConsumer.cs) | `MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer` |
| MiApp.Services | [Service/Email/Queue/EmailDispatchWorkerHostedService.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/EmailDispatchWorkerHostedService.cs) | `MiApp.Services.Service.Email.Queue.EmailDispatchWorkerHostedService` |
| MiApp.Services | [Service/Email/Queue/EmailOutboxRecoveryWorker.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/EmailOutboxRecoveryWorker.cs) | `MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryWorker` |
| MiApp.Services | [Service/Email/Queue/QueueHealthCheck.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/QueueHealthCheck.cs) | `MiApp.Services.Service.Email.Queue.QueueHealthCheck` |
| MiApp.Repository | [Repositorio/Email/RepositorioCorreoHealthCheck.cs](https://github.com/miguelurueta/MiApp.Repository/blob/fc6accf44d350b892ffd00cd7f3728ba3b6bc3a9/Repositorio/Email/RepositorioCorreoHealthCheck.cs) | `MiApp.Repository.Repositorio.Email.RepositorioCorreoHealthCheck` |

## Firmas participantes

| Propietario | Archivo | Firma exacta |
|---|---|---|
| `DocuArchi.Api.Infrastructure.DependencyInjection.EmailServiceCollectionExtensions` | DocuArchi.Api/`Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs` | `AddEmailDispatchEngine(services: IServiceCollection, configuration: IConfiguration): IServiceCollection` |
| `DocuArchi.Api.Infrastructure.DependencyInjection.EmailServiceCollectionExtensions` | DocuArchi.Api/`Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs` | `AddEmailDispatchService(services: IServiceCollection, configuration: IConfiguration): IServiceCollection` |
| `MiApp.Services.Service.Email.Queue.EmailDispatchWorkerHostedService` | MiApp.Services/`Service/Email/Queue/EmailDispatchWorkerHostedService.cs` | `ExecuteAsync(stoppingToken: CancellationToken): Task` |
| `MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer` | MiApp.Services/`Service/Email/Queue/AzureServiceBusEmailConsumer.cs` | `ConsumirAsync(ct: CancellationToken): Task` |
| `MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer` | MiApp.Services/`Service/Email/Queue/AzureServiceBusEmailConsumer.cs` | `DisposeAsync(): ValueTask` |
