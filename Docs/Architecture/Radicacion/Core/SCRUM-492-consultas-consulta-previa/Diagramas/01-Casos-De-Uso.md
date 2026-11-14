# SCRUM-492 — Casos-De-Uso

[Inventario](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md). Diagrama del código local, sin declarar aceptación completa.

```mermaid
flowchart TD
external_usuario["Usuario autenticado [external]"]
code_controller["ConsultaPreviaRadicadoController [code]"]
concept_uc1["UC-01 Estructura y selecciones [concept]"]
concept_uc2["UC-02 Listado y total [concept]"]
concept_uc3["UC-03 Detalle directo [concept]"]
concept_uc4["UC-04 Autocomplete [concept]"]
concept_uc5["UC-05 Acciones previas intactas [concept]"]
external_usuario --> code_controller
code_controller --> concept_uc1
code_controller --> concept_uc2
code_controller --> concept_uc3
code_controller --> concept_uc4
code_controller --> concept_uc5
```
