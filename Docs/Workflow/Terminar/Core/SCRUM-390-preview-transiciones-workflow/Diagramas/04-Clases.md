# Clases y dependencias

Convención: `[CODE]` es resoluble contra assemblies compilados; `[EXTERNAL]` y `[CONCEPT]` quedan explícitamente fuera de esa resolución.

```mermaid
classDiagram
class Controller["CODE WorkflowTransitionPreviewController"]
class Service["CODE ConsultarTransicionesDisponiblesService"]
class Authorization["CODE WorkflowPreviewAuthorizationService"]
class TaskRepository["CODE WorkflowTaskPreviewRepository"]
class ConnectorRepository["CODE WorkflowConnectorPreviewRepository"]
class PreviewDto["CODE WorkflowTransitionPreviewDto"]
class Database["EXTERNAL WorkflowDatabase"]
Controller --> Service
Service --> Authorization
Service --> TaskRepository
Service --> ConnectorRepository
Service --> PreviewDto
TaskRepository --> Database
ConnectorRepository --> Database
```

<!-- CODE-TYPE: DocuArchi.Api.Controllers.Workflow.Terminar.WorkflowTransitionPreviewController -->
<!-- CODE-TYPE: MiApp.Services.Service.Workflow.Terminar.ConsultarTransicionesDisponiblesService -->
<!-- CODE-TYPE: MiApp.Services.Service.Workflow.Terminar.WorkflowPreviewAuthorizationService -->
<!-- CODE-TYPE: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTaskPreviewRepository -->
<!-- CODE-TYPE: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowConnectorPreviewRepository -->
<!-- CODE-TYPE: MiApp.DTOs.DTOs.Workflow.Terminar.WorkflowTransitionPreviewDto -->
