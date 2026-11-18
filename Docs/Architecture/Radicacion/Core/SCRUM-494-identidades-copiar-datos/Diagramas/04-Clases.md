# SCRUM-494 — Clases

[Inventario](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md). Scope y referencias en documentation-local.json.

```mermaid
classDiagram
class code_controller["ConsultaPreviaRadicadoController [code]"]
class code_servicio["ConsultaPreviaRadicadoActionService [code]"]
class code_iservicio["IConsultaPreviaRadicadoActionService [code]"]
class code_repo["ConsultaPreviaRadicadoActionRepository [code]"]
class code_irepo["IConsultaPreviaRadicadoActionRepository [code]"]
class code_errores["ConsultaPreviaRadicadoErrorResponseFactory [code]"]
class code_referencias["ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel [code]"]
code_repo ..|> code_irepo
code_servicio ..|> code_iservicio
code_servicio --> code_errores
```
