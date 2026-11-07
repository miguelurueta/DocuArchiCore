# 01-Casos-De-Uso — SCRUM-490

Código [code], actores [external] y estados/reglas [concept] se distinguen explícitamente.

```mermaid
flowchart LR
  external_actor["Radicador autenticado [external]"]
  code_reg["RegistrarRadicacionEntranteService [code]"]
  code_take["TomarRadicadoPendienteService [code]"]
  code_active["RadicacionPendienteEstadoActivoService [code]"]
  concept_continuidad["Continuidad Workflow directa [concept]"]
  external_actor --> code_reg
  external_actor --> code_take
  external_actor --> code_active
  code_reg --> concept_continuidad
```
