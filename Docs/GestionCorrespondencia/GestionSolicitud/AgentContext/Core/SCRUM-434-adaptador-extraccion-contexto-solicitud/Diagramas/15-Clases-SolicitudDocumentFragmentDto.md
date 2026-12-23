# 15-Clases-SolicitudDocumentFragmentDto

Alcance explícito SCRUM-434; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente; el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentFragmentDto["SolicitudDocumentFragmentDto [code]"]
code_SolicitudDocumentFragmentDto : +FragmentId string
code_SolicitudDocumentFragmentDto : +Page intNullable
code_SolicitudDocumentFragmentDto : +Text string
```

Esta vista muestra los nombres reales de todos los parámetros, incluidos out/ref, y tipos abreviados para legibilidad; las firmas literales, tipos completos, valores predeterminados y retornos están en [04-Funciones.md](../04-Funciones.md). El constructor no devuelve un valor.
