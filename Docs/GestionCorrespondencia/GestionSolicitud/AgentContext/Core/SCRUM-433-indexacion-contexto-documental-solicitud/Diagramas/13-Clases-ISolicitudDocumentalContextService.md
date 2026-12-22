# 13-Clases-ISolicitudDocumentalContextService

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_ISolicitudDocumentalContextService["ISolicitudDocumentalContextService [code]"]
<<interface>> code_ISolicitudDocumentalContextService
code_ISolicitudDocumentalContextService : +ConsultarContextoSolicitudAsync(solicitud, actor, requestId, cancelacion) Task~AppResponses~SolicitudDocumentalContextResponseDto~~
class code_RechazoContextoSolicitudException["RechazoContextoSolicitudException [code]"]
code_RechazoContextoSolicitudException : +RechazoContextoSolicitudException(codigo, causa)
code_RechazoContextoSolicitudException : +string Codigo
class code_SolicitudDocumentalContextService["SolicitudDocumentalContextService [code]"]
code_SolicitudDocumentalContextService : -int LimiteInventario
code_SolicitudDocumentalContextService : +SolicitudDocumentalContextService(consulta, contextos, respuestas, identidades, configuracion, documentos, autorizacion, identidadDocumental, errores, logger)
code_SolicitudDocumentalContextService : +ConsultarContextoSolicitudAsync(solicitud, actor, requestId, cancelacion) Task~AppResponses~SolicitudDocumentalContextResponseDto~~
code_SolicitudDocumentalContextService : -EsSolicitudValida(solicitud, origen) bool
code_SolicitudDocumentalContextService : -ObtenerClaimUnico(actor, nombre) stringNullable
code_SolicitudDocumentalContextService : -ResolverGabineteRespuestaAsync(respuesta, actor, cancelacion) Task~ContextoDocumentalRadicadoDto~
code_SolicitudDocumentalContextService : -ResolverRespuestaAutorizadaAsync(entrada, actor, usuarioId, alias, cancelacion) Task~SolicitudRespuestaContextoRow~
code_SolicitudDocumentalContextService ..|> code_ISolicitudDocumentalContextService
```
