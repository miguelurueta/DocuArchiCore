# Cambios técnicos

## Capas modificadas

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/Radicacion/Tramite/RadicacionPendientesController.cs` | Controller | Lee `defaulaliaswf` y delega. | Claims, `requestId` | `AppResponses` | API existente. |
| MiApp.DTOs | `DTOs/Radicacion/Tramite/RadicacionPendienteEstadoActivoDto.cs` | DTO | Expone la ruta efectiva anulable en la raíz y conserva su alias legado anidado. | Datos del servicio | JSON compatible | Contrato. |
| MiApp.Models | `Models/Radicacion/Tramite/RadicacionPendienteEstadoActivoRow.cs` | Modelo | Proyecta ruta configurada. | Resultado Dapper | Modelo interno | Lectura. |
| MiApp.Repository | `Repositorio/Radicador/Tramite/RadicacionPendienteEstadoActivoRepository.cs` | Repository | Proyecta configuración positiva. | Alias GD | Fila de estado | Persistencia. |
| MiApp.Repository | `Repositorio/Workflow/RutaTrabajo/WorkflowRouteLookupRepository.cs` | Repository | Consulta ruta efectiva. | Tarea, alias WF | `int?` | Persistencia. |
| MiApp.Services | `Service/Radicacion/Tramite/RadicacionPendienteEstadoActivoService.cs` | Service | Orquesta y sanitiza. | Usuario, aliases | `AppResponses` | Caso de uso. |
| MiApp.Services | `Service/Workflow/RutaTrabajo/WorkflowRouteLookupService.cs` | Service | Capacidad neutral Workflow. | Tarea, alias WF | `int?` | Dominio Workflow. |
| DocuArchi.Api | `Infrastructure/DependencyInjection/RadicacionPendientesServiceCollectionExtensions.cs` | DI | Registra contratos. | `IServiceCollection` | Servicios scoped | Composición. |

## Persistencia y aislamiento

La consulta de estado usa `defaulalias`. La búsqueda de tarea usa `defaulaliaswf`,
`ID_TAREA` como filtro parametrizado y proyección explícita de
`Rutas_Workflow_id_Ruta`. No se concatena SQL ni se consulta una base desde el controller.

`InicioTareasWorkflow` es el modelo existente usado por la nueva consulta; no se duplicó
un modelo ni se introdujo una dependencia con Gestor Documental/Tipologías.

La ruta efectiva se asigna a `RadicacionPendienteEstadoActivoDto.IdRutaWorkflow` y el
campo existente de `ContextoDocumental` conserva el mismo valor solo durante la migración
compatible. `IdRutaWorkflowConfigurada` sigue siendo independiente y documental.
