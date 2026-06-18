## Why

Se requiere cerrar la brecha de garantia end-to-end local en `opsxj:orchestrate:publish` sin volver pesado el flujo por defecto. Hoy `dotnet build` y `opsxj:api:run` existen como disciplina operativa, documentacion o CI, pero publish no puede exigir evidencia local compatible con `PR Composition Strategy.Validation Mode` cuando el operador necesita un gate estricto.

## What Changes

- Agregar `-RequireValidationEvidence` a `opsxj:orchestrate:publish`.
- Mantener intacto el comportamiento default de publish.
- Agregar `opsxj:validation:evidence` para registrar evidencia estructurada sin ejecutar build/API.
- Leer `Tools/jira-open/.opsxj/reports/validation-evidence.json`.
- Mapear evidencia requerida contra `PR Composition Strategy.Validation Mode`.
- Integrar estado de evidencia en `opsxj:orchestrate:status`.
- Agregar pruebas focales y documentacion operativa.

## Capabilities

### New Capabilities
- jira-scrum-284: Gate opcional de evidencia local para `opsxj:orchestrate:publish`.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-284
- OpenSpec change path: openspec/changes/scrum-284-implementacion-garantia-endtoend-opsx/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Tooling paths: Tools/jira-open/opsxj.ps1, Tools/jira-open/package.json, Tools/jira-open/README.md
- Architecture docs: Docs/Architecture/MultiRepo/SCRUM-284-Validation-Evidence-Gate.md
