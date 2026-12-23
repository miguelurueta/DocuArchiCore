# 03-Estados

Alcance explícito SCRUM-434; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente; el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
flowchart TB
concept_ready["ready [concept]"]
concept_partial["partial [concept]"]
concept_empty["empty [concept]"]
concept_failed["failed [concept]"]
concept_stale["stale [concept]"]
concept_ready -->|cobertura incompleta o limite| concept_partial
concept_stale -->|inventario incompleto| concept_partial
concept_failed -->|inventario incompleto| concept_partial
concept_empty -->|solo inventario completo sin documentos| concept_empty
```
