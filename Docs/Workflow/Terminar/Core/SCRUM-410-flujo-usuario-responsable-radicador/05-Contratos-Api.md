# Contratos API

SCRUM-410 no cambia el contrato publico.

## Endpoint existente

| Campo | Valor |
|---|---|
| Metodo | `POST` |
| Ruta | `/api/workflow/tareas/{idTarea:long}/terminaciones` |
| Controller | `WorkflowTaskTerminationsController` |
| Request | `CompleteWorkflowTaskRequestDto` |
| Header | `Idempotency-Key` |
| Response | `AppResponses<CompleteWorkflowTaskResponseDto>` |

## Request permitido

```json
{
  "tokenVersion": 2530,
  "idConector": 254
}
```

El frontend no debe enviar usuario responsable, actividad destino, grupo, ruta, flujo ni datos de persistencia.

## Errores relevantes

| Codigo funcional | HTTP esperado | Causa |
|---|---:|---|
| `WORKFLOW_TASK_ACCESS_DENIED` | 403 | Usuario autenticado no coincide con usuario efectivo o hay contradiccion persistida. |
| `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE` | 409 | Responsable/radicador no resoluble, ambiguo o inactivo. |
| `WORKFLOW_TASK_CONCURRENCY_CONFLICT` | 409 | La fila bloqueada ya no coincide con el plan preparado. |

