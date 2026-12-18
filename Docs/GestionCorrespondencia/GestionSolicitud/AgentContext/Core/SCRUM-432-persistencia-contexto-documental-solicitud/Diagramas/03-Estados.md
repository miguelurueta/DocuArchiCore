# 03-Estados

Vista de persistencia interna de SCRUM-432. Firmas completas en inventario y decisiones en el flujo TXT. No representa una API ni un lector OCR terminado.

```mermaid
stateDiagram-v2
state "partial [concept]" as concept_partial
state "empty [concept]" as concept_empty
state "ready [concept]" as concept_ready
state "failed [concept]" as concept_failed
state "stale [concept]" as concept_stale
[*] --> concept_partial
concept_partial --> concept_empty: inventario completo sin documentos
concept_partial --> concept_ready: completo y todos listos
concept_ready --> concept_partial: inventario incompleto o mixto
concept_ready --> concept_stale: completo y todos stale
concept_partial --> concept_failed: completo y todos failed
concept_ready --> concept_empty: desvinculacion completa
```
