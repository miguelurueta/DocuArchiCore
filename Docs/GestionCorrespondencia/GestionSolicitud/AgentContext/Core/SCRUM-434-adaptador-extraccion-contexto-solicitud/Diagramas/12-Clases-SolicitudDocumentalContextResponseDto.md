# 12-Clases-SolicitudDocumentalContextResponseDto

Alcance explícito SCRUM-434; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente; el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentalContextResponseDto["SolicitudDocumentalContextResponseDto [code]"]
class code_SolicitudSourceCoverageDto["SolicitudSourceCoverageDto [code]"]
code_SolicitudDocumentalContextResponseDto : +AgentContext AgentContextEnvelope
code_SolicitudDocumentalContextResponseDto : +Documents List~SolicitudDocumentContextDto~
code_SolicitudDocumentalContextResponseDto : +RequestedLimits SolicitudDocumentContextLimitsDto
code_SolicitudDocumentalContextResponseDto : +SourceCoverage SolicitudSourceCoverageDto
code_SolicitudSourceCoverageDto : +AuthorizedDocumentsEvaluated int
code_SolicitudSourceCoverageDto : +DocumentsReturned int
code_SolicitudSourceCoverageDto : +DocumentsWithFragments int
code_SolicitudSourceCoverageDto : +InventoryComplete bool
code_SolicitudSourceCoverageDto : +UnpreparedDocuments int
```

Esta vista muestra los nombres reales de todos los parámetros, incluidos out/ref, y tipos abreviados para legibilidad; las firmas literales, tipos completos, valores predeterminados y retornos están en [04-Funciones.md](../04-Funciones.md). El constructor no devuelve un valor.
