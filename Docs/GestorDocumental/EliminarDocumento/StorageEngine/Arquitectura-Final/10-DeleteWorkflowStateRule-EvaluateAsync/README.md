# DeleteWorkflowStateRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteWorkflowStateRule.cs`

```mermaid
flowchart TD
    A[Snapshot.WorkflowRelationState] --> B{Hay pista workflow}
    B -- no --> Z[Allow]
    B -- yes --> C{Runtime invalido}
    C -- yes --> C1[Block DELETE_RUNTIME_INVALID]
    C -- no --> D{Hay fila funcional\ndat_adic_tar nombreRuta}
    D -- no --> Z
    D -- yes --> E{sourceModule = WORKFLOW}
    E -- no --> F{MASTER_ELIMINAR_REGISTRO}
    F -- no --> F1[Block DELETE_WORKFLOW_BLOCKED\nrelacion workflow desde modulo externo]
    F -- yes --> G{Documento principal}
    E -- yes --> G
    G -- no --> Z
    G -- yes --> H{Tiene sustituto}
    H -- no --> H1[Block DELETE_WORKFLOW_BLOCKED\nprincipal sin sustituto]
    H -- yes --> Z
```

## Decisiones SCRUM-238
1. `logdocuarchi.ID_TAREA_WF` no bloquea por si solo.
2. La fila funcional en `dat_adic_tar{nombreRuta}` confirma que el documento pertenece a workflow.
3. Si el origen no es `WORKFLOW`, se bloquea salvo `MASTER_ELIMINAR_REGISTRO`.
4. Si el origen es `WORKFLOW`, continua la regla de principal/sustituto.
5. Documento principal sin sustituto bloquea siempre.
