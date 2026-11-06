# Requerimientos y casos de uso — SCRUM-485

Decisiones D-01..D-07 y requisitos RQ-01..RQ-07: [OpenSpec](../../../../../openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/refinement.md). La autenticación valida `usuarioid` Gestión; el servicio consulta su relación radicador y utiliza la identidad canónica por Gestión para la propiedad inicial. Ni el radicador ni el destinatario son sustitutos del ID Workflow.

| Requisito | Implementación | Verificación |
|---|---|---|
| RQ-01 | ValidarIdentidadWorkflowDelActorAsync | A/B, A/A, cambio de actor/destinatario, ausencia, ambigüedad y cruce |
| RQ-02 | Cuenta habilitada/vigente y ValidarGrupoActividadYRutaDelActorAsync | Fecha actual/nula/futura, bloqueo y contexto SQL real |
| RQ-03 | Usuario específico cero o igual al actor | Conservación de configuración y rechazo previo |
| RQ-04 | Argumentos del alta, respuesta y vínculos existentes | Módulo 3, reutilización, persistencia A/B y regresiones |
| RQ-05 | Catálogo y proyección segura de errores afectados | HTTP Production y logs correlacionados |
| RQ-06 | Pruebas focales, HTTP, MySQL y E2E | Distinguir pruebas ejecutadas de aceptación pendiente |
| RQ-07 | Documentos propios, inventario y diagramas | Validación local DOC y revisión LEG/ERR |


Casos del alcance ampliado. La comprobación estructural local valida símbolos y firmas; la aceptación E2E y perfiles pendientes se registran por separado.


Casos del alcance ampliado. La comprobación estructural local valida símbolos y firmas; la aceptación E2E y perfiles pendientes se registran por separado.

## UC-01

- **actors**: Radicador autenticado; destinatario interno y remitente externo como roles distintos.
- **preconditions**: Trámite backend util_tipo_modulo_envio 2; identidad Workflow del actor única, habilitada y coherente con grupo, actividad y ruta. Expediente relacionado validado según UC-08 antes de preparar el alta.
- **mainFlow**: Validar el contexto inicial antes de escribir, registrar DA y crear o reutilizar la tarea Workflow conservando el actor como propietario. En modalidad 2 la nueva tarea conserva nodo registrado distinto de actividad, marcador de Radicación 1 y recuperación 0.
- **alternatives**: Actor igual al destinatario conserva el comportamiento; una tarea existente se reutiliza sin reasignación; el flujo con propietario distinto se rechaza. Soporte backend 3 sigue UC-07, con plantilla 7 directa y sin respuesta ni tarea Workflow.
- **errors**: Identidad ausente, ambigua o cruzada y contexto incompatible fallan antes del alta; los fallos posteriores conservan el límite DA/WF realmente alcanzado.
- **results**: Documento con propietario inicial autenticado, responsable interno independiente y remitente externo en la solicitud de respuesta.

Participantes implementados:

- `RegistrarRadicacionEntranteAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>`
- `ValidarIdentidadWorkflowDelActorAsync(actorGestion: MiApp.Models.Models.GestorDocumental.usuario.RemitDestInterno, idUsuarioGestion: int, requiereWorkflow: bool): System.Threading.Tasks.Task<MiApp.Services.Service.Radicacion.Tramite.RegistrarRadicacionEntranteService.UsuarioWorkflowInternoValidationResult>`
- `ConsultarGrupoConActividadEnRutaHabilitadaAsync(idGrupo: int, idRuta: int, aliasWorkflow: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.Repository.ErrorController.AppResponse<MiApp.Models.Models.Workflow.Grupo.GruposWorkflow>>`
- `ConstruirSolicitudRespuesta(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, parametrosBackendResult: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto, idUsuarioRadicador: int, idUsuarioGestion: int, idRadicadoPlantilla: int, radicadoTexto: string): MiApp.Repository.Repositorio.Radicador.Tramite.RegistroSolicitudRespuestaBuildResult`

## UC-02

- **actors**: Radicador autenticado en modalidades backend 1 o 3.
- **preconditions**: Configuración canónica backend disponible; las validaciones previas del registro permanecen vigentes.
- **mainFlow**: Evaluar la política existente sin exigir identidad Workflow donde no aplica y construir el marcador inicial según la modalidad.
- **alternatives**: Módulo 1 conserva flow_tipo en plantilla; módulos 2 y 3 comienzan con marcador 2; el registro general comienza con 0.
- **errors**: Un fallo DA revierte la transacción; módulo 3 no fuerza creación de tarea ni actualización de vínculo nulo al tomar pendiente.
- **results**: Alta que conserva su modalidad y no hereda valores de la configuración de otro trámite.

Participantes implementados:

- `RequiereWorkflowPorTipoEnvio(citaEstructuraTipoDoEntrante: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante): bool`
- `RegistrarRadicacionEntranteConDiagnosticoAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioRadicador: int, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int, moduloRegistro: string, estructuraPlantilla: MiApp.Models.Models.Radicacion.PlantillaRadicado.SystemPlantillaRadicado, camposDinamicosPlantilla: System.Collections.Generic.IReadOnlyCollection<MiApp.Models.Models.Radicacion.PlantillaRadicado.DetallePlantillaRadicado>, parametrosBackendResult: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto, citaEstructuraTipoDoEntrante: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, diagnosticoPersistencia: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>`
- `ConstruirRegistroPlantilla(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, camposDinamicosPlantilla: System.Collections.Generic.IReadOnlyCollection<MiApp.Models.Models.Radicacion.PlantillaRadicado.DetallePlantillaRadicado>, parametrosBackendResult: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto, idUsuarioRadicador: int, consecutivoRadTexto: string, consecutivoCodBarraTexto: string): MiApp.Repository.Repositorio.Radicador.Tramite.RegistroPlantillaBuildResult`
- `ConstruirRegistroGeneral(idPlantilla: int, idRadicadoPlantilla: int, nombrePlantilla: string, consecutivoRadTexto: string, consecutivoCodBarraTexto: string): MiApp.Repository.Repositorio.Radicador.Tramite.RegistroGeneralBuildResult`

## UC-03

- **actors**: Radicador y operador que inspecciona respuesta HTTP y logs por RequestId.
- **preconditions**: Fallo disponible en las ramas de propietario, fecha operativa, persistencia DA, creación Workflow o confirmación de vínculo afectadas.
- **mainFlow**: Conservar la causa tipada y las causas secundarias internas, proyectar únicamente diagnóstico permitido y emitir el evento correlacionado.
- **alternatives**: Resultado fallido sin excepción declara la limitación de causa; commit no confirmado exige comprobar el resultado antes de repetir.
- **errors**: No se publican mensajes crudos del proveedor, SQL, rutas, secretos ni contenido documental en HTTP ni logs técnicos.
- **results**: Contrato AppResponses compatible, diagnóstico seguro disponible en Production y resultado DA confirmado explícito cuando Workflow falla después.

Participantes implementados:

- `RegistrarEventoFalloAlta(respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>, idUsuarioGestion: int): void`
- `CrearFalloTransaccionRadicacion<T>(diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics, requestId: string): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>`
- `CrearFalloFechaOperativa<T>(requestId: string, causa: System.Exception? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>`
- `CrearFalloWorkflowRadicacion<T>(operacion: string, requestId: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>`

## UC-04

- **actors**: Radicador que registra otro documento o toma un pendiente.
- **preconditions**: Misma instancia DA con tablas InnoDB y fila de plantilla existente; el contexto protegido es radicador y plantilla.
- **mainFlow**: Bloquear la fila estable de plantilla y comprobar otro activo dentro de la transacción que inserta o activa el estado.
- **alternatives**: El alta bloquea primero su consecutivo sin incrementarlo antes de validar; la toma usa ReadCommitted y omite id_tarea_workflow si no se suministra.
- **errors**: Otro activo rechaza la operación; los fallos de escritura revierten la transacción; escritores legacy intactos no participan de esta exclusión.
- **results**: Como máximo un activo entre los caminos nuevos coordinados, sin rechazo por un activo ajeno ni consumo persistido de consecutivo al rechazar.

Participantes implementados:

- `BloquearPlantillaYConsultarActivoAsync(conexion: System.Data.IDbConnection, transaccion: System.Data.IDbTransaction, idPlantilla: int, idRadicador: int, idEstadoExcluido: long = 0): System.Threading.Tasks.Task<bool>`
- `TomarRadicadoPendienteConValidacionesAsync(idEstadoRadicado: long, idUsuarioGestion: int, defaultDbAlias: string, defaultDbAliasWorkflow: string?, request: MiApp.DTOs.DTOs.Radicacion.Tramite.TomarRadicadoPendienteRequestDto?, requestId: string? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.TomarRadicadoPendienteResponseDto>>`
- `TomaPendiente(idEstadoRadicado: long, idPlantilla: int, idUsuarioRadicador: int, idTareaWorkflow: long?, defaultDbAlias: string): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<int>>`
- `RegistrarRadicacionEntranteConDiagnosticoAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioRadicador: int, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int, moduloRegistro: string, estructuraPlantilla: MiApp.Models.Models.Radicacion.PlantillaRadicado.SystemPlantillaRadicado, camposDinamicosPlantilla: System.Collections.Generic.IReadOnlyCollection<MiApp.Models.Models.Radicacion.PlantillaRadicado.DetallePlantillaRadicado>, parametrosBackendResult: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto, citaEstructuraTipoDoEntrante: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, diagnosticoPersistencia: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>`

## UC-05

- **actors**: Radicador cuyo alta requiere Workflow, con o sin solicitud de respuesta según la configuración backend.
- **preconditions**: DA ya registrado y tarea Workflow creada; tabla y modalidad se resuelven desde vínculos backend.
- **mainFlow**: Confirmar dentro de DA el vínculo del estado y la respuesta existente; cuando falta respuesta autorizar únicamente con requiere_respuesta=0 en el trámite y plantilla relacionados. Confirmar el marcador de plantilla 2 a 7 solo para modalidad 2.
- **alternatives**: Respuesta válida existente conserva su recorrido sin consultar obligatoriedad adicional. La ausencia legítima no crea respuesta ni auditoría; el mismo vínculo se admite como reintento y la tarea preexistente no se duplica ni reasigna.
- **errors**: Respuesta obligatoria ausente, configuración ausente/nula/desconocida, duplicidad, cruce o marcador incompatible rechazan sin confirmar las escrituras DA. La causa SQL disponible se conserva y se sanitiza en el contrato existente; no hay rollback distribuido DA/Workflow.
- **results**: Vínculo confirmado y marcador 7 cuando corresponde; estado DA permanece 0 durante el alta, sin ejecutar terminación ni transición a 2.

Participantes implementados:

- `ConfirmarVinculoWorkflowRadicacionAsync(defaultDbAlias: string, idRegistroEstado: long, radicado: string, estado: int, idRutaWorkflow: int, idTareaWorkflow: long, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>>`
- `RegistrarTareaWorkflowInternaAsync(requestCanonico: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, tipoDocEntrante: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, workflowValidation: MiApp.DTOs.DTOs.Radicacion.Tramite.ValidaPreRegistroWorkflowResultDto, actividadInicioFlujo: MiApp.Models.Models.Workflow.Flujo.SolicitaDatosActividadInicioFlujo?, usuarioWorkflowInterno: MiApp.Models.Models.Workflow.Usuario.UsuarioWorkflow, gruposWorkflow: MiApp.Models.Models.Workflow.Grupo.GruposWorkflow, consecutivoGenerado: string, fechaOperativa: System.DateTime, tareaEsperada: long = 0, diagnosticoCompartido: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.RutaTrabajo.RegistroTareaWorkflowResultDto>>`
- `ConstruirAuditoriaInicialRespuesta(idRespuesta: int, idUsuarioRadicador: int, idUsuarioGestion: int, ipUsuario: string, moduloRegistro: string, userOper: string, fechaOperativa: System.DateTime? = null, consecutivoRadicado: string = "", nombrePlantilla: string = ""): MiApp.Repository.Repositorio.Radicador.Tramite.RegistroLogRespuestalBuildResult`
- `PermiteVinculoSinRespuestaAsync(conexion: System.Data.IDbConnection, transaccion: System.Data.IDbTransaction, idEstado: long): System.Threading.Tasks.Task<bool>`

## UC-06

- **actors**: Radicador que consulta el vencimiento desde el formulario.
- **preconditions**: Trámite con días configurados y feriados leídos por los repositorios existentes; fechaBase opcional del endpoint.
- **mainFlow**: Normalizar una base no laborable hasta el siguiente día hábil y contar los días hábiles posteriores configurados.
- **alternatives**: Cero días conserva success true, Sin resultados y data nula; base laboral mantiene su cómputo; se excluyen sábados, domingos y feriados configurados.
- **errors**: Los errores existentes del servicio conservan su contrato; este ajuste no implementa una migración general de diagnóstico de vencimiento.
- **results**: Domingo 2026-11-01 más un día sin feriados produce 2026-11-03; registrar-entrante conserva el vencimiento recibido sin recalcularlo.

Participantes implementados:

- `SolicitaFechaLimiteRespuesta(idTipoTramite: int, defaultDbAlias: string, fechaBase: System.DateTime? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.FechaLimiteRespuestaDto>>`
- `CalcularFechaVencimientoLaboral(startDate: System.DateTime, businessDays: int, holidays: System.Collections.Generic.HashSet<System.DateTime>): System.DateTime`

## UC-07

- **actors**: Radicador autenticado que registra soporte documental configurado en backend.
- **preconditions**: Trámite de la plantilla con util_tipo_modulo_envio=3, formulario válido, propietario autorizado y ausencia de otro activo en el mismo contexto.
- **mainFlow**: Emitir aviso técnico si requiere_respuesta=1, evaluar política sin Q06/Q07, preparar modalidad backend y persistir documento con plantilla 7, registro general y estado DA 0 dentro de la misma transacción.
- **alternatives**: Con requiere_respuesta=0 no emitir aviso. Un fallo exclusivo del logger no bloquea. Otras modalidades y el respaldo request conservan su comportamiento previo, sin cambiar configuración ni datos históricos.
- **errors**: Otro activo rechaza sin incrementar el consecutivo persistido. Un fallo de Q08 revierte las escrituras DA, incluido marcador y consecutivo, con diagnóstico existente y sin exponer proveedor.
- **results**: Soporte preparado sin tarea Workflow, sin solicitud ni auditoría de solicitud, configuración intacta y contrato HTTP de éxito compatible.

Participantes implementados:

- `RegistrarRadicacionEntranteAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>`
- `RegistrarAdvertenciaRespuestaOmitidaEnSoporte(tipoDocumento: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, idPlantilla: int, idUsuarioGestion: int): void`
- `Evaluate(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, citaEstructuraTipoDoEntrante: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante): MiApp.Repository.Repositorio.Radicador.Tramite.RegistroRadicacionDecision`
- `RegistrarRadicacionEntranteConDiagnosticoAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioRadicador: int, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int, moduloRegistro: string, estructuraPlantilla: MiApp.Models.Models.Radicacion.PlantillaRadicado.SystemPlantillaRadicado, camposDinamicosPlantilla: System.Collections.Generic.IReadOnlyCollection<MiApp.Models.Models.Radicacion.PlantillaRadicado.DetallePlantillaRadicado>, parametrosBackendResult: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto, citaEstructuraTipoDoEntrante: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, diagnosticoPersistencia: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>`
- `ObtenerMarcadorInicialPlantilla(parametros: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto): int`

## UC-08

- **actors**: Radicador autenticado que registra un trámite con expediente obligatorio u opcional.
- **preconditions**: Trámite leído desde backend y alias DA autenticado, con una selección por identidad o ausencia explícita.
- **mainFlow**: Evaluar obliga_exp_radicado, consultar identidad/código/estado si hay ID positivo y usar el código canónico antes de preparar parámetros y escrituras del alta.
- **alternatives**: Ausencia opcional incluida representación dinámica cero conserva el alta sin lectura. ID positivo sin texto se completa en servidor. Un lector previo sin capacidad mínima conserva fallback GetByIdAsync. Búsqueda y autocompletado de Expedientes permanecen sin cambios.
- **errors**: ID negativo o texto sin identidad, obligación incumplida, inexistente/inactivo, código vacío o identidad cruzada y consulta fallida rechazan antes del consecutivo. Preservar causa disponible, declarar ausencia y separar fallo auxiliar del logger sin exponer proveedor.
- **results**: Alta con referencia de expediente validada y código backend, o HTTP400 compatible correlacionado sin escrituras. No implica carga de documentos, bloqueo distribuido ni nuevas reglas de permisos.

Participantes implementados:

- `RegistrarRadicacionEntranteAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>`
- `ValidarExpedienteRelacionadoAntesDelAltaAsync(requestCanonico: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, tipoDocumento: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, defaultDbAlias: string, idUsuarioGestion: int): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>?>`
- `ConsultarExpedienteParaRadicacionAsync(idExpediente: int, defaultAlias: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Expedientes.ExpedienteDetalleDto?>>`
- `GetByIdAsync(idExpediente: int, defaultAlias: string): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.GestorDocumental.Expedientes.ExpedienteDetalleDto?>`
- `CrearRespuestaFalloExpedienteRelacionado(motivo: string, requestId: string, causa: System.Exception? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>`

Detalle vigente: [26-Expediente-Relacionado-Obligatorio-Y-Validado.md](26-Expediente-Relacionado-Obligatorio-Y-Validado.md).

## UC-09

- **actors**: Radicador autenticado y posterior operador Workflow.
- **preconditions**: Trámite backend modalidad1, identidad/grupo/ruta/gabinete preparados, expediente validado si aplica; alta documental DA confirmada sin estado DA.
- **mainFlow**: Reservar plantilla con Flag_Flow4, confirmar fase automática por identidad, crear o recuperar tarea única con marcador0 y selección NULL, enlazar respuesta si corresponde y confirmar Flag_Flow1.
- **alternatives**: Reejecutar la fase interna sobre el mismo radicado recupera la tarea inicial aun con estados posteriores; requiere_respuesta0 no inventa solicitud. Modalidad2 conserva su tarea seleccionada y estado DA; modalidad3 no crea tarea.
- **errors**: Identidad/ruta inválida rechaza antes del alta. Fallo de traspaso conserva alta en data y entrega diagnóstico seguro. DA y WF no son transacción distribuida; fallo posterior a commit WF se recupera sobre identidad existente. No existe barrido automático al reiniciar ni nueva API de recuperación.
- **results**: Tarea única disponible para operación Workflow; cero filas de ra_rad_estados_modulo_radicacion para modalidad1. Sin carga documental ni cierre/pending.

Participantes implementados:

- `ConfirmarContinuidadModalidadWorkflowAsync(alta: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>, requestCanonico: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, tipoDocumento: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, plantilla: MiApp.Models.Models.Radicacion.PlantillaRadicado.SystemPlantillaRadicado, preparacion: MiApp.DTOs.DTOs.Radicacion.Tramite.ValidaPreRegistroWorkflowResultDto, inicioFlujo: MiApp.Models.Models.Workflow.Flujo.SolicitaDatosActividadInicioFlujo?, propietario: MiApp.Models.Models.Workflow.Usuario.UsuarioWorkflow, grupo: MiApp.Models.Models.Workflow.Grupo.GruposWorkflow, idRadicador: int, aliasDa: string, fechaOperativa: System.DateTime): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>`
- `ConfirmarTraspasoAutomaticoWorkflowAsync(aliasDa: string, idPlantilla: int, idRadicado: int, idTipoTramite: int, nombrePlantilla: string, radicado: string, idRadicador: int, idRuta: int, prepararTarea: System.Func<long, System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.RutaTrabajo.RegistroTareaWorkflowResultDto>>>, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.RutaTrabajo.RegistroTareaWorkflowResultDto>>`
- `RegistrarTareaWorkflowSinSeleccionAsync(idRuta: int, nombreRuta: string, idGabinete: int, idImagen: int?, idActividadWorkflow: int, idUsuarioWorkflow: int, idFlujoTrabajo: int, idActiovidadFujoTrabajo: int, idUsuarioWorkflowFlujoTrabajo: int, estadoActividaModuloRad: int, estadoModuloRadicado: int, estadoRecuperacionFlujoTrabajo: int, relaciones: System.Collections.Generic.IReadOnlyCollection<MiApp.DTOs.DTOs.Radicacion.Tramite.RelacionCamposRutaWorklflowDto>, fechaIni: System.DateTime, defaultDbAlias: string, diagnostic: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics?, tareaEsperada: long): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.RutaTrabajo.RegistroTareaWorkflowResultDto>>`
- `BloquearRutaYRecuperarTareaDelRadicadoAsync(conexion: System.Data.IDbConnection, transaccion: System.Data.IDbTransaction, idRuta: int, nombreRuta: string, idGabinete: int, idUsuario: int, idActividad: int, idFlujo: int, idNodo: int, idUsuarioFlujo: int, relaciones: System.Collections.Generic.IReadOnlyCollection<MiApp.DTOs.DTOs.Radicacion.Tramite.RelacionCamposRutaWorklflowDto>, tareaEsperada: long): System.Threading.Tasks.Task<long>`
- `CrearFalloTraspasoAutomaticoWorkflow(alta: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics, diagnosticoWorkflow: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>`

## UC-10

- **actors**: Radicador autenticado que registra un documento relacionado con radicados existentes.
- **preconditions**: Trámite/plantilla del alias DA autenticado y selección por consecutivo; los IDs omitidos se completan y los positivos deben coincidir.
- **mainFlow**: Canonizar selección, resolver referencia por registro general y tabla real y eliminar repetidos. El orquestador resuelve después la modalidad desde expediente y relacionados validados; la configuración usa el módulo funcional. En Q04 revalidar bajo bloqueo e insertar seis columnas con consecutivo completo del padre dentro de la transacción DA.
- **alternatives**: Lista nula/vacía sin tipo3 conserva alta normal/expediente. Clientes que repiten interna/externa en TipoPlantillaRadicado reciben3 al aportar lista válida sin modificar TipoRadicado. Varios hijos producen vínculos únicos; conservar modalidades de envío1/2/3.
- **errors**: Relacionado3 sin selección, referencia inválida, ausente, ambigua o IDs cruzados rechazan antes del consecutivo. Fallo de consulta preserva causa con diagnóstico Production. Fallo Q04 revierte alta DA y evita Workflow posterior; no se afirma atomicidad distribuida.
- **results**: Nuevo radicado relacionado3 con vínculos canónicos y referencias intactas, o rechazo controlado sin escrituras. E2E moderna se compara con legacy0116/TUTELAS; toma/carga/terminación quedan fuera.

Participantes implementados:

- `ValidarRadicadosRelacionadosAntesDelAltaAsync(solicitud: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, aliasDa: string, actor: int): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>?>`
- `ConsultarIdentidadRadicadoRelacionadoAsync(consecutivo: string, aliasDa: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RadicadoRelacionadoDto?>>`
- `InsertarRelacionesRadicadosAsync(conn: System.Data.IDbConnection, trans: System.Data.IDbTransaction, request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idRadicadoPlantilla: int, consecutivoPadre: string): System.Threading.Tasks.Task`
- `CrearRespuestaFalloRadicadosRelacionados(motivo: string, requestId: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>`

## UC-11 — Modalidad documental derivada de vínculos (RQ-28)

- **actors**: Radicador autenticado que registra como nuevo, anexo, relacionado o ambos vínculos.
- **preconditions**: Trámite existente en el alias autenticado; expediente activo si se informa u obliga y referencias documentales validadas. Interna/Externa y módulo funcional son conceptos distintos de la modalidad documental.
- **mainFlow**: Validar expediente y relacionados antes de persistir; resolver Nuevo1 sin vínculos, Anexo2 solo con expediente y Relacionado3 con relacionados, incluido expediente simultáneo. Consultar configuración por tipoModuloRadicacion y entregar al repositorio una copia canónica sin modificar la solicitud original.
- **alternatives**: Se aceptan valores antiguos Nuevo1 o Anexo2 y se reemplazan por la modalidad derivada. Relacionado3 explícito sin referencias conserva el rechazo previo. Módulos funcionales1 y2 conservan su propia clave de configuración.
- **errors**: Expediente inválido o no disponible y referencias inexistentes, ambiguas o cruzadas rechazan antes del alta. Los errores de estos validadores conservan HTTP400, Code, UserMessage y correlación segura en Production. El fallo de Q04 revierte la transacción DA.
- **results**: Modalidad persistida coherente con los vínculos, sin cambiar Interna/Externa. Cuatro E2E API reales verificaron alta DA/WF; el posterior paso a pendiente fue realizado por el usuario. No demuestra implementación ni aceptación de React.

Evidencia adicional de errores de UC-11: [matriz negativa47](47-Matriz-Negativa-Backend-RQ28.md), siete rechazos Production reales con cero altas y capturas/consecutivos intactos. El expediente no activo queda sin ejecutar por falta de fixture; no se declara cobertura exhaustiva ni aceptación UI.

Participantes implementados:

- `RegistrarRadicacionEntranteAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioRadicador: int, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int, moduloRegistro: string, estructuraPlantilla: MiApp.Models.Models.Radicacion.PlantillaRadicado.SystemPlantillaRadicado, camposDinamicosPlantilla: System.Collections.Generic.IReadOnlyCollection<MiApp.Models.Models.Radicacion.PlantillaRadicado.DetallePlantillaRadicado>, parametrosBackendResult: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto, citaEstructuraTipoDoEntrante: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>`
- `ValidarRadicadosRelacionadosAntesDelAltaAsync(solicitud: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, aliasDa: string, actor: int): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>?>`
- `ResolverModalidadDocumentalDesdeRelacionesValidadas(idExpedienteValidado: int, tieneRadicadosRelacionadosValidados: bool): MiApp.DTOs.DTOs.Radicacion.Tramite.TipoPlantillaRadicadoDto`
