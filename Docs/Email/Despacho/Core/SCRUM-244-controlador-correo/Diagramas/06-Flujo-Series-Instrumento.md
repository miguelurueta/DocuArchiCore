# Composición y frontera de cola

Nombre histórico conservado. En main existe MessageBus local, pero esta extensión no lo registra ni configura Azure Service Bus. La presencia de clases no demuestra una composición ejecutable ni entrega real.

Convención y alcance: [01-Resumen](../01-Resumen.md). Firmas y propiedades: [inventario](../07-Inventario-Tecnico.md).

```mermaid
flowchart TD
  code_DI["EmailServiceCollectionExtensions [code]"]
  code_Service["ServicioDespachoCorreo [code]"]
  code_Queue["IServicioColaCorreo [code]"]
  code_Local["MessageBus [code]"]
  concept_Options["EmailDispatch:EnableDispatchService [concept]"]
  concept_Missing["La extensión no registra IServicioColaCorreo ni IMessageBus [concept]"]
  concept_Boundary["Composición externa necesaria para ejecutar el despacho [concept]"]
code_DI --> concept_Options
concept_Options -->|true| code_Service
code_Service --> code_Queue
code_DI --> concept_Missing
concept_Missing --> concept_Boundary
code_Local --> concept_Boundary
```

## Trazabilidad

| Símbolo del diagrama | Repositorio | Archivo relativo | Clase o interfaz |
|---|---|---|---|
| code_DI | DocuArchi.Api | `Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs` | `DocuArchi.Api.Infrastructure.DependencyInjection.EmailServiceCollectionExtensions` |
| code_Service | MiApp.Services | `Service/Email/ServicioDespachoCorreo.cs` | `MiApp.Services.Service.Email.ServicioDespachoCorreo` |
| code_Queue | MiApp.Services | `Service/Email/Queue/IServicioColaCorreo.cs` | `MiApp.Services.Service.Email.Queue.IServicioColaCorreo` |
| code_Local | MiApp.Services | `Service/Email/Queue/MessageBus.cs` | `MiApp.Services.Service.Email.Queue.MessageBus` |
| concept_Options | No aplica | No aplica | concept: EmailDispatch:EnableDispatchService [concept] |
| concept_Missing | No aplica | No aplica | concept: La extensión no registra IServicioColaCorreo ni IMessageBus [concept] |
| concept_Boundary | No aplica | No aplica | concept: Composición externa necesaria para ejecutar el despacho [concept] |
