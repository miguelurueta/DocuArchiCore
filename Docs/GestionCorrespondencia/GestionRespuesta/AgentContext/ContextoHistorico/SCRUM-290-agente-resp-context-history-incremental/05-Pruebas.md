# Pruebas

## Validaciones Ejecutadas

| Comando/Validacion | Resultado | Evidencia |
|---|---|---|
| `dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models\MiApp.Models.csproj` | PASS | PR `MiApp.Models` #85, checks verdes. Warnings preexistentes de nulabilidad. |
| `dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\MiApp.Repository.csproj` | PASS | PR `MiApp.Repository` #112, checks verdes. Warnings preexistentes. |
| `dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\MiApp.Services.csproj` | PASS | PR `MiApp.Services` #192, checks verdes. Warnings preexistentes. |
| `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "RespuestaHistoricalIncremental"` | PASS | 3/3 pruebas superadas. |
| `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "RespuestaHistoricalContext" /p:UseSharedCompilation=false` | PASS | 7/7 pruebas superadas tras mover consulta a namespace `ContextoHistorico.Consulta`. |
| `openspec.cmd validate scrum-290-agente-resp-context-history-incremental --strict` | PASS | Cambio OpenSpec valido. |

## Pruebas Focales Agregadas

| Prueba | Cobertura |
|---|---|
| `RunIncrementalBatchAsync_CuandoForceNoTieneReason_RetornaErrorSinLeerFuente` | Valida que `force=true` exige `Reason` y no consulta la fuente si la entrada es invalida. |
| `RunIncrementalBatchAsync_SinUpdatedAtConfiable_UsaModoPorIdMasReconciliacion` | Valida modo `by_id_plus_reconciliation`, capacidad `insert_only`, checkpoint por ID y omision por hash igual. |
| `RunIncrementalBatchAsync_ConUpdatedAtConfiable_UsaModoPorFecha` | Valida modo `by_updated_at`, capacidad `updated_at_incremental`, checkpoint `updated_at` y uso del repositorio por fecha. |

## E2E

No se ejecuto E2E HTTP porque SCRUM-290 no crea endpoint administrativo, worker ejecutable ni flujo frontend. El proceso queda preparado para un host operativo; el E2E debe ejecutarse cuando se implemente el disparador aprobado por API administrativa o scheduler.

## Riesgos Residuales

- La deteccion de modificaciones antiguas depende de reconciliacion hasta que exista `UPDATED_AT` o `FECHA_ACTUALIZACION_CONTEXTO` confiable.
- El servicio no queda registrado en un composition root de worker en este ticket; el host que lo consuma debe registrar dependencias.
- La API administrativa queda fuera de alcance y debe implementarse con el prompt `09-api-operativa-indexacion-contexto-historico.md` si el negocio la aprueba.
- La ejecucion real debe iniciar con lotes bajos y monitoreo de `durationMs`, `failed`, `skippedSameHash` y checkpoint.
