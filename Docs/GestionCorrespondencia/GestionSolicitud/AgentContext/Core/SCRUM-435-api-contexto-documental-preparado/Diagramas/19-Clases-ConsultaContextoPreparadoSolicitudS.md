# 19-Clases-ConsultaContextoPreparadoSolicitudS

Alcance explícito SCRUM-435; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La API consume el orquestador preparado. El indexador conserva su recorrido separado; no se ejecuta desde la lectura HTTP.

```mermaid
classDiagram
direction TB
class code_ConsultaContextoPreparadoSolicitudService["ConsultaContextoPreparadoSolicitudService [code]"]
class code_IConsultaContextoPreparadoSolicitudService["IConsultaContextoPreparadoSolicitudService [code]"]
code_ConsultaContextoPreparadoSolicitudService : +ConsultaContextoPreparadoSolicitudService(extraccion, errores, logger)
code_ConsultaContextoPreparadoSolicitudService : +ConsultarContextoPreparadoSolicitudAsync(solicitud, actor, requestId, cancelacion) Task~AppResponses~SolicitudDocumentalContextResponseDto~~
code_ConsultaContextoPreparadoSolicitudService : -ObtenerUsuarioCorrelacionSolicitud(actor) int
code_ConsultaContextoPreparadoSolicitudService ..|> code_IConsultaContextoPreparadoSolicitudService
code_IConsultaContextoPreparadoSolicitudService : +ConsultarContextoPreparadoSolicitudAsync(solicitud, actor, requestId, cancelacion) Task~AppResponses~SolicitudDocumentalContextResponseDto~~
```

Firmas completas, tipos de parámetros, atributos JSON y obligatoriedad declarada: [inventario](../04-Funciones.md). El constructor no devuelve valor. Los miembros implícitos del compilador no se inventan como campos declarados.
