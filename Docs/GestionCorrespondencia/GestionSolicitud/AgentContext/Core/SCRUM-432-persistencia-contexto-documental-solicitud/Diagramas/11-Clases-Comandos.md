# 11-Clases-Comandos

Vista de persistencia interna de SCRUM-432. Firmas completas en inventario y decisiones en el flujo TXT. No representa una API ni un lector OCR terminado.

```mermaid
classDiagram
direction TB
class code_SolicitudContextoProyeccion["SolicitudContextoProyeccion [code]"]
class code_SolicitudDocumentoProyeccion["SolicitudDocumentoProyeccion [code]"]
class code_SolicitudFragmentoReferencia["SolicitudFragmentoReferencia [code]"]
code_SolicitudContextoProyeccion : +Checkpoint SolicitudCheckpointAvanceNullable
code_SolicitudContextoProyeccion : +Documentos IReadOnlyList~SolicitudDocumentoProyeccion~
code_SolicitudContextoProyeccion : +EventoOrigen string
code_SolicitudContextoProyeccion : +IdentidadResuelta string
code_SolicitudContextoProyeccion : +IdSolicitud longNullable
code_SolicitudContextoProyeccion : +IdTareaWf longNullable
code_SolicitudContextoProyeccion : +InventarioCompleto bool
code_SolicitudContextoProyeccion : +Radicado stringNullable
code_SolicitudContextoProyeccion : +RevisionEsperada long
code_SolicitudDocumentoProyeccion : +Estado string
code_SolicitudDocumentoProyeccion : +Fragmentos IReadOnlyList~SolicitudFragmentoReferencia~
code_SolicitudDocumentoProyeccion : +Identidad StorageProcessingIdentity
code_SolicitudDocumentoProyeccion : +MotivoDisponibilidad stringNullable
code_SolicitudDocumentoProyeccion : +ReferenciaExtraccion stringNullable
code_SolicitudDocumentoProyeccion : +VersionOrigen stringNullable
code_SolicitudFragmentoReferencia : +IdFragmento string
code_SolicitudFragmentoReferencia : +Orden int
code_SolicitudFragmentoReferencia : +Pagina intNullable
code_SolicitudFragmentoReferencia : +ReferenciaArchivo stringNullable
code_SolicitudFragmentoReferencia : +ReferenciaExtraccion string
code_SolicitudFragmentoReferencia : +TokensEstimados intNullable
```
