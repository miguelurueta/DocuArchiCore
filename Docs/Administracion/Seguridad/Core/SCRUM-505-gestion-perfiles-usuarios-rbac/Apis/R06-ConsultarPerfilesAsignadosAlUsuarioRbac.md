# R06 — Consultar un vínculo exacto usuario-perfil con su estado independiente y paginación compatible.

`GET /api/administracion/seguridad/rbac/usuarios/{usuarioId}/perfiles`

Capacidad: `ADM_RBAC_CONSULTAR`. Actor y ámbito se acreditan en servidor.

PerfilCodigo opcional exacto y parametrizado se aplica a filas y Total. Sin filtros excluyentes, Total=0 demuestra ausencia al instante de lectura; una página vacía no. Activo del perfil, UsuarioActivo y RelacionActiva son independientes. No admite filtros exclusivos de auditoría y no sustituye expectativa transaccional.

La ampliación es opcional y preserva envelope/casing y el contrato sin parámetros nuevos. La consulta no produce eventos ni DML.

400 intención/filtros inválidos; 401 no autenticado; 403 capacidad/delegación prohibida; 404 recurso ausente después de autorizar; 409 expectativa/huella/clave en conflicto; 503 dependencia o confirmación incierta; 500 causa no clasificada controlada.

- [Caso de uso](../Diagramas/ConsultarPerfilesAsignadosAlUsuarioRbac/01-Casos-De-Uso.md)
- [Secuencia](../Diagramas/ConsultarPerfilesAsignadosAlUsuarioRbac/02-Secuencia.md)
- [Estados](../Diagramas/ConsultarPerfilesAsignadosAlUsuarioRbac/03-Estados.md)
- [Clases](../Diagramas/ConsultarPerfilesAsignadosAlUsuarioRbac/04-Clases.md)

Caso `UC-08`; origen RQ-05 y D-01..D-08.

`ConsultarPerfilesAsignadosAlUsuarioRbacAsync(usuarioId: uint, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
`ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
`ConsultarProyeccionAdministrativaRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>`
