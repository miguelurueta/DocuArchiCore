# Evidencia de pruebas

| Comando | Resultado esperado |
|---|---|
| `npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-publish` | Publicación histórica y escenarios `-Resume` PASS. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-orchestration-state` | Estado persistido y proyección compatibles. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-pr-composition` | Estrategia y plan de PR válidos. |
| `openspec.cmd validate scrum-370-publis-renaudable --strict` | Especificación OpenSpec válida. |
| `dotnet build DocuArchiCore.sln --no-restore` | PASS, 0 errores; advertencias preexistentes. |
| `dotnet test DocuArchiCore.sln --no-build` | Evidencia de test de solución; no valida contrato de tooling. |

No aplica contract HTTP, DI, repository ni E2E: no se modifican capas de negocio ni frontend.
