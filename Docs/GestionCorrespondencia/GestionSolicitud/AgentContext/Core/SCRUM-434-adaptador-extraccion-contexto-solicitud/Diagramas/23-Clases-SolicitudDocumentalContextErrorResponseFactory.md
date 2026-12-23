# 23-Clases-SolicitudDocumentalContextErrorResponseFactory

Alcance explícito SCRUM-434; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente; el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentalContextErrorResponseFactory["SolicitudDocumentalContextErrorResponseFactory [code]"]
class code_SolicitudDocumentalErrorCatalog["SolicitudDocumentalErrorCatalog [code]"]
class code_SolicitudDocumentalErrorDescriptor["SolicitudDocumentalErrorDescriptor [code]"]
code_SolicitudDocumentalContextErrorResponseFactory : +SolicitudDocumentalContextErrorResponseFactory(logger) void
code_SolicitudDocumentalContextErrorResponseFactory : +CrearErrorSolicitud(codigo, requestId, etapa, causa, usuarioId, duracionMs) AppResponses~SolicitudDocumentalContextResponseDto~
code_SolicitudDocumentalContextErrorResponseFactory : +ObtenerEstadoHttpSolicitud(respuesta) int
code_SolicitudDocumentalErrorCatalog : +ResolverErrorSolicitud(codigo) SolicitudDocumentalErrorDescriptor
code_SolicitudDocumentalErrorDescriptor : +SolicitudDocumentalErrorDescriptor(Codigo, Mensaje, EstadoHttp) void
code_SolicitudDocumentalErrorDescriptor : +Codigo string
code_SolicitudDocumentalErrorDescriptor : +EstadoHttp int
code_SolicitudDocumentalErrorDescriptor : +Mensaje string
```

Esta vista muestra los nombres reales de todos los parámetros, incluidos out/ref, y tipos abreviados para legibilidad; las firmas literales, tipos completos, valores predeterminados y retornos están en [04-Funciones.md](../04-Funciones.md). El constructor no devuelve un valor.
