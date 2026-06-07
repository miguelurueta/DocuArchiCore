# Repo Impact Plan

## Ticket

- Jira key: `SCRUM-259`
- Summary: `CREAR-CATALOGO-MULTIREPO`
- Coordinator change: `openspec/changes/scrum-259-crear-catalogo-multirepo/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | yes | implementation_required | contiene OpenSpec, `openspec/context/repo-catalog.json`, validacion pasiva y script npm | done | https://github.com/miguelurueta/DocuArchiCore/pull/332 | pending | in_review |
| DocuArchi.Api | yes | traceability_only | declarado en catalogo; sin diff funcional en este ticket | pending | n/a | pending | tracked |
| DocuArchiCore.Abstractions | yes | traceability_only | declarado en catalogo; sin diff funcional en este ticket | pending | n/a | pending | tracked |
| MiApp.DTOs | yes | traceability_only | declarado en catalogo; sin diff funcional en este ticket | pending | n/a | pending | tracked |
| MiApp.Models | yes | traceability_only | declarado en catalogo; sin diff funcional en este ticket | pending | n/a | pending | tracked |
| MiApp.Repository | yes | traceability_only | declarado en catalogo y boundary `Repository -> Services` prohibido declarativamente; sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Services | yes | traceability_only | declarado en catalogo; sin diff funcional en este ticket | pending | n/a | pending | tracked |
| DocuArchiCore.Web | yes | traceability_only | declarado como opcional, no requerido para backend build y solo materializable con impacto UI explicito; sin diff funcional | pending | n/a | pending | tracked |

## Operating Rule

Solo `DocuArchiCore` debe abrir branch/commit/PR para SCRUM-259. Los repos satelite quedan en `traceability_only` porque el cambio no modifica codigo, proyectos, referencias ni configuracion dentro de esos repos.

## No Runtime Change Rule

Este cambio no debe modificar:

- deteccion actual de repos impactados en `opsxj`;
- clonacion/materializacion de repos;
- ramas y PRs de repos satelite;
- `DocuArchiCore.sln`;
- `.csproj`;
- build backend;
- `DocuArchiCore.Web`.

## Future Follow-Up

Los siguientes prompts pueden consumir el catalogo:

- Prompt 2: `opsxj:workspace:guard`.
- Prompt 2B: `ChangedOnly` avanzado + merge-base + output JSON.
- Prompt 2C: secret scanner enterprise + baseline avanzado.
- Prompt 2D: CI/Codespaces enforcement.
- Prompt 4: bootstrap/doctor desde catalogo.

