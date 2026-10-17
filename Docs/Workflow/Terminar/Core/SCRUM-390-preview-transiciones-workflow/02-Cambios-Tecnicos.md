# SCRUM-390 — Cambios técnicos

| Repositorio | Archivo | Cambio |
|---|---|---|
| DocuArchi.Api | `Controllers/Workflow/Terminar/WorkflowTransitionPreviewController.cs` | Endpoint autenticado, Swagger, requestId seguro y traducción HTTP. |
| DocuArchi.Api | `Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs` | Grafo scoped del preview y selección existente de dialecto por `DbEngine`. |
| DocuArchi.Api | `Program.cs` | Única llamada de composición `AddWorkflowTerminar`; autenticación y autorización del endpoint. |
| DocuArchiCore | `Program.cs`, controller y extensión DI anteriores | Se retiró la publicación duplicada; Core no actúa como proxy. |
| MiApp.DTOs | `DTOs/Workflow/Terminar/WorkflowTransitionPreviewDtos.cs` | Contrato público seguro. |
| MiApp.Models | `Models/Workflow/Terminar/WorkflowPreviewModels.cs` | Proyecciones de lectura y modelos internos. |
| MiApp.Repository | `Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs` | Lecturas Dapper estructuradas para identidad, tarea, fuente, Ruta y Flujo. |
| MiApp.Services | `Service/Workflow/Terminar/WorkflowPreviewAuthorizationService.cs` | Contexto confiable y autorización. |
| MiApp.Services | `Service/Workflow/Terminar/ConsultarTransicionesDisponiblesService.cs` | Caso de uso y `tokenVersion = StateId` canónico. |
| MiApp.Services | `Service/Workflow/Terminar/Errors/WorkflowPreviewErrors.cs` | Catálogo y respuestas sanitizadas. |
| MiApp.Services | `Service/Mapping/Workflow/Terminar/WorkflowTransitionPreviewMapping.cs` | Mapeo al DTO público. |

Todas las operaciones de persistencia invocadas son `IDapperCrudEngine.GetAllAsync<T>(QueryOptions)`. No se abre transacción ni existe llamada a insert, update o delete en el módulo.
