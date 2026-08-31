# Cambios técnicos SCRUM-376

- Models: `MiApp.Models/Models/Workflow/Terminar/TransitionConnectorModels.cs`.
- DTOs: `MiApp.DTOs/DTOs/Workflow/Terminar/TransitionConnectorDtos.cs`.
- Repository: `MiApp.Repository/Repositorio/Workflow/Terminar/TransitionConnectorRepository.cs`.
- Services: resolver y validador en `MiApp.Services/Service/Workflow/Terminar/`.
- DI: `DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs`.

Las lecturas usan `DapperCrudEngine`, `QueryOptions`, columnas allowlist y parámetros.
No se ejecutan comandos, eventos, outbox ni actualizaciones de estado.
