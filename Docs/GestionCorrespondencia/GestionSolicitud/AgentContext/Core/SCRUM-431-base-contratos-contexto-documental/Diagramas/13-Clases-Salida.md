# 13-Clases-Salida

Miembros propios reales (incluye privados); tipos acortados para lectura. Firmas completas y atributos en 04-Funciones.md. No se presentan miembros heredados como propios.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentContextDto["SolicitudDocumentContextDto [code]"]
class code_SolicitudDocumentFragmentDto["SolicitudDocumentFragmentDto [code]"]
class code_SolicitudSourceCoverageDto["SolicitudSourceCoverageDto [code]"]
code_SolicitudDocumentContextDto : +Availability string
code_SolicitudDocumentContextDto : +AvailabilityReason string
code_SolicitudDocumentContextDto : +ExtractionRef stringNullable
code_SolicitudDocumentContextDto : +Fragments List~SolicitudDocumentFragmentDto~
code_SolicitudDocumentContextDto : +SourceVersion stringNullable
code_SolicitudDocumentContextDto : +StableSourceId string
code_SolicitudDocumentContextDto : +Summary stringNullable
code_SolicitudDocumentFragmentDto : +FragmentId string
code_SolicitudDocumentFragmentDto : +Page intNullable
code_SolicitudDocumentFragmentDto : +Text string
code_SolicitudSourceCoverageDto : +AuthorizedDocumentsEvaluated int
code_SolicitudSourceCoverageDto : +DocumentsReturned int
code_SolicitudSourceCoverageDto : +DocumentsWithFragments int
code_SolicitudSourceCoverageDto : +InventoryComplete bool
code_SolicitudSourceCoverageDto : +UnpreparedDocuments int
```
