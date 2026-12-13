# 03-Estados

```mermaid
stateDiagram-v2
state "Sin fila - revision 0 [concept]" as concept_ausente
state "Par confirmado - revision positiva [concept]" as concept_persistida
state "Conflicto 409 - sin cambio [concept]" as concept_conflicto
state "Commit incierto - reconciliar GET [concept]" as concept_incierto
[*] --> concept_ausente
concept_ausente --> concept_ausente: GET sin insertar
concept_ausente --> concept_persistida: PUT revision 0 y commit confirmado
concept_persistida --> concept_persistida: mismo par vigente o cambio confirmado
concept_ausente --> concept_conflicto: revision positiva sin fila
concept_persistida --> concept_conflicto: revision obsoleta o cambio real en maximo
concept_conflicto --> concept_persistida: GET del estado confirmado
concept_persistida --> concept_incierto: confirmacion no acreditable
concept_incierto --> concept_persistida: GET de reconciliacion
```
