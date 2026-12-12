# Estados de concesión y resultado durable

Estados del contrato, no clases. El evento es atómico; auditoría fallida revierte la transición. No hay versión global/ABA ni invalidación de JWT.

```mermaid
stateDiagram-v2
state "Relacion ausente [concept]" as concept_ausente
state "Relacion activa [concept]" as concept_activo
state "Relacion inactiva [concept]" as concept_inactivo
state "409 sin cambio [concept]" as concept_conflicto
state "Replay reautorizado [concept]" as concept_replay
[*] --> concept_ausente
concept_ausente --> concept_activo: asignar esperado ausente
concept_inactivo --> concept_activo: asignar esperado inactivo
concept_activo --> concept_inactivo: revocar esperado activo
concept_activo --> concept_activo: asignar activo, noop
concept_inactivo --> concept_inactivo: revocar inactivo, noop
concept_ausente --> concept_ausente: revocar ausente, sin insertar
concept_activo --> concept_conflicto: expectativa o huella divergente
concept_inactivo --> concept_conflicto: expectativa o huella divergente
concept_ausente --> concept_conflicto: expectativa o huella divergente
concept_activo --> concept_replay: misma key e intencion
concept_inactivo --> concept_replay: misma key e intencion
```
