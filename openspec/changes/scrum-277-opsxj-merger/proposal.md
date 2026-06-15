## Why

SCRUM-275 demostro que el cierre post-merge de OPSXJ puede fallar aunque el PR ya este mergeado y CI haya pasado. El flujo actual depende demasiado de validaciones tardias y de supuestos Git que no funcionan bien con squash merge.

## What Changes

- Endurecer `opsxj:orchestrate:archive` con preflight previo a cualquier mutacion.
- Soportar PRs mergeados por squash usando GitHub como fuente de verdad.
- Evitar commits de archive en ramas SCRUM.
- Alinear reglas de `orchestrate:publish` y `orchestrate:archive`.
- Formalizar el patron de evidencia `architecture-review.json`.
- Permitir evidencia versionada para cambios de tooling mediante `tooling-governance.json`.
- Agregar pruebas focales del tooling y documentacion tecnica.

## Capabilities

### New Capabilities

- `jira-scrum-277`: hardening del cierre post-merge OPSXJ.

### Modified Capabilities

- `opsxj-orchestrate-archive`: preflight, squash merge, branch safety y cierre transaccional.
- `opsxj-pr-composition`: validacion temprana de estrategia archivable.
- `opsxj-tooling-guard`: evidencia versionada compatible con metadata legacy.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-277
- OpenSpec change path: `openspec/changes/scrum-277-opsxj-merger/`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
- Architecture review standard: `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`
- Primary implementation path: `Tools/jira-open/`
- Documentation path: `Docs/Architecture/Core/Opsxj/SCRUM-277-hardening-cierre-post-merge-opsxj/`
