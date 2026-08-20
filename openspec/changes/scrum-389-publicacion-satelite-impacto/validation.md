## Validación local

SCRUM-389 no ejecuta GitHub, Jira ni repositorios reales durante sus pruebas. Los casos de publicación usan repositorios Git temporales y dobles explícitos de Jira/GitHub.

| Comando | Resultado |
| --- | --- |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-publish` | PASS — cinco satélites divergentes `traceability_only`, PR existente, promoción inconsistente, visibilidad temporal, publicación autorizada, reintentos, Resume y AutoMerge. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-orchestration-state` | PASS — estado persistido, proyección e idempotencia. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-pr-composition` | PASS — estrategia y gates de composición. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-archive` | PASS — regresión de archive. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-reconstruct` | PASS — reconstrucción legacy protegida. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-reconstruct-manifest` | PASS — reconstrucción inmutable por manifiesto. |
| Pruebas focales de `test-opsxj-orchestrated-suite.ps1` | PASS — composición, dependencias, clasificación, worktree, publicación, arquitectura, prompts, archive, gobernanza y workspace guard. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-ci-pr-validation` | PASS — decisiones de validación CI/PR. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-multirepo-manifest` | PASS — manifiesto inmutable de siete repositorios. |
| `openspec.cmd validate scrum-389-publicacion-satelite-impacto --strict` | PASS — artefactos del cambio válidos. |
| `Tools/Validate-OpenSpecContextReference.ps1 -ChangeName scrum-389-publicacion-satelite-impacto` | PASS — referencias de contexto completas. |
| `git diff --check` | PASS — sin errores de whitespace. |

Pendiente antes de publish: revisión arquitectónica registrada contra el commit de implementación.
