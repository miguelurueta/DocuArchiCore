## Why

En edicion de terceros/remitentes, el backend puede evaluar reglas de duplicidad y homonimia como si todos los campos del tercero estuvieran siendo editados. Eso genera falsos positivos cuando el usuario solo cambia un campo no participante de reglas, por ejemplo el correo electronico.

El flujo debe distinguir campos realmente modificados contra el estado actual en base de datos y evaluar solo las reglas cuyos campos participantes cambiaron.

## What Changes

- Formalizar la politica de edicion parcial de terceros/remitentes.
- Exigir que backend cargue el registro actual y calcule valores efectivos de edicion.
- Evaluar duplicidad/homonimia solo cuando cambia al menos un campo participante de la regla.
- Mantener evaluacion completa cuando cambia un campo participante de una regla compuesta.
- Documentar pruebas focales y E2E real para correo sin regla, nombre homonimo e identificacion duplicada.

## Capabilities

### New Capabilities
- jira-scrum-360: Edicion parcial de terceros con validacion selectiva de reglas.

### Modified Capabilities
- terceros-remitentes: Edicion de tercero/remitente.
- terceros-reglas-duplicidad: Evaluacion configurable de duplicidad y homonimia.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-360
- OpenSpec change path: openspec/changes/scrum-360-edicion-parcial-tercero/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Prompt source: Docs/Architecture/Radicacion/TercerosRemitentes/PROMPT-BE-17-EDICION-PARCIAL-VALIDACION-REGLAS-TERCERO.md
- Technical docs: Docs/Radicacion/TercerosRemitentes/Core/SCRUM-360-edicion-parcial-validacion-reglas-tercero/
