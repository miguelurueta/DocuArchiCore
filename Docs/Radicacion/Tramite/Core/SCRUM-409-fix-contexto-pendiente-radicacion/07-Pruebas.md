# Pruebas

## Comandos Esperados

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RadicacionPendienteEstadoActivo|FullyQualifiedName~RadicacionPendientesController"
dotnet build DocuArchiCore.sln --configuration Debug --no-restore
```

## E2E Read-Only

```powershell
$env:RUN_SCRUM319_ESTADO_ACTIVO_LIVE_E2E='1'
npm.cmd --prefix Tools/e2e-agent test -- test/scrum319EstadoActivoRadicacion.live.e2e.test.js
```

El E2E vivo no muta datos. Si hay activo, consulta BD por `id_estado_radicado` y compara:

- `ContextoDocumental.TipoPlantillaTramite` contra `ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado`.
- `ContextoDocumental.IdTipoTramite` contra `tipo_doc_entrante.tipo_tramite`.

## Resultado Local

| Comando | Resultado |
|---|---|
| `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RadicacionPendienteEstadoActivo|FullyQualifiedName~RadicacionPendientesController" --no-restore` | PASS: 29/29. Requirio detener API local `DocuArchi.Api` que bloqueaba DLLs de Debug. |
| `dotnet build DocuArchiCore.sln --configuration Debug --no-restore` | PASS: compilacion correcta, 10 advertencias existentes, 0 errores. |
| `npm.cmd --prefix Tools/e2e-agent test -- test/scrum319EstadoActivoRadicacion.live.e2e.test.js` | PASS tecnico: test cargado, 1 skipped por falta de `RUN_SCRUM319_ESTADO_ACTIVO_LIVE_E2E=1`. |
| `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-409 --format json` | PASS: 15 hallazgos documentales; `specificCoverageFound=false`. Se reutiliza/extendio el runner vivo existente SCRUM-319 para esta semantica. |
| `openspec.cmd validate scrum-409-fix-contexto-pendiente-radicacion --strict` | PASS. |

## Pruebas No Ejecutadas

No se ejecuto E2E live contra API/BD real en este cierre. El test quedo extendido y validado en modo skip; para evidencia live se debe habilitar `RUN_SCRUM319_ESTADO_ACTIVO_LIVE_E2E=1`, levantar API y proveer credenciales autorizadas.
