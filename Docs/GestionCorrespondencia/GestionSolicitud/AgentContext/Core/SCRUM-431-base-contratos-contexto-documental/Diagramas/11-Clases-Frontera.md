# 11-Clases-Frontera

Miembros propios reales (incluye privados); tipos acortados para lectura. Firmas completas y atributos en 04-Funciones.md. No se presentan miembros heredados como propios.

```mermaid
classDiagram
direction TB
class code_FronteraHttpSolicitudDocumental["FronteraHttpSolicitudDocumental [code]"]
class code_ResultadoAutorizacionSolicitudDocumental["ResultadoAutorizacionSolicitudDocumental [code]"]
code_FronteraHttpSolicitudDocumental : +OpcionesJson JsonSerializerOptions
code_FronteraHttpSolicitudDocumental : +FronteraHttpSolicitudDocumental(errores  SolicitudDocumentalContextErrorResponseFactory) void
code_FronteraHttpSolicitudDocumental : +CrearResultadoSolicitud(respuesta  AppResponses~SolicitudDocumentalContextResponseDto~) JsonResult
code_FronteraHttpSolicitudDocumental : +ObtenerCorrelacionSolicitud(contexto  HttpContext) string
code_FronteraHttpSolicitudDocumental : +OnActionExecutionAsync(context  ActionExecutingContext, next  ActionExecutionDelegate) Task
code_FronteraHttpSolicitudDocumental : +OnExceptionAsync(context  ExceptionContext) Task
code_FronteraHttpSolicitudDocumental : +OnResourceExecutionAsync(context  ResourceExecutingContext, next  ResourceExecutionDelegate) Task
code_FronteraHttpSolicitudDocumental : +PrepararRespuestaSolicitud(contexto  HttpContext) void
code_ResultadoAutorizacionSolicitudDocumental : +ResultadoAutorizacionSolicitudDocumental(anterior  IAuthorizationMiddlewareResultHandler) void
code_ResultadoAutorizacionSolicitudDocumental : +HandleAsync(next  RequestDelegate, context  HttpContext, policy  AuthorizationPolicy, authorizeResult  PolicyAuthorizationResult) Task
```
