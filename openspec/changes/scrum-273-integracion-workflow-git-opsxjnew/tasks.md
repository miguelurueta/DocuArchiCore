## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-273 y confirmar que el alcance es OPSXJ PR Composition Strategy, no optimizacion directa del workflow Git.
- [x] 1.2 Revisar evidencia de SCRUM-269 para identificar el problema de PRs multi-repo secuenciales.
- [x] 1.3 Revisar `opsxj:orchestrate:new`, `opsxj:orchestrate:publish`, `opsxj:orchestrate:archive` y `sync.md`.
- [x] 1.4 Revisar pruebas OPSXJ existentes para ubicar casos de impacto, publish y archive.

## 2. OpenSpec Refinement

- [x] 2.1 Refinar `proposal.md` con alcance, no-alcance e impacto real.
- [x] 2.2 Refinar `design.md` con contrato `PR Composition Strategy`, reglas por estrategia y metadata futura.
- [x] 2.3 Refinar `specs/jira-scrum-273/spec.md` con requisitos verificables.
- [x] 2.4 Refinar `tasks.md` para reemplazar plantilla generica de API por tareas OPSXJ reales.
- [x] 2.5 Ejecutar `openspec.cmd validate scrum-273-integracion-workflow-git-opsxjnew --strict`.

## 3. OPSXJ Implementation

- [ ] 3.1 Actualizar generacion de artefactos en `Tools/jira-open/opsxj.ps1` para incluir `PR Composition Strategy`.
- [ ] 3.2 Implementar parser/validador tolerante para la estrategia en `design.md` y/o `sync.md`.
- [ ] 3.3 Hacer que `opsxj:orchestrate:new` cree estrategia en `pending` sin bloquear.
- [ ] 3.4 Hacer que `opsxj:orchestrate:publish` bloquee si la estrategia esta incompleta o invalida.
- [ ] 3.5 Hacer que `opsxj:orchestrate:archive` valide coherencia entre `sync.md`, PR plan y evidencia de final integration.
- [ ] 3.6 Documentar o generar metadata futura `.opsxj/pr-validation.json` sin cambiar comportamiento del workflow Git.

## 4. Documentation

- [ ] 4.1 Actualizar `Tools/jira-open/README.md` con `PR Composition Strategy`.
- [ ] 4.2 Actualizar documentacion tecnica multi-repo/OPSXJ aplicable.
- [ ] 4.3 Documentar ejemplo SCRUM-269 como `multi_repo_compatible_sequence`.
- [ ] 4.4 Documentar explicitamente que la optimizacion de GitHub Actions queda para fase 2.

## 5. Tests

- [ ] 5.1 Agregar prueba: `orchestrate:new` genera estrategia pending y no bloquea.
- [ ] 5.2 Agregar prueba: `orchestrate:publish` falla si `Strategy: pending`.
- [ ] 5.3 Agregar prueba: `orchestrate:publish` falla si falta final integration PR o full reconstruct policy.
- [ ] 5.4 Agregar prueba: `orchestrate:publish` falla con valores invalidos.
- [ ] 5.5 Agregar prueba: `orchestrate:publish` pasa con estrategia completa y `sync.md` coherente.
- [ ] 5.6 Agregar prueba: `orchestrate:archive` falla si final integration no tiene evidencia de full reconstruct.
- [ ] 5.7 Agregar prueba: `orchestrate:archive` pasa con PR plan completo, PRs mergeados y repos traceability-only justificados.

## 6. Validation And Closeout

- [ ] 6.1 Ejecutar `npm.cmd --prefix Tools/jira-open test`.
- [ ] 6.2 Ejecutar `openspec.cmd validate scrum-273-integracion-workflow-git-opsxjnew --strict`.
- [ ] 6.3 Ejecutar build local si cambian scripts/harness que lo requieran.
- [ ] 6.4 Actualizar `sync.md` con PRs reales antes de publish/archive.
- [ ] 6.5 Ejecutar `opsxj:orchestrate:publish` cuando la estrategia este completa.
- [ ] 6.6 Ejecutar `opsxj:orchestrate:archive` despues de mergear PRs.
