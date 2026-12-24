# 21-Clases-ISolicitudDocumentalContextIndexing

Alcance explícito SCRUM-435; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La API consume el orquestador preparado. El indexador conserva su recorrido separado; no se ejecuta desde la lectura HTTP.

```mermaid
classDiagram
direction TB
class code_ISolicitudDocumentalContextIndexingService["ISolicitudDocumentalContextIndexingService [code]"]
class code_SolicitudDocumentalContextIndexingService["SolicitudDocumentalContextIndexingService [code]"]
code_ISolicitudDocumentalContextIndexingService : +IndexarContextoSolicitudAsync(entrada, actor, eventoOrigen, requestId, cancelacion) Task~SolicitudContextoFila~
code_ISolicitudDocumentalContextIndexingService : +ReconciliarContextoSolicitudAsync(entrada, actor, eventoOrigen, requestId, reserva, cancelacion) Task~SolicitudContextoFila~
code_SolicitudDocumentalContextIndexingService : +SolicitudDocumentalContextIndexingService(consultas, identidades, disponibilidad, preparacion, indices, eventos, tareas, workflow, opciones, logger, extraccion)
code_SolicitudDocumentalContextIndexingService : -CompletarReferenciaTareaAsync(entrada, actor, usuarioId, cancelacion) Task~SolicitudDocumentalContextRequestDto~
code_SolicitudDocumentalContextIndexingService : -ConsultarInventarioIndexacionAsync(entrada, actor, requestId, cancelacion) Task~InventarioContextoSolicitud~
code_SolicitudDocumentalContextIndexingService : -EjecutarIndexacionSolicitudAsync(entrada, actor, eventoOrigen, requestId, reserva, cancelacion) Task~SolicitudContextoFila~
code_SolicitudDocumentalContextIndexingService : +IndexarContextoSolicitudAsync(entrada, actor, eventoOrigen, requestId, cancelacion) Task~SolicitudContextoFila~
code_SolicitudDocumentalContextIndexingService : -ObtenerClaimIndexacion(actor, tipo) stringNullable
code_SolicitudDocumentalContextIndexingService : +ReconciliarContextoSolicitudAsync(entrada, actor, eventoOrigen, requestId, reserva, cancelacion) Task~SolicitudContextoFila~
code_SolicitudDocumentalContextIndexingService ..|> code_ISolicitudDocumentalContextIndexingService
```

Firmas completas, tipos de parámetros, atributos JSON y obligatoriedad declarada: [inventario](../04-Funciones.md). El constructor no devuelve valor. Los miembros implícitos del compilador no se inventan como campos declarados.
