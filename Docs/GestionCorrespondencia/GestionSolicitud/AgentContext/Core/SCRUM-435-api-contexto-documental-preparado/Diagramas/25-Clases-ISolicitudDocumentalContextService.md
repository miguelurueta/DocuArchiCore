# 25-Clases-ISolicitudDocumentalContextService

Alcance explícito SCRUM-435; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La API consume el orquestador preparado. El indexador conserva su recorrido separado; no se ejecuta desde la lectura HTTP.

```mermaid
classDiagram
direction TB
class code_ISolicitudDocumentalContextService["ISolicitudDocumentalContextService [code]"]
class code_RechazoContextoSolicitudException["RechazoContextoSolicitudException [code]"]
class code_SolicitudDocumentalContextService["SolicitudDocumentalContextService [code]"]
code_ISolicitudDocumentalContextService : +ConsultarContextoSolicitudAsync(solicitud, actor, requestId, cancelacion) Task~AppResponses~SolicitudDocumentalContextResponseDto~~
code_RechazoContextoSolicitudException : +RechazoContextoSolicitudException(codigo, causa)
code_RechazoContextoSolicitudException : +Codigo string
code_SolicitudDocumentalContextService : -LimiteInventario int
code_SolicitudDocumentalContextService : +SolicitudDocumentalContextService(consulta, contextos, respuestas, identidades, configuracion, documentos, autorizacion, identidadDocumental, errores, logger)
code_SolicitudDocumentalContextService : +ConsultarContextoSolicitudAsync(solicitud, actor, requestId, cancelacion) Task~AppResponses~SolicitudDocumentalContextResponseDto~~
code_SolicitudDocumentalContextService : -EsSolicitudValida(solicitud, origen) bool
code_SolicitudDocumentalContextService : -ObtenerClaimUnico(actor, nombre) stringNullable
code_SolicitudDocumentalContextService : -ResolverGabineteRespuestaAsync(respuesta, actor, cancelacion) Task~ContextoDocumentalRadicadoDto~
code_SolicitudDocumentalContextService : -ResolverRespuestaAutorizadaAsync(entrada, actor, usuarioId, alias, cancelacion) Task~SolicitudRespuestaContextoRow~
code_SolicitudDocumentalContextService ..|> code_ISolicitudDocumentalContextService
```

Firmas completas, tipos de parámetros, atributos JSON y obligatoriedad declarada: [inventario](../04-Funciones.md). El constructor no devuelve valor. Los miembros implícitos del compilador no se inventan como campos declarados.
