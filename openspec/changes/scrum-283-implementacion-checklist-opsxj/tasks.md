## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-283 y confirmar alcance: comando liviano `opsxj:orchestrate:status`.
- [x] 1.2 Confirmar repos impactados: implementacion solo en `DocuArchiCore`; satelites quedan `traceability_only`.
- [x] 1.3 Confirmar que no aplica estructura de tabla, API, DTO, modelo, service ni repository.

## 2. Especificacion Y Diseno

- [x] 2.1 Leer `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 2.2 Leer `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- [x] 2.3 Completar `specs/jira-scrum-283/spec.md` con requisitos finales.
- [x] 2.4 Completar `design.md` y `PR Composition Strategy`.

## 3. Implementacion

- [x] 3.1 Agregar comando `orchestrate:status` en `Tools/jira-open/opsxj.ps1`.
- [x] 3.2 Agregar parametro `-Output text|json` sin romper comandos existentes.
- [x] 3.3 Agregar script npm `opsxj:orchestrate:status`.
- [x] 3.4 Mantener el comando como lectura pura: sin Jira transitions, commits, push, archive ni escritura de OpenSpec.

## 4. Pruebas

- [x] 4.1 Agregar `Tools/jira-open/test-opsxj-orchestrate-status.ps1`.
- [x] 4.2 Agregar script npm `opsxj:test-orchestrate-status`.
- [x] 4.3 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-status`.
- [x] 4.4 Ejecutar pruebas de no regresion relacionadas.

## 5. Documentacion

- [x] 5.1 Actualizar `Tools/jira-open/README.md`.
- [x] 5.2 Agregar documentacion tecnica en `Docs/Architecture/MultiRepo/SCRUM-283-Orchestrate-Status.md`.

## 6. Revision Y Publicacion

- [x] 6.1 Ejecutar revision arquitectonica contra backend-architecture-review.
- [x] 6.2 Registrar evidencia de revision ligada al commit HEAD en `architecture-review.json`.
- [x] 6.3 Corregir hallazgos bloqueantes antes de `orchestrate:publish`.
- [x] 6.4 Ejecutar `opsxj:orchestrate:publish` solo con revision arquitectonica aprobada y vigente.
