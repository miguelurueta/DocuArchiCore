# Comparación de estados Normal y Final

```mermaid
flowchart LR
  T[CONCEPT:Tarea K existente]
  A[CONCEPT:Estado activo]
  N[CONCEPT:Estado destino Normal asignado]
  F[CONCEPT:Estado final sin usuario ni grupo]
  RN[CONCEPT:Resultado Normal con SuccessorTaskId]
  RF[CONCEPT:Resultado Final con SuccessorTaskId nulo]
  T --> A
  A -->|Normal| N
  A -->|Final| F
  N --> RN
  F --> RF
```

`CODE:CompleteWorkflowTaskResult.Final(Int64, Int64, Boolean, WorkflowTransitionConsistencyMode, Int64?)` construye el resultado terminal. Ambos caminos insertan un estado en `estados_tarea_workflow` con el mismo `Inicio_Tareas_Workflow_id_Tarea`; ninguno inserta una nueva cabecera en `inicio_tareas_workflow`.

<!-- CODE-REF: MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskResult.Final(System.Int64,System.Int64,System.Boolean,MiApp.Models.Models.Workflow.Terminar.WorkflowTransitionConsistencyMode,System.Int64?) : MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskResult -->

