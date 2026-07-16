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
