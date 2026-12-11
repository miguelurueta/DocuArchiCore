# Vista general SCRUM-505

Resumen basado en el recorrido de R08; las ocho rutas tienen sus cuatro vistas propias en carpetas por nombre de API.

# R08 — Secuencia

Asignar o reactivar explícitamente el perfil a un tercero, conservando sus otros perfiles.

```mermaid
sequenceDiagram
  actor external_operador as Operador de Gestion [external]
  participant code_RbacGestionPerfilesController as RbacGestionPerfilesController [code]
  participant code_RbacGestionPerfilesService as RbacGestionPerfilesService [code]
  participant code_RbacAdministracionContextoResolver as RbacAdministracionContextoResolver [code]
  participant code_RbacGestionPerfilesRepository as RbacGestionPerfilesRepository [code]
  participant code_RbacUnidadTrabajo as RbacUnidadTrabajo [code]
  participant code_RbacSesionRepositorio as RbacSesionRepositorio [code]
  participant code_RbacErrorResponseFactory as RbacErrorResponseFactory [code]
  participant code_RbacImpactoGestionService as RbacImpactoGestionService [code]
  participant code_RbacRegistroComandoRepository as RbacRegistroComandoRepository [code]
  alt Camino autenticado sin fallos
  external_operador->>code_RbacGestionPerfilesController: AsignarPerfilAUsuarioGestionRbacAsync(perfilCodigo: string, usuarioId: uint, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
  code_RbacGestionPerfilesController->>code_RbacGestionPerfilesService: AsignarPerfilAUsuarioGestionRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, usuarioId: uint, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
  code_RbacGestionPerfilesService->>code_RbacGestionPerfilesService: EjecutarIntencionGestionRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, capacidad: string, clave: string?, requestId: string, crearComando: System.Func<System.Guid, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido>, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
  code_RbacGestionPerfilesService->>code_RbacAdministracionContextoResolver: ResolverContextoAcreditadoAdministracionRbac(principal: System.Security.Claims.ClaimsPrincipal): MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto
  code_RbacGestionPerfilesService->>code_RbacGestionPerfilesService: ValidarIntencionGestionPerfilRbac(c: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido): void
  code_RbacGestionPerfilesService->>code_RbacGestionPerfilesRepository: EjecutarGestionPerfilOAsignacionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>
  code_RbacGestionPerfilesRepository->>code_RbacRegistroComandoRepository: AplicarOReproducirComandoRbacAuditadoAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, aplicar: System.Func<MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacResultadoComando>>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>
  code_RbacRegistroComandoRepository->>code_RbacUnidadTrabajo: EjecutarTrabajoRbacConAutorizacionVigenteAsync<T>(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, capacidad: string, escritura: bool, trabajo: System.Func<MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, System.Threading.Tasks.Task<T>>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<T>
  code_RbacUnidadTrabajo->>code_RbacSesionRepositorio: ConsultarFilasRbacEnTransaccionAsync<T>(consulta: MiApp.Repository.DataAccess.QueryOptions, bloquear: bool = false): System.Threading.Tasks.Task<T[]>
  Note over code_RbacUnidadTrabajo: Cerrojo compartido y autoridad vigente antes de la clave/recurso
  alt Clave existente y huella de solicitud idéntica
    Note over code_RbacRegistroComandoRepository: Reproducir resultado original sin ejecutar callback ni comparar impacto
  else Intención nueva autorizada
    Note over code_RbacRegistroComandoRepository,code_RbacGestionPerfilesRepository: Invocar callback prestando la sesión de la misma unidad
  code_RbacGestionPerfilesRepository->>code_RbacGestionPerfilesRepository: LeerEstadoCompletoGestionRbacAsync(sesion: MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, bloquear: bool): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion>
  code_RbacGestionPerfilesRepository->>code_RbacImpactoGestionService: CalcularImpactoEfectivoGestionRbac(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, estado: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion): MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion
  Note over code_RbacGestionPerfilesRepository: Comparar estado y huella de impacto /  si difieren lanzar 409 sin mutación/evento
  code_RbacGestionPerfilesRepository->>code_RbacGestionPerfilesRepository: AplicarTransicionRecursoGestionRbacAsync(sesion: MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, perfilId: uint, anterior: string): System.Threading.Tasks.Task
  Note over code_RbacGestionPerfilesRepository: Solo si cambia /  no-op conserva filas y autoría
  code_RbacRegistroComandoRepository->>code_RbacSesionRepositorio: RegistrarEventoAuditoriaComandoRbacAsync(valores: System.Collections.Generic.Dictionary<string, object?>): System.Threading.Tasks.Task
  end
  Note over code_RbacUnidadTrabajo: Commit de cambio y evento /  si no hay confirmación, diagnóstico incierto y reconciliación con la misma intención
  code_RbacGestionPerfilesService-->>code_RbacGestionPerfilesController: Resultado público y RequestId actual [concept]
  code_RbacGestionPerfilesController-->>external_operador: HTTP 200 y envelope compatible [external]
  else Fallo dentro del caso de uso
  Note over code_RbacErrorResponseFactory: Ante fallo se detiene el camino desde el último paso alcanzado /  nunca ejecutar lo posterior como si hubiera éxito
  code_RbacGestionPerfilesService->>code_RbacErrorResponseFactory: CrearRespuestaErrorAdministrativoRbac(causa: System.Exception, requestId: string, durationMs: long, actorId: uint? = null): MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp
  Note over code_RbacGestionPerfilesController: Éxito y error son salidas alternativas /  RequestId actual y diagnóstico seguro en Production
  code_RbacErrorResponseFactory-->>code_RbacGestionPerfilesService: Diagnóstico público seguro [concept]
  code_RbacGestionPerfilesService-->>code_RbacGestionPerfilesController: Estado y envelope de error [concept]
  code_RbacGestionPerfilesController-->>external_operador: HTTP de error y RequestId actual [external]
  end
```

Las llamadas rotuladas usan firmas compiladas exactas. Los callbacks indicados conservan la sesión y sus recursos prestados; las notas explican delegación, no métodos ficticios. La salida de error representa el último paso alcanzado y no una llamada adicional en éxito.

Persona y perfil activos; autoconcesión y perfil reservado prohibidos. Revisar todo contenido delegable. Reactivar limpia revocado_por/en y registra asignado_por/en del actor/UTC actuales; un no-op no reescribe la fila.

El camino de llamadas parte de autenticación/binding aceptados; rechazos de JWT/policy/binding pueden finalizar en la frontera antes del controlador. La rama de error representa el último paso alcanzado dentro del caso de uso y excluye los pasos nominales posteriores.
