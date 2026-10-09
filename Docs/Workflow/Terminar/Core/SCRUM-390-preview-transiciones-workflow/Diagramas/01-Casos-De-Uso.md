# Casos de uso

Convención: `[CODE]` es un símbolo compilado; `[EXTERNAL]` es un actor/sistema externo excluido de resolución; `[CONCEPT]` es un estado o decisión conceptual.

```mermaid
flowchart LR
Usuario([EXTERNAL UsuarioWorkflow]) --> Controller[CODE WorkflowTransitionPreviewController]
Controller --> Servicio[CODE ConsultarTransicionesDisponiblesService]
Servicio --> Autorizacion[CODE WorkflowPreviewAuthorizationService]
Servicio --> Tarea[CODE WorkflowTaskPreviewRepository]
Servicio --> Conectores[CODE WorkflowConnectorPreviewRepository]
Conectores --> Base[(EXTERNAL WorkflowDatabase)]
Servicio --> Preview[CONCEPT PreviewSoloLectura]
```

Trazabilidad: controller en `DocuArchi.Api/Controllers/Workflow/Terminar/WorkflowTransitionPreviewController.cs`; servicios en `MiApp.Services/Service/Workflow/Terminar/`; repositorios en `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs`.

<!-- CODE-TYPE: DocuArchi.Api.Controllers.Workflow.Terminar.WorkflowTransitionPreviewController -->
<!-- CODE-TYPE: MiApp.Services.Service.Workflow.Terminar.ConsultarTransicionesDisponiblesService -->
<!-- CODE-TYPE: MiApp.Services.Service.Workflow.Terminar.WorkflowPreviewAuthorizationService -->
<!-- CODE-TYPE: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTaskPreviewRepository -->
<!-- CODE-TYPE: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowConnectorPreviewRepository -->
