# 16-Clases-Errores

Miembros propios reales (incluye privados); tipos acortados para lectura. Firmas completas y atributos en 04-Funciones.md. No se presentan miembros heredados como propios.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentalContextErrorResponseFactory["SolicitudDocumentalContextErrorResponseFactory [code]"]
class code_SolicitudDocumentalErrorCatalog["SolicitudDocumentalErrorCatalog [code]"]
class code_SolicitudDocumentalErrorDescriptor["SolicitudDocumentalErrorDescriptor [code]"]
code_SolicitudDocumentalContextErrorResponseFactory : +SolicitudDocumentalContextErrorResponseFactory(logger  ILogger~SolicitudDocumentalContextErrorResponseFactory~) void
code_SolicitudDocumentalContextErrorResponseFactory : +CrearErrorSolicitud(codigo  string, requestId  string, etapa  string, causa  ExceptionNullable   null, usuarioId  int   0, duracionMs  long   0) AppResponses~SolicitudDocumentalContextResponseDto~
code_SolicitudDocumentalContextErrorResponseFactory : +ObtenerEstadoHttpSolicitud(respuesta  AppResponses~SolicitudDocumentalContextResponseDto~) int
code_SolicitudDocumentalErrorCatalog : +ResolverErrorSolicitud(codigo  string) SolicitudDocumentalErrorDescriptor
code_SolicitudDocumentalErrorDescriptor : +SolicitudDocumentalErrorDescriptor(Codigo  string, Mensaje  string, EstadoHttp  int) void
code_SolicitudDocumentalErrorDescriptor : +Codigo string
code_SolicitudDocumentalErrorDescriptor : +EstadoHttp int
code_SolicitudDocumentalErrorDescriptor : +Mensaje string
```
