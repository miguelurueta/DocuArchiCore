## Controller

Nombre: `EnviarPendiente`
Ruta: `DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionPendientesController.cs`
Firma: `Task<ActionResult<AppResponses<EnviarRadicadoPendienteResponseDto>>> EnviarPendiente(long idEstadoRadicado, EnviarRadicadoPendienteRequestDto? request)`
Responsabilidad: validar claims y delegar al caso de uso.
Parametros: `idEstadoRadicado`, request opcional con `Motivo`.
Retorno: `200 OK` con `AppResponses<EnviarRadicadoPendienteResponseDto>` o `400/500` con error controlado.
Dependencias: `IClaimValidationService`, `IEnviarRadicadoPendienteService`.

## Service

Nombre: `EnviarRadicadoPendienteService.EnviaPendiente`
Ruta: `MiApp.Services/Service/Radicacion/Tramite/EnviarRadicadoPendienteService.cs`
Firma: `Task<AppResponses<EnviarRadicadoPendienteResponseDto>> EnviaPendiente(long idEstadoRadicado, int idUsuarioGestion, string defaultDbAlias, EnviarRadicadoPendienteRequestDto? request, string? requestId = null)`
Responsabilidad: validar entrada, resolver usuario radicador, resolver plantilla default, validar registro y ejecutar transicion.
Retorno success: `EstadoAnterior=0`, `EstadoActual=1`, `DestinoPostRegistro=resumen`.
Errores: validacion, no encontrado, forbidden, ya pendiente, estado invalido, concurrencia, repository error, inesperado.

## Repository

Nombre: `EnviarRadicadoPendienteRepository.SolicitaRegistro`
Ruta: `MiApp.Repository/Repositorio/Radicador/Tramite/EnviarRadicadoPendienteRepository.cs`
Firma: `Task<AppResponses<EnviarRadicadoPendienteRegistroRow>> SolicitaRegistro(long idEstadoRadicado, string defaultDbAlias)`
Responsabilidad: consultar registro minimo por id.
Retorno: row interno con id, consecutivo, estado, usuario radicador y plantilla.

Nombre: `EnviarRadicadoPendienteRepository.EnviaPendiente`
Firma: `Task<AppResponses<int>> EnviaPendiente(long idEstadoRadicado, int idPlantilla, int idUsuarioRadicador, string defaultDbAlias)`
Responsabilidad: actualizar estrictamente `estado = 0` a `estado = 1`.
Retorno: numero de filas afectadas segun `QueryResult.TotalRecords`.
Validaciones: parametros obligatorios y alias requerido.
