# 15-Clase-SolicitudFragmentoFila

Vista de persistencia interna de SCRUM-432. Firmas completas en inventario y decisiones en el flujo TXT. No representa una API ni un lector OCR terminado.

```mermaid
classDiagram
direction TB
class code_SolicitudFragmentoFila["SolicitudFragmentoFila [code]"]
code_SolicitudFragmentoFila : +CreatedAt DateTime
code_SolicitudFragmentoFila : +DocumentContextId long
code_SolicitudFragmentoFila : +ExtractionRef string
code_SolicitudFragmentoFila : +FragmentId string
code_SolicitudFragmentoFila : +FragmentKey string
code_SolicitudFragmentoFila : +Id long
code_SolicitudFragmentoFila : +MetadataJson stringNullable
code_SolicitudFragmentoFila : +PageNumber intNullable
code_SolicitudFragmentoFila : +SelectionOrder int
code_SolicitudFragmentoFila : +SourceFileRef stringNullable
code_SolicitudFragmentoFila : +TokenEstimate intNullable
```
