# 03-Estados — SCRUM-485 ampliado

Convención: [code] identifica un tipo real y sus llamadas se resuelven por firma exacta; [external] identifica un actor externo; [concept] identifica un resultado o estado funcional, sin resolución como símbolo.

```mermaid
flowchart TD
  code_repo["RegistrarRadicacionEntranteRepository [code]"]
  code_bind["RaRadEstadosModuloRadicacionR [code]"]
  concept_ready["Contexto validado [concept]"]
  concept_reject["Activo existente: rechazo [concept]"]
  concept_da0["Estado DA 0 y plantilla 2 [concept]"]
  concept_wf["Tarea Workflow creada [concept]"]
  concept_bound["Estado DA 0 y plantilla 7 [concept]"]
  concept_partial["Fallo después de DA [concept]"]
  concept_support["Soporte backend 3: DA 0 y plantilla 7 [concept]"]
  code_repo -->|Backend 3, commit DA| concept_support
  concept_ready --> code_repo
  code_repo --> concept_reject
  code_repo -->|Modalidad 2| concept_da0
  concept_da0 --> concept_wf
  concept_da0 --> concept_partial
  concept_wf --> code_bind
  code_bind --> concept_bound
  code_bind --> concept_partial
  concept_reserved1["Modalidad1: plantilla4 sin estado DA [concept]"]
  concept_transferred1["Tarea marcador0 selección NULL y plantilla1 [concept]"]
  code_repo -->|Modalidad1 commit DA| concept_reserved1
  concept_reserved1 --> code_bind
  code_bind -->|Traspaso modalidad1 confirmado| concept_transferred1
  concept_reserved1 -->|Fallo parcial conserva alta| concept_partial
```

La toma de pendiente realiza DA 1 a 0 con exclusión; el alta de modalidad 2 conserva DA 0. No representa DA 0 a 2 ni terminación posterior. Una transacción DA revertida no implica rollback distribuido de una tarea Workflow ya creada.

Fuentes: `MiApp.Repository/Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs`, `MiApp.Repository/Repositorio/Radicador/PlantillaRadicado/RaRadEstadosModuloRadicacionR.cs`. Trazabilidad y firmas: diagram-contract.json y 04-Funciones.md.

Modalidad backend 3 confirma plantilla 7 directamente en DA, sin Q06/Q07 ni tarea Workflow. Este diagrama no afirma cierre 0 a 2 del soporte. Fuentes adicionales: `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroRadicacionPolicyService.cs` y `ValoresInternosAltaRadicacion.cs`.

Precondición vigente del alta: la selección informada de expediente se confirma antes de llegar a la transacción DA; si falta siendo obligatoria, es inexistente/inactiva o falla su consulta, no se crea ningún estado ni se incrementa el consecutivo. No altera estados0/1/2 ni los marcadores documentales. Fuente adicional: ExpedienteRepository.ConsultarExpedienteParaRadicacionAsync y RegistrarRadicacionEntranteService.ValidarExpedienteRelacionadoAntesDelAltaAsync, detalladas en 26-Expediente-Relacionado-Obligatorio-Y-Validado.md.
