# Funciones

## `RadicacionPendientesController.TomarPendiente`

- Repo: `DocuArchi.Api`
- Ruta: `POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar`
- Parametros: `long idEstadoRadicado`, `TomarRadicadoPendienteRequestDto? request`
- Claims: `defaulalias`, `usuarioid`; `defaulaliaswf` se pasa si existe.
- Retorno: `ActionResult<AppResponses<TomarRadicadoPendienteResponseDto>>`
- Errores: claim faltante, `usuarioid` invalido, error funcional del service, inesperado 500 sanitizado.

## `TomarRadicadoPendienteService.TomaPendiente`

- Repo: `MiApp.Services`
- Responsabilidad: validar usuario, plantilla, pertenencia, estado, activo existente, workflow y update final.
- Parametros: id estado, usuario gestion, alias DA, alias WF opcional, request, requestId.
- Retorno: `AppResponses<TomarRadicadoPendienteResponseDto>`.
- Errores: `VALIDATION`, `FORBIDDEN`, `ACTIVE_EXISTS`, `INVALID_STATE`, `WORKFLOW_ERROR`, `CONCURRENCY`.

## `TomarRadicadoPendienteWorkflowProvisioner.ObtieneOTomaTareaWorkflow`

- Repo: `MiApp.Services`
- Responsabilidad: usar tarea recibida/existente o crear una tarea workflow antes de activar.
- Parametros: fila pendiente, usuario gestion, aliases, request, requestId.
- Retorno: `AppResponses<long>` con `idTareaWorkflow`.
- Regla: si no puede obtener tarea valida, no permite actualizar estado.

## `TomarRadicadoPendienteRepository.TomaPendiente`

- Repo: `MiApp.Repository`
- Responsabilidad: update estricto y parametrizado `estado = 1 -> 0`.
- Parametros: id estado, plantilla, usuario radicador, tarea workflow, alias.
- Retorno: filas afectadas.
- Prueba: valida filtros, valores y reglas de `QueryOptions`.
