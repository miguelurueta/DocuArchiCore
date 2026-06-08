# Repo Impact Plan - SCRUM-261

## Ticket

- Jira key: `SCRUM-261`
- Summary: `IMPLEMENTACION-WORKSPACE-GUARD-CLI`
- Coordinator change: `openspec/changes/scrum-261-implementacion-workspace-guard-cli/`
- Fase: `PROMPT 3A - CLI gates`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | yes | implementation_required | contiene `Tools/jira-open/opsxj.ps1`, pruebas de tooling, OpenSpec y documentacion | done | https://github.com/miguelurueta/DocuArchiCore/pull/335 | pending | in_review |
| DocuArchi.Api | no | no_code_change | el guard lo puede inspeccionar via catalogo, pero no requiere diff funcional | n/a | n/a | n/a | n_a |
| DocuArchiCore.Abstractions | no | no_code_change | sin cambios de contratos ni referencias | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | Web sigue fuera del build backend; sin impacto UI | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | sin cambios de DTOs | n/a | n/a | n/a | n_a |
| MiApp.Services | no | no_code_change | sin cambios de services | n/a | n/a | n/a | n_a |
| MiApp.Repository | no | no_code_change | sin cambios de repository | n/a | n/a | n/a | n_a |
| MiApp.Models | no | no_code_change | sin cambios de models | n/a | n/a | n/a | n_a |

## Operating Rule

Este cambio solo debe abrir PR funcional en `DocuArchiCore`.

Los repos satelite aparecen para trazabilidad arquitectonica, pero no deben recibir branches, commits ni PRs vacios.

## Components To Review

| Componente | Revision esperada |
|---|---|
| `Tools/jira-open/opsxj.ps1` | Integracion de guard en `orchestrate:new`, `orchestrate:publish`, `orchestrate:archive`. |
| `Tools/jira-open/workspace-guard.ps1` | Solo consumo; no recrear guard base salvo ajustes menores indispensables. |
| `Tools/jira-open/package.json` | Solo si se agrega script de pruebas nuevo. |
| `openspec/context/repo-catalog.json` | Solo lectura; no modificar en SCRUM-261. |
| `openspec/context/workspace-guard-baseline.json` | Solo lectura; no modificar salvo ajuste menor justificado. |
| `Docs/Architecture/MultiRepo/` | Documentacion tecnica de CLI gates. |
| `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md` | Actualizacion de estado de gobernanza. |

## Out Of Scope

No modificar:

- GitHub Actions;
- Codespaces;
- repos satelite;
- `.sln` o `.csproj` productivos;
- codigo .NET productivo;
- scanner enterprise de secretos;
- merge-base avanzado de `ChangedOnly`.
