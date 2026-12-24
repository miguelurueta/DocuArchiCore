# 11-Clases-SolicitudDocumentalContextRequestDt

Alcance explícito SCRUM-435; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La API consume el orquestador preparado. El indexador conserva su recorrido separado; no se ejecuta desde la lectura HTTP.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentalContextRequestDto["SolicitudDocumentalContextRequestDto [code]"]
code_SolicitudDocumentalContextRequestDto : +IdRespuestaRadicado longNullable
code_SolicitudDocumentalContextRequestDto : +IdRutaWorkflow intNullable
code_SolicitudDocumentalContextRequestDto : +IdTareaWorkflow longNullable
code_SolicitudDocumentalContextRequestDto : +IncluirFragmentos bool
code_SolicitudDocumentalContextRequestDto : +IncluirResumen bool
code_SolicitudDocumentalContextRequestDto : +IncluirUrlsTemporales bool
code_SolicitudDocumentalContextRequestDto : +Limits SolicitudDocumentContextLimitsDtoNullable
code_SolicitudDocumentalContextRequestDto : +Radicado stringNullable
code_SolicitudDocumentalContextRequestDto : +ResolutionSource stringNullable
code_SolicitudDocumentalContextRequestDto : +Tipo stringNullable
code_SolicitudDocumentalContextRequestDto : +WorkflowAccessMode stringNullable
```

Firmas completas, tipos de parámetros, atributos JSON y obligatoriedad declarada: [inventario](../04-Funciones.md). El constructor no devuelve valor. Los miembros implícitos del compilador no se inventan como campos declarados.
