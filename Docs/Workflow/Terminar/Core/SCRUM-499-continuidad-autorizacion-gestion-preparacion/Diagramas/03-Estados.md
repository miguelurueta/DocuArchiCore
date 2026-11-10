# Estados observables y lectura

```mermaid
flowchart TD
  concept_origen["Origen Workflow de A activo; DA estado 0 [concept]"]
  concept_entrega["Entrega gestionada atomica A a B; SCRUM-418 [concept]"]
  concept_sucesor["Origen cerrado; sucesor de B activo; DA estado 2 [concept]"]
  code_service["PreparacionRespuestaService [code]"]
  concept_lectura["Preparacion autorizada sin escrituras; puedeConfirmar=false [concept]"]
  concept_denegado["Actor ajeno o asignacion ausente: 403 sin contexto [concept]"]
  concept_conflicto["Contexto autorizado inconsistente: 409 [concept]"]
  concept_fallo["Lectura fallida: 500 con diagnostico seguro [concept]"]
  concept_origen --> concept_entrega --> concept_sucesor
  concept_sucesor --> code_service
  code_service --> concept_lectura
  code_service --> concept_denegado
  code_service --> concept_conflicto
  code_service --> concept_fallo
  concept_lectura --> concept_sucesor
```

Los estados son conceptos del recorrido persistido, no clases nuevas. Preparación no cambia responsabilidad, propietario, área ni estado.
