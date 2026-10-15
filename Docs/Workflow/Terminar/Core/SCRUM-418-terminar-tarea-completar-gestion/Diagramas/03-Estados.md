# Estados y decisiones persistidas

## Convención

- `[CODE]`: estado derivado de modelos/servicios compilados.
- `[EXTERNAL]`: acción iniciada fuera del backend.
- `[CONCEPT]`: estado compuesto de negocio.

```mermaid
stateDiagram-v2
  [*] --> TareaActiva: [EXTERNAL] UsuarioAutenticado posee tarea
  TareaActiva --> PreviewEmitido: [CODE] ManagedDestinationPreviewTokenService.Issue
  PreviewEmitido --> TareaActiva: token vencido o fingerprint cambió
  PreviewEmitido --> Preparada: [CODE] WorkflowTerminationPreparationResolver.ResolveAsync Ready
  Preparada --> Reservada: idempotencia Proceed
  Preparada --> Reproducida: idempotencia Replay mismo hash
  Preparada --> Rechazada: conflicto o topología inválida
  Reservada --> Comprometida: [CONCEPT] TransaccionAtomica COMMIT
  Reservada --> TareaActiva: [CONCEPT] TransaccionAtomica ROLLBACK
  Comprometida --> Reproducida: repetición idéntica
  Reproducida --> [*]
  Rechazada --> [*]
```

`PreviewEmitido` no es un estado de base de datos. `Comprometida` implica origen cerrado, sucesora activa, Radicación `2`, auditoría e idempotencia `COMPLETED`; no implica evento/outbox para `ManagedDestination`.

Trazabilidad: `ManagedDestinationPreviewTokenService.cs`, `WorkflowTerminationPreparationResolver.cs`, `CompleteWorkflowTaskService.cs`, `WorkflowIdempotencyRepository.cs` y `DapperCrudWorkflowTransitionStores.cs`.

<!-- CODE-TYPE: MiApp.Services.Service.Workflow.Terminar.ManagedDestinationPreviewTokenService -->
<!-- CODE-TYPE: MiApp.Services.Service.Workflow.Terminar.WorkflowTerminationPreparationResolver -->
<!-- CODE-TYPE: MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskService -->
