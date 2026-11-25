# Estados y decisión de resultado

Diagrama conceptual de decisiones, no un enum único. La misma asignación revierte el trabajo de lectura, comprueba representaciones y devuelve 200/CambioAplicado=false; no pasa por una auditoría funcional nueva. Una confirmación cuya respuesta se pierde puede acreditarse y devolver éxito. Una contradicción o lectura indeterminada conserva el material para reconciliación.

```mermaid
flowchart TD
    concept_inicio["Validaciones y preparación [concept]"]
    concept_material["Material durable preparado si aplica XML [concept]"]
    concept_auditoria["Auditoría identificada y reemplazos [concept]"]
    concept_commit["Decisión de commit [concept]"]
    concept_confirmada["Confirmada [concept]"]
    concept_no_confirmada["NoConfirmada [concept]"]
    concept_indeterminada["Indeterminada [concept]"]
    concept_exito["200 resultado acreditado [concept]"]
    concept_fallo["500 reversión acreditada [concept]"]
    concept_pendiente["500 recuperación pendiente [concept]"]
    concept_inicio --> concept_material
    concept_material --> concept_auditoria
    concept_auditoria --> concept_commit
    concept_commit --> concept_confirmada
    concept_commit --> concept_no_confirmada
    concept_commit --> concept_indeterminada
    concept_confirmada --> concept_exito
    concept_no_confirmada --> concept_fallo
    concept_indeterminada --> concept_pendiente
```
