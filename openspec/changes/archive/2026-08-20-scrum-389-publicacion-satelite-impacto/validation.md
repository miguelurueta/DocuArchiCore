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
| `npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-389 -NonInteractive` | PASS — cinco satélites diferidos con `OPSXJ_TRACEABILITY_DIVERGENCE_IGNORED`; no se creó ni mutó una PR, rama, worktree, commit, push o visibilidad satélite. |

La revisión arquitectónica aprobada quedó registrada en `architecture-review.json` y ligada al commit de implementación `fd1b1bedecf55b8f38461fd0f5666a76faef93f1`.

## Riesgo residual

El comportamiento de GitHub Actions no es una condición de este cambio: la publicación no consulta ni modifica satélites de trazabilidad. La integración se limita a la PR coordinadora; para mergear con límites de Actions se usa la ventana temporal pública únicamente en `DocuArchiCore`, seguida de la restauración inmediata a privado.
