# Componentes registrados y dependencias externas

Las aristas son dependencias conceptuales, no llamadas con nombres ficticios. UseAzureServiceBus selecciona AzureServiceBusMessageBus/consumidor/hosted services; false selecciona MessageBus en memoria y NoOpConsumidorMensajes. Solo se instancia una rama. El Worker se aloja dentro del proceso API; no es otro microservicio independiente. Nombre de cola configurable en EmailQueueOptions.QueueName; no se publica aquí una cadena de conexión.

Convención: `[CODE]` símbolo resuelto contra código; `[EXTERNAL]` actor/sistema externo; `[CONCEPT]` estado o regla, nunca método inventado. Las llamadas CODE incluyen tipos totalmente cualificados. Flechas discontinuas son resultados.

```mermaid
flowchart TD
  code_di["[CODE] DocuArchi.Api.Infrastructure.DependencyInjection.EmailServiceCollectionExtensions"]
  code_controller["[CODE] DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo"]
  code_service["[CODE] MiApp.Services.Service.Email.ServicioDespachoCorreo"]
  code_repo["[CODE] MiApp.Repository.Repositorio.Email.RepositorioCorreo"]
  code_queue["[CODE] MiApp.Services.Service.Email.Queue.AzureServiceBusMessageBus"]
  code_local["[CODE] MiApp.Services.Service.Email.Queue.MessageBus"]
  code_consumer["[CODE] MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer"]
  code_worker["[CODE] MiApp.Services.Service.Email.Queue.EmailDispatchWorkerHostedService"]
  code_recovery["[CODE] MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryWorker"]
  code_processor["[CODE] MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo"]
  code_acs["[CODE] MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider"]
  code_cert["[CODE] MiApp.Services.Service.Email.CertimailEmailProvider"]
  code_store["[CODE] MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore"]
  code_source["[CODE] MiApp.Services.Service.Email.Attachments.DeniedEmailAttachmentSource"]
  code_scanner["[CODE] MiApp.Services.Service.Email.Attachments.ClamAvEmailAttachmentScanner"]
  external_sql["[EXTERNAL] MySQL mediante IDapperCrudEngine"]
  external_broker["[EXTERNAL] Azure Service Bus"]
  external_acsRemote["[EXTERNAL] Azure ACS"]
  external_clam["[EXTERNAL] ClamD local"]
  concept_shared["[CONCEPT] Volumen Email separado del gabinete"]
  code_di --> code_service
  code_di --> code_worker
  code_di --> code_recovery
  code_controller --> code_service
  code_service --> code_repo
  code_service --> code_queue
  code_service --> code_local
  code_repo --> external_sql
  code_queue --> external_broker
  external_broker --> code_consumer
  code_worker --> code_consumer
  code_recovery --> code_repo
  code_consumer --> code_processor
  code_processor --> code_repo
  code_processor --> code_store
  code_processor --> code_acs
  code_processor --> code_cert
  code_acs --> external_acsRemote
  code_store --> concept_shared
  code_store --> code_source
  code_store --> code_scanner
  code_scanner --> external_clam
```

## Trazabilidad

| Repositorio | Ruta relativa | Símbolo CODE | Firma exacta |
|---|---|---|---|
| DocuArchi.Api | Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs | DocuArchi.Api.Infrastructure.DependencyInjection.EmailServiceCollectionExtensions | DocuArchi.Api.Infrastructure.DependencyInjection.EmailServiceCollectionExtensions |
| DocuArchi.Api | Controllers/Email/Despacho/ControladorCorreo.cs | DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo | DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo |
| MiApp.Services | Service/Email/ServicioDespachoCorreo.cs | MiApp.Services.Service.Email.ServicioDespachoCorreo | MiApp.Services.Service.Email.ServicioDespachoCorreo |
| MiApp.Repository | Repositorio/Email/RepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.RepositorioCorreo | MiApp.Repository.Repositorio.Email.RepositorioCorreo |
| MiApp.Services | Service/Email/Queue/AzureServiceBusMessageBus.cs | MiApp.Services.Service.Email.Queue.AzureServiceBusMessageBus | MiApp.Services.Service.Email.Queue.AzureServiceBusMessageBus |
| MiApp.Services | Service/Email/Queue/MessageBus.cs | MiApp.Services.Service.Email.Queue.MessageBus | MiApp.Services.Service.Email.Queue.MessageBus |
| MiApp.Services | Service/Email/Queue/AzureServiceBusEmailConsumer.cs | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer |
| MiApp.Services | Service/Email/Queue/EmailDispatchWorkerHostedService.cs | MiApp.Services.Service.Email.Queue.EmailDispatchWorkerHostedService | MiApp.Services.Service.Email.Queue.EmailDispatchWorkerHostedService |
| MiApp.Services | Service/Email/Queue/EmailOutboxRecoveryWorker.cs | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryWorker | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryWorker |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo |
| MiApp.Services | Service/Email/AzureCommunicationServicesEmailProvider.cs | MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider | MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider |
| MiApp.Services | Service/Email/CertimailEmailProvider.cs | MiApp.Services.Service.Email.CertimailEmailProvider | MiApp.Services.Service.Email.CertimailEmailProvider |
| MiApp.Services | Service/Email/Attachments/FileEmailAttachmentStore.cs | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.DeniedEmailAttachmentSource | MiApp.Services.Service.Email.Attachments.DeniedEmailAttachmentSource |
| MiApp.Services | Service/Email/Attachments/ClamAvEmailAttachmentScanner.cs | MiApp.Services.Service.Email.Attachments.ClamAvEmailAttachmentScanner | MiApp.Services.Service.Email.Attachments.ClamAvEmailAttachmentScanner |
