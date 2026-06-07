# Repo Impact Plan

## Ticket

- Jira key: `SCRUM-259`
- Summary: `CREAR-CATALOGO-MULTIREPO`
- Coordinator change: `openspec/changes/scrum-259-crear-catalogo-multirepo/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | yes | implementation_required | contiene OpenSpec, `openspec/context/repo-catalog.json`, validacion pasiva y script npm | done | https://github.com/miguelurueta/DocuArchiCore/pull/332 | pending | in_review |
| DocuArchi.Api | no | no_code_change | declarado en catalogo; sin diff funcional en este ticket | n/a | n/a | n/a | n_a |
| DocuArchiCore.Abstractions | no | no_code_change | declarado en catalogo; sin diff funcional en este ticket | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | declarado en catalogo; sin diff funcional en este ticket | n/a | n/a | n/a | n_a |
| MiApp.Models | no | no_code_change | declarado en catalogo; sin diff funcional en este ticket | n/a | n/a | n/a | n_a |
| MiApp.Repository | no | no_code_change | declarado en catalogo y boundary `Repository -> Services` prohibido declarativamente; sin diff funcional | n/a | n/a | n/a | n_a |
| MiApp.Services | no | no_code_change | declarado en catalogo; sin diff funcional en este ticket | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | declarado como opcional, no requerido para backend build y solo materializable con impacto UI explicito; sin diff funcional | n/a | n/a | n/a | n_a |

## Operating Rule

Solo `DocuArchiCore` debe abrir branch/commit/PR para SCRUM-259. Los repos satelite quedan en `no_code_change` porque el cambio no modifica codigo, proyectos, referencias ni configuracion dentro de esos repos. Aunque aparecen declarados en el catalogo, no deben pasar por publish/archive satelite en este ticket.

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
