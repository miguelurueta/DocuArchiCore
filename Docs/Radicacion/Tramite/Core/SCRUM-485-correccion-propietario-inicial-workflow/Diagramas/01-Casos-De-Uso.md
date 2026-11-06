# 01-Casos-De-Uso — SCRUM-485 ampliado

Convención: [code] identifica un tipo real y sus llamadas se resuelven por firma exacta; [external] identifica un actor externo; [concept] identifica un resultado o estado funcional, sin resolución como símbolo.

```mermaid
flowchart TD
  external_actor["Radicador autenticado [external]"]
  code_reg["RegistrarRadicacionEntranteService [code]"]
  code_pending["TomarRadicadoPendienteService [code]"]
  code_due["FechaLimiteRespuestaService [code]"]
  concept_UC_01["UC-01 [concept]"]
  concept_UC_02["UC-02 [concept]"]
  concept_UC_03["UC-03 [concept]"]
  concept_UC_04["UC-04 [concept]"]
  concept_UC_05["UC-05 [concept]"]
  concept_UC_06["UC-06 [concept]"]
  concept_UC_07["UC-07 [concept]"]
  code_reg --> concept_UC_07
  concept_UC_08["UC-08 [concept]"]
  code_reg --> concept_UC_08
  external_actor --> code_reg
  external_actor --> code_pending
  external_actor --> code_due
  code_reg --> concept_UC_01
  code_reg --> concept_UC_02
  code_reg --> concept_UC_03
  code_pending --> concept_UC_04
  code_reg --> concept_UC_05
  code_due --> concept_UC_06
  concept_UC_09["UC-09 [concept]"]
  code_reg --> concept_UC_09
  concept_UC_10["UC-10 [concept]"]
  code_reg --> concept_UC_10
  concept_UC_11["UC-11 [concept]"]
  code_reg --> concept_UC_11
```

UC-01..11 se detallan con actores, precondiciones, alternativas, errores y resultados en 02-Modelo-De-Requerimientos.md.

Fuentes: `MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs`, `MiApp.Services/Service/Radicacion/Tramite/TomarRadicadoPendienteService.cs`, `MiApp.Services/Service/Radicacion/Tramite/FechaLimiteRespuestaService.cs`. Trazabilidad y firmas: diagram-contract.json y 04-Funciones.md.
