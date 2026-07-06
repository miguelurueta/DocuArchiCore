# Pruebas

## Pruebas Focales

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~ListaRadicadosPendientes|FullyQualifiedName~TramiteControllerContract"
```

Resultado:

- Correctas: 14
- Omitidas: 1
- Con error: 0

La prueba omitida corresponde a una integracion existente con MySQL Testcontainers marcada como pendiente.

## E2E Real

Comando:

```powershell
$env:RUN_SCRUM318_PENDIENTES_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5022'
npm.cmd --prefix Tools/e2e-agent test -- test/scrum318PendientesRadicacion.live.e2e.test.js
```

Resultado:

- Tests: 1
- Pass: 1
- Fail: 0

Evidencia:

`Tools/e2e-agent/reports/scrum-318-pendientes-radicacion-live/summary.json`

## Datos Reales Observados

| Escenario | HTTP | success | rowCount | total |
|---|---:|---:|---:|---:|
| GET compatible | 200 | true | 58 | 58 |
| POST AppTable | 200 | true | 5 | 58 |
| POST busqueda `2200466700018` | 200 | true | 0 | 0 |

Primer registro real:

- `consecutivo_radicado`: `2600466700015`
- `id_estado_radicado`: `199`
- `id_tarea_workflow`: `941`
- `tramite`: `OFICIO`

## Cobertura

- Listado con pendientes.
- Listado sin pendientes en POST.
- Columnas `tramite` e `id_tarea_workflow`.
- Payload de accion.
- Pagination.Total.
- Busqueda simple.
- Ordenamiento por allowlist.
- Claims invalidos en controller.
- Error sanitizado con requestId.

