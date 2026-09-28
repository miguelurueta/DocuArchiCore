# Funciones

| Funcion | Ruta | Firma | Retorno | Cambio |
|---|---|---|---|---|
| `WorkflowTerminationPreparationResolver.ResolveAsync` | `MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs` | `Task<TrustedWorkflowTerminationPreparation> ResolveAsync(CompleteWorkflowTaskCommand command, CancellationToken cancellationToken)` | Preparacion confiable o rechazo tipado | Usa usuario efectivo de flujo y permite destino virtual en flujo. |
| `WorkflowTerminationPreparationResolver.ResolveEffectiveWorkflowUserId` | mismo archivo | `int? ResolveEffectiveWorkflowUserId(WorkflowTerminationPreparationTask task)` | Usuario efectivo o `null` | Nueva funcion privada; rechaza contradiccion entre `WorkflowUserId` y `FlowWorkflowUserId`. |
| `CompleteWorkflowTaskService.CompleteAsync` | `MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs` | `Task<CompleteWorkflowTaskServiceResult> CompleteAsync(CompleteWorkflowTaskCommand command, CancellationToken cancellationToken)` | Resultado de terminacion | Mantiene contrato; la revalidacion transaccional usa usuario efectivo. |
| `CompleteWorkflowTaskService.MatchesLockedTask` | mismo archivo | `bool MatchesLockedTask(TransitionResolutionContext context, WorkflowLockedActiveTask task)` | `bool` | Compara usuario efectivo en lugar de `WorkflowUserId` directo. |
| `CompleteWorkflowTaskService.ResolveEffectiveWorkflowUserId` | mismo archivo | `int? ResolveEffectiveWorkflowUserId(WorkflowLockedActiveTask task)` | Usuario efectivo o `null` | Nueva funcion privada para fila bloqueada bajo transaccion. |

## Validaciones

- `taskId`, `tokenVersion`, `idConector` y `Idempotency-Key` siguen validados por contrato existente.
- Si el usuario efectivo no coincide con `command.WorkflowUserId`, se devuelve acceso denegado.
- Si las columnas persistidas de usuario se contradicen, se devuelve acceso denegado.
- Si el responsable virtual no se resuelve, se mantiene `ManagedDestinationUnavailable`.

