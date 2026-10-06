# SCRUM-390 — Cambios técnicos enterprise

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchiCore | `Controllers/Workflow/Terminar/WorkflowTransitionPreviewController.cs` | Controller | GET autenticado, Swagger y traducción HTTP | Route + principal + cancelación | `AppResponses<WorkflowTransitionPreviewDto>` | Nuevo |
| MiApp.Services | `Service/Workflow/Terminar/ConsultarTransicionesDisponiblesService.cs` | Service | Caso de uso Ruta/Flujo y token opaco | Tarea + contexto confiable | Resultado tipado | Nuevo |
| MiApp.Services | `Service/Workflow/Terminar/WorkflowPreviewAuthorizationService.cs` | Service | Claims e identidad persistida | `ICurrentUserService` | Identidad autorizada | Nuevo |
| MiApp.Repository | `Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs` | Repository | Lecturas estructuradas y allowlist | IDs y alias confiables | Proyecciones internas | Nuevo |
| MiApp.DTOs | `DTOs/Workflow/Terminar/WorkflowTransitionPreviewDtos.cs` | DTO | Contrato HTTP mínimo | Resultado del caso de uso | JSON | Nuevo |
| MiApp.Models | `Models/Workflow/Terminar/WorkflowPreviewModels.cs` | Models | Filas y contratos internos | Persistencia | Objetos tipados | Nuevo |
| DocuArchiCore | `Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs` | DI | Registros scoped | `IServiceCollection` | Grafo del módulo | Nuevo |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/` | Tests | Funcional, concurrencia y contrato documental | Código compilado + docs | Pass/fail preciso | Nuevo |

## Inconsistencias corregidas

- La tarea activa usa los tres predicados legacy y la ruta/actividad del estado, no del documento.
- `ConnectorSource` expresa procedencia Ruta/Flujo, no `TransitionKind`.
- Lista vacía ya no se documenta como error.
- El contrato omite prioridad y anexo no verificables.
- Los diagramas genéricos se reemplazaron por clases y firmas exactas.
