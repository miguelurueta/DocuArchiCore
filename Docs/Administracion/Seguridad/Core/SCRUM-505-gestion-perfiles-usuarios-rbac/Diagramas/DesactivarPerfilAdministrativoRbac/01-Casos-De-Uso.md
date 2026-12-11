# R15 — Caso de uso

Desactivar globalmente el perfil preservando relaciones y trazabilidad.

```mermaid
flowchart LR
  external_operador["Operador de Gestion [external]"]
  concept_intencion(["Desactivar globalmente el perfil preservando relaciones y trazabilidad. [concept]"])
  code_RbacGestionPerfilesController["RbacGestionPerfilesController [code]"]
  code_RbacGestionPerfilesService["RbacGestionPerfilesService [code]"]
  concept_resultado(["Resultado compatible o error controlado [concept]"])
  external_operador --> concept_intencion
  concept_intencion --> code_RbacGestionPerfilesController
  code_RbacGestionPerfilesController --> code_RbacGestionPerfilesService
  code_RbacGestionPerfilesService --> concept_resultado
```

Perfil reservado o propio del actor prohibido. No borra relaciones ni personas. Cuenta solo cambios efectivos considerando otros perfiles; no modifica los tokens emitidos. Estado ya inactivo con expectativas e impacto coincidentes admite no-op.

`DesactivarPerfilAdministrativoRbacAsync(perfilCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
`DesactivarPerfilAdministrativoRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
`EjecutarGestionPerfilOAsignacionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>`
