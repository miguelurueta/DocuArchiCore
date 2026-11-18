# SCRUM-493 — Clases

[Inventario](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md). Alcance definido en documentation-local.json.

```mermaid
classDiagram
class code_servicio["ConsultaPreviaRadicadoActionService [code]"]
class code_repo["ConsultaPreviaRadicadoActionRepository [code]"]
class code_irepo["IConsultaPreviaRadicadoActionRepository [code]"]
class code_errores["ConsultaPreviaRadicadoErrorResponseFactory [code]"]
code_repo ..|> code_irepo
code_servicio --> code_errores
```
