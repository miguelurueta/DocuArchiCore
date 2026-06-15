## 1. Discovery

- [x] 1.1 Confirmar que SCRUM-277 es tooling/gobernanza OPSXJ y no cambio funcional de API.
- [x] 1.2 Confirmar repo principal impactado: `DocuArchiCore`.
- [x] 1.3 Confirmar repos satelite como `traceability_only` sin diff real.
- [x] 1.4 Revisar flujo actual de `Invoke-OrchestrateArchive`, `Assert-ChangeMergedInGit`, `Assert-PrCompositionStrategy` y `opsxj-tooling-guard.ps1`.
- [x] 1.5 Revisar el incidente SCRUM-275 como caso base: squash merge, PR Composition Strategy tardia, cambios parciales, branch incorrecto y evidencia arquitectonica.

## 2. Especificacion

- [x] 2.1 Completar `specs/jira-scrum-277/spec.md` con requisitos testables.
- [x] 2.2 Mantener referencia a `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 2.3 Mantener referencia a `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- [x] 2.4 Validar que los escenarios cubren preflight, squash merge, rama `main`, archive transaccional, publish/archive strategy, evidencia y tooling governance.

## 3. Implementacion En Tools/jira-open

- [x] 3.1 Reordenar `orchestrate:archive` para ejecutar validacion de repos impactados antes de limpieza o mutaciones.
- [x] 3.2 Implementar fallback `Assert-ChangeMergedInGit` con soporte GitHub PR merged y compatibilidad Git ancestor.
- [x] 3.3 Resolver PR desde `sync.md` para validar squash merge y ramas eliminadas.
- [x] 3.4 Endurecer `orchestrate:archive` para continuar desde `main` cuando el cambio ya esta materializado.
- [x] 3.5 Evitar retorno obligatorio a ramas SCRUM durante cierre post-merge.
- [x] 3.6 Mantener Jira dentro del archive existente, posterior a validaciones previas del orquestador.
- [x] 3.7 Alinear `Assert-PrCompositionStrategy` para que publish bloquee estrategias que archive rechazara.
- [x] 3.8 Mantener validacion evidence-only commit para `architecture-review.json`.
- [x] 3.9 Agregar soporte de evidencia versionada `tooling-governance.json` en `opsxj-tooling-guard.ps1`.
- [x] 3.10 Mantener compatibilidad con metadata legacy `opsx:explore` y autorizacion existente.

## 4. Documentacion Tecnica

- [x] 4.1 Crear `Docs/Architecture/Core/Opsxj/SCRUM-277-hardening-cierre-post-merge-opsxj/01-Resumen.md`.
- [x] 4.2 Crear `02-Cambios-Tecnicos.md`.
- [x] 4.3 Crear `03-Flujo-Opsxj.md`.
- [x] 4.4 Crear `04-Contrato-Tooling-Governance.md`.
- [x] 4.5 Crear `05-Pruebas.md`.
- [x] 4.6 Crear `06-Riesgos-Y-Operacion.md`.
- [x] 4.7 Documentar pruebas focales y suite OPSXJ.
- [x] 4.8 Documentar operacion y riesgos residuales.

## 5. Pruebas

- [x] 5.1 Actualizar prueba de archive con merge previo invalido y caso valido.
- [x] 5.2 Crear prueba de archive con squash merge.
- [x] 5.3 Validar que archive bloquea estrategia no archivable antes de limpiar.
- [x] 5.4 Validar que archive no borra logs si preflight falla.
- [x] 5.5 Validar que archive puede continuar desde `main`.
- [x] 5.6 Validar que publish bloquea estrategia no archivable.
- [x] 5.7 Validar evidencia `architecture-review.json` con suite existente.
- [x] 5.8 Mantener validacion tooling guard con metadata legacy.
- [x] 5.9 Validar tooling guard con `tooling-governance.json`.
- [x] 5.10 Agregar pruebas nuevas a `Tools/jira-open/test-opsxj-orchestrated-suite.ps1`.

## 6. Validacion

- [x] 6.1 Ejecutar `npm.cmd --prefix Tools/jira-open test`.
- [x] 6.2 Ejecutar pruebas focales nuevas de archive squash/preflight.
- [x] 6.3 Ejecutar pruebas focales de PR Composition Strategy.
- [x] 6.4 Ejecutar pruebas focales de architecture review evidence dentro del suite OPSXJ.
- [x] 6.5 Ejecutar pruebas focales de tooling governance.
- [x] 6.6 Ejecutar `openspec.cmd validate scrum-277-opsxj-merger --strict`.
- [x] 6.7 Confirmar que no se ejecuta E2E porque el cambio es tooling OPSXJ y no runtime funcional de API.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra `backend-architecture-review`.
- [x] 7.2 Crear `openspec/changes/scrum-277-opsxj-merger/architecture-review.json`.
- [x] 7.3 Crear `openspec/changes/scrum-277-opsxj-merger/tooling-governance.json`.
- [x] 7.4 Corregir hallazgos bloqueantes antes de `orchestrate:publish`.

## 8. Publicacion Y Cierre

- [x] 8.1 Dejar `opsxj:orchestrate:publish` listo para ejecutarse con evidencia vigente.
- [x] 8.2 Dejar CI GitHub como validacion posterior al push.
- [x] 8.3 Dejar PR coordinador listo para merge posterior.
- [x] 8.4 Dejar `opsxj:orchestrate:archive` cubierto por pruebas para cierre post-merge.
- [x] 8.5 Dejar criterios de cierre documentados para Jira, OpenSpec y working tree limpio.
