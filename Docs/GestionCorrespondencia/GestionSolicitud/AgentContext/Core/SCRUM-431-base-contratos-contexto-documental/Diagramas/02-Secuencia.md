# API: frontera HTTP, callbacks y respuesta

Una vista del mismo POST /api/GestionCorrespondencia/solicitudes/contexto-documental. Los saltos a otras vistas son de documentación, no llamadas adicionales. Las firmas de flechas son exactas; los valores/decisiones se precisan en notas y en el TXT.

```mermaid
sequenceDiagram
participant external_Cliente as Cliente/tool [external]
participant external_MVC as ASP.NET Core [external]
participant code_ResultadoAutorizacionSolicitudDocumental as ResultadoAutorizacionSolicitudDocumental [code]
participant code_FronteraHttpSolicitudDocumental as FronteraHttpSolicitudDocumental [code]
participant code_SolicitudDocumentalContextController as SolicitudDocumentalContextController [code]
participant code_SolicitudDocumentalContextService as SolicitudDocumentalContextService [code]
external_Cliente-->>external_MVC: POST con JWT y body [concept]
external_MVC->>code_ResultadoAutorizacionSolicitudDocumental: HandleAsync(next: Microsoft.AspNetCore.Http.RequestDelegate, context: Microsoft.AspNetCore.Http.HttpContext, policy: Microsoft.AspNetCore.Authorization.AuthorizationPolicy, authorizeResult: Microsoft.AspNetCore.Authorization.Policy.PolicyAuthorizationResult): System.Threading.Tasks.Task
alt challenge o forbid propio
Note over code_ResultadoAutorizacionSolicitudDocumental: 401 / 403 seguros, no-store y correlación, no entra a MVC. Rutas ajenas delegan al handler anterior.
else autorización satisfecha
external_MVC->>code_FronteraHttpSolicitudDocumental: OnResourceExecutionAsync(context: Microsoft.AspNetCore.Mvc.Filters.ResourceExecutingContext, next: Microsoft.AspNetCore.Mvc.Filters.ResourceExecutionDelegate): System.Threading.Tasks.Task
code_FronteraHttpSolicitudDocumental->>code_FronteraHttpSolicitudDocumental: PrepararRespuestaSolicitud(contexto: Microsoft.AspNetCore.Http.HttpContext): void
code_FronteraHttpSolicitudDocumental->>code_FronteraHttpSolicitudDocumental: ObtenerCorrelacionSolicitud(contexto: Microsoft.AspNetCore.Http.HttpContext): string
alt query string
Note over code_FronteraHttpSolicitudDocumental: 400 y cortocircuito antes del binding
else body
Note over external_MVC: Activa controller por DI y hace binding JSON. Unknown members y límites mal tipados invalidan ModelState.
external_MVC->>code_FronteraHttpSolicitudDocumental: OnActionExecutionAsync(context: Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext, next: Microsoft.AspNetCore.Mvc.Filters.ActionExecutionDelegate): System.Threading.Tasks.Task
alt ModelState inválido o cuerpo ausente
Note over code_FronteraHttpSolicitudDocumental: 400 antes de la acción, parser Exception solo privada
else request enlazado
external_MVC->>code_SolicitudDocumentalContextController: ConsultarContextoDocumentalSolicitudAsync(solicitud: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
code_SolicitudDocumentalContextController->>code_FronteraHttpSolicitudDocumental: ObtenerCorrelacionSolicitud(contexto: Microsoft.AspNetCore.Http.HttpContext): string
code_SolicitudDocumentalContextController->>code_SolicitudDocumentalContextService: ConsultarContextoSolicitudAsync(solicitud: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto?, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>>
Note over code_SolicitudDocumentalContextService: Detalles en vistas 05 a 10: valida, resuelve, autoriza, limita y revalida.
code_SolicitudDocumentalContextController->>code_FronteraHttpSolicitudDocumental: CrearResultadoSolicitud(respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>): Microsoft.AspNetCore.Mvc.JsonResult
code_SolicitudDocumentalContextController-->>external_MVC: JsonResult local, serialización posterior a la acción [concept]
end
end
end
opt excepción MVC no manejada, respuesta no iniciada y no RequestAborted
external_MVC->>code_FronteraHttpSolicitudDocumental: OnExceptionAsync(context: Microsoft.AspNetCore.Mvc.Filters.ExceptionContext): System.Threading.Tasks.Task
Note over code_FronteraHttpSolicitudDocumental: Error de catálogo, cancelación abortada se propaga sin HTTP 499 inventado
end
external_MVC-->>external_Cliente: 200 partial/empty o 400/401/403/404/409/500 según catálogo [concept]
```
