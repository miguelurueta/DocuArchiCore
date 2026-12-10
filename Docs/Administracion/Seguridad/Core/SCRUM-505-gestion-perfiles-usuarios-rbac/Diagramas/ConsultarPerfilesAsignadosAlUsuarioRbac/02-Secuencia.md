# R06 — Secuencia

Consultar un vínculo exacto usuario-perfil con su estado independiente y paginación compatible.

```mermaid
sequenceDiagram
  actor external_operador as Operador de Gestion [external]
  participant code_RbacAdministracionConsultasController as RbacAdministracionConsultasController [code]
  participant code_RbacAdministracionConsultasService as RbacAdministracionConsultasService [code]
  participant code_RbacAdministracionContextoResolver as RbacAdministracionContextoResolver [code]
  participant code_RbacAdministracionConsultasRepository as RbacAdministracionConsultasRepository [code]
  participant code_RbacUnidadTrabajo as RbacUnidadTrabajo [code]
  participant code_RbacSesionRepositorio as RbacSesionRepositorio [code]
  participant code_RbacErrorResponseFactory as RbacErrorResponseFactory [code]
  alt Camino autenticado sin fallos
  external_operador->>code_RbacAdministracionConsultasController: ConsultarPerfilesAsignadosAlUsuarioRbacAsync(usuarioId: uint, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
  code_RbacAdministracionConsultasController->>code_RbacAdministracionConsultasService: ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
  code_RbacAdministracionConsultasService->>code_RbacAdministracionContextoResolver: ResolverContextoAcreditadoAdministracionRbac(principal: System.Security.Claims.ClaimsPrincipal): MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto
  code_RbacAdministracionConsultasService->>code_RbacAdministracionConsultasService: ValidarFiltrosConsultaAdministrativaRbac(tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, f: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfil: string?, usuario: uint): void
  code_RbacAdministracionConsultasService->>code_RbacAdministracionConsultasRepository: ConsultarProyeccionAdministrativaRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>
  code_RbacAdministracionConsultasRepository->>code_RbacUnidadTrabajo: EjecutarTrabajoRbacConAutorizacionVigenteAsync<T>(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, capacidad: string, escritura: bool, trabajo: System.Func<MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, System.Threading.Tasks.Task<T>>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<T>
  code_RbacUnidadTrabajo->>code_RbacSesionRepositorio: ConsultarFilasRbacEnTransaccionAsync<T>(consulta: MiApp.Repository.DataAccess.QueryOptions, bloquear: bool = false): System.Threading.Tasks.Task<T[]>
  code_RbacAdministracionConsultasRepository->>code_RbacAdministracionConsultasRepository: ConsultarPaginaAdministrativaRbacConTotalAsync(sesion: MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>
  code_RbacAdministracionConsultasRepository->>code_RbacAdministracionConsultasRepository: ConstruirOpcionesConsultaAdministrativaRbac(c: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios): MiApp.Repository.DataAccess.QueryOptions
  Note over code_RbacAdministracionConsultasRepository: PerfilCodigo exacto parametrizado aplicado a COUNT y filas del mismo snapshot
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

PerfilCodigo opcional exacto y parametrizado se aplica a filas y Total. Sin filtros excluyentes, Total=0 demuestra ausencia al instante de lectura; una página vacía no. Activo del perfil, UsuarioActivo y RelacionActiva son independientes. No admite filtros exclusivos de auditoría y no sustituye expectativa transaccional.

El camino de llamadas parte de autenticación/binding aceptados; rechazos de JWT/policy/binding pueden finalizar en la frontera antes del controlador. La rama de error representa el último paso alcanzado dentro del caso de uso y excluye los pasos nominales posteriores.
