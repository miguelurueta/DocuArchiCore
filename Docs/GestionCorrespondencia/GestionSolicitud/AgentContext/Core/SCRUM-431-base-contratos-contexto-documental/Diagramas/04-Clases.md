# 04-Clases

Miembros propios reales (incluye privados); tipos acortados para lectura. Firmas completas y atributos en 04-Funciones.md. No se presentan miembros heredados como propios.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentalContextController["SolicitudDocumentalContextController [code]"]
class code_ISolicitudDocumentalContextService["ISolicitudDocumentalContextService [code]"]
class code_SolicitudDocumentalContextResponseDto["SolicitudDocumentalContextResponseDto [code]"]
code_SolicitudDocumentalContextController : +SolicitudDocumentalContextController(servicio  ISolicitudDocumentalContextService) void
code_SolicitudDocumentalContextController : +ConsultarContextoDocumentalSolicitudAsync(solicitud  SolicitudDocumentalContextRequestDto, cancelacion  CancellationToken) Task~IActionResult~
code_SolicitudDocumentalContextController --> code_ISolicitudDocumentalContextService
code_ISolicitudDocumentalContextService : +ConsultarContextoSolicitudAsync(solicitud  SolicitudDocumentalContextRequestDtoNullable, actor  ClaimsPrincipal, requestId  string, cancelacion  CancellationToken   default) Task~AppResponses~SolicitudDocumentalContextResponseDto~~
code_SolicitudDocumentalContextResponseDto : +AgentContext AgentContextEnvelope
code_SolicitudDocumentalContextResponseDto : +Documents List~SolicitudDocumentContextDto~
code_SolicitudDocumentalContextResponseDto : +RequestedLimits SolicitudDocumentContextLimitsDto
code_SolicitudDocumentalContextResponseDto : +SourceCoverage SolicitudSourceCoverageDto
```
