# 12-Clases-Entrada

Miembros propios reales (incluye privados); tipos acortados para lectura. Firmas completas y atributos en 04-Funciones.md. No se presentan miembros heredados como propios.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentalContextRequestDto["SolicitudDocumentalContextRequestDto [code]"]
class code_SolicitudDocumentContextLimitsDto["SolicitudDocumentContextLimitsDto [code]"]
code_SolicitudDocumentalContextRequestDto : +IdRespuestaRadicado longNullable
code_SolicitudDocumentalContextRequestDto : +IdRutaWorkflow intNullable
code_SolicitudDocumentalContextRequestDto : +IdTareaWorkflow longNullable
code_SolicitudDocumentalContextRequestDto : +Limits SolicitudDocumentContextLimitsDtoNullable
code_SolicitudDocumentalContextRequestDto : +Radicado stringNullable
code_SolicitudDocumentalContextRequestDto : +ResolutionSource stringNullable
code_SolicitudDocumentalContextRequestDto : +Tipo stringNullable
code_SolicitudDocumentalContextRequestDto : +WorkflowAccessMode stringNullable
code_SolicitudDocumentContextLimitsDto : +MaxCharacters int
code_SolicitudDocumentContextLimitsDto : +MaxDocuments int
code_SolicitudDocumentContextLimitsDto : +MaxFragmentsPerDocument int
```
