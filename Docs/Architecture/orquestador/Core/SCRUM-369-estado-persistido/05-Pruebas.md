# Pruebas

## Ejecutadas

| Comando | Cobertura | Resultado |
|---|---|---|
| `npm.cmd --prefix Tools/jira-open run opsxj:test-orchestration-state` | Estado, proyección, plantilla, reintento, JSON corrupto y conflicto sin PR adicional | PASS |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-impact` | Clasificación y compatibilidad de `sync.md` | PASS |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-pr-composition` | Estrategia y gates de PR existentes | PASS |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-new-architecture-tasks` | Plantilla de tareas arquitectónicas | PASS |
| `dotnet test tests\\TramiteDiasVencimiento.Tests\\TramiteDiasVencimiento.Tests.csproj --no-build --no-restore --filter "FullyQualifiedName~ListaDocumentosRadicadoServiceTests|FullyQualifiedName~ListaDocumentosRadicadosContractRegressionTests"` | Regresión .NET focal | PASS, 19/19 |

## No aplican

- E2E en `Tools/e2e-agent`: no hay UI, API HTTP ni flujo de negocio.
- Pruebas de DI, repository, Dapper o MySQL: no se modifican capas .NET.
- Contrato HTTP: no hay endpoint. El contrato JSON local se cubre en la prueba focal.

El build `dotnet build DocuArchiCore.sln --no-restore` pasó tras detener, con autorización, la instancia externa `DocuArchi.Api` (PID 13900): 0 errores y 2 advertencias preexistentes (`NU1903` y `NU1510`).

La suite completa `npm.cmd --prefix Tools/jira-open test` también fue ejecutada: los tres primeros grupos pasaron y `test-opsxj-orchestrate-worktree-flow.ps1` falló en el comportamiento preexistente de publicación/worktree (`no diff detected` cuando el fixture espera crear un PR). `Invoke-OrchestratePublish` no forma parte de SCRUM-369; su reconciliación corresponde al PROMPT-08.

Riesgo residual: las llamadas reales a Jira/GitHub se simulan en pruebas unitarias; la publicación remota se valida en el flujo posterior de publicación.
