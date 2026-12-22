# 12-Clases-SolicitudDocumentalContextErrorResponseFactory

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_SolicitudDocumentalContextErrorResponseFactory["SolicitudDocumentalContextErrorResponseFactory [code]"]
code_SolicitudDocumentalContextErrorResponseFactory : +SolicitudDocumentalContextErrorResponseFactory(logger)
code_SolicitudDocumentalContextErrorResponseFactory : +CrearErrorSolicitud(codigo, requestId, etapa, causa, usuarioId, duracionMs) AppResponses~SolicitudDocumentalContextResponseDto~
code_SolicitudDocumentalContextErrorResponseFactory : +ObtenerEstadoHttpSolicitud(respuesta) int
class code_SolicitudDocumentalErrorCatalog["SolicitudDocumentalErrorCatalog [code]"]
code_SolicitudDocumentalErrorCatalog : +ResolverErrorSolicitud(codigo) SolicitudDocumentalErrorDescriptor
class code_SolicitudDocumentalErrorDescriptor["SolicitudDocumentalErrorDescriptor [code]"]
code_SolicitudDocumentalErrorDescriptor : +SolicitudDocumentalErrorDescriptor(Codigo, Mensaje, EstadoHttp)
code_SolicitudDocumentalErrorDescriptor : +string Codigo
code_SolicitudDocumentalErrorDescriptor : +int EstadoHttp
code_SolicitudDocumentalErrorDescriptor : +string Mensaje
```
