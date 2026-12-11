# Vista general SCRUM-505

Resumen basado en el recorrido de R08; las ocho rutas tienen sus cuatro vistas propias en carpetas por nombre de API.

# R08 — Caso de uso

Asignar o reactivar explícitamente el perfil a un tercero, conservando sus otros perfiles.

```mermaid
flowchart LR
  external_operador["Operador de Gestion [external]"]
  concept_intencion(["Asignar o reactivar explícitamente el perfil a un tercero, conservando sus otros perfiles. [concept]"])
  code_RbacGestionPerfilesController["RbacGestionPerfilesController [code]"]
  code_RbacGestionPerfilesService["RbacGestionPerfilesService [code]"]
  concept_resultado(["Resultado compatible o error controlado [concept]"])
  external_operador --> concept_intencion
  concept_intencion --> code_RbacGestionPerfilesController
  code_RbacGestionPerfilesController --> code_RbacGestionPerfilesService
  code_RbacGestionPerfilesService --> concept_resultado
```

Persona y perfil activos; autoconcesión y perfil reservado prohibidos. Revisar todo contenido delegable. Reactivar limpia revocado_por/en y registra asignado_por/en del actor/UTC actuales; un no-op no reescribe la fila.

`AsignarPerfilAUsuarioGestionRbacAsync(perfilCodigo: string, usuarioId: uint, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
`AsignarPerfilAUsuarioGestionRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, usuarioId: uint, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>`
`EjecutarGestionPerfilOAsignacionRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, revisar: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoGestion, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacImpactoGestion>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>`
