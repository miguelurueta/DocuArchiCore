# 12-Clases-SolicitudDocumentalContextResponseD

Alcance explícito SCRUM-435; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La API consume el orquestador preparado. El indexador conserva su recorrido separado; no se ejecuta desde la lectura HTTP.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentalContextResponseDto["SolicitudDocumentalContextResponseDto [code]"]
class code_SolicitudSourceCoverageDto["SolicitudSourceCoverageDto [code]"]
code_SolicitudDocumentalContextResponseDto : +AgentContext AgentContextEnvelope
code_SolicitudDocumentalContextResponseDto : +Documents List~SolicitudDocumentContextDto~
code_SolicitudDocumentalContextResponseDto : +RequestedLimits SolicitudDocumentContextLimitsDto
code_SolicitudDocumentalContextResponseDto : +SchemaVersion string
code_SolicitudDocumentalContextResponseDto : +SourceCoverage SolicitudSourceCoverageDto
code_SolicitudSourceCoverageDto : +AuthorizedDocumentsEvaluated int
code_SolicitudSourceCoverageDto : +DocumentsExcluded int
code_SolicitudSourceCoverageDto : +DocumentsFailed int
code_SolicitudSourceCoverageDto : +DocumentsFound int
code_SolicitudSourceCoverageDto : +DocumentsPartial int
code_SolicitudSourceCoverageDto : +DocumentsPaused int
code_SolicitudSourceCoverageDto : +DocumentsPending int
code_SolicitudSourceCoverageDto : +DocumentsProcessing int
code_SolicitudSourceCoverageDto : +DocumentsReady int
code_SolicitudSourceCoverageDto : +DocumentsReturned int
code_SolicitudSourceCoverageDto : +DocumentsStale int
code_SolicitudSourceCoverageDto : +DocumentsUnsupported int
code_SolicitudSourceCoverageDto : +DocumentsWithFragments int
code_SolicitudSourceCoverageDto : +InventoryComplete bool
code_SolicitudSourceCoverageDto : +UnpreparedDocuments int
```

Firmas completas, tipos de parámetros, atributos JSON y obligatoriedad declarada: [inventario](../04-Funciones.md). El constructor no devuelve valor. Los miembros implícitos del compilador no se inventan como campos declarados.
