# Casos de uso implementados

## Convención

- `[CODE]`: clase, contrato o método resoluble contra un ensamblado compilado.
- `[EXTERNAL]`: actor o sistema fuera de los repositorios revisados.
- `[CONCEPT]`: estado o frontera arquitectónica sin símbolo C# propio.

```mermaid
flowchart LR
  Usuario["[EXTERNAL] UsuarioAutenticado"] --> UC1["UC-01 Consultar política"]
  Usuario --> UC2["UC-02 Confirmar destino gestionado"]
  Usuario --> UC3["UC-03 Conservar conector manual"]
  Usuario --> UC4["UC-04 Reintentar idempotentemente"]
  UC1 --> Policy["[CODE] RadicationCompletionPolicyController"]
  Policy --> Preview["[CONCEPT] PreviewProtegido"]
  UC2 --> Complete["[CODE] WorkflowTaskTerminationsController"]
  UC3 --> Complete
  UC4 --> Complete
  Complete --> Atomic["[CONCEPT] TransaccionAtomica"]
  Atomic --> MySql["[EXTERNAL] MySqlCompartido"]
  Soporte["[EXTERNAL] OperadorSoporte"] --> Audit["[CONCEPT] AuditoriaEIdempotencia"]
  MySql --> Audit
```

Trazabilidad: UC-01 corresponde a `RadicationCompletionPolicyController.cs` y `RadicationCompletionPolicyService.cs`; UC-02/03/04 corresponden a `WorkflowTaskTerminationsController.cs` y `CompleteWorkflowTaskService.cs`. La especificación detallada está en `../02-Modelo-De-Requerimientos.md`.

<!-- CODE-TYPE: DocuArchi.Api.Controllers.Radicacion.Terminar.RadicationCompletionPolicyController -->
<!-- CODE-TYPE: DocuArchi.Api.Controllers.Workflow.Terminar.WorkflowTaskTerminationsController -->
