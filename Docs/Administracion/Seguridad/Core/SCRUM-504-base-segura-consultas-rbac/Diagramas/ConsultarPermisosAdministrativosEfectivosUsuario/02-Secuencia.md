# R07 — Secuencia

`GET /api/administracion/seguridad/rbac/usuarios/{usuarioId}/permisos-efectivos` — `ConsultarPermisosAdministrativosEfectivosUsuarioAsync`. Explicar el acceso administrativo efectivo de una persona mediante la unión de todos sus perfiles activos y sus vías de concesión.

Se muestra el camino nominal y la salida de error desde el ultimo paso alcanzado. Un fallo de contexto/filtros/autoridad/recurso impide ejecutar los pasos siguientes; no todas las llamadas se ejecutan en ese caso. JWT/Authorize pueden rechazar antes de entrar a la accion; el model binding puede rechazar con 400 antes de la accion y la frontera RBAC normaliza esas respuestas.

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
  external_operador->>code_controlador: ConsultarPermisosAdministrativosEfectivosUsuarioAsync(usuarioId: uint, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
  code_controlador->>code_controlador: ResponderConsultaAdministrativaRbacAsync(tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
  code_controlador->>code_servicio: ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
  code_servicio->>code_contexto: ResolverContextoAcreditadoAdministracionRbac(principal: System.Security.Claims.ClaimsPrincipal): MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto
  code_contexto-->>code_servicio: Contexto acreditado del actor [concept]
  code_servicio->>code_servicio: ValidarFiltrosConsultaAdministrativaRbac(tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, f: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfil: string?, usuario: uint): void
  code_servicio->>code_repositorio: ConsultarProyeccionAdministrativaRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>
  code_repositorio->>code_unidad: EjecutarTrabajoRbacConAutorizacionVigenteAsync<T>(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, capacidad: string, escritura: bool, trabajo: System.Func<MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, System.Threading.Tasks.Task<T>>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<T>
  Note over code_unidad: RepeatableRead, escritura=false, capacidad ADM_RBAC_CONSULTAR
  code_unidad->>code_sesion: ConsultarFilasRbacEnTransaccionAsync<T>(consulta: MiApp.Repository.DataAccess.QueryOptions, bloquear: bool = false): System.Threading.Tasks.Task<T[]>
  code_sesion-->>code_unidad: Autoridad vigente o rechazo antes del recurso [concept]
  code_unidad->>code_repositorio: ConsultarPaginaAdministrativaRbacConTotalAsync(sesion: MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>
  code_repositorio->>code_repositorio: ExigirExistenciaRecursoAdministrativoRbacAsync(sesion: MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, tabla: string, columna: string, condicion: string, identidad: object): System.Threading.Tasks.Task
  code_repositorio->>code_sesion: ConsultarFilasRbacEnTransaccionAsync<T>(consulta: MiApp.Repository.DataAccess.QueryOptions, bloquear: bool = false): System.Threading.Tasks.Task<T[]>
  Note over code_repositorio: Verificar usuario existente, si falta, propagar 404 y detener lectura
  code_repositorio->>code_repositorio: ConstruirOpcionesConsultaAdministrativaRbac(c: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios): MiApp.Repository.DataAccess.QueryOptions
  Note over code_repositorio: adm_perfil_permiso + adm_perfil + adm_permiso + adm_usuario_perfil + remit_dest_interno
  code_repositorio->>code_sesion: ConsultarFilasRbacEnTransaccionAsync<T>(consulta: MiApp.Repository.DataAccess.QueryOptions, bloquear: bool = false): System.Threading.Tasks.Task<T[]>
  code_sesion-->>code_repositorio: COUNT del mismo filtro [concept]
  code_repositorio->>code_sesion: ConsultarFilasRbacEnTransaccionAsync<T>(consulta: MiApp.Repository.DataAccess.QueryOptions, bloquear: bool = false): System.Threading.Tasks.Task<T[]>
  code_sesion-->>code_repositorio: Pagina ordenada del recurso [concept]
  Note over code_repositorio: Permisos distintos primero, consultar todos los perfiles activos de origen de esta pagina
  code_repositorio->>code_sesion: ConsultarFilasRbacEnTransaccionAsync<T>(consulta: MiApp.Repository.DataAccess.QueryOptions, bloquear: bool = false): System.Threading.Tasks.Task<T[]>
  code_sesion-->>code_repositorio: Origenes completos y sin duplicados [concept]
  alt Lectura completada
    code_repositorio-->>code_unidad: Pagina con total real [concept]
    code_unidad-->>code_repositorio: Commit de lectura confirmado y pagina [concept]
    code_repositorio-->>code_servicio: Modelos internos confirmados [concept]
    code_servicio-->>code_controlador: Mapeo a RbacPermisoEfectivoDto[] y meta [concept]
    code_controlador-->>external_operador: HTTP 200 con envelope [external]
  else Fallo en el ultimo paso alcanzado
    Note over code_servicio: No se ejecutan los pasos posteriores al fallo, catch conserva su causa
  code_servicio->>code_errores: CrearRespuestaErrorAdministrativoRbac(causa: System.Exception, requestId: string, durationMs: long, actorId: uint? = null): MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp
    code_errores-->>code_servicio: Estado y diagnostico seguros [concept]
    code_servicio-->>code_controlador: Envelope de error [concept]
    code_controlador-->>external_operador: HTTP de error y RequestId [external]
  end
```

Cuenta permisos distintos, pagina primero esos permisos y carga después todos los orígenes de la página. Filtra códigos ADM_. No genera JWT ni cambia permisos del actor.

La sesion reutiliza GetAllBeginTransAsync del motor Dapper existente. Conteo y pagina comparten conexion/snapshot; la unidad confirma antes del mapeo de DTO en Service. No hay escrituras de negocio ni comandos HTTP en este recorrido.

[Ficha de R07](../../Apis/R07-Consultar-Permisos-Efectivos-Usuario.md). [Resumen de objetivos](../../03-Resumen-Funcional-Apis-Y-Funciones.md).
