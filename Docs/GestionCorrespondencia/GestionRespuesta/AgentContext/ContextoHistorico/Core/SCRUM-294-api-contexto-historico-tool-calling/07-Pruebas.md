# Pruebas

## Ejecutadas

```powershell
dotnet build DocuArchiCore.sln
```

Resultado: compilacion correcta, 0 errores. Warnings existentes: `Microsoft.OpenApi` NU1903, NU1510 y nullable en codigo no relacionado.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "RespuestaHistoricalContext"
```

Resultado: 12 tests superados.

```powershell
npm.cmd --prefix Tools/e2e-agent test -- test/scrum294ContextHistoryToolCalling.e2e.test.js
```

Resultado: 2 tests superados.

```powershell
openspec.cmd validate scrum-294-agente-resp-context-history-api-tool-cal
```

Resultado: `Change 'scrum-294-agente-resp-context-history-api-tool-cal' is valid`. La telemetria PostHog fallo por red restringida, sin afectar la validacion.

## Observaciones

La primera ejecucion de `dotnet test` fallo por permisos del sandbox al escribir `obj/bin` en repos referenciados. Se reejecuto con permiso elevado y paso.

Se observaron warnings existentes de nullable, vulnerabilidad conocida en `Microsoft.OpenApi` y falta de acceso a NuGet para vulnerabilidades; no bloquearon los tests focales.

## Verificación posterior de compatibilidad — SCRUM-430

El 2026-10-27 se reutilizó `scrum294ContextHistoryToolCalling.live.e2e.test.js`, sin modificar sus aserciones, contra DocuArchi.Api/Program.cs completo en Production, login real y base configurada del proyecto. Resultado: **1 PASS, 0 fallos, 0 omitidas, 2,6 segundos**, HTTP 200 y contexto `partial`. Esta corrida valida el contrato histórico con el flag de extensión apagado. Las dos pruebas Node citadas arriba son estáticas y no equivalen a esta E2E live.

La suite de SCRUM-430 con HTTP/JWT/MySQL reales aislados, contratos y regresiones pasó **20/20**, sin omisiones; comprueba por separado la extensión habilitada. La inyección de fallos y los mocks se identifican en su reporte. Los [resultados](../../../Core/SCRUM-430-agentcontext-contrato-transversal/Evidencias/Resultados-E2E.md) y la [evidencia de la E2E reutilizada](../../../Core/SCRUM-430-agentcontext-contrato-transversal/Evidencias/existing-scrum294-live.json) permanecen en la carpeta de SCRUM-430; no reemplazan los resultados originales de este ticket.
