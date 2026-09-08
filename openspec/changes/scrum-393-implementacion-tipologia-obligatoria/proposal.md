## Why

El GET de tipologias solo expone id y descripcion. Debe informar politica global, obligatoriedad y unicidad reales sin romper consumidores existentes.

## What Changes

- Extender el mismo GET mediante el contrato opt-in `versionContrato=2`.
- Conservar por defecto el contrato legado con `data` como arreglo.
- Consultar las reglas con DapperCrudEngine + QueryOptions y consolidar por ID canonico.
- Cubrir contrato, repository, DI, regresion focal y E2E real.

## Capabilities

### New Capabilities
- jira-scrum-393: Inicio de cambio OpenSpec originado en Jira issue SCRUM-393.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-393
- OpenSpec change path: openspec/changes/scrum-393-implementacion-tipologia-obligatoria/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
