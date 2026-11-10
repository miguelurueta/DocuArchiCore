# Casos de uso

```mermaid
flowchart LR
  external_a["A: actor del alta [external]"]
  external_b["B: responsable operativo [external]"]
  external_c["C: tercero [external]"]
  concept_entrega["Entrega gestionada atomica A a B; SCRUM-418 [concept]"]
  code_controller["PreparacionRespuestaController [code]"]
  code_service["PreparacionRespuestaService [code]"]
  concept_resultado["Propietario A preservado; acceso solo a responsable autorizado [concept]"]
  external_a --> concept_entrega
  concept_entrega --> external_b
  external_b --> code_controller
  external_a --> code_controller
  external_c --> code_controller
  code_controller --> code_service
  code_service --> concept_resultado
```
