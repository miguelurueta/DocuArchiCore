# 02-Secuencia

```mermaid
sequenceDiagram
participant external_usuario as Usuario autenticado [external]
participant code_controller as PreferenciaSidebarController [code]
participant code_service as PreferenciaSidebarService [code]
participant code_owner as PropietarioSidebarService [code]
participant code_repository as PreferenciaSidebarRepository [code]
participant external_mysql as MySQL InnoDB [external]
external_usuario->>code_controller: GuardarPreferenciaSidebarAsync(solicitud: MiApp.DTOs.DTOs.Account.Preferencias.Sidebar.GuardarPreferenciaSidebarSolicitud, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
code_controller->>code_service: GuardarPreferenciaSidebarAsync(principal: System.Security.Claims.ClaimsPrincipal, solicitud: MiApp.DTOs.DTOs.Account.Preferencias.Sidebar.GuardarPreferenciaSidebarSolicitud, requestId: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Account.Preferencias.Sidebar.PreferenciaSidebarRespuesta?>>
code_service->>code_owner: ResolverPropietarioSidebarAsync(principal: System.Security.Claims.ClaimsPrincipal, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Account.Preferencias.Sidebar.PropietarioSidebar?>
code_service->>code_repository: GuardarPreferenciaSidebarAsync(usuarioGestionId: uint, empresaId: int, aliasGestion: string, color: string, patron: string, revisionEsperada: int, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Account.Preferencias.Sidebar.ResultadoGuardadoSidebar>
code_repository->>external_mysql: bloquear propietario, comparar, guardar, releer y commit [external]
external_mysql-->>code_repository: confirmación o fallo conservado [external]
code_repository-->>code_service: estado confirmado o conflicto [concept]
code_service-->>code_controller: sobre público sanitizado [concept]
code_controller-->>external_usuario: HTTP 200 o error con no-store y requestId [external]
```
