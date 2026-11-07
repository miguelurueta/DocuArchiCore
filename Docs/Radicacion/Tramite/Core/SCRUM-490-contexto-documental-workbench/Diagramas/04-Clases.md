# 04-Clases — SCRUM-490

Código [code], actores [external] y estados/reglas [concept] se distinguen explícitamente.

```mermaid
classDiagram
  class code_reg["RegistrarRadicacionEntranteService [code]"]
  class code_take["TomarRadicadoPendienteService [code]"]
  class code_active["RadicacionPendienteEstadoActivoService [code]"]
  class code_mapper["ContextoDocumentalRadicacionMapper [code]"]
  class code_ireg["IRegistrarRadicacionEntranteService [code]"]
  class code_itake["ITomarRadicadoPendienteService [code]"]
  class code_iact["IRadicacionPendienteEstadoActivoService [code]"]
  code_reg ..|> code_ireg
  code_take ..|> code_itake
  code_active ..|> code_iact
```
