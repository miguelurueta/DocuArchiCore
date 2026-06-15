## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-274 y confirmar que el alcance es optimizacion de GitHub Actions basada en metadata OPSXJ.
- [x] 1.2 Revisar workflows actuales `.github/workflows/multirepo-backend-build.yml` y `.github/workflows/reusable-multirepo-backend-build.yml`.
- [x] 1.3 Revisar documentacion CI multi-repo existente en `Docs/Architecture/Core/CI/MultiRepo-GitHub-Actions.md`.
- [x] 1.4 Confirmar dependencia de SCRUM-273: `PR Composition Strategy` y contrato `.opsxj/pr-validation.json`.

## 2. OpenSpec Refinement

- [x] 2.1 Refinar `proposal.md` con alcance, no-alcance e impacto real.
- [x] 2.2 Refinar `design.md` con decision matrix, metadata contract, validation modes y fallback.
- [x] 2.3 Refinar `specs/jira-scrum-274/spec.md` con requisitos verificables.
- [x] 2.4 Reemplazar plantilla generica de API en `tasks.md` por tareas CI/OPSXJ reales.
- [x] 2.5 Ejecutar `openspec.cmd validate scrum-274-optimisar-workflow-git --strict`.

## 3. Workflow Implementation

- [x] 3.1 Implementar lectura de `.opsxj/pr-validation.json` en el workflow reusable.
- [x] 3.2 Validar JSON y allowed values con mensaje claro `Invalid .opsxj/pr-validation.json`.
- [x] 3.3 Calcular `effective_validation_mode` aplicando reglas de `push main`, `finalIntegration` y `fullReconstructRequired`.
- [x] 3.4 Mantener comportamiento actual cuando metadata no existe.
- [x] 3.5 Implementar path `docs_only` sin reconstruct, restore ni build.
- [x] 3.6 Implementar path `fast_check` con guards ligeros sin reconstruct.
- [x] 3.7 Implementar path `repo_build` con build focal o fallback documentado.
- [x] 3.8 Implementar path `architecture_guard` usando guards predefinidos allowlisted.
- [x] 3.9 Mantener path `full_reconstruct` con `workspace:reconstruct`, restore y build completo.
- [x] 3.10 Garantizar que `push` a `main` siempre ejecute `full_reconstruct`.

## 4. Guard Governance

- [x] 4.1 Definir allowlist inicial de guards: `models_no_storage_dtos`, `program_no_storage_di`, `no_project_reference_missing`.
- [x] 4.2 Impedir ejecucion de comandos arbitrarios desde metadata.
- [x] 4.3 Documentar comportamiento ante guard desconocido.

## 5. Documentation

- [x] 5.1 Actualizar `Docs/Architecture/Core/CI/MultiRepo-GitHub-Actions.md`.
- [x] 5.2 Actualizar documentacion MultiRepo/OPSXJ aplicable.
- [x] 5.3 Actualizar `Tools/jira-open/README.md` con metadata contract y validation modes.
- [x] 5.4 Documentar ejemplos SCRUM-269 para cleanup y final integration.
- [x] 5.5 Documentar que GitHub branch protection no se modifica automaticamente.

## 6. Tests

- [x] 6.1 Agregar prueba: metadata ausente conserva comportamiento actual.
- [x] 6.2 Agregar prueba: JSON invalido falla con mensaje claro.
- [x] 6.3 Agregar prueba: `docs_only` no ejecuta reconstruct/build.
- [x] 6.4 Agregar prueba: `repo_build` ejecuta build focal.
- [x] 6.5 Agregar prueba: `architecture_guard` ejecuta solo guards allowlisted.
- [x] 6.6 Agregar prueba: `finalIntegration=true` fuerza `full_reconstruct`.
- [x] 6.7 Agregar prueba: `push main` fuerza `full_reconstruct`.

## 7. Validation And Closeout

- [x] 7.1 Ejecutar pruebas de workflow decision/harness.
- [x] 7.2 Ejecutar `openspec.cmd validate scrum-274-optimisar-workflow-git --strict`.
- [x] 7.3 Validar que no se cambien secretos ni branch protection.
- [x] 7.4 Validar que PR sin metadata mantiene full reconstruct.
- [x] 7.5 Validar working tree limpio antes de publish/archive.
- [ ] 7.6 Ejecutar `opsxj:orchestrate:archive` despues del merge.
