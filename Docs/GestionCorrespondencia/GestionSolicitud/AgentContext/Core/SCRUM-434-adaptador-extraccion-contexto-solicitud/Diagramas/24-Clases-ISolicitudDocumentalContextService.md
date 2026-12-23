# 24-Clases-ISolicitudDocumentalContextService

Alcance explícito SCRUM-434; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente; el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
classDiagram
direction TB
class code_ISolicitudDocumentalContextService["ISolicitudDocumentalContextService [code]"]
class code_RechazoContextoSolicitudException["RechazoContextoSolicitudException [code]"]
class code_SolicitudDocumentalContextService["SolicitudDocumentalContextService [code]"]
code_ISolicitudDocumentalContextService : +ConsultarContextoSolicitudAsync(solicitud, actor, requestId, cancelacion) Task~AppResponses~SolicitudDocumentalContextResponseDto~~
code_RechazoContextoSolicitudException : +RechazoContextoSolicitudException(codigo, causa) void
code_RechazoContextoSolicitudException : +Codigo string
code_SolicitudDocumentalContextService : -LimiteInventario int
code_SolicitudDocumentalContextService : +SolicitudDocumentalContextService(consulta, contextos, respuestas, identidades, configuracion, documentos, autorizacion, identidadDocumental, errores, logger) void
code_SolicitudDocumentalContextService : +ConsultarContextoSolicitudAsync(solicitud, actor, requestId, cancelacion) Task~AppResponses~SolicitudDocumentalContextResponseDto~~
code_SolicitudDocumentalContextService : -EsSolicitudValida(solicitud, origen) bool
code_SolicitudDocumentalContextService : -ObtenerClaimUnico(actor, nombre) stringNullable
code_SolicitudDocumentalContextService : -ResolverGabineteRespuestaAsync(respuesta, actor, cancelacion) Task~ContextoDocumentalRadicadoDto~
code_SolicitudDocumentalContextService : -ResolverRespuestaAutorizadaAsync(entrada, actor, usuarioId, alias, cancelacion) Task~SolicitudRespuestaContextoRow~
code_SolicitudDocumentalContextService ..|> code_ISolicitudDocumentalContextService
```

Esta vista muestra los nombres reales de todos los parámetros, incluidos out/ref, y tipos abreviados para legibilidad; las firmas literales, tipos completos, valores predeterminados y retornos están en [04-Funciones.md](../04-Funciones.md). El constructor no devuelve un valor.
