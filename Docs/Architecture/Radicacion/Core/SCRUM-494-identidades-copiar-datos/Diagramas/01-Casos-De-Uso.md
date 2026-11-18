# SCRUM-494 — Casos-De-Uso

[Inventario](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md). Scope y referencias en documentation-local.json.

```mermaid
flowchart TD
external_usuario["Usuario autenticado [external]"]
code_controller["ConsultaPreviaRadicadoController [code]"]
concept_uc1["UC-01 Preview compatible [concept]"]
concept_uc2["UC-02 Referencia no acreditada [concept]"]
concept_uc3["UC-03 Error seguro [concept]"]
concept_uc4["UC-04 Fronteras preservadas [concept]"]
external_usuario --> code_controller
code_controller --> concept_uc1
code_controller --> concept_uc2
code_controller --> concept_uc3
code_controller --> concept_uc4
```
