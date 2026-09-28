# Casos de uso

```plantuml
@startuml
left to right direction
actor "Cliente HTTP autenticado" as Cliente
rectangle "Workflow Terminar" {
  usecase "Terminar tarea normal" as UC1
  usecase "Resolver usuario efectivo de flujo" as UC2
  usecase "Resolver USUARIORESPONSABLE" as UC3
  usecase "Resolver USUARIORESPONSABLERADICADOR" as UC4
  usecase "Crear sucesor activo" as UC5
}
Cliente --> UC1
UC1 --> UC2
UC1 --> UC3
UC1 --> UC4
UC1 --> UC5
@enduml
```

Trazabilidad:

- `WorkflowTaskTerminationsController.CompleteAsync`
- `WorkflowTerminationPreparationResolver.ResolveAsync`
- `CompleteWorkflowTaskService.CompleteAsync`

