# 10-Clases-ISolicitudDocumentalContextIndexingService

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_ISolicitudDocumentalContextIndexingService["ISolicitudDocumentalContextIndexingService [code]"]
<<interface>> code_ISolicitudDocumentalContextIndexingService
code_ISolicitudDocumentalContextIndexingService : +IndexarContextoSolicitudAsync(entrada, actor, eventoOrigen, requestId, cancelacion) Task~SolicitudContextoFila~
code_ISolicitudDocumentalContextIndexingService : +ReconciliarContextoSolicitudAsync(entrada, actor, eventoOrigen, requestId, reserva, cancelacion) Task~SolicitudContextoFila~
class code_SolicitudDocumentalContextIndexingService["SolicitudDocumentalContextIndexingService [code]"]
code_SolicitudDocumentalContextIndexingService : +SolicitudDocumentalContextIndexingService(consultas, identidades, disponibilidad, preparacion, indices, eventos, tareas, workflow, opciones, logger)
code_SolicitudDocumentalContextIndexingService : -CompletarReferenciaTareaAsync(entrada, actor, usuarioId, cancelacion) Task~SolicitudDocumentalContextRequestDto~
code_SolicitudDocumentalContextIndexingService : -ConsultarInventarioIndexacionAsync(entrada, actor, requestId, cancelacion) Task~InventarioContextoSolicitud~
code_SolicitudDocumentalContextIndexingService : -EjecutarIndexacionSolicitudAsync(entrada, actor, eventoOrigen, requestId, reserva, cancelacion) Task~SolicitudContextoFila~
code_SolicitudDocumentalContextIndexingService : +IndexarContextoSolicitudAsync(entrada, actor, eventoOrigen, requestId, cancelacion) Task~SolicitudContextoFila~
code_SolicitudDocumentalContextIndexingService : -ObtenerClaimIndexacion(actor, tipo) stringNullable
code_SolicitudDocumentalContextIndexingService : +ReconciliarContextoSolicitudAsync(entrada, actor, eventoOrigen, requestId, reserva, cancelacion) Task~SolicitudContextoFila~
code_SolicitudDocumentalContextIndexingService ..|> code_ISolicitudDocumentalContextIndexingService
```
