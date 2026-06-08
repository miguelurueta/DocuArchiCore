# Repo Impact Plan

Use this plan for Jira ticket `SCRUM-264` to decide where implementation, validation and archive actions belong.

## Ticket

- Jira key: `SCRUM-264`
- Summary: `SANITIZAR-SECRETOS-CONFIGURACION-MULTI-REPO`
- Coordinator change: `openspec/changes/scrum-264-sanitizar-secretos-configuracion-multi-r/`
- Prompt base: `Docs/Architecture/MultiRepo/Prompts/PROMPT-07-sanitizar-secretos-y-configuracion-local-multi-repo.md`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | no | validation_or_config_examples | Se inventaria configuracion y se valida compatibilidad de `api:run`; no debe abrir PR satelite salvo secreto real/config example requerido. | n/a | n/a | n/a | validation_only |
| DocuArchiCore | yes | implementation_required | Contiene OpenSpec, `openspec/context`, `Tools/jira-open`, documentacion y guard/doctor tooling. | done | https://github.com/miguelurueta/DocuArchiCore/pull/339 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | Sin configuracion runtime esperada. Solo consulta si el inventario lo requiere. | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | Fuera del build backend principal; no participa salvo impacto UI explicito. | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | validation_only | Validacion de ausencia de secretos/configuracion sensible; sin diff esperado. | n/a | n/a | n/a | validation_only |
| MiApp.Services | no | validation_only | Validacion de ausencia de secretos/configuracion sensible; sin diff esperado. | n/a | n/a | n/a | validation_only |
| MiApp.Repository | no | validation_only | Validacion de ausencia de secretos/configuracion sensible; sin diff esperado. | n/a | n/a | n/a | validation_only |
| MiApp.Models | no | validation_only | Validacion de ausencia de secretos/configuracion sensible; sin diff esperado. | n/a | n/a | n/a | validation_only |

## Operating Rule

Only `DocuArchiCore` is `implementation_required` at the start of SCRUM-264 because the expected implementation lives in:

```text
openspec/context/config-catalog.json
openspec/context/workspace-secrets-baseline.json
Tools/jira-open/
Docs/Architecture/
```

Do not open satellite PRs unless the inventory proves that a satellite repo contains a versioned secret or config example that must be replaced by a safe placeholder/template. If that happens, update this matrix before publishing.

## Validation Rule

Repos marked `validation_only` are inspected by tooling and documented in reports, but they must not receive empty commits or empty PRs.

## Out Of Scope For Sync

- No CI enforcement PR.
- No Codespaces config PR unless existing files require safe placeholders.
- No product API/controller/service/repository changes.
- No destructive cleanup of local config files.
