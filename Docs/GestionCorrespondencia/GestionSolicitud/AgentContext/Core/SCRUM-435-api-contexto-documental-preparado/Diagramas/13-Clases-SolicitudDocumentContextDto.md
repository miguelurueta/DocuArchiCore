# 13-Clases-SolicitudDocumentContextDto

Alcance explícito SCRUM-435; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La API consume el orquestador preparado. El indexador conserva su recorrido separado; no se ejecuta desde la lectura HTTP.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentContextDto["SolicitudDocumentContextDto [code]"]
code_SolicitudDocumentContextDto : +Availability string
code_SolicitudDocumentContextDto : +AvailabilityReason string
code_SolicitudDocumentContextDto : +ExtractionRef stringNullable
code_SolicitudDocumentContextDto : +Fragments List~SolicitudDocumentFragmentDto~
code_SolicitudDocumentContextDto : +SourceVersion stringNullable
code_SolicitudDocumentContextDto : +StableSourceId string
code_SolicitudDocumentContextDto : +Summary stringNullable
```

Firmas completas, tipos de parámetros, atributos JSON y obligatoriedad declarada: [inventario](../04-Funciones.md). El constructor no devuelve valor. Los miembros implícitos del compilador no se inventan como campos declarados.
