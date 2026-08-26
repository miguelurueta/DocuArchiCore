## Why

Workflow necesita un preview de sólo lectura para que un usuario autorizado conozca
las transiciones disponibles de una tarea activa, sin ejecutar la terminación. El
legado distingue el origen técnico de los conectores (`RUTA` o `FLUJO`), pero no
contiene una clasificación confiable de `Normal`, `Final`, `Automatico` y
`Reasignacion`. Tratar esos conceptos como equivalentes introduciría deuda de
contrato y podría habilitar una transición incorrecta.

## What Changes

- Exponer el preview autenticado y estrictamente de lectura de transiciones de una
  tarea Workflow activa.
- Separar en el contrato el origen configuracional (`Ruta` o `Flujo`) del tipo
  funcional de transición (`Normal`, `Final`, `Automatico` o `Reasignacion`).
- Exigir una clasificación versionada, con dueño funcional, antes de retornar un
  tipo; no derivarlo del nombre, el destino, `actividad_final` ni de `RUTA/FLUJO`.
- Mantener `Automatico` y `Reasignacion` como valores contractuales diferidos y
  sin acción de escritura en este cambio.

## Capabilities

### New Capabilities
- jira-scrum-375: Preview autenticado y declarativo de transiciones Workflow,
  respaldado por tarea activa, ruta efectiva, autorización y clasificación de
  conectores verificable.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-375
- OpenSpec change path: openspec/changes/scrum-375-contratos-preview-terminar-tarea/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
