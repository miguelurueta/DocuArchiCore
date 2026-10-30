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

## UC-01

- **actors**: Radicador autenticado y destinatario de gestión como roles distintos.
- **preconditions**: Modalidad backend Workflow; actor Gestión y radicador válidos; configuración y alias disponibles.
- **mainFlow**: Resolver identidad única y cuenta vigente, validar grupo/actividad/ruta y propietario específico de flujo, continuar el alta y crear o reutilizar tarea.
- **alternatives**: Actor igual al destinatario conserva el alta; tarea existente se reutiliza sin reasignarla.
- **errors**: Relación ausente, ambigua o cruzada, cuenta no habilitada o contexto incompatible rechazan antes de escribir.
- **results**: Tarea nueva con propietario y actividad del actor; respuesta destinada al destinatario y radicador del actor conservados.

Firmas participantes:

- `RegistrarRadicacionEntranteAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>`
- `ValidarIdentidadWorkflowDelActorAsync(actorGestion: MiApp.Models.Models.GestorDocumental.usuario.RemitDestInterno, idUsuarioGestion: int, requiereWorkflow: bool): System.Threading.Tasks.Task<MiApp.Services.Service.Radicacion.Tramite.RegistrarRadicacionEntranteService.UsuarioWorkflowInternoValidationResult>`
- `ValidarGrupoActividadYRutaDelActorAsync(tipoDocumento: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, actorWorkflow: MiApp.Models.Models.Workflow.Usuario.UsuarioWorkflow?, idRutaBackend: int, actividadInicioFlujo: MiApp.Models.Models.Workflow.Flujo.SolicitaDatosActividadInicioFlujo?): System.Threading.Tasks.Task<MiApp.Services.Service.Radicacion.Tramite.RegistrarRadicacionEntranteService.GruposWorkflowValidationResult>`
- `ConsultarGrupoConActividadEnRutaHabilitadaAsync(idGrupo: int, idRuta: int, aliasWorkflow: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.Repository.ErrorController.AppResponse<MiApp.Models.Models.Workflow.Grupo.GruposWorkflow>>`

## UC-02

- **actors**: Radicador autenticado en una modalidad que no crea tarea Workflow.
- **preconditions**: Configuración backend de envío sin Workflow; se mantienen las validaciones previas del alta.
- **mainFlow**: Los validadores de identidad y grupo retornan sin consultar nuevas dependencias Workflow y continúa el registro existente.
- **alternatives**: La modalidad de envío procede del backend aunque el frontend informe otro tipo de módulo público.
- **errors**: Las validaciones preexistentes del registro mantienen su contrato y no se atribuyen a identidad Workflow.
- **results**: Radicación conserva su recorrido sin nuevas exigencias de cuenta, grupo o actividad Workflow.

Firmas participantes:

- `RequiereWorkflowPorTipoEnvio(citaEstructuraTipoDoEntrante: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante): bool`
- `ValidarIdentidadWorkflowDelActorAsync(actorGestion: MiApp.Models.Models.GestorDocumental.usuario.RemitDestInterno, idUsuarioGestion: int, requiereWorkflow: bool): System.Threading.Tasks.Task<MiApp.Services.Service.Radicacion.Tramite.RegistrarRadicacionEntranteService.UsuarioWorkflowInternoValidationResult>`
- `ValidarGrupoActividadYRutaDelActorAsync(tipoDocumento: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, actorWorkflow: MiApp.Models.Models.Workflow.Usuario.UsuarioWorkflow?, idRutaBackend: int, actividadInicioFlujo: MiApp.Models.Models.Workflow.Flujo.SolicitaDatosActividadInicioFlujo?): System.Threading.Tasks.Task<MiApp.Services.Service.Radicacion.Tramite.RegistrarRadicacionEntranteService.GruposWorkflowValidationResult>`

## UC-03

- **actors**: Radicador autenticado y operador que inspecciona Network/logs correlacionados.
- **preconditions**: Fallo observado durante la preparación del propietario inicial dentro de las ramas afectadas.
- **mainFlow**: Clasificar el motivo y la causa disponible, proyectar solo diagnóstico permitido y emitir respuesta y log con el mismo RequestId.
- **alternatives**: Causa desconocida o resultado fallido sin excepción conserva su limitación; evidencia secundaria disponible se mantiene separada.
- **errors**: Un mensaje crudo del proveedor no se incorpora al cuerpo ni al log; claves no permitidas se reducen a fallo no clasificado.
- **results**: HTTP 400 compatible con Code/UserMessage y metadata técnica segura disponible también en Production.

Firmas participantes:

- `CrearFalloPropietarioInicial(motivo: string, operacion: string, causa: System.Exception? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>`
- `CrearRespuestaFalloPropietarioInicial(motivo: string, operacion: string, requestId: string, causa: System.Exception? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>`

