# 08-Clases-ISolicitudDocumentalContextEventRepository

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_ISolicitudDocumentalContextEventRepository["ISolicitudDocumentalContextEventRepository [code]"]
<<interface>> code_ISolicitudDocumentalContextEventRepository
code_ISolicitudDocumentalContextEventRepository : +ConsultarCheckpointAsync(ambito, particion, proceso, tipo, cancelacion) Task~SolicitudCheckpointFilaNullable~
code_ISolicitudDocumentalContextEventRepository : +ConsultarEventoOrigenAsync(ambito, identidadResuelta, eventoOrigen, cancelacion) Task~SolicitudEventoFilaNullable~
code_ISolicitudDocumentalContextEventRepository : +ConsultarEventosAsync(ambito, identidadResuelta, cancelacion) Task~IReadOnlyList~SolicitudEventoFila~~
class code_SolicitudDocumentalContextEventRepository["SolicitudDocumentalContextEventRepository [code]"]
code_SolicitudDocumentalContextEventRepository : -PersistenciaContextoSolicitud _persistencia
code_SolicitudDocumentalContextEventRepository : +SolicitudDocumentalContextEventRepository(conexiones, motor)
code_SolicitudDocumentalContextEventRepository : ~AvanzarCheckpointAsync(sesion, ambito, avance, ahora) Task
code_SolicitudDocumentalContextEventRepository : +ConsultarCheckpointAsync(ambito, particion, proceso, tipo, cancelacion) Task~SolicitudCheckpointFilaNullable~
code_SolicitudDocumentalContextEventRepository : ~ConsultarCheckpointInternoAsync(sesion, ambito, particion, proceso, tipo) Task~SolicitudCheckpointFilaNullable~
code_SolicitudDocumentalContextEventRepository : +ConsultarEventoOrigenAsync(ambito, identidadResuelta, eventoOrigen, cancelacion) Task~SolicitudEventoFilaNullable~
code_SolicitudDocumentalContextEventRepository : +ConsultarEventosAsync(ambito, identidadResuelta, cancelacion) Task~IReadOnlyList~SolicitudEventoFila~~
code_SolicitudDocumentalContextEventRepository ..|> code_ISolicitudDocumentalContextEventRepository
```
