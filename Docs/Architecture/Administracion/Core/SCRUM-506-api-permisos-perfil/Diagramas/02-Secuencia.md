# Secuencia de ambas operaciones

Firmas exactas. DI resuelve puertos a implementaciones. La decisión es un callback puro. Los pasos finales solo pertenecen a la rama exitosa; cualquier excepción corta y revierte, nunca continúa hacia commit.

```mermaid
sequenceDiagram
actor external_operador as Operador autenticado [external]
participant code_controller as RbacPermisosPerfilController [code]
participant code_service as RbacPermisosPerfilService [code]
participant code_repo as RbacPermisosPerfilRepository [code]
participant code_sesion as RbacSesionRepositorio [code]
participant external_registro as Registro y unidad compartidos [external]
alt R10
external_operador->>code_controller: AsignarPermisoAPerfilRbacAsync(perfilCodigo: string, permisoCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioPermisoPerfilDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
code_controller->>code_controller: ResponderCambioPermisoPerfilRbacAsync(ejecutar: System.Func<System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>>): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
code_controller->>code_service: AsignarPermisoAPerfilRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, permisoCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioPermisoPerfilDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
else R11
external_operador->>code_controller: RevocarPermisoDePerfilRbacAsync(perfilCodigo: string, permisoCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioPermisoPerfilDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
code_controller->>code_controller: ResponderCambioPermisoPerfilRbacAsync(ejecutar: System.Func<System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>>): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
code_controller->>code_service: RevocarPermisoDePerfilRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, permisoCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioPermisoPerfilDto, clave: string?, requestId: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
end
code_service->>code_service: EjecutarCambioPermisoPerfilRbacAsync(principal: System.Security.Claims.ClaimsPrincipal, perfilCodigo: string, permisoCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioPermisoPerfilDto, clave: string?, requestId: string, operacion: string, capacidad: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Administracion.Seguridad.Rbac.RbacRespuestaHttp>
code_service->>code_service: ValidarIntencionPermisoPerfilRbac(perfilCodigo: string, permisoCodigo: string, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioPermisoPerfilDto, clave: string?, operacion: string): MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido
Note over code_service: Error de identidad, ambito o validacion termina aqui, sin invocar el siguiente paso
code_service->>code_repo: EjecutarCambioPermisoPerfilRbacAsync(contexto: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacAdministracionContexto, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, requestId: string, decidir: System.Func<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoPermisoPerfil, MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacResultadoComando>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoConfirmado>
code_repo->>external_registro: [external] Reautorizar y resolver key bajo cerrojo
alt replay autorizado
external_registro-->>code_repo: [concept] Resultado durable sin callback
else intencion nueva
Note over code_repo: Dentro del callback autorizado de la misma unidad
code_repo->>code_repo: LeerRelacionPermisoPerfilBloqueadaRbacAsync(sesion: MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido): System.Threading.Tasks.Task<MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoPermisoPerfil>
code_repo->>code_service: DecidirTransicionPermisoPerfilRbac(comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, estado: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoPermisoPerfil): MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacResultadoComando
Note over code_repo,code_service: El callback puro rechaza delegacion, recurso o expectativa y corta antes del DML
alt hay cambio
code_repo->>code_repo: AplicarTransicionPermisoPerfilRbacAsync(sesion: MiApp.Repository.Repositorio.Administracion.Seguridad.Rbac.RbacSesionRepositorio, comando: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacComandoCompartido, estado: MiApp.Models.Models.Administracion.Seguridad.Rbac.RbacEstadoPermisoPerfil): System.Threading.Tasks.Task
alt asignar ausente
code_repo->>code_sesion: InsertarRecursoGestionRbacEnTransaccionAsync(tabla: string, valores: System.Collections.Generic.Dictionary<string, object?>): System.Threading.Tasks.Task
else reactivar o revocar
code_repo->>code_sesion: ActualizarCamposRecursoRbacEnTransaccionAsync(consulta: MiApp.Repository.DataAccess.QueryOptions): System.Threading.Tasks.Task<bool>
end
else noop
Note over code_repo: No escribir relacion ni renovar autoria
end
external_registro->>code_sesion: RegistrarEventoAuditoriaComandoRbacAsync(valores: System.Collections.Generic.Dictionary<string, object?>): System.Threading.Tasks.Task
Note over external_registro,code_sesion: Solo con todos los pasos exitosos se confirma la unidad
Note over code_service,code_repo: Excepcion corta el flujo, revierte y retorna error por fabrica existente
end
code_repo-->>code_service: [concept] Resultado durable confirmado o reproducido
code_service-->>code_controller: [concept] Envelope y correlacion actuales
code_controller-->>external_operador: [concept] HTTP 200 o error seguro
```
