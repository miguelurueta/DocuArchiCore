# Funciones

## RadicacionPendientesController.EstadoActivo

- Repo: DocuArchi.Api
- Ruta: `Controllers/Radicacion/Tramite/RadicacionPendientesController.cs`
- Firma: `Task<ActionResult<AppResponses<RadicacionPendienteEstadoActivoDto>>> EstadoActivo()`
- Responsabilidad: validar claims y delegar la consulta al service.
- Parametros: ninguno por query/body.
- Claims: `defaulalias`, `usuarioid` y `defaulaliaswf` cuando existe una tarea activa.
- Retorno: `200 OK` con `AppResponses<RadicacionPendienteEstadoActivoDto>` si la consulta es exitosa; `400` para validaciones; `500` para error inesperado sanitizado.

## IRadicacionPendienteEstadoActivoService.SolicitaEstadoActivo

- Repo: MiApp.Services
- Ruta: `Service/Radicacion/Tramite/RadicacionPendienteEstadoActivoService.cs`
- Firma: `Task<AppResponses<RadicacionPendienteEstadoActivoDto>> SolicitaEstadoActivo(int idUsuarioGestion, string defaultDbAlias, string? requestId = null, string? workflowDbAlias = null)`
- Responsabilidad: resolver usuario radicador, plantilla default, consultar activo, resolver la ruta efectiva de la tarea con el alias Workflow y mapear contrato.
- Validaciones: usuario gestion positivo, alias requerido, usuario radicador relacionado, plantilla default.
- Errores: respuestas sanitizadas con `Code`, `UserMessage`, `meta.RequestId`.

## IRadicacionPendienteEstadoActivoRepository.SolicitaEstadoActivo

- Repo: MiApp.Repository
- Ruta: `Repositorio/Radicador/Tramite/RadicacionPendienteEstadoActivoRepository.cs`
- Firma: `Task<AppResponses<List<RadicacionPendienteEstadoActivoRow>>> SolicitaEstadoActivo(int idPlantilla, int idUsuarioRadicacion, string defaultDbAlias)`
- Responsabilidad: consultar hasta dos activos estado 0 para retornar el mas reciente y detectar inconsistencias.
- Acceso datos: `DapperCrudEngine + QueryOptions`.
- Parametros SQL: `@estado`, `@idUsuarioRadicacion`, `@idPlantilla`.

## RadicacionPendienteEstadoActivoDto

- Repo: MiApp.DTOs
- Ruta: `DTOs/Radicacion/Tramite/RadicacionPendienteEstadoActivoDto.cs`
- Responsabilidad: contrato publico para restaurar contexto documental en frontend.
- Continuidad: `IdRutaWorkflow` es la ruta efectiva canónica en la raíz;
  `ContextoDocumental.IdRutaWorkflowConfigurada` sigue siendo configuración documental y
  `ContextoDocumental.IdRutaWorkflow` es un alias temporal de compatibilidad.
