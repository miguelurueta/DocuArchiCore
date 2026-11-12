# Modelo de requerimientos SCRUM-496

Alcance: diez servicios, once pares HTTP y selector interno. Los cuatro controladores y DTOs existentes se inspeccionan como contexto; no se modifican ni se atribuye a SCRUM-496 su implementación histórica. Los símbolos inventariados son todos los miembros de los archivos productivos cambiados.

Autorización global: los cuatro controladores declaran [Authorize] y [ApiController]; se reutilizan autenticación JWT, correlación y binding de Program.cs. El alias efectivo se obtiene de defaulalias, no del query/body. Las transiciones y el alta resuelven usuarioid y su relación con el radicador. No se añade permiso o política global nueva.

Validación global: binding/ModelState de ASP.NET y filtros existentes permanecen. Validaciones locales: ID positivo, alias no vacío, actor relacionado, plantilla única por dirección y marca, nombre de tabla válido, pertenencia del trámite, propietario/estado y ausencia de otro activo. El inventario DeclaredRequired no demuestra estas reglas.

## UC-01 — Consultar contexto entrante

Actores: Usuario autenticado del módulo Radicación.

Precondiciones: JWT válido con defaulalias; usuarioid cuando el consumidor lo requiere; exactamente una plantilla entrante activa, marcada y con nombre de tabla válido.

Flujo principal: Consultar predeterminada, estructura, token, fecha, activo, contador y listados mediante los servicios existentes; el alias procede de claims.

Alternativas: Cero coincidencias de token, cero pendientes o ausencia de activo siguen siendo resultados satisfactorios; fecha sin días conserva data nula.

Errores: Configuración inválida o fallo de selección produce el código público propio del consumidor y diagnóstico seguro; trámite ajeno se rechaza.

Resultados: ID, metadata y filas pertenecen al ámbito entrante; las consultas no consumen consecutivos.

Firmas participantes:

- `SolicitarPlantillaDefaultAsync(defaultDbAlias: string, requestId: string): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.PlatillaRadicado.PlantillaRadicacionDefaultDto>>`
- `SolicitaEstructuraCamposRadicacion(defaultDbAlias: string): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.List<MiApp.DTOs.DTOs.General.Class_config_general_service>>>`
- `ServiceSolicitaAutoCompleteTokenRadicadoAsync(parameterAutoComplete: MiApp.DTOs.DTOs.General.ParameterAutoComplete, defaultDbAlias: string): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.List<MiApp.DTOs.DTOs.General.rowTomSelect>>>`
- `SolicitaFechaLimiteRespuesta(idTipoTramite: int, defaultDbAlias: string, fechaBase: System.DateTime? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.FechaLimiteRespuestaDto>>`
- `SolicitaEstadoActivo(idUsuarioGestion: int, defaultDbAlias: string, requestId: string? = null, workflowDbAlias: string? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RadicacionPendienteEstadoActivoDto>>`
- `SolicitaTotalPendientes(idUsuarioGestion: int, defaultDbAlias: string, requestId: string? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RadicacionPendientesContadorDto>>`
- `SolicitaListaRadicadosPendientes(idUsuarioGestion: int, defaultDbAlias: string, request: MiApp.DTOs.DTOs.UI.MuiTable.DynamicUiTableQueryRequestDto): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.UI.MuiTable.DynamicUiTableDto>>`

## UC-02 — Registrar alta coherente

Actores: Radicador autenticado de Gestión.

Precondiciones: Usuario relacionado, body válido, trámite perteneciente a la plantilla operativa y validaciones actuales de modalidad y Workflow satisfechas.

Flujo principal: Canonicalizar IdPlantilla backend; bloquear secuencia Q01; revalidar plantilla en la misma transacción antes de Q02/Q03; ejecutar las escrituras aplicables y coordinar Workflow existente.

Alternativas: IdPlantilla JSON del cliente se ignora; se mantienen modalidades y reglas previas de Q04 y propietario inicial.

Errores: Contradicción detectada en revalidación o fallo de persistencia revierte DA; la causa principal y secundarias permanecen internas y se proyectan de forma controlada.

Resultados: Una identidad documental con el consecutivo y referencias de la plantilla entrante; no se escribe en saliente.

Firmas participantes:

- `RegistrarRadicacionEntranteAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>`
- `RegistrarRadicacionEntranteConDiagnosticoAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioRadicador: int, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int, moduloRegistro: string, estructuraPlantilla: MiApp.Models.Models.Radicacion.PlantillaRadicado.SystemPlantillaRadicado, camposDinamicosPlantilla: System.Collections.Generic.IReadOnlyCollection<MiApp.Models.Models.Radicacion.PlantillaRadicado.DetallePlantillaRadicado>, parametrosBackendResult: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto, citaEstructuraTipoDoEntrante: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, diagnosticoPersistencia: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>`
- `RevalidarPlantillaPredeterminadaPorDireccionAsync(defaultDbAlias: string, direccion: MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion, idPlantillaEsperada: int, conexion: System.Data.IDbConnection, transaccion: System.Data.IDbTransaction, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Radicacion.PlantillaRadicado.SystemPlantillaRadicado>>`

## UC-03 — Enviar y tomar pendientes

Actores: Propietario autenticado del estado.

Precondiciones: Usuario Gestión relacionado con radicador; identidad persistida perteneciente a la plantilla entrante; estado origen permitido y reglas Workflow existentes.

Flujo principal: Enviar cambia 0 a 1; tomar valida ausencia de otro activo, coordina/reutiliza tarea y confirma 1 a 0 mediante exclusión existente.

Alternativas: La tarea enviada por el cliente no reemplaza el vínculo backend; listados y contador reflejan las transiciones.

Errores: Ajeno, repetición, histórico inactivo, otra plantilla o activo competidor conservan rechazos; una compensación fallida no sustituye la causa primaria.

Resultados: Mismo ID y consecutivo; un solo activo propio; otros registros y vínculos permanecen intactos.

Firmas participantes:

- `EnviaPendiente(idEstadoRadicado: long, idUsuarioGestion: int, defaultDbAlias: string, request: MiApp.DTOs.DTOs.Radicacion.Tramite.EnviarRadicadoPendienteRequestDto?, requestId: string? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.EnviarRadicadoPendienteResponseDto>>`
- `TomaPendiente(idEstadoRadicado: long, idUsuarioGestion: int, defaultDbAlias: string, defaultDbAliasWorkflow: string?, request: MiApp.DTOs.DTOs.Radicacion.Tramite.TomarRadicadoPendienteRequestDto?, requestId: string? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.TomarRadicadoPendienteResponseDto>>`

## UC-04 — Diagnosticar fallo de selección

Actores: Cliente autenticado y operador que correlaciona requestId.

Precondiciones: Fallo del selector, revalidación o pertenencia de trámite dentro de los once pares HTTP afectados.

Flujo principal: Preservar diagnóstico interno y proyectar Code, UserMessage y metadata controlada; el filtro enlaza requestId y registro estructurado en Production.

Alternativas: Causa no disponible se identifica sin inventar detalles de proveedor; fallos de logging o rollback se distinguen como secundarios.

Errores: No se exponen SQL, ex.Message, secretos, rutas o contenido documental de la causa; no se uniforman status históricos.

Resultados: Respuesta visible en Network y log seguro con stage, operation, errorCode, metaStatus, durationMs y usuarioId pertinente.

Firmas participantes:

- `PropagarFalloSeleccionPlantilla<T>(origen: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Radicacion.PlantillaRadicado.SystemPlantillaRadicado>?, requestId: string?, codigoPublico: string = "PLANTILLA_RADICACION_DEFAULT_NOT_FOUND", mensajePublico: string = "No fue posible validar la plantilla de radicación.", estadoMeta: string = "ERROR", campo: string? = null, mensajeUsuario: string? = null, tipoError: string = "Error"): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>`
- `OnActionExecutionAsync(context: Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext, next: Microsoft.AspNetCore.Mvc.Filters.ActionExecutionDelegate): System.Threading.Tasks.Task`

## Fronteras HTTP y DTOs

Los once pares y sus requests/responses se detallan en [05-Contratos-Api.md](05-Contratos-Api.md). Las entradas escalares usan ruta/query; token recibe ParameterAutoComplete; alta recibe RegistrarRadicacionEntranteRequestDto; listado POST recibe DynamicUiTableQueryRequestDto; enviar/tomar reciben sus DTOs existentes. Se preservan AppResponses, AppError, AppMeta, rowTomSelect y DynamicUiTableDto. No se infiere obligatoriedad de nullabilidad.

Los GET de predeterminada/estructura/token/fecha requieren alias; activos/contador/listados/alta/transiciones requieren además la identidad que resuelve el controlador. Un JWT ausente produce 401. El controlador de tomar conserva 403 para prohibición; enviar conserva 400. Los fallos del selector observados son 400 en los once pares. El filtro no decide autorización ni cambia esos códigos.
