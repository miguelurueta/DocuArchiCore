# Pruebas

## Cobertura focal

| Escenario | Prueba |
|---|---|
| Ruta efectiva distinta de la configurada | `SolicitaEstadoActivo_CuandoHayActivo_RetornaContextoDocumental` |
| Tarea sin ruta | `SolicitaEstadoActivo_CuandoRutaWorkflowNoExiste_NoUsaRutaConfiguradaComoFallback` |
| Alias Workflow ausente | `SolicitaEstadoActivo_CuandoFaltaAliasWorkflow_RetornaRutaEfectivaNulaDeFormaControlada` |
| Sin estado activo | `SolicitaEstadoActivo_CuandoNoHayActivo_RetornaSuccessFalseContextoLimpio` |
| Consulta parametrizada y alias Workflow | `WorkflowRouteLookupRepositoryTests.ResolveByTaskAsync_ConsultaRutaEfectivaConAliasWorkflow` |
| Ruta cero o negativa | `WorkflowRouteLookupRepositoryTests.ResolveByTaskAsync_NormalizaRutaNoValidaANull` |
| Propagación del claim | `RadicacionPendientesControllerTests.EstadoActivo_CuandoClaimsValidos_RetornaOk` |
| Contrato JSON | `RadicacionPendienteEstadoActivoContractTests.EstadoActivo_ContratoJsonExponeRutasEfectivaYConfiguradaPorSeparado` |

## Comandos

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~RadicacionPendienteEstadoActivo|FullyQualifiedName~WorkflowRouteLookup|FullyQualifiedName~RadicacionPendientesController"
dotnet build DocuArchiCore.sln --configuration Debug --no-restore
```

Resultado ejecutado: build aislado de la solución **PASS** (0 errores; advertencias
preexistentes) y pruebas focales **PASS** (29/29), incluyendo el contrato JSON y DI.

## Evidencia

- Build aislado: `0 errores`; se evitó la DLL bloqueada de Visual Studio usando
  `.build-validation` temporal por repositorio.
- Test focal: `Correctas: 29, Con error: 0, Omitido: 0`.
- E2E discovery: `Swagger fetch failed with HTTP 0`; se conserva la salida y el comando
  reproducible en la sección E2E.

## E2E

El cambio modifica un endpoint de Radicación, pero su comprobación E2E requiere un token
con los dos aliases y una tarea Workflow real en las bases aisladas. Se intentó el
descubrimiento seguro, sin ejecutar endpoints de negocio:

```powershell
npm.cmd --prefix Tools/e2e-agent run list:apis -- --target radicacion --method GET
```

Resultado: **no ejecutable en el ambiente actual**. El agente respondió
`Swagger fetch failed with HTTP 0` tanto dentro como fuera del sandbox; por tanto la API
o su Swagger configurado no estaban accesibles desde esta sesión. No se simularon tokens,
claims ni datos de base. La cobertura alternativa verificable es el build aislado PASS y
las 29 pruebas focales PASS, incluidas rutas, aliases, contrato JSON y DI.
