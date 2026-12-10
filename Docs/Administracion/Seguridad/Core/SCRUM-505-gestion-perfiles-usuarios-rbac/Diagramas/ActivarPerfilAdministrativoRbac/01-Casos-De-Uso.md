# R14 — Caso de uso

Activar un perfil revisando el contenido y las relaciones que recuperarían efecto.

```mermaid
flowchart LR
  external_operador["Operador de Gestion [external]"]
  concept_intencion(["Activar un perfil revisando el contenido y las relaciones que recuperarían efecto. [concept]"])
  code_RbacGestionPerfilesController["RbacGestionPerfilesController [code]"]
  code_RbacGestionPerfilesService["RbacGestionPerfilesService [code]"]
  concept_resultado(["Resultado compatible o error controlado [concept]"])
  external_operador --> concept_intencion
  concept_intencion --> code_RbacGestionPerfilesController
  code_RbacGestionPerfilesController --> code_RbacGestionPerfilesService
  code_RbacGestionPerfilesService --> concept_resultado
```

Perfil reservado o propio del actor prohibido. Revisa todos los permisos enlazados activos contra delegabilidad, incluso enlaces que no están en una página. Conserva las relaciones; actor y UTC actualizan auditoría del perfil solo ante cambio.

`ActivarPerfilAdministrativoRbacAsync(perfilCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
`ActivarPerfilAdministrativoRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
`EjecutarGestionPerfilOAsignacionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>`
