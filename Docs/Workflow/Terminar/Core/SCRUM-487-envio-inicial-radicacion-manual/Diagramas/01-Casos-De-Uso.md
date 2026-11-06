# SCRUM-487 — 01-Casos-De-Uso.md

Convención: code_ referencia un tipo real [code]; external_ identifica un actor fuera del código [external]; concept_ representa un estado o condición, con motivo explícito en el contrato [concept].

```mermaid
flowchart TD
external_actor["Actor autenticado [external]"]
code_controller["WorkflowTaskTerminationsController [code]"]
code_motor["CompleteWorkflowTaskService [code]"]
code_preparacion["WorkflowTerminationPreparationResolver [code]"]
code_contexto["WorkflowRadicacionManualContextRepository [code]"]
concept_casos["Normal/Final por Ruta/Flujo [concept]"]
external_actor --> code_controller
code_controller --> code_motor
code_motor --> code_preparacion
code_preparacion --> code_contexto
code_motor --> concept_casos
```

Trazabilidad contrastada: `DocuArchi.Api/Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs`, `MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs`, `MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs`, `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowRadicacionManualContextRepository.cs`
