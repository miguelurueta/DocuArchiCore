# Modelo de requerimientos y casos de uso

Alcance: ocho consultas nuevas y soporte propio. Login/claims/menú son contexto preservado con regresión focal; el login real y motor 5.1 no se acreditan por este contrato documental.

## UC-01 GET /api/administracion/seguridad/rbac/perfiles

actors: Operador de Gestion autenticado con capacidad de consulta vigente.
preconditions: Ambito aislado acreditado y catalogo disponible; ADM_RBAC_CONSULTAR en JWT y en DB actual.
mainFlow: GET /api/administracion/seguridad/rbac/perfiles acredita contexto, autoriza dentro de la unidad y devuelve la proyeccion/pagina del recurso solicitado.
alternatives: Listado vacio conserva 200 y total real; estados inactivos y de enlace se exponen por separado. R07 conserva otras vias activas del mismo permiso.
errors: 400 parametros invalidos; 401 no autenticado; 403 autoridad ausente; 404 recurso inexistente cuando corresponde; 503 fuente/ambito indisponible; 500 inesperado controlado.
results: AppResponses conserva success/message/data/meta/errors y correlacion actual; auditoria distingue procedencia y correlacion historica sin motivo privado.

JWT Bearer y [Authorize] con ADM_RBAC_CONSULTAR; la unidad revalida persona/perfil/enlaces/permiso activos en el ambito acreditado antes de consultar recursos.
Binding MVC y atributos Range/StringLength/RegularExpression del filtro; ValidarFiltrosConsultaAdministrativaRbac comprueba offset, codigos, destinatario positivo y aplicabilidad. RbacFronteraStartupFilter normaliza 400/401/403 solo en RBAC.

- ConsultarCatalogoPerfilesRbacAsync(filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
- ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
- ConsultarProyeccionAdministrativaRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>
- EjecutarTrabajoRbacConAutorizacionVigenteAsync<T>(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, capacidad: string, escritura: bool, trabajo: System.Func<MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, System.Threading.Tasks.Task<T>>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<T>

## UC-02 GET /api/administracion/seguridad/rbac/permisos

actors: Operador de Gestion autenticado con capacidad de consulta vigente.
preconditions: Ambito aislado acreditado y catalogo disponible; ADM_RBAC_CONSULTAR en JWT y en DB actual.
mainFlow: GET /api/administracion/seguridad/rbac/permisos acredita contexto, autoriza dentro de la unidad y devuelve la proyeccion/pagina del recurso solicitado.
alternatives: Listado vacio conserva 200 y total real; estados inactivos y de enlace se exponen por separado. R07 conserva otras vias activas del mismo permiso.
errors: 400 parametros invalidos; 401 no autenticado; 403 autoridad ausente; 404 recurso inexistente cuando corresponde; 503 fuente/ambito indisponible; 500 inesperado controlado.
results: AppResponses conserva success/message/data/meta/errors y correlacion actual; auditoria distingue procedencia y correlacion historica sin motivo privado.

JWT Bearer y [Authorize] con ADM_RBAC_CONSULTAR; la unidad revalida persona/perfil/enlaces/permiso activos en el ambito acreditado antes de consultar recursos.
Binding MVC y atributos Range/StringLength/RegularExpression del filtro; ValidarFiltrosConsultaAdministrativaRbac comprueba offset, codigos, destinatario positivo y aplicabilidad. RbacFronteraStartupFilter normaliza 400/401/403 solo en RBAC.

- ConsultarCatalogoPermisosRbacAsync(filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
- ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
- ConsultarProyeccionAdministrativaRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>
- EjecutarTrabajoRbacConAutorizacionVigenteAsync<T>(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, capacidad: string, escritura: bool, trabajo: System.Func<MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, System.Threading.Tasks.Task<T>>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<T>

## UC-03 GET /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}

actors: Operador de Gestion autenticado con capacidad de consulta vigente.
preconditions: Ambito aislado acreditado y catalogo disponible; ADM_RBAC_CONSULTAR en JWT y en DB actual.
mainFlow: GET /api/administracion/seguridad/rbac/perfiles/{perfilCodigo} acredita contexto, autoriza dentro de la unidad y devuelve la proyeccion/pagina del recurso solicitado.
alternatives: Listado vacio conserva 200 y total real; estados inactivos y de enlace se exponen por separado. R07 conserva otras vias activas del mismo permiso.
errors: 400 parametros invalidos; 401 no autenticado; 403 autoridad ausente; 404 recurso inexistente cuando corresponde; 503 fuente/ambito indisponible; 500 inesperado controlado.
results: AppResponses conserva success/message/data/meta/errors y correlacion actual; auditoria distingue procedencia y correlacion historica sin motivo privado.

JWT Bearer y [Authorize] con ADM_RBAC_CONSULTAR; la unidad revalida persona/perfil/enlaces/permiso activos en el ambito acreditado antes de consultar recursos.
Binding MVC y atributos Range/StringLength/RegularExpression del filtro; ValidarFiltrosConsultaAdministrativaRbac comprueba offset, codigos, destinatario positivo y aplicabilidad. RbacFronteraStartupFilter normaliza 400/401/403 solo en RBAC.

- ConsultarDetallePerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
- ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
- ConsultarProyeccionAdministrativaRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>
- EjecutarTrabajoRbacConAutorizacionVigenteAsync<T>(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, capacidad: string, escritura: bool, trabajo: System.Func<MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, System.Threading.Tasks.Task<T>>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<T>

## UC-04 GET /api/administracion/seguridad/rbac/auditoria

actors: Operador de Gestion autenticado con capacidad de consulta vigente.
preconditions: Ambito aislado acreditado y catalogo disponible; ADM_RBAC_AUDITORIA_CONSULTAR en JWT y en DB actual.
mainFlow: GET /api/administracion/seguridad/rbac/auditoria acredita contexto, autoriza dentro de la unidad y devuelve la proyeccion/pagina del recurso solicitado.
alternatives: Listado vacio conserva 200 y total real; estados inactivos y de enlace se exponen por separado. R07 conserva otras vias activas del mismo permiso.
errors: 400 parametros invalidos; 401 no autenticado; 403 autoridad ausente; 404 recurso inexistente cuando corresponde; 503 fuente/ambito indisponible; 500 inesperado controlado.
results: AppResponses conserva success/message/data/meta/errors y correlacion actual; auditoria distingue procedencia y correlacion historica sin motivo privado.

JWT Bearer y [Authorize] con ADM_RBAC_AUDITORIA_CONSULTAR; la unidad revalida persona/perfil/enlaces/permiso activos en el ambito acreditado antes de consultar recursos.
Binding MVC y atributos Range/StringLength/RegularExpression del filtro; ValidarFiltrosConsultaAdministrativaRbac comprueba offset, codigos, destinatario positivo y aplicabilidad. RbacFronteraStartupFilter normaliza 400/401/403 solo en RBAC.

- ConsultarEventosAuditoriaRbacAsync(filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
- ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
- ConsultarProyeccionAdministrativaRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>
- EjecutarTrabajoRbacConAutorizacionVigenteAsync<T>(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, capacidad: string, escritura: bool, trabajo: System.Func<MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, System.Threading.Tasks.Task<T>>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<T>

## UC-05 GET /api/administracion/seguridad/rbac/usuarios/{usuarioId}/perfiles

actors: Operador de Gestion autenticado con capacidad de consulta vigente.
preconditions: Ambito aislado acreditado y catalogo disponible; ADM_RBAC_CONSULTAR en JWT y en DB actual.
mainFlow: GET /api/administracion/seguridad/rbac/usuarios/{usuarioId}/perfiles acredita contexto, autoriza dentro de la unidad y devuelve la proyeccion/pagina del recurso solicitado.
alternatives: Listado vacio conserva 200 y total real; estados inactivos y de enlace se exponen por separado. R07 conserva otras vias activas del mismo permiso.
errors: 400 parametros invalidos; 401 no autenticado; 403 autoridad ausente; 404 recurso inexistente cuando corresponde; 503 fuente/ambito indisponible; 500 inesperado controlado.
results: AppResponses conserva success/message/data/meta/errors y correlacion actual; auditoria distingue procedencia y correlacion historica sin motivo privado.

JWT Bearer y [Authorize] con ADM_RBAC_CONSULTAR; la unidad revalida persona/perfil/enlaces/permiso activos en el ambito acreditado antes de consultar recursos.
Binding MVC y atributos Range/StringLength/RegularExpression del filtro; ValidarFiltrosConsultaAdministrativaRbac comprueba offset, codigos, destinatario positivo y aplicabilidad. RbacFronteraStartupFilter normaliza 400/401/403 solo en RBAC.

- ConsultarPerfilesAsignadosAlUsuarioRbacAsync(usuarioId: uint, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
- ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
- ConsultarProyeccionAdministrativaRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>
- EjecutarTrabajoRbacConAutorizacionVigenteAsync<T>(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, capacidad: string, escritura: bool, trabajo: System.Func<MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, System.Threading.Tasks.Task<T>>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<T>

## UC-06 GET /api/administracion/seguridad/rbac/usuarios/{usuarioId}/permisos-efectivos

actors: Operador de Gestion autenticado con capacidad de consulta vigente.
preconditions: Ambito aislado acreditado y catalogo disponible; ADM_RBAC_CONSULTAR en JWT y en DB actual.
mainFlow: GET /api/administracion/seguridad/rbac/usuarios/{usuarioId}/permisos-efectivos acredita contexto, autoriza dentro de la unidad y devuelve la proyeccion/pagina del recurso solicitado.
alternatives: Listado vacio conserva 200 y total real; estados inactivos y de enlace se exponen por separado. R07 conserva otras vias activas del mismo permiso.
errors: 400 parametros invalidos; 401 no autenticado; 403 autoridad ausente; 404 recurso inexistente cuando corresponde; 503 fuente/ambito indisponible; 500 inesperado controlado.
results: AppResponses conserva success/message/data/meta/errors y correlacion actual; auditoria distingue procedencia y correlacion historica sin motivo privado.

JWT Bearer y [Authorize] con ADM_RBAC_CONSULTAR; la unidad revalida persona/perfil/enlaces/permiso activos en el ambito acreditado antes de consultar recursos.
Binding MVC y atributos Range/StringLength/RegularExpression del filtro; ValidarFiltrosConsultaAdministrativaRbac comprueba offset, codigos, destinatario positivo y aplicabilidad. RbacFronteraStartupFilter normaliza 400/401/403 solo en RBAC.

- ConsultarPermisosAdministrativosEfectivosUsuarioAsync(usuarioId: uint, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
- ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
- ConsultarProyeccionAdministrativaRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>
- EjecutarTrabajoRbacConAutorizacionVigenteAsync<T>(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, capacidad: string, escritura: bool, trabajo: System.Func<MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, System.Threading.Tasks.Task<T>>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<T>

## UC-07 GET /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/permisos

actors: Operador de Gestion autenticado con capacidad de consulta vigente.
preconditions: Ambito aislado acreditado y catalogo disponible; ADM_RBAC_CONSULTAR en JWT y en DB actual.
mainFlow: GET /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/permisos acredita contexto, autoriza dentro de la unidad y devuelve la proyeccion/pagina del recurso solicitado.
alternatives: Listado vacio conserva 200 y total real; estados inactivos y de enlace se exponen por separado. R07 conserva otras vias activas del mismo permiso.
errors: 400 parametros invalidos; 401 no autenticado; 403 autoridad ausente; 404 recurso inexistente cuando corresponde; 503 fuente/ambito indisponible; 500 inesperado controlado.
results: AppResponses conserva success/message/data/meta/errors y correlacion actual; auditoria distingue procedencia y correlacion historica sin motivo privado.

JWT Bearer y [Authorize] con ADM_RBAC_CONSULTAR; la unidad revalida persona/perfil/enlaces/permiso activos en el ambito acreditado antes de consultar recursos.
Binding MVC y atributos Range/StringLength/RegularExpression del filtro; ValidarFiltrosConsultaAdministrativaRbac comprueba offset, codigos, destinatario positivo y aplicabilidad. RbacFronteraStartupFilter normaliza 400/401/403 solo en RBAC.

- ConsultarPermisosAsignadosAlPerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
- ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
- ConsultarProyeccionAdministrativaRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>
- EjecutarTrabajoRbacConAutorizacionVigenteAsync<T>(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, capacidad: string, escritura: bool, trabajo: System.Func<MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, System.Threading.Tasks.Task<T>>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<T>

## UC-08 GET /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/usuarios

actors: Operador de Gestion autenticado con capacidad de consulta vigente.
preconditions: Ambito aislado acreditado y catalogo disponible; ADM_RBAC_CONSULTAR en JWT y en DB actual.
mainFlow: GET /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/usuarios acredita contexto, autoriza dentro de la unidad y devuelve la proyeccion/pagina del recurso solicitado.
alternatives: Listado vacio conserva 200 y total real; estados inactivos y de enlace se exponen por separado. R07 conserva otras vias activas del mismo permiso.
errors: 400 parametros invalidos; 401 no autenticado; 403 autoridad ausente; 404 recurso inexistente cuando corresponde; 503 fuente/ambito indisponible; 500 inesperado controlado.
results: AppResponses conserva success/message/data/meta/errors y correlacion actual; auditoria distingue procedencia y correlacion historica sin motivo privado.

JWT Bearer y [Authorize] con ADM_RBAC_CONSULTAR; la unidad revalida persona/perfil/enlaces/permiso activos en el ambito acreditado antes de consultar recursos.
Binding MVC y atributos Range/StringLength/RegularExpression del filtro; ValidarFiltrosConsultaAdministrativaRbac comprueba offset, codigos, destinatario positivo y aplicabilidad. RbacFronteraStartupFilter normaliza 400/401/403 solo en RBAC.

- ConsultarUsuariosVinculadosAlPerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
- ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
- ConsultarProyeccionAdministrativaRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>
- EjecutarTrabajoRbacConAutorizacionVigenteAsync<T>(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, capacidad: string, escritura: bool, trabajo: System.Func<MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, System.Threading.Tasks.Task<T>>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<T>

## UC-09 — Ampliación backend

actors: Operador de Gestion autenticado con capacidad de consulta vigente.

preconditions: Ambito aislado acreditado y catalogo disponible; ADM_RBAC_AUDITORIA_CONSULTAR en JWT y en DB actual.

mainFlow: GET /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/catalogo-permisos acredita contexto, reautoriza y devuelve página y Total del snapshot. EstadoAsignacion: activo/inactivo/ausente/sin_asignar. sin_asignar incluye ausente e inactivo; Activo filtra el permiso. RelacionActiva no se acepta como filtro. Perfil inactivo conserva su catálogo; ausencia de vínculo devuelve RelacionActiva/AsignadoEn/AsignadoPor null.

alternatives: Vacío válido conserva 200/Total. Perfil inexistente produce 404 después de autorizar solo en R17. R18 puede incluir personas sin membresía.

errors: 400 parametros invalidos; 401 no autenticado; 403 autoridad ausente; 404 recurso inexistente cuando corresponde; 503 fuente/ambito indisponible; 500 inesperado controlado.

results: AppResponses conserva success/message/data/meta/errors y correlacion actual; auditoria distingue procedencia y correlacion historica sin motivo privado.

Símbolos:
- ConsultarCatalogoPermisosContextualizadoAlPerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
- ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
- ConsultarProyeccionAdministrativaRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>
- EjecutarTrabajoRbacConAutorizacionVigenteAsync<T>(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, capacidad: string, escritura: bool, trabajo: System.Func<MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, System.Threading.Tasks.Task<T>>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<T>

## UC-10 — Ampliación backend

actors: Operador de Gestion autenticado con capacidad de consulta vigente.

preconditions: Ambito aislado acreditado y catalogo disponible; ADM_RBAC_CONSULTAR en JWT y en DB actual.

mainFlow: GET /api/administracion/seguridad/rbac/usuarios acredita contexto, reautoriza y devuelve página y Total del snapshot. Buscar literal por ID/login; orden Login, UsuarioId. Activo filtra Estado_Usuario=1. Incluye personas sin perfiles y no expone nombre personal, área, correo ni datos documentales.

alternatives: Vacío válido conserva 200/Total. Perfil inexistente produce 404 después de autorizar solo en R17. R18 puede incluir personas sin membresía.

errors: 400 parametros invalidos; 401 no autenticado; 403 autoridad ausente; 404 recurso inexistente cuando corresponde; 503 fuente/ambito indisponible; 500 inesperado controlado.

results: AppResponses conserva success/message/data/meta/errors y correlacion actual; auditoria distingue procedencia y correlacion historica sin motivo privado.

Símbolos:
- BuscarUsuariosParaSeleccionAdministrativaRbacAsync(filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
- ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
- ConsultarProyeccionAdministrativaRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>
- EjecutarTrabajoRbacConAutorizacionVigenteAsync<T>(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, capacidad: string, escritura: bool, trabajo: System.Func<MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, System.Threading.Tasks.Task<T>>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<T>
