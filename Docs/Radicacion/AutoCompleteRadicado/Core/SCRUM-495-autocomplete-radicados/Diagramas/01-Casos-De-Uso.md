# SCRUM-495 — Casos-De-Uso

[Inventario](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md).

```mermaid
flowchart TD
external_usuario["Usuario autenticado [external]"]
code_controller["SugerenciasRadicadosController [code]"]
concept_uc1["UC-01 Buscar sugerencias [concept]"]
concept_uc2["UC-02 Rechazar solicitud o configuración [concept]"]
concept_uc3["UC-03 Rechazar identidad o fallo de dependencia [concept]"]
concept_uc4["UC-04 Seguridad y cancelación [concept]"]
external_usuario --> code_controller
code_controller --> concept_uc1
code_controller --> concept_uc2
code_controller --> concept_uc3
code_controller --> concept_uc4
```
