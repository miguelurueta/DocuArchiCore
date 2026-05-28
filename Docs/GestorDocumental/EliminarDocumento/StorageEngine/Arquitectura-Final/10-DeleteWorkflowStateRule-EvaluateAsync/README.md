# DeleteWorkflowStateRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteWorkflowStateRule.cs`

```mermaid
flowchart TD
    A[Snapshot] --> B{IdTareaWorkflow > 0}
    B -- yes --> C[Block DELETE_WORKFLOW_BLOCKED]
    B -- no --> D[Allow]
```
