# 24-Clases-SolicitudDocumentalContextErrorResp

Alcance explícito SCRUM-435; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La API consume el orquestador preparado. El indexador conserva su recorrido separado; no se ejecuta desde la lectura HTTP.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentalContextErrorResponseFactory["SolicitudDocumentalContextErrorResponseFactory [code]"]
class code_SolicitudDocumentalErrorCatalog["SolicitudDocumentalErrorCatalog [code]"]
class code_SolicitudDocumentalErrorDescriptor["SolicitudDocumentalErrorDescriptor [code]"]
code_SolicitudDocumentalContextErrorResponseFactory : +SolicitudDocumentalContextErrorResponseFactory(logger)
code_SolicitudDocumentalContextErrorResponseFactory : +CrearErrorSolicitud(codigo, requestId, etapa, causa, usuarioId, duracionMs) AppResponses~SolicitudDocumentalContextResponseDto~
code_SolicitudDocumentalContextErrorResponseFactory : +ObtenerEstadoHttpSolicitud(respuesta) int
code_SolicitudDocumentalErrorCatalog : +ResolverErrorSolicitud(codigo) SolicitudDocumentalErrorDescriptor
code_SolicitudDocumentalErrorDescriptor : +SolicitudDocumentalErrorDescriptor(Codigo, Mensaje, EstadoHttp)
code_SolicitudDocumentalErrorDescriptor : +Codigo string
code_SolicitudDocumentalErrorDescriptor : +EstadoHttp int
code_SolicitudDocumentalErrorDescriptor : +Mensaje string
```

Firmas completas, tipos de parámetros, atributos JSON y obligatoriedad declarada: [inventario](../04-Funciones.md). El constructor no devuelve valor. Los miembros implícitos del compilador no se inventan como campos declarados.
