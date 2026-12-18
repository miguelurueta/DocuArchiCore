# Estados de la base contractual

No hay transición ready ni jobs OCR en esta fase. Son estados de respuesta, no escrituras de trámite.

```mermaid
stateDiagram-v2
state "Entrada validada [concept]" as concept_Entrada
state "Error HTTP controlado [concept]" as concept_Rechazo
state "partial [concept]" as concept_Partial
state "empty [concept]" as concept_Empty
[*] --> concept_Entrada
concept_Entrada --> concept_Rechazo: validación o acreditación fallida
concept_Entrada --> concept_Partial: documentos autorizados o inventario incompleto
concept_Entrada --> concept_Empty: completo y sin autorizados
concept_Rechazo --> [*]
concept_Partial --> [*]
concept_Empty --> [*]
```
