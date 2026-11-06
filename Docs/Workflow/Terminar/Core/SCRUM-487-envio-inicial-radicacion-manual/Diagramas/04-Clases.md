# SCRUM-487 — 04-Clases.md

Convención: code_ referencia un tipo real [code]; external_ identifica un actor fuera del código [external]; concept_ representa un estado o condición, con motivo explícito en el contrato [concept].

```mermaid
classDiagram
class code_preparacion["WorkflowTerminationPreparationResolver [code]"]
class code_contexto["WorkflowRadicacionManualContextRepository [code]"]
class code_interfaz["IWorkflowRadicacionManualContextRepository [code]"]
class code_store["DapperCrudWorkflowRadicacionTransitionStore [code]"]
class code_transicion["TrustedRadicacionStateTransition [code]"]
class code_snapshot["ContextoConfiableEnvioInicialRadicacion [code]"]
code_contexto ..|> code_interfaz
note for code_preparacion "Constructor: dependencia IWorkflowRadicacionManualContextRepository?; firma exacta en inventario"
note for code_store "Constructor: dependencia IWorkflowRadicacionManualContextRepository?; firma exacta en inventario"
note for code_transicion "Propiedad ContextoInicialManual opcional de ContextoConfiableEnvioInicialRadicacion"
```

Trazabilidad contrastada: `MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs`, `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowRadicacionManualContextRepository.cs`, `MiApp.Repository/Repositorio/Workflow/Terminar/DapperCrudWorkflowTransitionStores.cs`, `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowRadicacionTransitionRepository.cs`
