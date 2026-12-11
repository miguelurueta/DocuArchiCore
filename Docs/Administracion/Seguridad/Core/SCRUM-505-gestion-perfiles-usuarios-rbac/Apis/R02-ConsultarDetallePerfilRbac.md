# R02 — Conservar el detalle existente y añadir revisión opcional del impacto en la misma lectura autorizada.

`GET /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}`

Capacidad: `ADM_RBAC_CONSULTAR + capacidad de la operación cuando se revisa impacto`. Actor y ámbito se acreditan en servidor.

OperacionImpacto=asignar|revocar|activar|desactivar; UsuarioImpactoId positivo solo para asignar/revocar. Sin esos parámetros mantiene la consulta previa. meta.Metadata.Impacto añade Operacion, EstadoAnterior, EstadoActual previsto, HuellaImpacto, UsuariosAfectados y RequiereNuevoLogin. Detalle/conteos/impacto proceden del mismo snapshot y se acreditan ambas capacidades antes de consultar recursos.

La ampliación es opcional y preserva envelope/casing y el contrato sin parámetros nuevos. La consulta no produce eventos ni DML.

400 intención/filtros inválidos; 401 no autenticado; 403 capacidad/delegación prohibida; 404 recurso ausente después de autorizar; 409 expectativa/huella/clave en conflicto; 503 dependencia o confirmación incierta; 500 causa no clasificada controlada.

- [Caso de uso](../Diagramas/ConsultarDetallePerfilRbac/01-Casos-De-Uso.md)
- [Secuencia](../Diagramas/ConsultarDetallePerfilRbac/02-Secuencia.md)
- [Estados](../Diagramas/ConsultarDetallePerfilRbac/03-Estados.md)
- [Clases](../Diagramas/ConsultarDetallePerfilRbac/04-Clases.md)

Caso `UC-07`; origen RQ-03 y D-01..D-08.

`ConsultarDetallePerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
`ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
`ConsultarRevisionImpactoGestionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, capacidad: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacRevisionGestion>`
