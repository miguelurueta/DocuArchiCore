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

## Rectificación de evidencia SCRUM-419

La E2E original con `2000466703321` certificó HTTP exitoso y usuario Workflow `153`,
pero ese usuario provenía del identificador externo `161`, que colisionaba con una fila
de `remit_dest_interno`. La semántica legacy correcta resolvía el responsable interno
`136` hacia el usuario Workflow `139`. Por ello, éxito HTTP no basta: las regresiones
deben comprobar columna física, relación Workflow y usuario sucesor.

## Inventario E2E

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-410 --format json
```

Resultado:

- `specificCoverageFound`: `false`
- Hallazgos: 17, todos de documentacion relacionada.
- Recomendacion del agente: no hay cobertura especifica para `SCRUM-410`; se debe declarar un escenario seguro nuevo si el flujo generico no expresa esta semantica.
