# R18 — Secuencia

`GET /api/administracion/seguridad/rbac/usuarios` — `BuscarUsuariosParaSeleccionAdministrativaRbacAsync`. Buscar personas del ámbito administrativo con identidad mínima, incluidas personas sin perfiles. No consulta un perfil concreto ni comprueba existencia de un recurso de ruta.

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
  external_operador->>code_controlador: BuscarUsuariosParaSeleccionAdministrativaRbacAsync(filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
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
  code_repositorio->>code_repositorio: ConstruirOpcionesConsultaAdministrativaRbac(c: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios): MiApp.Repository.DataAccess.QueryOptions
  Note over code_repositorio: remit_dest_interno con busqueda por ID/Login y estado de persona sin joins de membresia
  code_repositorio->>code_sesion: ConsultarFilasRbacEnTransaccionAsync<T>(consulta: MiApp.Repository.DataAccess.QueryOptions, bloquear: bool = false): System.Threading.Tasks.Task<T[]>
  code_sesion-->>code_repositorio: COUNT del mismo filtro [concept]
  code_repositorio->>code_sesion: ConsultarFilasRbacEnTransaccionAsync<T>(consulta: MiApp.Repository.DataAccess.QueryOptions, bloquear: bool = false): System.Threading.Tasks.Task<T[]>
  code_sesion-->>code_repositorio: Pagina ordenada del recurso [concept]
  alt Lectura completada
    code_repositorio-->>code_unidad: Pagina con total real [concept]
    code_unidad-->>code_repositorio: Commit de lectura confirmado y pagina [concept]
    code_repositorio-->>code_servicio: Modelos internos confirmados [concept]
    code_servicio-->>code_controlador: Mapeo a RbacUsuarioSeleccionDto[] y meta [concept]
    code_controlador-->>external_operador: HTTP 200 con envelope [external]
  else Fallo en el ultimo paso alcanzado
    Note over code_servicio: No se ejecutan los pasos posteriores al fallo, catch conserva su causa
  code_servicio->>code_errores: CrearRespuestaErrorAdministrativoRbac(causa: System.Exception, requestId: string, durationMs: long, actorId: uint? = null): MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp
    code_errores-->>code_servicio: Estado y diagnostico seguros [concept]
    code_servicio-->>code_controlador: Envelope de error [concept]
    code_controlador-->>external_operador: HTTP de error y RequestId [external]
  end
```

Buscar personas del ámbito administrativo con identidad mínima, incluidas personas sin perfiles. No consulta un perfil concreto ni comprueba existencia de un recurso de ruta.

La sesion reutiliza GetAllBeginTransAsync del motor Dapper existente. Conteo y pagina comparten conexion/snapshot; la unidad confirma antes del mapeo de DTO en Service. No hay escrituras de negocio ni comandos HTTP en este recorrido.

[Ficha de R18](../../Apis/R18-BuscarUsuariosParaSeleccionAdministrativaRbac.md). [Resumen de objetivos](../../03-Resumen-Funcional-Apis-Y-Funciones.md).


Alcance específico: Buscar literal por ID/login; orden Login, UsuarioId. Activo filtra Estado_Usuario=1. Incluye personas sin perfiles y no expone nombre personal, área, correo ni datos documentales.
