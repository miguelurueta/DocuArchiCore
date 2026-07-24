# Pruebas

Comando ejecutado:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacion|TercerosPlantillaUbicacion"
```

Resultado:

- 57 pruebas superadas.
- 0 fallidas.
- Warnings existentes de nulabilidad y vulnerabilidad NuGet no bloqueantes.
- Warning NU1900 por red restringida al consultar vulnerabilidades NuGet.

Cobertura agregada:

- Ubicacion deshabilitada no consulta catalogos.
- Ubicacion habilitada retorna campos canonicos y seleccion actual.
- Gate de endpoints impide catalogos cuando la ubicacion no esta habilitada.
- QueryOptions para `pais_radicacion`, `depart_radicacion`, `municipio_radicacion`.
- Controller `ubicacion/paises`.
- DI de service/repository de ubicacion.

E2E real ejecutado:

```powershell
$env:RUN_SCRUM347_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5022'
npm.cmd --prefix Tools\e2e-agent test -- test\scrum347TercerosUbicacion.live.e2e.test.js
```

Resultado: 1/1 OK.

Evidencia: `Tools/e2e-agent/reports/scrum-347-terceros-ubicacion-live/summary.json`.
