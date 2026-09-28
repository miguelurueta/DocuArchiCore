# Pruebas

## Ejecutadas

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~WorkflowTerminationPreparationResolverTests|FullyQualifiedName~CompleteWorkflowTaskServiceTests" --no-restore
```

Resultado:

- PASS: 20
- FAIL: 0
- SKIP: 0

## Observacion de suite amplia

Tambien se ejecuto un filtro amplio `FullyQualifiedName~Workflow.Terminar`. El cambio propio paso, pero fallo `WorkflowTerminationSqlServerSmokeTests.SqlServer2022ContainerAcceptsConnection` porque Docker/Testcontainers no esta disponible. Ese fallo no esta asociado a SCRUM-410.

## Pendiente

- Build/reconstruct final contra HEAD final.
- E2E viva mutante con fixture real `USUARIORESPONSABLE`.
- E2E viva para `USUARIORESPONSABLERADICADOR` si existe fixture.

## Inventario E2E

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-410 --format json
```

Resultado:

- `specificCoverageFound`: `false`
- Hallazgos: 17, todos de documentacion relacionada.
- Recomendacion del agente: no hay cobertura especifica para `SCRUM-410`; se debe declarar un escenario seguro nuevo si el flujo generico no expresa esta semantica.
