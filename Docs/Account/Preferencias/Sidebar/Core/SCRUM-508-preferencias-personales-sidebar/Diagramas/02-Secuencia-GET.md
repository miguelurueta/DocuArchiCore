# Radiografía — GET /api/account/me/preferencias/sidebar

Secuencia del endpoint con el filtro real, sus delegados MVC y las llamadas estáticas realizadas por el controlador. `FronteraHttpPreferenciaSidebar` aparece como participante de código y sus operaciones conservan la firma exacta.

[SVG](Exportados/02-Secuencia-GET.svg) · [PNG](Exportados/02-Secuencia-GET.png) · [Visor con zoom](Visor.html)

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"14px"},"sequence":{"useMaxWidth":false,"wrap":true,"width":185,"actorMargin":16,"diagramMarginX":16,"messageFontSize":14,"actorFontSize":14,"wrapPadding":10,"mirrorActors":false}}}%%
sequenceDiagram
participant external_usuario as Cliente HTTP [external]
participant external_mvc as ASP.NET Core MVC [external]
participant code_frontera as FronteraHttpPreferenciaSidebar [code]
participant code_controller as PreferenciaSidebarController [code]
participant code_service as PreferenciaSidebarService [code]
participant code_owner as PropietarioSidebarService [code]
participant code_repository as PreferenciaSidebarRepository [code]
participant external_mysql as MySQL InnoDB [external]
external_usuario->>external_mvc: GET /api/account/me/preferencias/sidebar [external]
Note over external_mvc,code_frontera: ServiceFilter - Order -10000 - MVC activa la frontera registrada por DI [external]
Note over external_mvc: Autenticacion y autorizacion previas - su rechazo 401 o 403 no entra en la accion [external]
external_mvc->>code_frontera: OnResourceExecutionAsync(context: Microsoft.AspNetCore.Mvc.Filters.ResourceExecutingContext, next: Microsoft.AspNetCore.Mvc.Filters.ResourceExecutionDelegate): System.Threading.Tasks.Task
code_frontera->>code_frontera: PrepararRespuestaHttpSidebar(contexto: Microsoft.AspNetCore.Http.HttpContext): void
code_frontera->>code_frontera: ObtenerCorrelacionHttpSidebar(contexto: Microsoft.AspNetCore.Http.HttpContext): string
Note over code_frontera: Asigna no-store y X-Request-Id, registra callback OnStarting [concept]
alt Hay query o el GET puede tener cuerpo
code_frontera->>code_frontera: CrearErrorFronteraSidebar(contexto: Microsoft.AspNetCore.Http.HttpContext, codigo: string?, operacion: MiApp.Services.Service.Account.Preferencias.Sidebar.OperacionSidebar, causa: System.Exception? = null): Microsoft.AspNetCore.Mvc.JsonResult
code_frontera-->>external_mvc: context.Result = JsonResult 400, sin invocar next [concept]
external_mvc->>external_mvc: Ejecutar resultado del cortocircuito [external]
else Transporte admitido
code_frontera->>external_mvc: await next() - ResourceExecutionDelegate [external]
alt MVC completa binding y accion sin excepcion no controlada
external_mvc->>external_mvc: Enlazar CancellationToken y construir contexto de accion [external]
external_mvc->>code_frontera: OnActionExecutionAsync(context: Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext, next: Microsoft.AspNetCore.Mvc.Filters.ActionExecutionDelegate): System.Threading.Tasks.Task
alt ModelState invalido
code_frontera->>code_frontera: CrearErrorFronteraSidebar(contexto: Microsoft.AspNetCore.Http.HttpContext, codigo: string?, operacion: MiApp.Services.Service.Account.Preferencias.Sidebar.OperacionSidebar, causa: System.Exception? = null): Microsoft.AspNetCore.Mvc.JsonResult
code_frontera-->>external_mvc: context.Result = JsonResult 400, sin next de accion [concept]
else Modelo valido
code_frontera->>external_mvc: await next() - ActionExecutionDelegate [external]
external_mvc->>code_controller: ConsultarPreferenciaSidebarAsync(cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
code_controller->>code_frontera: ObtenerCorrelacionHttpSidebar(contexto: Microsoft.AspNetCore.Http.HttpContext): string
code_frontera-->>code_controller: requestId de servidor saneado [concept]
code_controller->>code_service: ConsultarPreferenciaSidebarAsync(principal: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Account.Preferencias.Sidebar.PreferenciaSidebarRespuesta?>>
code_service->>code_service: EjecutarOperacionSidebarAsync(principal: System.Security.Claims.ClaimsPrincipal, requestId: string, operacion: MiApp.Services.Service.Account.Preferencias.Sidebar.OperacionSidebar, accion: System.Func<MiApp.Services.Service.Account.Preferencias.Sidebar.PropietarioSidebar, System.Threading.Tasks.Task<MiApp.Models.Models.Account.Preferencias.Sidebar.PreferenciaSidebar?>>, solicitudValida: bool, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Account.Preferencias.Sidebar.PreferenciaSidebarRespuesta?>>
Note over code_service: Comprueba principal y solicitud antes de consultar propietario [concept]
code_service->>code_owner: ResolverPropietarioSidebarAsync(principal: System.Security.Claims.ClaimsPrincipal, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Account.Preferencias.Sidebar.PropietarioSidebar?>
code_owner-->>code_service: Propietario vigente o null [concept]
Note over code_service: La falta de propietario produce 403 y omite persistencia [concept]
opt Propietario acreditado y solicitud valida
code_service->>code_repository: ConsultarPreferenciaSidebarAsync(usuarioGestionId: uint, aliasGestion: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Account.Preferencias.Sidebar.PreferenciaSidebar?>
code_repository->>external_mysql: SELECT de la preferencia propia, sin crear fila [external]
external_mysql-->>code_repository: Resultado o causa conservada [external]
code_repository-->>code_service: Preferencia, ausencia real o excepcion con causa [concept]
end
Note over code_service: Fila presente se proyecta con AutoMapper, ausencia real produce defaults, fallos producen error [concept]
code_service-->>code_controller: AppResponses con exito o error controlado [concept]
code_controller->>code_frontera: CrearResultadoJsonSidebar(respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Account.Preferencias.Sidebar.PreferenciaSidebarRespuesta?>): Microsoft.AspNetCore.Mvc.JsonResult
code_frontera-->>code_controller: JsonResult con OpcionesJson y estado HTTP del catalogo [concept]
code_controller-->>external_mvc: IActionResult todavia pendiente de ejecucion [concept]
external_mvc-->>code_frontera: ActionExecutedContext devuelto por next de accion [external]
code_frontera-->>external_mvc: OnActionExecutionAsync finaliza sin trabajo posterior [concept]
end
else MVC entrega excepcion no controlada de su ambito
Note over external_mvc,code_frontera: Rama alternativa - puede originarse durante creacion, binding, filtros de accion o accion [external]
external_mvc->>code_frontera: OnExceptionAsync(context: Microsoft.AspNetCore.Mvc.Filters.ExceptionContext): System.Threading.Tasks.Task
alt Response.HasStarted es false
code_frontera->>code_frontera: CrearErrorFronteraSidebar(contexto: Microsoft.AspNetCore.Http.HttpContext, codigo: string?, operacion: MiApp.Services.Service.Account.Preferencias.Sidebar.OperacionSidebar, causa: System.Exception? = null): Microsoft.AspNetCore.Mvc.JsonResult
Note over code_frontera: Usa codigo null y OperacionSidebar.ConsultarPreferencia incluso en PUT [concept]
code_frontera-->>external_mvc: Asigna context.Result y ExceptionHandled = true [concept]
else Respuesta ya iniciada
code_frontera-->>external_mvc: Devuelve Task.CompletedTask sin marcar la excepcion como manejada [concept]
end
end
opt MVC dispone de un resultado para ejecutar
external_mvc->>external_mvc: Ejecutar JsonResult y serializar la respuesta [external]
Note over code_frontera,external_mvc: OnStarting reafirma Cache-Control no-store antes de enviar encabezados [concept]
end
external_mvc-->>code_frontera: ResourceExecutedContext devuelto por next de recurso [external]
code_frontera-->>external_mvc: OnResourceExecutionAsync finaliza tras el resto del recorrido [concept]
end
external_mvc-->>external_usuario: Respuesta HTTP y correlacion, o propagacion si ya comenzo la respuesta [external]
```

- [Radiografía de helpers y errores de GET](09-Secuencia-GET-Frontera-Errores.md): correlación, fábrica de errores, catálogo y selección de estado HTTP.
- El atributo `[ServiceFilter(typeof(FronteraHttpPreferenciaSidebar), Order = -10000)]` hace que MVC ejecute los callbacks. El controlador no llama directamente a `OnResourceExecutionAsync` ni a `OnActionExecutionAsync`.
- El controlador sí llama a `ObtenerCorrelacionHttpSidebar` antes del servicio y a `CrearResultadoJsonSidebar` al recibir su respuesta.
- `OnExceptionAsync` es una alternativa para excepciones no controladas de su ámbito MVC. No es un paso normal después de un resultado exitoso. Los errores de negocio y persistencia capturados por el servicio vuelven como `AppResponses`.
- El filtro de excepciones no cubre middleware de autenticación, filtros de recurso, filtros de resultado ni la ejecución de resultados. Si la respuesta comenzó, el código no asigna un nuevo resultado ni marca `ExceptionHandled`.
- `OnActionExecutionAsync` y `OnResourceExecutionAsync` no agregan trabajo después de `await next()` en esta implementación. La serialización ocurre en MVC, no dentro del controlador.

[Mapa de llamadas y archivos](00-Radiografia-Por-Api.md) · [Contrato](../05-Contratos-Api.md) · [Firmas completas](../04-Funciones.md)

[Ciclo de filtros MVC, ASP.NET Core 10](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/filters?view=aspnetcore-10.0#exception-filters).
