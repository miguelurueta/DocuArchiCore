# 02-Secuencia — SCRUM-485 ampliado

Convención: [code] identifica un tipo real y sus llamadas se resuelven por firma exacta; [external] identifica un actor externo; [concept] identifica un resultado o estado funcional, sin resolución como símbolo.

```mermaid
sequenceDiagram
  participant external_actor as Radicador autenticado [external]
  participant code_wftransfer as RegistroRadicadoTareaWorkflowRepository [code]
  participant code_reg as RegistrarRadicacionEntranteService [code]
  participant code_repo as RegistrarRadicacionEntranteRepository [code]
  participant code_lock as ExclusionActivoRadicacion [code]
  participant code_tpl as RegistroPlantillaBuilder [code]
  participant code_general as RegistroGeneralBuilder [code]
  participant code_resp as RegistroSolicitudRespuestaBuilder [code]
  participant code_log as RegistroLogRespuestalBuilder [code]
  participant code_state as RegistroEstadoIniciallBuilder [code]
  participant code_ownererr as PropietarioInicialRadicacionErrors [code]
  participant code_err as ErroresAltaRadicacion [code]
  participant code_bind as RaRadEstadosModuloRadicacionR [code]
  participant code_policy as RegistroRadicacionPolicyService [code]
  participant code_values as ValoresInternosAltaRadicacion [code]
  participant code_expRepo as ExpedienteRepository [code]
  participant code_expErr as ExpedienteRelacionadoRadicacionErrors [code]
  external_actor->>code_reg: RegistrarRadicacionEntranteAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>
  Note over code_reg: Lee trámite backend y valida expediente antes de fecha, parámetros y escrituras
  code_reg->>code_reg: ValidarExpedienteRelacionadoAntesDelAltaAsync(requestCanonico: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, tipoDocumento: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, defaultDbAlias: string, idUsuarioGestion: int): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>?>
  opt Identidad positiva informada
    code_reg->>code_expRepo: ConsultarExpedienteParaRadicacionAsync(idExpediente: int, defaultAlias: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Expedientes.ExpedienteDetalleDto?>>
    Note over code_expRepo: Consulta mínima, ausencia distinta de fallo, código canónico y estado activo
  end
  break Expediente obligatorio ausente, selección inválida o consulta fallida
    code_reg->>code_reg: CrearFalloExpedienteRelacionado(motivo: string, idUsuarioGestion: int, causa: System.Exception? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>
    code_reg->>code_expErr: CrearRespuestaFalloExpedienteRelacionado(motivo: string, requestId: string, causa: System.Exception? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>
    code_reg-->>external_actor: HTTP 400 con diagnóstico seguro y sin alta [concept]
  end
  Note over code_reg: Valida referencias después del expediente y antes de parámetros y escrituras
  code_reg->>code_reg: ValidarRadicadosRelacionadosAntesDelAltaAsync(solicitud: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, aliasDa: string, actor: int): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>?>
  opt Hay selecciones con consecutivo válido
    loop Cada referencia distinta
      code_reg->>code_repo: ConsultarIdentidadRadicadoRelacionadoAsync(consecutivo: string, aliasDa: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RadicadoRelacionadoDto?>>
    end
  end
  break Sin selección requerida, referencia inválida o consulta fallida
    code_reg->>code_reg: CrearFalloRadicadosRelacionados(motivo: string, actor: int, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>
    code_reg-->>external_actor: HTTP 400 correlacionado sin consumo de consecutivo [concept]
  end
  code_reg->>code_reg: ResolverModalidadDocumentalDesdeRelacionesValidadas(idExpedienteValidado: int, tieneRadicadosRelacionadosValidados: bool): MiApp.DTOs.DTOs.Radicacion.Tramite.TipoPlantillaRadicadoDto
  Note over code_reg: Sin vínculos Nuevo1, solo expediente Anexo2, relacionados o ambos Relacionado3
  Note over code_reg: Configuración por tipoModuloRadicacion, Interna/Externa se conserva
  Note over code_reg: Después captura DateHelper una vez y valida actor, cuenta, grupo y ruta
  alt Contexto del propietario inválido
    code_reg->>code_ownererr: CrearRespuestaFalloPropietarioInicial(motivo: string, operacion: string, requestId: string, causa: System.Exception? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>
  else Contexto preparado
    opt Backend 3 y requiere_respuesta igual a 1
      code_reg->>code_reg: RegistrarAdvertenciaRespuestaOmitidaEnSoporte(tipoDocumento: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, idPlantilla: int, idUsuarioGestion: int): void
      Note over code_reg: Aviso seguro correlacionado, fallo auxiliar de logger no rechaza
    end
    code_reg->>code_repo: RegistrarRadicacionEntranteConDiagnosticoAsync(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, idUsuarioRadicador: int, idUsuarioGestion: int, defaultDbAlias: string, ipUsuario: string, tipoModuloRadicacion: int, moduloRegistro: string, estructuraPlantilla: MiApp.Models.Models.Radicacion.PlantillaRadicado.SystemPlantillaRadicado, camposDinamicosPlantilla: System.Collections.Generic.IReadOnlyCollection<MiApp.Models.Models.Radicacion.PlantillaRadicado.DetallePlantillaRadicado>, parametrosBackendResult: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto, citaEstructuraTipoDoEntrante: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, diagnosticoPersistencia: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>
    code_repo->>code_policy: Evaluate(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, citaEstructuraTipoDoEntrante: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante): MiApp.Repository.Repositorio.Radicador.Tramite.RegistroRadicacionDecision
    Note over code_policy: Backend 3 excluye Q06 y Q07, Q08 y Q09 conservan sus reglas
    Note over code_repo: Q01 bloquea el consecutivo sin incrementarlo antes de validar
    code_repo->>code_lock: BloquearPlantillaYConsultarActivoAsync(conexion: System.Data.IDbConnection, transaccion: System.Data.IDbTransaction, idPlantilla: int, idRadicador: int, idEstadoExcluido: long = 0): System.Threading.Tasks.Task<bool>
    alt Otro activo del mismo contexto
      code_repo-->>code_reg: Rechazo sin alta ni incremento persistido [concept]
    else Sin otro activo
      Note over code_repo: Q02 incrementa, Q03 y Q05 persisten valores preparados
      code_repo->>code_tpl: ConstruirRegistroPlantilla(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, camposDinamicosPlantilla: System.Collections.Generic.IReadOnlyCollection<MiApp.Models.Models.Radicacion.PlantillaRadicado.DetallePlantillaRadicado>, parametrosBackendResult: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto, idUsuarioRadicador: int, consecutivoRadTexto: string, consecutivoCodBarraTexto: string): MiApp.Repository.Repositorio.Radicador.Tramite.RegistroPlantillaBuildResult
      code_tpl->>code_values: ObtenerMarcadorInicialPlantilla(parametros: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto): int
      Note over code_tpl: Backend 3 inserta plantilla 7, rollback DA revierte también ese insert
      code_repo->>code_general: ConstruirRegistroGeneral(idPlantilla: int, idRadicadoPlantilla: int, nombrePlantilla: string, consecutivoRadTexto: string, consecutivoCodBarraTexto: string): MiApp.Repository.Repositorio.Radicador.Tramite.RegistroGeneralBuildResult
      opt Backend distinto de 3 y requiere_respuesta igual a 1
        code_repo->>code_resp: ConstruirSolicitudRespuesta(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, parametrosBackendResult: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto, idUsuarioRadicador: int, idUsuarioGestion: int, idRadicadoPlantilla: int, radicadoTexto: string): MiApp.Repository.Repositorio.Radicador.Tramite.RegistroSolicitudRespuestaBuildResult
        code_repo->>code_log: ConstruirAuditoriaInicialRespuesta(idRespuesta: int, idUsuarioRadicador: int, idUsuarioGestion: int, ipUsuario: string, moduloRegistro: string, userOper: string, fechaOperativa: System.DateTime? = null, consecutivoRadicado: string = "", nombrePlantilla: string = ""): MiApp.Repository.Repositorio.Radicador.Tramite.RegistroLogRespuestalBuildResult
      end
      opt Política habilita Q08
        code_repo->>code_state: ConstruirEstadoInicialRadicacion(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, parametrosBackendResult: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto, plantilla: MiApp.Models.Models.Radicacion.PlantillaRadicado.SystemPlantillaRadicado, idUsuarioRadicador: int, idRadicadoPlantilla: int, consecutivo: int, consecutivoRadicadoTexto: string): MiApp.Repository.Repositorio.Radicador.Tramite.RegistroEstadoIniciallBuildResult
      end
      alt Fallo DA
        Note over code_repo: Rollback y captura separada de fallos secundarios
        code_reg->>code_err: CrearFalloTransaccionRadicacion<T>(diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics, requestId: string): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
      else Commit DA confirmado
        Note over code_reg: Consulta tarea reutilizable y modalidad 2 crea con nodo registrado, marcador 1 y recuperacion 0
        opt Modalidad 2 sin tarea existente
          code_reg->>code_reg: RegistrarTareaWorkflowInternaAsync(requestCanonico: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, tipoDocEntrante: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, workflowValidation: MiApp.DTOs.DTOs.Radicacion.Tramite.ValidaPreRegistroWorkflowResultDto, actividadInicioFlujo: MiApp.Models.Models.Workflow.Flujo.SolicitaDatosActividadInicioFlujo?, usuarioWorkflowInterno: MiApp.Models.Models.Workflow.Usuario.UsuarioWorkflow, gruposWorkflow: MiApp.Models.Models.Workflow.Grupo.GruposWorkflow, consecutivoGenerado: string, fechaOperativa: System.DateTime, tareaEsperada: long = 0, diagnosticoCompartido: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.RutaTrabajo.RegistroTareaWorkflowResultDto>>
          alt Creación Workflow fallida
            code_reg->>code_err: CrearFalloWorkflowRadicacion<T>(operacion: string, requestId: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
          else Tarea creada
            code_reg->>code_bind: ConfirmarVinculoWorkflowRadicacionAsync(defaultDbAlias: string, idRegistroEstado: long, radicado: string, estado: int, idRutaWorkflow: int, idTareaWorkflow: long, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>>
            opt No existe respuesta
              code_bind->>code_bind: PermiteVinculoSinRespuestaAsync(conexion: System.Data.IDbConnection, transaccion: System.Data.IDbTransaction, idEstado: long): System.Threading.Tasks.Task<bool>
              Note over code_bind: Solo requiere_respuesta backend igual a 0 autoriza ausencia
            end
            alt Vínculo DA fallido
              code_reg->>code_err: CrearFalloWorkflowRadicacion<T>(operacion: string, requestId: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
            else Vínculo confirmado
              Note over code_bind: Plantilla 2 a 7 en modalidad 2, estado DA conserva 0
            end
          end
        end
      end
    end
  end
  code_reg-->>external_actor: AppResponses del contrato existente [external]
  opt Modalidad backend1 después del alta DA confirmada
  code_reg->>code_reg: ConfirmarContinuidadModalidadWorkflowAsync(alta: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>, requestCanonico: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, tipoDocumento: MiApp.Models.Models.Radicacion.TipoTramite.TipoDocEntrante, plantilla: MiApp.Models.Models.Radicacion.PlantillaRadicado.SystemPlantillaRadicado, preparacion: MiApp.DTOs.DTOs.Radicacion.Tramite.ValidaPreRegistroWorkflowResultDto, inicioFlujo: MiApp.Models.Models.Workflow.Flujo.SolicitaDatosActividadInicioFlujo?, propietario: MiApp.Models.Models.Workflow.Usuario.UsuarioWorkflow, grupo: MiApp.Models.Models.Workflow.Grupo.GruposWorkflow, idRadicador: int, aliasDa: string, fechaOperativa: System.DateTime): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>>
  code_reg->>code_bind: ConfirmarTraspasoAutomaticoWorkflowAsync(aliasDa: string, idPlantilla: int, idRadicado: int, idTipoTramite: int, nombrePlantilla: string, radicado: string, idRadicador: int, idRuta: int, prepararTarea: System.Func<long, System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.RutaTrabajo.RegistroTareaWorkflowResultDto>>>, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.RutaTrabajo.RegistroTareaWorkflowResultDto>>
  code_bind->>code_wftransfer: RegistrarTareaWorkflowSinSeleccionAsync(idRuta: int, nombreRuta: string, idGabinete: int, idImagen: int?, idActividadWorkflow: int, idUsuarioWorkflow: int, idFlujoTrabajo: int, idActiovidadFujoTrabajo: int, idUsuarioWorkflowFlujoTrabajo: int, estadoActividaModuloRad: int, estadoModuloRadicado: int, estadoRecuperacionFlujoTrabajo: int, relaciones: System.Collections.Generic.IReadOnlyCollection<MiApp.DTOs.DTOs.Radicacion.Tramite.RelacionCamposRutaWorklflowDto>, fechaIni: System.DateTime, defaultDbAlias: string, diagnostic: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics?, tareaEsperada: long): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.RutaTrabajo.RegistroTareaWorkflowResultDto>>
  code_wftransfer->>code_wftransfer: BloquearRutaYRecuperarTareaDelRadicadoAsync(conexion: System.Data.IDbConnection, transaccion: System.Data.IDbTransaction, idRuta: int, nombreRuta: string, idGabinete: int, idUsuario: int, idActividad: int, idFlujo: int, idNodo: int, idUsuarioFlujo: int, relaciones: System.Collections.Generic.IReadOnlyCollection<MiApp.DTOs.DTOs.Radicacion.Tramite.RelacionCamposRutaWorklflowDto>, tareaEsperada: long): System.Threading.Tasks.Task<long>
  Note over code_wftransfer: Serializa ruta, crea o recupera identidad inicial, marcador0 y selección NULL, transacción WF separada
  alt Confirmación DA y WF exitosa
  Note over code_reg: HTTP200 con idTareaWorkflow, cero estados DA, marcador plantilla1
  else Fallo de traspaso posterior al alta
  code_reg->>code_reg: CrearFalloTraspasoAutomaticoWorkflow(alta: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics, diagnosticoWorkflow: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteResponseDto>
  Note over code_reg: HTTP400 conserva data del alta, no repetir registro, causa sanitizada y commit desconocido explícito
  end
  end
```

Representa el alta con implementaciones de builders de la composición por defecto. La frontera HTTP, lectura de configuración, DateHelper y persistencia Workflow existente son contexto fuera de los 16 archivos inventariados. Las notas identifican esos límites sin inventar símbolos. El servicio conserva caminos de compatibilidad para implementaciones sin capacidad diagnóstica. La rama de fecha operativa no disponible rechaza antes de persistir y se prueba por HTTP; la toma y vencimiento tienen sus firmas en UC-04/06.

Fuentes: `MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs`, `MiApp.Repository/Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs`, `MiApp.Repository/Repositorio/Radicador/Tramite/ExclusionActivoRadicacion.cs`, `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroPlantillaBuilder.cs`, `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroGeneralBuilder.cs`, `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroSolicitudRespuestaBuilder.cs`, `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroLogRespuestalBuilder.cs`, `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroEstadoIniciallBuilder.cs`, `MiApp.Services/Service/Radicacion/Tramite/Errors/PropietarioInicialRadicacionErrors.cs`, `MiApp.Services/Service/Radicacion/Tramite/Errors/ErroresAltaRadicacion.cs`, `MiApp.Repository/Repositorio/Radicador/PlantillaRadicado/RaRadEstadosModuloRadicacionR.cs`. Trazabilidad y firmas: diagram-contract.json y 04-Funciones.md.
