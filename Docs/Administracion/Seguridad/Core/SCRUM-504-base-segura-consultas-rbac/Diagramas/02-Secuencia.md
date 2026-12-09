# Secuencia representativa R01

Destinos concretos resueltos por DI; las firmas proceden de Roslyn. El callback del repositorio se ejecuta después de acreditar autoridad. Retornos de negocio se clasifican como conceptos, sin inventar llamadas C#.

```mermaid
sequenceDiagram
  actor external_operador as Operador autenticado [external]
  participant code_controlador as RbacAdministracionConsultasController [code]
  participant code_servicio as RbacAdministracionConsultasService [code]
  participant code_contexto as RbacAdministracionContextoResolver [code]
  participant code_repositorio as RbacAdministracionConsultasRepository [code]
  participant code_unidad as RbacUnidadTrabajo [code]
  participant code_sesion as RbacSesionRepositorio [code]
  participant code_errores as RbacErrorResponseFactory [code]
  external_operador->>code_controlador: ConsultarCatalogoPerfilesRbacAsync(filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
  code_controlador->>code_controlador: ResponderConsultaAdministrativaRbacAsync(tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
  code_controlador->>code_servicio: ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
  code_servicio->>code_contexto: ResolverContextoAcreditadoAdministracionRbac(principal: System.Security.Claims.ClaimsPrincipal): MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto
  code_contexto-->>code_servicio: Contexto acreditado [concept]
  code_servicio->>code_repositorio: ConsultarProyeccionAdministrativaRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>
  code_repositorio->>code_unidad: EjecutarTrabajoRbacConAutorizacionVigenteAsync<T>(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, capacidad: string, escritura: bool, trabajo: System.Func<MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, System.Threading.Tasks.Task<T>>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<T>
  code_unidad->>code_sesion: ConsultarFilasRbacEnTransaccionAsync<T>(consulta: MiApp.Repository.DataAccess.QueryOptions, bloquear: bool = false): System.Threading.Tasks.Task<T[]>
  code_unidad->>code_repositorio: ConsultarPaginaAdministrativaRbacConTotalAsync(sesion: MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>
  code_repositorio->>code_repositorio: ConstruirOpcionesConsultaAdministrativaRbac(c: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios): MiApp.Repository.DataAccess.QueryOptions
  code_repositorio->>code_sesion: ConsultarFilasRbacEnTransaccionAsync<T>(consulta: MiApp.Repository.DataAccess.QueryOptions, bloquear: bool = false): System.Threading.Tasks.Task<T[]>
  alt Consulta disponible
    code_repositorio-->>code_servicio: Pagina con total real [concept]
    code_servicio-->>code_controlador: Contrato mapeado [concept]
    code_controlador-->>external_operador: HTTP 200 con envelope [external]
  else Fallo de la unidad
  code_servicio->>code_errores: CrearRespuestaErrorAdministrativoRbac(causa: System.Exception, requestId: string, durationMs: long, actorId: uint? = null): MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp
    code_errores-->>code_controlador: Diagnostico controlado y correlacion [concept]
    code_controlador-->>external_operador: Estado HTTP propio del error [external]
  end
```
