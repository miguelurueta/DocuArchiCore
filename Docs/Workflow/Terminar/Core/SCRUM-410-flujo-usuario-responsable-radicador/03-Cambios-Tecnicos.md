# Cambios tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `MiApp.Services` | `Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs` | Resolver | Preparar plan confiable antes de UoW | `CompleteWorkflowTaskCommand`, tarea activa, conector, politica | `TrustedWorkflowTerminationPreparation` | Usuario efectivo y destino virtual en flujo |
| `MiApp.Services` | `Service/Workflow/Terminar/CompleteWorkflowTaskService.cs` | Service | Revalidar fila bloqueada y ejecutar transaccion | Comando, preparacion, lock WF | `CompleteWorkflowTaskServiceResult` | Usuario efectivo bajo lock |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowTerminationPreparationResolverTests.cs` | Tests | Verificar preparacion de flujo responsable | Dobles Moq | PASS | Cubre sucesor de flujo virtual |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/CompleteWorkflowTaskServiceTests.cs` | Tests | Verificar revalidacion transaccional | Dobles Moq | PASS | Cubre owner efectivo y contradiccion |

## Detalle

`WorkflowTerminationPreparationResolver.ResolveAsync(...)`:

- Lee alias WF desde claim `defaulaliaswf`.
- Lee tarea activa con `IWorkflowTerminationPreparationTaskRepository.FindSelectedActiveAsync(...)`.
- Calcula usuario efectivo con precedencia de flujo.
- Resuelve conectores con `ITransitionConnectorResolver.ResolveAsync(...)`.
- Resuelve politica de actividad con `IWorkflowActivityDestinationPolicyResolver.ResolveAsync(...)`.
- Para politica virtual resuelve responsable con `IWorkflowVirtualDestinationRepository.ResolveAsync(...)`.
- En flujo mantiene la actividad destino del conector y solo usa el responsable resuelto como usuario destino.

`CompleteWorkflowTaskService.CompleteAsync(...)`:

- Conserva validaciones previas, Before pipeline, idempotencia y UoW existentes.
- En `ExecuteInTransactionAsync(...)`, despues del lock, calcula usuario efectivo sobre `WorkflowLockedActiveTask`.
- `MatchesLockedTask(...)` compara contra usuario efectivo, ruta, actividad origen, flow id y flow activity.

## Rectificación SCRUM-419

La E2E real posterior demostró que la resolución original de `USUARIORESPONSABLE`
interpretaba el nombre físico de la columna y podía seleccionar al tercero externo.
El contrato persistido por legacy y por el escritor moderno es:

```text
Destinatario_Externo_id_Dest_Ext       -> responsable interno
Remit_Dest_Interno_id_Remit_Dest_Int  -> tercero externo
```

`WorkflowVirtualDestinationRepository` debe leer exclusivamente la primera columna y
resolverla contra `remit_dest_interno.id_Remit_Dest_Int`, sin fallback. Esta
rectificación no modifica `USUARIORESPONSABLERADICADOR`, contratos HTTP ni transacción.

