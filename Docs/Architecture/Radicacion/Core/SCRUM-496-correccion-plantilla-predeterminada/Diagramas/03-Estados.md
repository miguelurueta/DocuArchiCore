# Estados SCRUM-496

Se conservan los IDs; histórico inactivo o saliente no autoriza estas transiciones. La exclusión existente protege un activo por usuario/plantilla.

```mermaid
flowchart LR
  concept_sin["Sin estado propio [concept]"]
  concept_activo["Activo propio estado 0 [concept]"]
  concept_pendiente["Pendiente propio estado 1 [concept]"]
  concept_rechazo["Rechazo por propietario estado o plantilla [concept]"]
  code_enviar["EnviarRadicadoPendienteService [code]"]
  code_tomar["TomarRadicadoPendienteService [code]"]
  concept_sin -->|Alta confirmada| concept_activo
  concept_activo --> code_enviar
  code_enviar -->|0 a 1| concept_pendiente
  concept_pendiente --> code_tomar
  code_tomar -->|1 a 0 con exclusion| concept_activo
  code_enviar --> concept_rechazo
  code_tomar --> concept_rechazo
```
