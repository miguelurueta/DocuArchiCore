# Repo Impact Plan

## Ticket

- Jira key: `SCRUM-262`
- Summary: `IMPLEMENTACION-WORKSPACE-DOCTOR`
- Coordinator change: `openspec/changes/scrum-262-implementacion-workspace-doctor/`
- Pull request: https://github.com/miguelurueta/DocuArchiCore/pull/337

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | yes | implementation_required | contiene `Tools/jira-open`, OpenSpec, docs y catalogos de contexto | done | https://github.com/miguelurueta/DocuArchiCore/pull/337 | pending | in_review |
| DocuArchi.Api | no | validation_only | doctor/bootstrap validan presencia, proyecto, Swagger opcional y referencias; sin diff funcional esperado ni PR satelite | n/a | n/a | n/a | validation_only |
| DocuArchiCore.Abstractions | no | validation_only | doctor valida ProjectReferences permitidos; sin diff funcional esperado ni PR satelite | n/a | n/a | n/a | validation_only |
| MiApp.DTOs | no | validation_only | doctor valida presencia, proyecto y referencias; sin diff funcional esperado ni PR satelite | n/a | n/a | n/a | validation_only |
| MiApp.Models | no | validation_only | doctor valida presencia, proyecto y referencias; sin diff funcional esperado ni PR satelite | n/a | n/a | n/a | validation_only |
| MiApp.Repository | no | validation_only | doctor valida presencia, proyecto y referencias; sin diff funcional esperado ni PR satelite | n/a | n/a | n/a | validation_only |
| MiApp.Services | no | validation_only | doctor valida presencia, proyecto y referencias; sin diff funcional esperado ni PR satelite | n/a | n/a | n/a | validation_only |
| DocuArchiCore.Web | no | optional_validation_only | Web sigue opcional y no requerido para backend build; doctor no falla por ausencia | n/a | n/a | n/a | optional |
| CI | no | no_code_change | este ticket no crea enforcement CI | n/a | n/a | n/a | n_a |
| Codespaces | no | documentation_only | se documenta compatibilidad, sin cambiar devcontainer/workflows | n/a | n/a | n/a | n_a |

## Operating Rule

Solo `DocuArchiCore` debe tener diff funcional de implementacion en este SCRUM.

Los repos satelite se consideran `validation_only` porque el tooling los inspecciona usando `repo-catalog.json`; por semantica de `opsxj:orchestrate:publish`, quedan con `Impacta? = no` para evitar PRs satelite vacios o falsos positivos por ramas historicas. Solo deben cambiar a `Impacta? = yes` si aparece un diff real aprobado.

## Scope Guard

No modificar:

- controllers;
- DTOs;
- modelos de dominio;
- services de negocio;
- repositories de negocio;
- `.sln` o `.csproj` productivos;
- workflows CI;
- Codespaces.

Excepcion: si una validacion descubre que el catalogo apunta a una ruta/proyecto imposible, documentar el hallazgo y pedir decision antes de corregir fuera de `DocuArchiCore`.
