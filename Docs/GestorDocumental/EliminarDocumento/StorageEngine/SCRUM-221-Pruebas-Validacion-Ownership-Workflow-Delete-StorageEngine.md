# SCRUM-221 - Pruebas Validacion Ownership Workflow Delete StorageEngine

## Suites actualizadas
- `tests/TramiteDiasVencimiento.Tests/DeleteOwnershipRuleTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteRestrictionDataProviderPermissionTests.cs`

## Matriz de escenarios

1. WORKFLOW + master=1 -> allow.
2. WORKFLOW + master=0 + owner==login -> allow.
3. WORKFLOW + master=0 + owner!=login -> `DELETE_FORBIDDEN_OWNER`.
4. WORKFLOW + relacion workflow funcional -> allow en ownership si owner/master aplica; bloqueo de relacion/reemplazo queda delegado a workflow rule.
5. SourceModule inválido -> bloqueo de ownership por source invalid.
6. GD_PRODUCCION -> comportamiento previo preservado.

## Evidencia de ejecución
Comando sugerido de ejecución focal:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "DeleteOwnershipRuleTests|StorageDeleteRestrictionDataProviderPermissionTests|StorageDeleteRestrictionPipelineTests"
```

## No-regresión
- `DeleteOwnershipRule` para `GD_PRODUCCION` mantiene permiso `GA_ELIMINA_DOCUMENTOS`.
- `DeleteWorkflowStateRule` mantiene causal de bloqueo por relacion workflow funcional.
- No se alteran códigos HTTP mapping ni contrato endpoint.
