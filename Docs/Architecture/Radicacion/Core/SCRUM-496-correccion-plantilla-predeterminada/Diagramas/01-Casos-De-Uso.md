# Casos de uso SCRUM-496

UC-01 consulta; UC-02 alta; UC-03 transiciones; UC-04 diagnóstico. La topología muestra responsabilidades, no una nueva ruta HTTP.

```mermaid
flowchart TD
  external_actor["Usuario autenticado React [external]"]
  code_default["PlantillaRadicacionDefaultService [code]"]
  code_selector["SystemPlantillaRadicadoR [code]"]
  code_alta["RegistrarRadicacionEntranteService [code]"]
  code_persistencia["RegistrarRadicacionEntranteRepository [code]"]
  concept_rechazo["Rechazo seguro sin escritura [concept]"]
  concept_confirmacion["Documento y estado confirmados [concept]"]
  external_actor --> code_default
  code_default --> code_selector
  code_selector --> concept_rechazo
  external_actor --> code_alta
  code_alta --> code_selector
  code_alta --> code_persistencia
  code_persistencia --> code_selector
  code_persistencia --> concept_confirmacion
```
