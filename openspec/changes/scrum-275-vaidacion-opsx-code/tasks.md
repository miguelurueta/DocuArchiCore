## 1. Discovery

- [x] 1.1 Revisar Jira SCRUM-275 y confirmar que el alcance es tooling/gobernanza OPSXJ, no cambio funcional de API.
- [x] 1.2 Leer `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md` como fuente normativa.
- [x] 1.3 Revisar `Tools/jira-open/opsxj.ps1` e identificar los puntos actuales de `Write-ChangeArtifacts` e `Invoke-OrchestratePublish`.
- [x] 1.4 Confirmar que `sync.md`, `orchestrate:archive`, `workspace guard`, `Assert-TasksCompletedForFlow`, `Assert-OpenSpecReviewGate` y `Assert-PrCompositionStrategy` no se reemplazan.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Confirmar repos impactados y responsabilidad por repo antes de modificar archivos.
- [x] 2.2 Confirmar que el cambio no crea Controllers, DTOs, Models, Services ni Repositories funcionales.
- [x] 2.3 Confirmar que no se requiere estructura de tabla ni SQL.
- [x] 2.4 Confirmar ruta de documentacion tecnica: `Docs/Architecture/Core/Opsxj/SCRUM-275-validacion-opsx-code/`.
- [x] 2.5 Confirmar que las reglas nuevas aplican solo al diff del SCRUM y no bloquean deuda historica fuera del cambio.

## 3. Especificacion

- [x] 3.1 Completar `specs/jira-scrum-275/spec.md` con requisitos testables para generacion de tareas, referencia al SKILL, evidencia de revision y gate de publish.
- [x] 3.2 Mantener referencia explicita a `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 3.3 Mantener referencia explicita a `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- [x] 3.4 Definir escenarios de fallo para evidencia ausente, `status != passed`, `commitSha` desactualizado y E2E requerido sin evidencia.

## 4. Implementacion En Tools/jira-open

- [x] 4.1 Actualizar `Write-ChangeArtifacts` para que `tasks.md` nazca alineado al `backend-architecture-review`.
- [x] 4.2 Eliminar de la plantilla toda instruccion que sugiera registrar DI directamente en `Program.cs`.
- [x] 4.3 Agregar tareas generadas sobre rutas por repo, documentacion por SCRUM, DI en extension method del modulo, repositories con `DapperCrudEngine + QueryOptions`, pruebas y E2E segun riesgo.
- [x] 4.4 Agregar referencia normativa al SKILL en `proposal.md` y `design.md` generados por `orchestrate:new`.
- [x] 4.5 Crear soporte para `openspec/changes/<change>/architecture-review.json` con formato versionado y commit HEAD.
- [x] 4.6 Implementar `Assert-ArchitectureReviewGate` sin reemplazar gates existentes.
- [x] 4.7 Invocar `Assert-ArchitectureReviewGate` en `Invoke-OrchestratePublish` despues de `Assert-OpenSpecReviewGate` y antes de publicar PRs satelite.
- [x] 4.8 Implementar `OPSXJ_ARCHITECTURE_REVIEW_GATE_MODE` con valores `required`, `advisory`, `off` y default `required`.
- [x] 4.9 Garantizar que `sync.md` no cambia de formato ni contrato.

## 5. Documentacion Tecnica

- [x] 5.1 Crear `Docs/Architecture/Core/Opsxj/SCRUM-275-validacion-opsx-code/01-Resumen.md`.
- [x] 5.2 Crear `Docs/Architecture/Core/Opsxj/SCRUM-275-validacion-opsx-code/02-Cambios-Tecnicos.md`.
- [x] 5.3 Crear `Docs/Architecture/Core/Opsxj/SCRUM-275-validacion-opsx-code/03-Flujo-Opsxj.md`.
- [x] 5.4 Crear `Docs/Architecture/Core/Opsxj/SCRUM-275-validacion-opsx-code/04-Evidencia-Architecture-Review.md`.
- [x] 5.5 Crear `Docs/Architecture/Core/Opsxj/SCRUM-275-validacion-opsx-code/05-Pruebas.md`.
- [x] 5.6 Documentar comportamiento cuando HEAD cambia despues de la revision.
- [x] 5.7 Documentar variables de configuracion, modo `required/advisory/off`, riesgos residuales y comandos de prueba.

## 6. Pruebas

- [x] 6.1 Crear `Tools/jira-open/test-opsxj-orchestrate-new-architecture-tasks.ps1`.
- [x] 6.2 Crear `Tools/jira-open/test-opsxj-architecture-review-gate.ps1`.
- [x] 6.3 Agregar scripts `opsxj:test-orchestrate-new-architecture-tasks` y `opsxj:test-architecture-review-gate` en `Tools/jira-open/package.json`.
- [x] 6.4 Actualizar `Tools/jira-open/test-opsxj-orchestrated-suite.ps1` para incluir las pruebas nuevas.
- [x] 6.5 Validar que `orchestrate:new` genera `tasks.md` con referencia al SKILL, rutas por repo, documentacion Core/SCRUM, DI fuera de `Program.cs`, `DapperCrudEngine + QueryOptions` y E2E condicional.
- [x] 6.6 Validar que `orchestrate:publish` falla si no existe `architecture-review.json`.
- [x] 6.7 Validar que `orchestrate:publish` falla si `status != passed`.
- [x] 6.8 Validar que `orchestrate:publish` falla si `commitSha != HEAD`.
- [x] 6.9 Validar que `orchestrate:publish` falla si `requiredE2E = true` sin evidencia E2E.
- [x] 6.10 Validar que `orchestrate:publish` pasa el gate si la evidencia es valida.

## 7. Validacion

- [x] 7.1 Ejecutar `npm.cmd --prefix Tools/jira-open test`.
- [x] 7.2 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-new-architecture-tasks`.
- [x] 7.3 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:test-architecture-review-gate`.
- [x] 7.4 Ejecutar `openspec.cmd validate scrum-275-vaidacion-opsx-code --strict`.
- [x] 7.5 Confirmar que no se ejecuto E2E porque el cambio es tooling/gobernanza y no modifica runtime funcional de API.

## 8. Publicacion

- [x] 8.1 Definir que `architecture-review.json` debe quedar ligado al commit revisado antes de `opsxj:orchestrate:publish`.
- [x] 8.2 Confirmar que no quedan hallazgos bloqueantes conocidos antes de publish.
- [x] 8.3 Confirmar que `opsxj:orchestrate:publish` solo debe ejecutarse con gate arquitectonico aprobado y vigente.
- [x] 8.4 Consolidar archivos modificados, pruebas ejecutadas, modo final del gate y riesgos residuales.
