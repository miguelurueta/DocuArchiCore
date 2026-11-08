# 03-Estados — SCRUM-490

Código [code], actores [external] y estados/reglas [concept] se distinguen explícitamente.

```mermaid
flowchart LR
  concept_registrado["Alta confirmada [concept]"]
  concept_activo["Activo documental 0 [concept]"]
  concept_pendiente["Pendiente 1 [concept]"]
  concept_workflow["Workflow directo [concept]"]
  concept_registrado -->|modalidad 2 o 3| concept_activo
  concept_activo -->|envio autorizado existente| concept_pendiente
  concept_pendiente -->|toma autorizada existente| concept_activo
  concept_registrado -->|modalidad 1| concept_workflow
```
