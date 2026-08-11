# Pruebas

## Comandos y evidencia

| Comando | Resultado | Evidencia |
|---|---|---|
| `npm.cmd --prefix Tools/jira-open run opsxj:test-orchestration-state` | PASS | Estado, grafo, reintento, JSON corrupto y conflicto bloqueado antes de un PR adicional. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-impact` | PASS | Clasificación y `sync.md`. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-pr-composition` | PASS | Reglas de composición existentes. |
| `npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-369 -NonInteractive -ForceIncompleteTasks` | PASS | Cinco satélites quedaron como trazabilidad; no se creó PR adicional y `sync.md` se confirmó en `8352418`. |
| `dotnet build DocuArchiCore.sln --no-restore` | PASS, 0 errores | Ejecutado sobre `8352418`; permanecen 9 advertencias preexistentes (`NU1903`, `NU1510` y nulabilidad heredada). |
| `dotnet test tests\\TramiteDiasVencimiento.Tests\\TramiteDiasVencimiento.Tests.csproj --no-build --no-restore --filter "FullyQualifiedName~ListaDocumentosRadicadoServiceTests|FullyQualifiedName~ListaDocumentosRadicadosContractRegressionTests"` | PASS, 19/19 | Regresión focal sin recompilar binarios bloqueados. |
| `npm.cmd --prefix Tools/jira-open test` | Fallo parcial | `test-opsxj-orchestrate-worktree-flow.ps1` expone flujo Publish de PROMPT-08; las pruebas de SCRUM-369 pasan. |

## E2E

E2E: no_aplica. `Tools/e2e-agent` no se ejecuta porque el cambio no modifica UI, API HTTP ni un proceso end to end. La cobertura alternativa son fixtures de Jira/GitHub/Git y la prueba focal del CLI.
