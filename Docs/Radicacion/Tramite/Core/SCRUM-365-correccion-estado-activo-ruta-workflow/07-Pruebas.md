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
- E2E real: **PASS** (login `200` y `GET /api/radicacion/pendientes/estado-activo` `200`).

## E2E

Se agregó `Tools/e2e-agent/test/scrum365EstadoActivoRutaWorkflow.live.e2e.test.js`.
La prueba se ejecuta únicamente bajo activación explícita, autentica con la configuración
local existente y realiza solo el `GET` del endpoint. No simula claims ni modifica datos.

Comando ejecutado contra la API local iniciada temporalmente en el puerto `5022`:

```powershell
$env:RUN_SCRUM365_ESTADO_ACTIVO_LIVE_E2E = '1'
$env:E2E_BASE_URL = 'http://localhost:5022'
node --test Tools/e2e-agent/test/scrum365EstadoActivoRutaWorkflow.live.e2e.test.js
```

Resultado: **PASS** (`1/1`, duración total `2946 ms`). El login respondió `200` y el
endpoint respondió `200` con `success=true`, `meta.status=ok`, una tarea activa (`966`) y
`estadoActual=0`. El contrato expuso los dos campos nuevos dentro de
`contextoDocumental`: `idRutaWorkflow=9` e `idRutaWorkflowConfigurada=9`.

La evidencia no contiene token ni contenido documental y quedó en
`Tools/e2e-agent/reports/scrum-365-estado-activo-ruta-workflow-live/summary.json`.
