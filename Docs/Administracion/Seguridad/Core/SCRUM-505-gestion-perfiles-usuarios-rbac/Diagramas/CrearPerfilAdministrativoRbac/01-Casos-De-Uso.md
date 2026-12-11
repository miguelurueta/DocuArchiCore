# R12 — Caso de uso

Crear un perfil con código único, vacío e inactivo, con auditoría atómica.

```mermaid
flowchart LR
  external_operador["Operador de Gestion [external]"]
  concept_intencion(["Crear un perfil con código único, vacío e inactivo, con auditoría atómica. [concept]"])
  code_RbacGestionPerfilesController["RbacGestionPerfilesController [code]"]
  code_RbacGestionPerfilesService["RbacGestionPerfilesService [code]"]
  concept_resultado(["Resultado compatible o error controlado [concept]"])
  external_operador --> concept_intencion
  concept_intencion --> code_RbacGestionPerfilesController
  code_RbacGestionPerfilesController --> code_RbacGestionPerfilesService
  code_RbacGestionPerfilesService --> concept_resultado
```

Exige EstadoEsperado=ausente, Codigo/Nombre/Descripcion explícitos y motivo. Codigo canónico mayúsculo e inmutable; duplicado o equivalente por collation produce 409. No concede permisos ni crea membresías. HTTP 201 también en replay.

`CrearPerfilAdministrativoRbacAsync(solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCrearPerfilDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
`CrearPerfilAdministrativoRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCrearPerfilDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
`EjecutarGestionPerfilOAsignacionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>`
