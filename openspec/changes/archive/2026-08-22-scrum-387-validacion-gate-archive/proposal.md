## Why

Los checks actuales pueden quedar verdes aunque el `HEAD` de un PR no conserve una
atestación remota de la unidad funcional que se pretende fusionar. En particular,
un commit posterior de documentación, métricas o archive no puede ocultar una
validación funcional ausente, cancelada o incompatible.

## What Changes

- Incorporar un `validation-gate` final, siempre visible y sin trabajo pesado.
- Formalizar el contrato de atestación remota, incluidos perfiles, heads
  materializados, checks ejecutados y resultado del run remoto.
- Permitir reutilización exclusivamente para evidencia posterior incluida en una
  allowlist explícita; cualquier cambio funcional exige una unidad nueva.
- Hacer que el PR de archive use detector y gate, exija el check del gate al
  fusionar y no cree un segundo commit sólo para guardar evidencia operacional.
- Documentar los pasos administrativos para hacer requerido el gate, con permisos
  mínimos y migración de cambios legacy. No se modificarán protección de rama ni
  visibilidad de repositorios.

## Scope

Este es un cambio `single_repo` en `DocuArchiCore`, responsable de tooling,
workflow, pruebas, OpenSpec y documentación. No modifica contratos HTTP, APIs,
DTOs, modelos, repositorios, servicios ni DI de los repositorios satélite.

## Impact

- Jira: [SCRUM-387](https://contasoftcompany.atlassian.net/browse/SCRUM-387)
- Workflow: `.github/workflows/multirepo-backend-build.yml`
- Contratos y gate: `Tools/jira-open/*.ps1`
- Archive idempotente: `Tools/jira-open/opsxj.ps1`
- Documentación: `Docs/Architecture/Opsxj/Core/SCRUM-387-validacion-gate-archive/`
- Reglas aplicables: `openspec/context/OPSXJ_BACKEND_RULES.md` y
  `openspec/context/multi-repo-context.md`.

## PR Composition Strategy

Strategy: single_repo

Final integration PR: this coordinator PR

Full reconstruct policy: gate-only changes run focused PowerShell tests locally;
remote heavy validation is selected only by the immutable validation plan.

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | implementation | opsxj-tests | none | Immutable validation gate |
