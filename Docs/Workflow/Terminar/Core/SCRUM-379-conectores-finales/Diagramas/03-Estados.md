# Estados persistidos e idempotencia

```mermaid
stateDiagram-v2
  [*] --> Activo: CONCEPT estado abierto
  Activo --> Reservado: CONCEPT reserva idempotencia
  Reservado --> Cerrado: CONCEPT lock token y CAS
  Cerrado --> EstadoCreado: CONCEPT inserta estado de la misma tarea
  EstadoCreado --> Completado: CONCEPT auditoria outbox e idempotencia
  Completado --> Completado: CONCEPT replay sin escritura
  Reservado --> [*]: CONCEPT rollback ante falla
```

`CODE:CompleteWorkflowTaskResult` conserva `SuccessorTaskId` para compatibilidad Normal; en Final retorna `SuccessorTaskId = null`, `CreatedStateId = id del estado final` y `Operation = Final`.

Trazabilidad: `CompleteWorkflowTaskModels.cs`, `CompleteWorkflowTaskService.cs`, `WorkflowIdempotencyRepository.cs` y las unidades de trabajo MySQL/SQL Server. La transición no crea una cabecera de tarea.

