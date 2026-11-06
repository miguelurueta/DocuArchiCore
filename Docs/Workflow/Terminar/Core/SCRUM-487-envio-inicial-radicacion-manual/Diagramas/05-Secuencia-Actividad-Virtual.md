# SCRUM-487 — Continuidad de actividad virtual

Convención: code_ [code] referencia clases implementadas; external_ [external] es el receptor. Mensajes [concept] describen condiciones/resultados y no aparentan métodos.

```mermaid
sequenceDiagram
participant external_actor as Receptor autenticado [external]
participant code_conectores as TransitionConnectorResolver [code]
participant code_validador as ValidadorActividadVirtualOrigenWorkflow [code]
external_actor->>code_conectores: Consulta sobre estado seleccionado [concept]
alt Actividades coincidentes
code_conectores-->>external_actor: Conservar validación estricta [concept]
else Actividad distinta del nodo
code_conectores->>code_validador: ValidarOrigenVirtualAsync(tarea: MiApp.Models.Models.Workflow.Terminar.WorkflowPreviewTaskRow, nodo: MiApp.Models.Models.Workflow.Terminar.WorkflowFlowActivityRow, identidad: MiApp.Models.Models.Workflow.Terminar.WorkflowPreviewIdentity, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<bool>
alt Nodo virtual y relaciones acreditadas
code_validador-->>code_conectores: Acreditación positiva sin escrituras [concept]
code_conectores-->>external_actor: Conectores del nodo y versión del estado [concept]
else Nodo ordinario o relación incoherente
code_validador-->>code_conectores: Acreditación negativa [concept]
code_conectores-->>external_actor: Rechazo sin conectores [concept]
end
end
```

Fuentes: MiApp.Services/Service/Workflow/Terminar/TransitionConnectorResolver.cs y ValidadorActividadVirtualOrigenWorkflow.cs. Preparación: WorkflowTerminationPreparationResolver.ResolveAsync; confirmación: CompleteWorkflowTaskService.EjecutarTerminacionEnTransaccionAsync. Firmas exactas en04.
