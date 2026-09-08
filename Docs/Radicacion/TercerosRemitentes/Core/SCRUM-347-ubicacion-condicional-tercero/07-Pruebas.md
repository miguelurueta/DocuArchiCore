# Pruebas

## dotnet build

El comando `dotnet test` ejecutado compilo `MiApp.DTOs`, `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api` y el proyecto de pruebas.

## dotnet test

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacion|TercerosPlantillaUbicacion"
```

## Resultado

- Total: 57
- Superado: 57
- Fallidas: 0
- Omitidas: 0

## Evidencia

La salida de consola mostro `Correctas! - Con error: 0, Superado: 57, Omitido: 0`.

## E2E Real

```powershell
npm.cmd --prefix Tools\jira-open run opsxj:api:run -- -KeepRunning -NoBrowser -Urls http://localhost:5022 -SkipDoctor -Output json
$env:RUN_SCRUM347_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5022'
npm.cmd --prefix Tools\e2e-agent test -- test\scrum347TercerosUbicacion.live.e2e.test.js
```

Resultado: 1/1 OK contra API local viva, login/JWT real y DB real.

Evidencia: `Tools/e2e-agent/reports/scrum-347-terceros-ubicacion-live/summary.json`.

Datos validados:

- `idScript=798`
- `plantillaValidacion=destinatario_externo`
- `ubicacion.habilitada=true`
- Campos canonicos: `pais`, `departamento`, `municipio`
- Paises: HTTP 200, 1 opcion
- Departamentos: HTTP 200, 31 opciones para `idPais=1`
- Municipios: HTTP 200, 9 opciones para `idDepartamento=1191`

La E2E detecto y obligo a corregir dos puntos:

- `COALESCE(pv.Habilita_Ubicacion, 0)` debe ir en `RawSelect`, no en `Columns`, para evitar SQL invalido por coma interna en `DapperCrudEngine`.
- El mapper canonico debe reconocer el typo legacy `Departemento` como `departamento`, preservando `nombreCampoLegacy` y exponiendo etiqueta moderna `Departamento`.
