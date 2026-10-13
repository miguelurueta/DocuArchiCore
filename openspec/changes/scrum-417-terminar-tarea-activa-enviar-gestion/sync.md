# Repo Impact Plan

## Ticket

- Jira key: `SCRUM-417`
- Summary: `TERMINAR-TAREA-ACTIVA-ENVIAR-GESTION`
- Coordinator change: `openspec/changes/scrum-417-terminar-tarea-activa-enviar-gestion/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | Registro DI productivo y pruebas de composición/contrato | pending | pending | pending | todo |
| DocuArchiCore | yes | implementation_required | Coordinación OpenSpec, pruebas integradas y documentación; sin código productivo | done | https://github.com/miguelurueta/DocuArchiCore/pull/690 | pending | planning |
| DocuArchiCore.Abstractions | no | no_code_change | No requiere contratos transversales | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | Frontend fuera de alcance | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | No cambia el contrato HTTP público | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | Gateway real, autorización, despacho por modalidad y errores seguros | pending | pending | pending | todo |
| MiApp.Repository | yes | implementation_required | Lectura parametrizada de tarea activa y relación tarea–Radicación | pending | pending | pending | todo |
| MiApp.Models | yes | implementation_required | Ampliación del contexto interno confiable del gateway | pending | pending | pending | todo |

## Operating Rule

- Implementar sólo en filas `implementation_required` y únicamente desde rutas canónicas.
- Secuencia: `MiApp.Models` → `MiApp.Repository` → `MiApp.Services` → `DocuArchi.Api` → `DocuArchiCore`.
- `DocuArchiCore` conserva coordinación, pruebas integradas, tooling y documentación; no recibe código productivo.
- No modificar DTO público, Abstractions, Web/React, esquema ni `CloseRadication`.
- `WorkflowManagedDestination` permanece cerrado si la capacidad complementaria no es ejecutable.

## Dependency Resolution

Schema version: 1.0
Source: architectural refinement after `opsxj:orchestrate:new`

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No external dependency is pinned during planning |
