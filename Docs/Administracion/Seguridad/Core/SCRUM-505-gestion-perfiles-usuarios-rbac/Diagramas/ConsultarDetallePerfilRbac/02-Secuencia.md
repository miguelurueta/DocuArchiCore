# R02 — Secuencia

Conservar el detalle existente y añadir revisión opcional del impacto en la misma lectura autorizada.

```mermaid
sequenceDiagram
  actor external_operador as Operador de Gestion [external]
  participant code_RbacAdministracionConsultasController as RbacAdministracionConsultasController [code]
  participant code_RbacAdministracionConsultasService as RbacAdministracionConsultasService [code]
  participant code_RbacAdministracionContextoResolver as RbacAdministracionContextoResolver [code]
  participant code_RbacGestionPerfilesRepository as RbacGestionPerfilesRepository [code]
  participant code_RbacUnidadTrabajo as RbacUnidadTrabajo [code]
  participant code_RbacSesionRepositorio as RbacSesionRepositorio [code]
  participant code_RbacErrorResponseFactory as RbacErrorResponseFactory [code]
  participant code_RbacGestionPerfilesService as RbacGestionPerfilesService [code]
  participant code_RbacImpactoGestionService as RbacImpactoGestionService [code]
  participant code_RbacRegistroComandoRepository as RbacRegistroComandoRepository [code]
  alt Camino autenticado sin fallos
  external_operador->>code_RbacAdministracionConsultasController: ConsultarDetallePerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
  code_RbacAdministracionConsultasController->>code_RbacAdministracionConsultasService: ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
  code_RbacAdministracionConsultasService->>code_RbacAdministracionContextoResolver: ResolverContextoAcreditadoAdministracionRbac(principal: System.Security.Claims.ClaimsPrincipal): MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto
  code_RbacAdministracionConsultasService->>code_RbacAdministracionConsultasService: ValidarFiltrosConsultaAdministrativaRbac(tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, f: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfil: string?, usuario: uint): void
  Note over code_RbacAdministracionConsultasService: Rama opcional con OperacionImpacto /  sin ella se conserva Repository de consulta SCRUM-504
  code_RbacAdministracionConsultasService->>code_RbacGestionPerfilesService: ConsultarRevisionImpactoPerfilRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, operacion: string, usuarioId: uint?, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<(MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacPerfilDto Perfil, MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacImpactoGestionDto Impacto)>
  code_RbacGestionPerfilesService->>code_RbacGestionPerfilesRepository: ConsultarRevisionImpactoGestionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, capacidad: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacRevisionGestion>
  code_RbacGestionPerfilesRepository->>code_RbacUnidadTrabajo: EjecutarTrabajoRbacConAutorizacionVigenteAsync<T>(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, capacidad: string, escritura: bool, trabajo: System.Func<MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, System.Threading.Tasks.Task<T>>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<T>
  code_RbacUnidadTrabajo->>code_RbacSesionRepositorio: ConsultarFilasRbacEnTransaccionAsync<T>(consulta: MiApp.Repository.DataAccess.QueryOptions, bloquear: bool = false): System.Threading.Tasks.Task<T[]>
  code_RbacGestionPerfilesRepository->>code_RbacGestionPerfilesRepository: LeerEstadoCompletoGestionRbacAsync(sesion: MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, bloquear: bool): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion>
  code_RbacGestionPerfilesRepository->>code_RbacImpactoGestionService: CalcularImpactoEfectivoGestionRbac(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, estado: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion): MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion
  Note over code_RbacGestionPerfilesRepository: Callback de revisión /  detalle e impacto del mismo snapshot, sin DML ni eventos
  code_RbacAdministracionConsultasService-->>code_RbacAdministracionConsultasController: Resultado público y RequestId actual [concept]
  code_RbacAdministracionConsultasController-->>external_operador: HTTP 200 y envelope compatible [external]
  else Fallo dentro del caso de uso
  Note over code_RbacErrorResponseFactory: Ante fallo se detiene el camino desde el último paso alcanzado /  nunca ejecutar lo posterior como si hubiera éxito
  code_RbacAdministracionConsultasService->>code_RbacErrorResponseFactory: CrearRespuestaErrorAdministrativoRbac(causa: System.Exception, requestId: string, durationMs: long, actorId: uint? = null): MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp
  Note over code_RbacAdministracionConsultasController: Éxito y error son salidas alternativas /  RequestId actual y diagnóstico seguro en Production
  code_RbacErrorResponseFactory-->>code_RbacAdministracionConsultasService: Diagnóstico público seguro [concept]
  code_RbacAdministracionConsultasService-->>code_RbacAdministracionConsultasController: Estado y envelope de error [concept]
  code_RbacAdministracionConsultasController-->>external_operador: HTTP de error y RequestId actual [external]
  end
```

Las llamadas rotuladas usan firmas compiladas exactas. Los callbacks indicados conservan la sesión y sus recursos prestados; las notas explican delegación, no métodos ficticios. La salida de error representa el último paso alcanzado y no una llamada adicional en éxito.

OperacionImpacto=asignar|revocar|activar|desactivar; UsuarioImpactoId positivo solo para asignar/revocar. Sin esos parámetros mantiene la consulta previa. meta.Metadata.Impacto añade Operacion, EstadoAnterior, EstadoActual previsto, HuellaImpacto, UsuariosAfectados y RequiereNuevoLogin. Detalle/conteos/impacto proceden del mismo snapshot y se acreditan ambas capacidades antes de consultar recursos.

El camino de llamadas parte de autenticación/binding aceptados; rechazos de JWT/policy/binding pueden finalizar en la frontera antes del controlador. La rama de error representa el último paso alcanzado dentro del caso de uso y excluye los pasos nominales posteriores.
