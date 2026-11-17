# SCRUM-493 — Casos-De-Uso

[Inventario](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md). Alcance definido en documentation-local.json.

```mermaid
flowchart TD
external_usuario["Usuario autenticado [external]"]
code_controller["ConsultaPreviaRadicadoController [code]"]
concept_uc1["UC-01 Anexar expediente [concept]"]
concept_uc2["UC-02 Relacionar radicados [concept]"]
concept_uc3["UC-03 Lecturas de contexto [concept]"]
concept_uc4["UC-04 Copia de contexto [concept]"]
external_usuario --> code_controller
code_controller --> concept_uc1
code_controller --> concept_uc2
code_controller --> concept_uc3
code_controller --> concept_uc4
```
