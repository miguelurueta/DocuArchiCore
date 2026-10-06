# SCRUM-390 — Cambios técnicos

| Repositorio | Archivo | Cambio |
|---|---|---|
| DocuArchiCore | `Controllers/Workflow/Terminar/WorkflowTransitionPreviewController.cs` | Endpoint autenticado, Swagger y traducción HTTP. |
| DocuArchiCore | `Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs` | Grafo scoped del preview. |
| DocuArchiCore | `Program.cs` | Única llamada de composición `AddWorkflowTerminar`. |
| MiApp.DTOs | `DTOs/Workflow/Terminar/WorkflowTransitionPreviewDtos.cs` | Contrato público seguro. |
| MiApp.Models | `Models/Workflow/Terminar/WorkflowPreviewModels.cs` | Proyecciones de lectura y modelos internos. |
| MiApp.Repository | `Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs` | Lecturas Dapper estructuradas para identidad, tarea, fuente, Ruta y Flujo. |
| MiApp.Services | `Service/Workflow/Terminar/WorkflowPreviewAuthorizationService.cs` | Contexto confiable y autorización. |
| MiApp.Services | `Service/Workflow/Terminar/ConsultarTransicionesDisponiblesService.cs` | Caso de uso y token opaco. |
| MiApp.Services | `Service/Workflow/Terminar/Errors/WorkflowPreviewErrors.cs` | Catálogo y respuestas sanitizadas. |
| MiApp.Services | `Service/Mapping/Workflow/Terminar/WorkflowTransitionPreviewMapping.cs` | Mapeo al DTO público. |

Todas las operaciones de persistencia invocadas son `IDapperCrudEngine.GetAllAsync<T>(QueryOptions)`. No se abre transacción ni existe llamada a insert, update o delete en el módulo.
