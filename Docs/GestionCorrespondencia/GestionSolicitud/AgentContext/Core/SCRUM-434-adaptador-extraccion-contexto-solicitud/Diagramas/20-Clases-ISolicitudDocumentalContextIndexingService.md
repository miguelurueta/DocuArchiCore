# 20-Clases-ISolicitudDocumentalContextIndexingService

Alcance explícito SCRUM-434; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente; el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
classDiagram
direction TB
class code_ISolicitudDocumentalContextIndexingService["ISolicitudDocumentalContextIndexingService [code]"]
class code_SolicitudDocumentalContextIndexingService["SolicitudDocumentalContextIndexingService [code]"]
code_ISolicitudDocumentalContextIndexingService : +IndexarContextoSolicitudAsync(entrada, actor, eventoOrigen, requestId, cancelacion) Task~SolicitudContextoFila~
code_ISolicitudDocumentalContextIndexingService : +ReconciliarContextoSolicitudAsync(entrada, actor, eventoOrigen, requestId, reserva, cancelacion) Task~SolicitudContextoFila~
code_SolicitudDocumentalContextIndexingService : +SolicitudDocumentalContextIndexingService(consultas, identidades, disponibilidad, preparacion, indices, eventos, tareas, workflow, opciones, logger, extraccion) void
code_SolicitudDocumentalContextIndexingService : -CompletarReferenciaTareaAsync(entrada, actor, usuarioId, cancelacion) Task~SolicitudDocumentalContextRequestDto~
code_SolicitudDocumentalContextIndexingService : -ConsultarInventarioIndexacionAsync(entrada, actor, requestId, cancelacion) Task~InventarioContextoSolicitud~
code_SolicitudDocumentalContextIndexingService : -EjecutarIndexacionSolicitudAsync(entrada, actor, eventoOrigen, requestId, reserva, cancelacion) Task~SolicitudContextoFila~
code_SolicitudDocumentalContextIndexingService : +IndexarContextoSolicitudAsync(entrada, actor, eventoOrigen, requestId, cancelacion) Task~SolicitudContextoFila~
code_SolicitudDocumentalContextIndexingService : -ObtenerClaimIndexacion(actor, tipo) stringNullable
code_SolicitudDocumentalContextIndexingService : +ReconciliarContextoSolicitudAsync(entrada, actor, eventoOrigen, requestId, reserva, cancelacion) Task~SolicitudContextoFila~
code_SolicitudDocumentalContextIndexingService ..|> code_ISolicitudDocumentalContextIndexingService
```

Esta vista muestra los nombres reales de todos los parámetros, incluidos out/ref, y tipos abreviados para legibilidad; las firmas literales, tipos completos, valores predeterminados y retornos están en [04-Funciones.md](../04-Funciones.md). El constructor no devuelve un valor.
