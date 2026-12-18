# 13-Clase-SolicitudContextoFila

Vista de persistencia interna de SCRUM-432. Firmas completas en inventario y decisiones en el flujo TXT. No representa una API ni un lector OCR terminado.

```mermaid
classDiagram
direction TB
class code_SolicitudContextoFila["SolicitudContextoFila [code]"]
code_SolicitudContextoFila : +CompletenessScore decimalNullable
code_SolicitudContextoFila : +ContextKey string
code_SolicitudContextoFila : +ContextStatus string
code_SolicitudContextoFila : +ContextVersion long
code_SolicitudContextoFila : +CreatedAt DateTime
code_SolicitudContextoFila : +DocumentsExcluded int
code_SolicitudContextoFila : +DocumentsFailed int
code_SolicitudContextoFila : +DocumentsFound int
code_SolicitudContextoFila : +DocumentsIndexed int
code_SolicitudContextoFila : +DocumentsPartial int
code_SolicitudContextoFila : +DocumentsPaused int
code_SolicitudContextoFila : +DocumentsPending int
code_SolicitudContextoFila : +DocumentsProcessing int
code_SolicitudContextoFila : +DocumentsReady int
code_SolicitudContextoFila : +DocumentsStale int
code_SolicitudContextoFila : +DocumentsUnsupported int
code_SolicitudContextoFila : +FreshnessScore decimalNullable
code_SolicitudContextoFila : +Id long
code_SolicitudContextoFila : +IdSolicitud longNullable
code_SolicitudContextoFila : +IdTareaWf longNullable
code_SolicitudContextoFila : +IndexedAt DateTimeNullable
code_SolicitudContextoFila : +InventoryComplete bool
code_SolicitudContextoFila : +MetadataJson stringNullable
code_SolicitudContextoFila : +QualityScore decimalNullable
code_SolicitudContextoFila : +Radicado stringNullable
code_SolicitudContextoFila : +ScopeKey string
code_SolicitudContextoFila : +SolicitudIdentity string
code_SolicitudContextoFila : +SourceHash stringNullable
code_SolicitudContextoFila : +SourceUpdatedAt DateTimeNullable
code_SolicitudContextoFila : +UpdatedAt DateTime
```
