# 09-Clases-FronteraHttpSolicitudDocumental

Alcance explícito SCRUM-435; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La API consume el orquestador preparado. El indexador conserva su recorrido separado; no se ejecuta desde la lectura HTTP.

```mermaid
classDiagram
direction TB
class code_FronteraHttpSolicitudDocumental["FronteraHttpSolicitudDocumental [code]"]
code_FronteraHttpSolicitudDocumental : ~OpcionesJson JsonSerializerOptions
code_FronteraHttpSolicitudDocumental : +FronteraHttpSolicitudDocumental(errores)
code_FronteraHttpSolicitudDocumental : ~CrearResultadoSolicitud(respuesta) JsonResult
code_FronteraHttpSolicitudDocumental : ~ObtenerCorrelacionSolicitud(contexto) string
code_FronteraHttpSolicitudDocumental : +OnActionExecutionAsync(context, next) Task
code_FronteraHttpSolicitudDocumental : +OnExceptionAsync(context) Task
code_FronteraHttpSolicitudDocumental : +OnResourceExecutionAsync(context, next) Task
code_FronteraHttpSolicitudDocumental : ~PrepararRespuestaSolicitud(contexto) void
```

Firmas completas, tipos de parámetros, atributos JSON y obligatoriedad declarada: [inventario](../04-Funciones.md). El constructor no devuelve valor. Los miembros implícitos del compilador no se inventan como campos declarados.
