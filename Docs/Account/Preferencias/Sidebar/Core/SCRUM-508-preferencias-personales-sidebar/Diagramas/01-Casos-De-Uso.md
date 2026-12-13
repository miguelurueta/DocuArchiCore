# 01-Casos-De-Uso

```mermaid
flowchart LR
external_usuario["Usuario autenticado [external]"]
code_controller["PreferenciaSidebarController [code]"]
code_service["PreferenciaSidebarService [code]"]
concept_consultar(["UC-01 Consultar sin escritura [concept]"])
concept_guardar(["UC-02 Guardar o restablecer el par [concept]"])
external_usuario --> code_controller
code_controller --> code_service
code_service --> concept_consultar
code_service --> concept_guardar
```
