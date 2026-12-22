# 56-Clase-SolicitudContextoProyeccion-00ad4

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_00ad4d33ee81["SolicitudContextoProyeccion [code]"]
code_class_00ad4d33ee81 : +SolicitudCheckpointAvanceNullable Checkpoint
code_class_00ad4d33ee81 : +IReadOnlyList~SolicitudDocumentoProyeccion~ Documentos
code_class_00ad4d33ee81 : +string EventoOrigen
code_class_00ad4d33ee81 : +string IdentidadResuelta
code_class_00ad4d33ee81 : +longNullable IdSolicitud
code_class_00ad4d33ee81 : +longNullable IdTareaWf
code_class_00ad4d33ee81 : +bool InventarioCompleto
code_class_00ad4d33ee81 : +stringNullable Radicado
code_class_00ad4d33ee81 : +SolicitudLeaseIndexacionNullable ReservaSeguimiento
code_class_00ad4d33ee81 : +long RevisionEsperada
code_class_00ad4d33ee81 : +SolicitudSeguimientoIndexacionNullable Seguimiento
```
