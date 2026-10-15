# SCRUM-420 — baseline de limites y consultas

## Inventario previo

El inventario focal sobre `MiApp.Repository/Repositorio/Workflow/Terminar` encontro 25 asignaciones `Limit = 2` antes de implementar:

| Clasificacion | Archivo | Cantidad | Decision |
|---|---|---:|---|
| Coleccion funcional | `TransitionConnectorRepository.cs` | 2 | Retirar: Ruta y Flujo no tienen maximo funcional |
| Unicidad/configuracion ambigua | `WorkflowActivityMetadataRepository.cs` | 2 | Preservar |
| Unicidad de destino gestionado | `WorkflowManagedDestinationRepository.cs` | 5 | Preservar |
| Unicidad de identidad, tarea y fuente Preview | `WorkflowPreviewRepositories.cs` | 3 | Preservar; Preview queda fuera de alcance |
| Unicidad de estado de radicacion | `WorkflowRadicacionPreparationRepository.cs` | 1 | Preservar |
| Unicidad de grupo/usuario sucesor | `WorkflowSuccessorDestinationRepository.cs` | 2 | Preservar |
| Unicidad de contexto de notificacion | `WorkflowTaskNotificationContextRepository.cs` | 3 | Preservar |
| Unicidad de destinatario | `WorkflowTaskNotificationRecipientRepository.cs` | 1 | Preservar |
| Unicidad de estado activo seleccionado | `WorkflowTerminationPreparationTaskRepository.cs` | 1 | Preservar |
| Unicidad de destino virtual | `WorkflowVirtualDestinationRepository.cs` | 5 | Preservar |

Los 23 limites preservados acotan lecturas que posteriormente exigen una fila, detectan ambiguedad con dos filas o verifican `TotalRecords == 1`. No son catalogos de conectores autorizados.

## Baseline de las dos colecciones

`GetRouteConnectorsAsync` usa tabla `actividades_disponibles_envio`, conserva `RouteColumns`, el alias confiable y filtros `id_Ruta = routeId` y `Listado_Actividades_Workflow_Id_Actividad = sourceActivityId`.

`GetFlowConnectorsAsync` usa tabla `wf_registro_conectores_actividades_envio_flujo_trabajo`, conserva `FlowColumns`, el alias confiable, filtros por workflow y actividad de flujo origen, condicion `ID_USUARIO_WORKFLOW_FUENTE IS NULL OR ... = @WorkflowUserId` y `RawParameters["WorkflowUserId"] = workflowUserId`.

`QueryOptions.Limit` es `int?`; omitir la asignacion deja el valor esperado en `null`.
