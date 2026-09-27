# Estados

```plantuml
@startuml
[*] --> ActivoSeleccionado
ActivoSeleccionado --> PreparacionRechazada : usuario efectivo invalido / responsable no resoluble
ActivoSeleccionado --> Preparado : plan confiable
Preparado --> Bloqueado : FOR UPDATE
Bloqueado --> ConcurrencyConflict : fila no coincide
Bloqueado --> Cerrado : CloseAsync
Cerrado --> SucesorActivo : CreateAsync
SucesorActivo --> IdempotenciaCompletada
IdempotenciaCompletada --> [*]
PreparacionRechazada --> [*]
ConcurrencyConflict --> [*]
@enduml
```

Campos relevantes del sucesor:

| Campo | Valor |
|---|---|
| `Inicio_Tareas_Workflow_id_Tarea` | misma tarea |
| `Id_Actividad` | `connector.DestinationActivityId` |
| `Id_Usuario` | responsable resuelto |
| `ID_FLUJO_TRABAJO` | mismo flujo |
| `ID_ACTIVIDAD_FLUJO_TRABAJO` | `connector.DestinationFlowActivityId` |
| `ID_USUARIO_WORKFLOW_FLUJO_TRABAJO` | responsable resuelto |

