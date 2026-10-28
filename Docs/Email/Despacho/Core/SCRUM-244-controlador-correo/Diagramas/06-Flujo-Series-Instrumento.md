# Componentes y selección del transporte de correo

Se conserva el nombre histórico del archivo para no romper enlaces. Su contenido anterior de series de instrumento archivístico no pertenecía a SCRUM-244 y era explícitamente conceptual: se sustituye por componentes verificados del despacho. La inspección del registro DI no demuestra entrega real de correo ni funcionamiento del Worker.

Convención y alcance: [01-Resumen](../01-Resumen.md). Firmas y propiedades: [inventario](../07-Inventario-Tecnico.md).

```mermaid
flowchart TD
  code_DI["EmailServiceCollectionExtensions [code]"]
  code_Local["MessageBus [code]"]
  code_Azure["AzureServiceBusMessageBus [code]"]
  code_Queue["ServicioColaCorreo [code]"]
  concept_Options["EmailDispatch:Broker:UseAzureServiceBus [concept]"]
  external_AzureBroker["Azure Service Bus [external]"]
  concept_Memory["ConcurrentDictionary local; no consumidor real en esta rama [concept]"]
  concept_Outside["Worker y proveedores registrados; revisión funcional fuera de SCRUM-244 [concept]"]
code_DI --> concept_Options
concept_Options -->|false| code_Local
concept_Options -->|true| code_Azure
code_Queue -->|transporte local| code_Local
code_Queue -->|transporte Azure| code_Azure
code_Local --> concept_Memory
code_Azure --> external_AzureBroker
code_DI --> concept_Outside
```

## Trazabilidad

| Símbolo del diagrama | Repositorio | Archivo relativo | Clase o interfaz |
|---|---|---|---|
| code_DI | DocuArchi.Api | `Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs` | `DocuArchi.Api.Infrastructure.DependencyInjection.EmailServiceCollectionExtensions` |
| code_Local | MiApp.Services | `Service/Email/Queue/MessageBus.cs` | `MiApp.Services.Service.Email.Queue.MessageBus` |
| code_Azure | MiApp.Services | `Service/Email/Queue/AzureServiceBusMessageBus.cs` | `MiApp.Services.Service.Email.Queue.AzureServiceBusMessageBus` |
| code_Queue | MiApp.Services | `Service/Email/Queue/ServicioColaCorreo.cs` | `MiApp.Services.Service.Email.Queue.ServicioColaCorreo` |
| concept_Options | No aplica | No aplica | concept: EmailDispatch:Broker:UseAzureServiceBus [concept] |
| external_AzureBroker | No aplica | No aplica | external: Azure Service Bus [external] |
| concept_Memory | No aplica | No aplica | concept: ConcurrentDictionary local; no consumidor real en esta rama [concept] |
| concept_Outside | No aplica | No aplica | concept: Worker y proveedores registrados; revisión funcional fuera de SCRUM-244 [concept] |
