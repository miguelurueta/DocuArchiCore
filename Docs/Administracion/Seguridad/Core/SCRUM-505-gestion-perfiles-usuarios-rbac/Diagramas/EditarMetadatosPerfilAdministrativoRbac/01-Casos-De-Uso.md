# R13 — Caso de uso

Editar únicamente nombre y descripción con comprobación del estado y de los valores anteriores.

```mermaid
flowchart LR
  external_operador["Operador de Gestion [external]"]
  concept_intencion(["Editar únicamente nombre y descripción con comprobación del estado y de los valores anteriores. [concept]"])
  code_RbacGestionPerfilesController["RbacGestionPerfilesController [code]"]
  code_RbacGestionPerfilesService["RbacGestionPerfilesService [code]"]
  concept_resultado(["Resultado compatible o error controlado [concept]"])
  external_operador --> concept_intencion
  concept_intencion --> code_RbacGestionPerfilesController
  code_RbacGestionPerfilesController --> code_RbacGestionPerfilesService
  code_RbacGestionPerfilesService --> concept_resultado
```

NombreEsperado y DescripcionEsperada son explícitos; null difiere de vacío. No edita código, estado, miembros ni permisos. Perfil reservado o propio del actor, 403. Igualdad de valores y expectativas permite no-op.

`EditarMetadatosPerfilAdministrativoRbacAsync(perfilCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEditarPerfilDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
`EditarMetadatosPerfilAdministrativoRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacEditarPerfilDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
`EjecutarGestionPerfilOAsignacionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>`
