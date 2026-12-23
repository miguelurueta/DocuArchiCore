# 11-Clases-SolicitudDocumentalContextRequestDto

Alcance explícito SCRUM-434; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente; el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentalContextRequestDto["SolicitudDocumentalContextRequestDto [code]"]
code_SolicitudDocumentalContextRequestDto : +IdRespuestaRadicado longNullable
code_SolicitudDocumentalContextRequestDto : +IdRutaWorkflow intNullable
code_SolicitudDocumentalContextRequestDto : +IdTareaWorkflow longNullable
code_SolicitudDocumentalContextRequestDto : +Limits SolicitudDocumentContextLimitsDtoNullable
code_SolicitudDocumentalContextRequestDto : +Radicado stringNullable
code_SolicitudDocumentalContextRequestDto : +ResolutionSource stringNullable
code_SolicitudDocumentalContextRequestDto : +Tipo stringNullable
code_SolicitudDocumentalContextRequestDto : +WorkflowAccessMode stringNullable
```

Esta vista muestra los nombres reales de todos los parámetros, incluidos out/ref, y tipos abreviados para legibilidad; las firmas literales, tipos completos, valores predeterminados y retornos están en [04-Funciones.md](../04-Funciones.md). El constructor no devuelve un valor.
