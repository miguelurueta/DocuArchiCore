# SCRUM-487 — 03-Estados.md

Convención: code_ referencia un tipo real [code]; external_ identifica un actor fuera del código [external]; concept_ representa un estado o condición, con motivo explícito en el contrato [concept].

```mermaid
flowchart TD
concept_activo["DA activo 0 [concept]"]
concept_pendiente["DA pendiente 1 [concept]"]
concept_plan["Origen unico y autorizado [concept]"]
concept_rechazo["Rechazo sin efectos confirmados [concept]"]
concept_enviado["DA enviado 2 [concept]"]
concept_workflow["Actividad posterior Workflow [concept]"]
concept_activo --> concept_plan
concept_pendiente --> concept_rechazo
concept_plan -->|commit atomico| concept_enviado
concept_plan -->|cambio o fallo; rollback| concept_activo
concept_enviado --> concept_workflow
concept_workflow -->|sin repetir cierre DA| concept_workflow
```

Trazabilidad contrastada: Estados y condiciones respaldados por WorkflowTerminationPreparationResolver y el motor de transición, inventariados en 04-Funciones.md.
