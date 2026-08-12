# Pruebas y evidencia

Resultado: las pruebas focales de PowerShell pasaron.

| Comando | Resultado | Evidencia |
|---|---|---|
| `powershell -File Tools/jira-open/test-opsxj-validation-evidence.ps1` | PASS | JSON versionado y caché |
| `powershell -File Tools/jira-open/test-opsxj-orchestrate-archive-flow.ps1` | PASS | `ci_pending` no transiciona Jira |
| `powershell -File Tools/jira-open/test-opsxj-orchestrate-status.ps1` | PASS | métricas en status JSON |
| `powershell -File Tools/jira-open/test-ci-pr-validation.ps1` | PASS | concurrencia y summary CI |
| `openspec.cmd validate scrum-371-archivo-idemponente --strict` | PASS | cambio válido |
| `dotnet build DocuArchiCore.sln --no-restore --nologo` | PASS, 0 errores | advertencias preexistentes de paquetes/nullability |
| `dotnet test DocuArchiCore.sln --no-build --nologo` | PASS | proceso finalizó con código 0 |

El cambio es PowerShell, pero se ejecutaron `dotnet build` y `dotnet test` como
verificación transversal. El workflow final ejecuta reconstrucción completa por
el cambio de tooling/workflow.

E2E: no aplica, no existe flujo de UI o API de negocio. La evidencia es la
ejecución focal simulada de GitHub/Jira y la verificación de OpenSpec.
