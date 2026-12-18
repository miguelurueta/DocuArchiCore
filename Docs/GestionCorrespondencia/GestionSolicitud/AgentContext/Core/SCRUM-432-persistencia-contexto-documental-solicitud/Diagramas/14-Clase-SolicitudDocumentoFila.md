# 14-Clase-SolicitudDocumentoFila

Vista de persistencia interna de SCRUM-432. Firmas completas en inventario y decisiones en el flujo TXT. No representa una API ni un lector OCR terminado.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentoFila["SolicitudDocumentoFila [code]"]
code_SolicitudDocumentoFila : +AvailabilityReason stringNullable
code_SolicitudDocumentoFila : +ContentHash stringNullable
code_SolicitudDocumentoFila : +ContentType stringNullable
code_SolicitudDocumentoFila : +ContextId long
code_SolicitudDocumentoFila : +ContextVersion long
code_SolicitudDocumentoFila : +CreatedAt DateTime
code_SolicitudDocumentoFila : +Extension stringNullable
code_SolicitudDocumentoFila : +ExtractionErrorCode stringNullable
code_SolicitudDocumentoFila : +ExtractionErrorMessage stringNullable
code_SolicitudDocumentoFila : +ExtractionRef stringNullable
code_SolicitudDocumentoFila : +ExtractionStatus string
code_SolicitudDocumentoFila : +FragmentCount intNullable
code_SolicitudDocumentoFila : +Gabinete string
code_SolicitudDocumentoFila : +Id long
code_SolicitudDocumentoFila : +IdDocumento long
code_SolicitudDocumentoFila : +IndexedAt DateTimeNullable
code_SolicitudDocumentoFila : +MetadataJson stringNullable
code_SolicitudDocumentoFila : +NombreArchivo stringNullable
code_SolicitudDocumentoFila : +PageCount intNullable
code_SolicitudDocumentoFila : +PolicyVersion stringNullable
code_SolicitudDocumentoFila : +SourceKey string
code_SolicitudDocumentoFila : +SourceType string
code_SolicitudDocumentoFila : +SourceUpdatedAt DateTimeNullable
code_SolicitudDocumentoFila : +SourceVersion stringNullable
code_SolicitudDocumentoFila : +StableSourceId string
code_SolicitudDocumentoFila : +TipoDocumento stringNullable
code_SolicitudDocumentoFila : +UpdatedAt DateTime
```
