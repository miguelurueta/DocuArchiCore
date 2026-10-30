# 02-Secuencia — SCRUM-485

Convención: símbolos del código [code], actores externos [external], estados/casos funcionales [concept]. Alcance: preparación inicial del servicio; frontera HTTP y otras dependencias se documentan como contexto, sin inventar participantes de código.

```mermaid
sequenceDiagram
  participant external_actor as Radicador autenticado [external]
  participant code_servicio as RegistrarRadicacionEntranteService [code]
  participant code_grupo as GruposWorkflowR [code]
  participant code_errores as PropietarioInicialRadicacionErrors [code]
  external_actor->>code_servicio: RegistrarRadicacionEntranteAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>
  code_servicio->>code_servicio: ValidarIdentidadWorkflowDelActorAsync(actorGestion: MiApp.Models.Models.GestorDocumental.usuario.RemitDestInterno, idUsuarioGestion: int, requiereWorkflow: bool): System.Threading.Tasks.Task<MiApp.Services.Service.Radicacion.Tramite.RegistrarRadicacionEntranteService.UsuarioWorkflowInternoValidationResult>
  alt Identidad inválida o dependencia fallida
    code_servicio->>code_servicio: CrearFalloPropietarioInicial(motivo: string, operacion: string, causa: System.Exception? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>
    code_servicio->>code_errores: CrearRespuestaFalloPropietarioInicial(motivo: string, operacion: string, requestId: string, causa: System.Exception? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>
  else Identidad preparada
    code_servicio->>code_servicio: ValidarGrupoActividadYRutaDelActorAsync(tipoDocumento: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, actorWorkflow: MiApp.Models.Models.Workflow.Usuario.UsuarioWorkflow?, idRutaBackend: int, actividadInicioFlujo: MiApp.Models.Models.Workflow.Flujo.SolicitaDatosActividadInicioFlujo?): System.Threading.Tasks.Task<MiApp.Services.Service.Radicacion.Tramite.RegistrarRadicacionEntranteService.GruposWorkflowValidationResult>
    alt Ruta o usuario específico incompatibles
      Note over code_servicio: Rechazo controlado antes de las escrituras
    else Contexto de ruta compatible
      code_servicio->>code_grupo: ConsultarGrupoConActividadEnRutaHabilitadaAsync(idGrupo: int, idRuta: int, aliasWorkflow: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.Repository.ErrorController.AppResponse<MiApp.Models.Models.Workflow.Grupo.GruposWorkflow>>
      alt Grupo o actividad no utilizables
        Note over code_servicio: Fallo de preparación sin alta
      else Preparación válida
        Note over code_servicio: Alta DA existente y consulta de tarea reutilizable
        alt No existe tarea y corresponde Workflow
          code_servicio->>code_servicio: RegistrarTareaWorkflowInternaAsync(requestCanonico: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, tipoDocEntrante: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, workflowValidation: MiApp.DTOs.DTOs.Radicacion.Tramite.ValidaPreRegistroWorkflowResultDto, actividadInicioFlujo: MiApp.Models.Models.Workflow.Flujo.SolicitaDatosActividadInicioFlujo?, usuarioWorkflowInterno: MiApp.Models.Models.Workflow.Usuario.UsuarioWorkflow, gruposWorkflow: MiApp.Models.Models.Workflow.Grupo.GruposWorkflow): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.RutaTrabajo.RegistroTareaWorkflowResultDto>>
        else Tarea reutilizable o modalidad sin Workflow
          Note over code_servicio: Conservar recorrido existente sin reasignar
        end
      end
    end
  end
  code_servicio-->>external_actor: AppResponses del contrato existente [external]
```

La identidad se consulta internamente con FindByManagementUserAsync del repositorio canónico de contexto. Los validadores retornan éxito sin consultas nuevas cuando no aplica Workflow. No se intercambian identificadores de actividad de grupo y de flujo.

Fuentes: `MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs`, `MiApp.Repository/Repositorio/Workflow/Grupo/GruposWorkflowR.cs`, `MiApp.Services/Service/Radicacion/Tramite/Errors/PropietarioInicialRadicacionErrors.cs`. Las firmas/propietarios y relaciones se contrastan con diagram-contract.json y 04-Funciones.md.
