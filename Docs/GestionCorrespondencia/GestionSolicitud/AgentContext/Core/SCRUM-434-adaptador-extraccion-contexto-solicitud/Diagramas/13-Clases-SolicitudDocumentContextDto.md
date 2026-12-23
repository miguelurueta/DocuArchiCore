# 13-Clases-SolicitudDocumentContextDto

Alcance explícito SCRUM-434; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente; el adaptador interno no está conectado al endpoint hasta SCRUM-435.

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

Esta vista muestra los nombres reales de todos los parámetros, incluidos out/ref, y tipos abreviados para legibilidad; las firmas literales, tipos completos, valores predeterminados y retornos están en [04-Funciones.md](../04-Funciones.md). El constructor no devuelve un valor.
