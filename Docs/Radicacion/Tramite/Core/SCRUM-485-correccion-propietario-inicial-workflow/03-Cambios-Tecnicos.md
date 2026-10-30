# Cambios técnicos — SCRUM-485

| Repo | Archivo relativo | Cambio |
|---|---|---|
| MiApp.Services | Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs | Reutiliza actor Gestión; consulta canónica por Gestión con unicidad y relaciones coherentes; valida cuenta y contexto antes del alta; correlaciona fallos focales |
| MiApp.Services | Service/Radicacion/Tramite/Errors/PropietarioInicialRadicacionErrors.cs | Catálogo controlado y respuesta compatible de los errores nuevos; reutiliza WorkflowTerminationDiagnostics para cadenas de causa tipadas |
| MiApp.Repository | Repositorio/Workflow/Grupo/GruposWorkflowR.cs | Nueva lectura de grupo habilitado con actividad de la misma ruta y ruta habilitada; causa de proveedor en DatabaseOperationDiagnostics |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests/Radicacion/Tramite | Pruebas del servicio, HTTP Production y MySQL aislado |

No se cambian DTOs, esquemas productivos, controller, registros DI ni repositorio de INSERT de tareas. `IWorkflowPreviewIdentityRepository` e `IHttpContextAccessor` ya se registran en la composición existente. Se añaden al constructor como dependencias opcionales para conservar consumidores de construcción manual; si se requiere Workflow y falta la dependencia de identidad, la preparación falla explícitamente.

Consulta nueva: grupo por ID y ruta, `Estado_Grupo=1`, `Estado_Ruta=1`, y actividad relacionada cuya ruta coincide. No hay columna de habilitación de actividad en el modelo revisado; no se inventa. Se usa `Limit=2` y se rechaza cardinalidad ambigua. Las otras consultas del repositorio no cambian.

La consulta canónica de identidad existente usa `Relacion_Gestion` con límite 2. La cuenta se obtiene por su ID con el repositorio existente y diagnóstico en memoria. Se contrastan los IDs y las relaciones de cuenta/grupo/ruta; la vigencia mantiene la comparación por fecha local de la regla de acceso.
