# Funciones modificadas y agregadas

## Controller

**Nombre:** `EstadoActivo`
**Ruta:** `DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionPendientesController.cs`
**Firma:** `Task<ActionResult<AppResponses<RadicacionPendienteEstadoActivoDto>>> EstadoActivo()`
**Responsabilidad:** valida `defaulalias` y `usuarioid`; obtiene opcionalmente
`defaulaliaswf` y delega al servicio.
**Parametros:** no recibe parámetros HTTP; consume únicamente claims y `TraceIdentifier`.
**Retorno:** `200` con contrato de éxito; `400` para validaciones; `500` inesperado
sanitizado.
**Errores:** `AppResponses` con códigos controlados y `requestId`.
**Dependencias:** `IClaimValidationService`, `IRadicacionPendienteEstadoActivoService`.
**Observabilidad:** propaga `requestId` al caso de uso.
**Pruebas:** `RadicacionPendientesControllerTests`.

## Servicio de estado activo

**Nombre:** `SolicitaEstadoActivo`
**Ruta:** `MiApp.Services/Service/Radicacion/Tramite/RadicacionPendienteEstadoActivoService.cs`
**Firma:** `Task<AppResponses<RadicacionPendienteEstadoActivoDto>> SolicitaEstadoActivo(int idUsuarioGestion, string defaultDbAlias, string? requestId = null, string? workflowDbAlias = null)`
**Responsabilidad:** obtiene usuario y plantilla, consulta el estado activo y resuelve la
ruta efectiva cuando hay tarea; la retorna en la raíz del DTO junto a `IdTareaWorkflow`
y conserva el alias anidado solo por compatibilidad temporal.
**Parametros:** usuario autenticado, alias documental, `requestId` y alias Workflow opcional.
**Retorno:** contrato de éxito, validación o error sanitizado.
**Errores:** conserva `AppResponses`, `Code`, `UserMessage` y `requestId`; no devuelve
mensajes de excepción crudos.
**Dependencias:** repositorios de usuario/plantilla/estado y `IWorkflowRouteLookupService`.
**Observabilidad:** registra `requestId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus`.
**Pruebas:** `RadicacionPendienteEstadoActivoServiceTests`.

## Capacidad neutral de Workflow

**Nombre:** `ResolveByTaskAsync`
**Rutas:** `MiApp.Services/Service/Workflow/RutaTrabajo/WorkflowRouteLookupService.cs` y
`MiApp.Repository/Repositorio/Workflow/RutaTrabajo/WorkflowRouteLookupRepository.cs`
**Firma pública:** `Task<int?> ResolveByTaskAsync(long idTareaWorkflow, string workflowAlias, string requestId)`
**Responsabilidad:** obtiene la ruta real de una tarea; devuelve `null` para tarea, alias
o ruta no válidos.
**Parametros:** identificador de tarea, alias Workflow de servidor y `requestId` de correlación.
**Retorno:** ruta efectiva positiva o `null`.
**Errores:** no expone detalles de persistencia; el orquestador informa estado controlado.
**Dependencias:** `IWorkflowRouteLookupRepository`, `IDapperCrudEngine`, `InicioTareasWorkflow`.
**Observabilidad:** el resultado se registra por el servicio de estado activo con el `requestId`.
**Pruebas:** `WorkflowRouteLookupRepositoryTests`.
**Persistencia:** `GetAllAsync<InicioTareasWorkflow>` con `TableName = INICIO_TAREAS_WORKFLOW`,
filtro `ID_TAREA`, `Limit = 1` y `DefaultAlias = workflowAlias`.
