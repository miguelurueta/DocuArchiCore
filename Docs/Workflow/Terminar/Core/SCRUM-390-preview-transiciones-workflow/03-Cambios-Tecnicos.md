# SCRUM-390 — Cambios técnicos enterprise

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/Workflow/Terminar/WorkflowTransitionPreviewController.cs` | Controller | GET autenticado, Swagger y traducción HTTP | Route + principal + cancelación | `AppResponses<WorkflowTransitionPreviewDto>` | Movido al host público |
| MiApp.Services | `Service/Workflow/Terminar/ConsultarTransicionesDisponiblesService.cs` | Service | Caso de uso Ruta/Flujo y versión canónica `StateId` | Tarea + contexto confiable | Resultado tipado | Actualizado por SCRUM-419 |
| MiApp.Services | `Service/Workflow/Terminar/WorkflowPreviewAuthorizationService.cs` | Service | Claims e identidad persistida | `ICurrentUserService` | Identidad autorizada | Nuevo |
| MiApp.Repository | `Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs` | Repository | Lecturas estructuradas y allowlist | IDs y alias confiables | Proyecciones internas | Nuevo |
| MiApp.DTOs | `DTOs/Workflow/Terminar/WorkflowTransitionPreviewDtos.cs` | DTO | Contrato HTTP mínimo | Resultado del caso de uso | JSON | Nuevo |
| MiApp.Models | `Models/Workflow/Terminar/WorkflowPreviewModels.cs` | Models | Filas y contratos internos | Persistencia | Objetos tipados | Nuevo |
| DocuArchi.Api | `Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs` | DI | Registros scoped; reutiliza usuario actual y dialecto configurado | `IServiceCollection`, `IConfiguration` | Grafo del módulo | Actualizado |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/` | Tests | Funcional, concurrencia y contrato documental | Código compilado + docs | Pass/fail preciso | Nuevo |

## Inconsistencias corregidas

- La tarea activa usa los tres predicados legacy y la ruta/actividad del estado, no del documento.
- `ConnectorSource` expresa procedencia Ruta/Flujo, no `TransitionKind`.
- Lista vacía ya no se documenta como error.
- El contrato omite prioridad y anexo no verificables.
- Los diagramas genéricos se reemplazaron por clases y firmas exactas.
- El controller y el grafo preview dejaron de residir en Core y se integraron al assembly público `DocuArchi.Api`, sin proxy.

## Consumo desde Radicación — SCRUM-417

La política de terminación de Radicación reutiliza `WorkflowPreviewAuthorizationService`,
`IWorkflowTaskPreviewRepository` e `IWorkflowRadicacionPreparationRepository`; no duplica sus
consultas. El gateway comprueba que la identidad resuelta coincide con el usuario y alias internos,
que existe exactamente una tarea seleccionada activa y que el estado de Radicación solicitado es
el relacionado con esa tarea. Sólo entonces referencia la URI pública de preview. Esta integración
es de lectura y no materializa conectores ni invoca terminación.
