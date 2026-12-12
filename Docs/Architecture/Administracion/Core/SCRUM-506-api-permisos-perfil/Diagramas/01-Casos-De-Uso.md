# Casos de uso R10/R11

Políticas separadas y autorización viva. Flujos/alternativas/errores en el modelo de requerimientos.

```mermaid
flowchart TD
external_operador["Operador autenticado [external]"]
code_controller["RbacPermisosPerfilController [code]"]
code_service["RbacPermisosPerfilService [code]"]
concept_asignar["UC-506-01 Asignar o reactivar [concept]"]
concept_revocar["UC-506-02 Revocar [concept]"]
concept_resultado["Transicion, noop o replay [concept]"]
external_operador --> code_controller
code_controller --> code_service
code_service --> concept_asignar
code_service --> concept_revocar
concept_asignar --> concept_resultado
concept_revocar --> concept_resultado
```

Referencias de frontera:

AsignarPermisoAPerfilRbacAsync(perfilCodigo: string, permisoCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioPermisoPerfilDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
RevocarPermisoDePerfilRbacAsync(perfilCodigo: string, permisoCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioPermisoPerfilDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
