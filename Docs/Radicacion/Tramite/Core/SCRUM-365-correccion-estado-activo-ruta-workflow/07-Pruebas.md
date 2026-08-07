# Pruebas

## Cobertura focal

| Escenario | Prueba |
|---|---|
| Ruta efectiva raíz distinta de la configurada | `SolicitaEstadoActivo_CuandoHayActivo_RetornaRutaWorkflowRaizYAliasLegado` |
| Tarea sin ruta | `SolicitaEstadoActivo_CuandoRutaWorkflowNoExiste_NoUsaRutaConfiguradaComoFallback` |
| Alias Workflow ausente | `SolicitaEstadoActivo_CuandoFaltaAliasWorkflow_RetornaRutaEfectivaNulaDeFormaControlada` |
| Sin estado activo | `SolicitaEstadoActivo_CuandoNoHayActivo_RetornaSuccessFalseContextoLimpio` |
| Consulta parametrizada y alias Workflow | `WorkflowRouteLookupRepositoryTests.ResolveByTaskAsync_ConsultaRutaEfectivaConAliasWorkflow` |
| Ruta cero o negativa | `WorkflowRouteLookupRepositoryTests.ResolveByTaskAsync_NormalizaRutaNoValidaANull` |
| Propagación del claim | `RadicacionPendientesControllerTests.EstadoActivo_CuandoClaimsValidos_RetornaOk` |
| Contrato JSON raíz y alias legado | `RadicacionPendienteEstadoActivoContractTests.EstadoActivo_ContratoJsonExponeRutaEfectivaRaizYMantieneAliasLegado` |

## Comandos

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~RadicacionPendienteEstadoActivo|FullyQualifiedName~WorkflowRouteLookup|FullyQualifiedName~RadicacionPendientesController"
dotnet build DocuArchiCore.sln --configuration Debug --no-restore
```

La validación confirma la ruta efectiva en la raíz, la igualdad del alias legado y la
independencia de la ruta configurada.

## Evidencia

- Compilación integral aislada: `0 errores` y `302 advertencias` históricas. La salida se
  dirigió a `.build-validation` para no bloquear la API local existente.
- Test focal: `Correctas: 27, Con error: 0, Omitido: 0`. Se excluyó solo durante la
  ejecución `TercerosPlantillaValidacionServiceTests.cs`, incompatible de forma previa por
  llamadas sin el parámetro requerido `requestId`; el proyecto se restituyó inmediatamente.
- OpenSpec estricto y referencia de contexto multirrepo: **PASS**.
- Swagger: el documento `radicacion/swagger.json` conserva publicado el GET.
- E2E real: **PASS** (login `200`, GET `200`, tarea `966`, ruta raíz `9`, alias legado `9`
  y ruta configurada `9`).

## Estado de la evidencia

**Corte: 2026-08-07.** Esta evidencia fue obtenida contra una instancia local aislada y
una base de datos configurada para E2E. La corrección no tiene commit, PR, push ni merge;
por tanto, no acredita despliegue ni validación CI remota. La evidencia debe repetirse en
el PR y después del despliegue según el orden de [despliegue](10-Despliegue-Y-Rollback.md).

## E2E

Se agregó `Tools/e2e-agent/test/scrum365EstadoActivoRutaWorkflow.live.e2e.test.js`.
La prueba se ejecuta únicamente bajo activación explícita, autentica con la configuración
local existente y realiza solo el `GET` del endpoint. No simula claims ni modifica datos.

Comando ejecutado contra una API temporal compilada de forma aislada en el puerto `5023`:

```powershell
$env:RUN_SCRUM365_ESTADO_ACTIVO_LIVE_E2E = '1'
$env:E2E_BASE_URL = 'http://127.0.0.1:5023'
node --test Tools/e2e-agent/test/scrum365EstadoActivoRutaWorkflow.live.e2e.test.js
```

La corrida confirmó `data.IdRutaWorkflow=9`, el alias legado
`data.ContextoDocumental.IdRutaWorkflow=9` y
`data.ContextoDocumental.IdRutaWorkflowConfigurada=9`.

La evidencia no contiene token ni contenido documental y quedó en
`Tools/e2e-agent/reports/scrum-365-estado-activo-ruta-workflow-live/summary.json`.
