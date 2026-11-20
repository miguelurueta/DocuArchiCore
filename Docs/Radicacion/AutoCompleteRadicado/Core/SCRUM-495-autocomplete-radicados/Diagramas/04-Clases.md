# SCRUM-495 — Clases

[Inventario](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md).

```mermaid
classDiagram
class code_controller["SugerenciasRadicadosController [code]"]
class code_servicio["BusquedaRadicadosService [code]"]
class code_iservicio["IBusquedaRadicadosService [code]"]
class code_repo["BusquedaRadicadosRepository [code]"]
class code_irepo["IBusquedaRadicadosRepository [code]"]
class code_errores["ErroresSugerenciasRadicados [code]"]
class code_criterios["CriteriosBusquedaRadicados [code]"]
class code_resultado["ResultadoSugerenciasRadicadosDto [code]"]
code_servicio ..|> code_iservicio
code_repo ..|> code_irepo
code_controller --> code_iservicio
code_servicio --> code_irepo
code_servicio --> code_errores
```
