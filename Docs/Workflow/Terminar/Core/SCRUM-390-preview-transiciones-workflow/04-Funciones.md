# SCRUM-390 — Funciones verificadas

Cada entrada documenta **Ruta**, **Firma**, **Responsabilidad**, **Parametros**, **Retorno**, **Errores**, **Dependencias**, **Observabilidad** y **Pruebas**.

## `WorkflowTransitionPreviewController.GetAsync`

- Ruta: `DocuArchi.Api/Controllers/Workflow/Terminar/WorkflowTransitionPreviewController.cs`.
- Firma: `Task<ActionResult<AppResponses<WorkflowTransitionPreviewDto>>> GetAsync(long idTarea, CancellationToken cancellationToken)`.
- Responsabilidad: delegar y mapear 200/400/403/404/409/500.
- Parametros: ID de ruta y cancelación.
- Retorno: envelope tipado.
- Errores: catálogo `WorkflowPreviewErrorCatalog`; cancelación se propaga.
- Dependencias: `IConsultarTransicionesDisponiblesService`.
- Observabilidad: `requestId` desde Activity/HTTP, validado contra la convención segura antes de publicarse.
- Pruebas: assembly, atributos, firma, matriz HTTP, cancelación, saneamiento, Swagger y 401 real.

## `ConsultarTransicionesDisponiblesService.ConsultarAsync`

- Ruta: `MiApp.Services/Service/Workflow/Terminar/ConsultarTransicionesDisponiblesService.cs`.
- Firma: `Task<WorkflowPreviewServiceResult> ConsultarAsync(long idTarea, CancellationToken cancellationToken)`.
- Responsabilidad: autorización inicial y estado; delegar fuente, autorización vigente y normalización a `ITransitionConnectorResolver.ResolveSelectionAsync`, proyectando requisitos y token numérico.
- Parametros: ID y cancelación.
- Retorno: estado tipado con DTO opcional.
- Errores: convierte fallos inesperados a `UnexpectedFailure`; propaga cancelación.
- Dependencias: autorización, repositorio de tarea, resolvedor canónico, AutoMapper y logger.
- Observabilidad: stages `preview.complete`, `preview.validation`, `preview.unexpected`.
- Pruebas: Ruta, Flujo, vacío, 400/403/404/409/500 y 20 lectores concurrentes.

## `WorkflowPreviewAuthorizationService.ResolveAsync`

- Ruta: `MiApp.Services/Service/Workflow/Terminar/WorkflowPreviewAuthorizationService.cs`.
- Firma: `Task<WorkflowPreviewAuthorizationResult> ResolveAsync(CancellationToken cancellationToken)`.
- Responsabilidad: resolver claims e identidad Workflow única.
- Parametros: cancelación.
- Retorno: estado e identidad opcional.
- Errores: denegado, configuración incompleta o fallo inesperado.
- Dependencias: `ICurrentUserService`, `IWorkflowPreviewIdentityRepository`.
- Observabilidad: el caso de uso registra el desenlace sin secretos.
- Pruebas: acceso denegado impide consultas posteriores.

## Repositorios de preview

- Ruta: `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs`.
- Firma: `FindByManagementUserAsync`, `FindSelectedActiveAsync`, `ResolveConnectorSourceAsync`, `FindRouteAsync` y `FindFlowAsync`; las firmas exactas están en `03-Funciones.md` y el contrato de diagramas.
- Responsabilidad: sólo lecturas mediante `GetAllAsync<T>(QueryOptions)`.
- Parametros: IDs positivos, alias confiable, nombre de ruta allowlisted y cancelación.
- Retorno: `Task<IReadOnlyList<TProjection>>`.
- Errores: argumentos inválidos, metadato no allowlisted, lectura fallida y cancelación.
- Dependencias: `IDapperCrudEngine`, `IWorkflowDatabaseDialect`.
- Observabilidad: no registra SQL ni secretos.
- Pruebas: filtros/parametros estructurados, allowlist y cancelación antes de DB.
