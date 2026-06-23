# Pruebas

## Validaciones Ejecutadas

| Comando/Validacion | Resultado | Evidencia |
|---|---|---|
| `dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models\MiApp.Models.csproj` | PASS | PR `MiApp.Models` #84, checks verdes. Warnings preexistentes de nulabilidad. |
| `dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\MiApp.Repository.csproj` | PASS | PR `MiApp.Repository` #111, checks verdes. Warnings preexistentes. |
| `dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\MiApp.Services.csproj` | PASS | PR `MiApp.Services` #191, checks verdes. Warnings preexistentes. |
| `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "RespuestaHistoricalBackfill"` | PASS | 3/3 pruebas superadas. |
| `openspec.cmd validate scrum-289-agente-resp-context-history-backfil --strict` | PASS | Cambio OpenSpec valido. |

## Pruebas Focales Agregadas

| Prueba | Cobertura |
|---|---|
| `StableSourceId_DebeSerDeterministicoParaPrincipalYAnexo` | Valida reglas obligatorias de `stable_source_id` para documento principal y anexo. |
| `RunBatchAsync_CuandoForceNoTieneReason_RetornaErrorSinLeerFuente` | Valida que `force=true` exige `Reason` y no consulta la fuente si la entrada es invalida. |
| `RunBatchAsync_DryRunProcesaSoloRespuestaEfectivaYSinPersistir` | Valida `DryRun`, filtro de respuesta efectiva, conteos de principal/anexo y ausencia de persistencia. |

## E2E

No se ejecuto E2E HTTP porque SCRUM-289 no crea endpoint administrativo ni flujo frontend. El proceso queda preparado para worker/job; el E2E operativo debe ejecutarse cuando se implemente el disparador aprobado por API administrativa o scheduler.

## Riesgos Residuales

- El servicio no queda registrado en un composition root de worker en este ticket; el host que lo consuma debe registrar las dependencias.
- La API administrativa queda fuera de alcance y debe implementarse con el prompt `09-api-operativa-indexacion-contexto-historico.md` si el negocio la aprueba.
- La corrida real sobre los aproximadamente 500.000 registros debe iniciarse con lotes bajos y monitoreo de `durationMs`, `failed` y checkpoint.

