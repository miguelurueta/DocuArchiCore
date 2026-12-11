# R06 — Caso de uso

Consultar un vínculo exacto usuario-perfil con su estado independiente y paginación compatible.

```mermaid
flowchart LR
  external_operador["Operador de Gestion [external]"]
  concept_intencion(["Consultar un vínculo exacto usuario-perfil con su estado independiente y paginación compatible. [concept]"])
  code_RbacAdministracionConsultasController["RbacAdministracionConsultasController [code]"]
  code_RbacAdministracionConsultasService["RbacAdministracionConsultasService [code]"]
  concept_resultado(["Resultado compatible o error controlado [concept]"])
  external_operador --> concept_intencion
  concept_intencion --> code_RbacAdministracionConsultasController
  code_RbacAdministracionConsultasController --> code_RbacAdministracionConsultasService
  code_RbacAdministracionConsultasService --> concept_resultado
```

PerfilCodigo opcional exacto y parametrizado se aplica a filas y Total. Sin filtros excluyentes, Total=0 demuestra ausencia al instante de lectura; una página vacía no. Activo del perfil, UsuarioActivo y RelacionActiva son independientes. No admite filtros exclusivos de auditoría y no sustituye expectativa transaccional.

`ConsultarPerfilesAsignadosAlUsuarioRbacAsync(usuarioId: uint, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
`ConsultarProyeccionAdministrativaRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, tipo: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaTipo, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, perfilCodigo: string?, usuarioId: uint, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
`ConsultarProyeccionAdministrativaRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, criterios: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaCriterios, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacConsultaPagina>`
