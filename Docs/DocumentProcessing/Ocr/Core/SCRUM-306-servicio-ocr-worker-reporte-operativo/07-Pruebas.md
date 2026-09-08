# Pruebas

## Build

Comando:

```powershell
dotnet build tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore
```

Resultado obtenido: compilacion correcta, 0 errores. Las advertencias son preexistentes de nulabilidad, APIs obsoletas y compatibilidad Windows.

## Unitarias/Focales

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build --filter "FullyQualifiedName~OcrWorkerServicesTests|FullyQualifiedName~OcrDependencyInjectionTests|FullyQualifiedName~OcrArtifactServicesTests"
```

Resultado obtenido: 17 pruebas superadas, 0 fallidas, 0 omitidas.

Casos SCRUM-306:

| Prueba | Entrada | Resultado |
|---|---|---|
| `QueueService_CreateQueuedJobAsync_RegistraJobQueued` | Request valido con provider y alias. | Job `queued`. |
| `Worker_ProcesaQueuedYFinalizaReady` | Job `queued`, procesador fake `ready`. | Estado final `ready`, intento incrementado. |
| `Worker_FalloControlado_DejaFailedConError` | Job `retry_pending`, procesador fake `failed`. | Estado `failed`, `errorCode`. |
| `Worker_NoReprocesaReadySinRetryExplicito` | Job `ready`. | No procesa; retorna `no_job`. |
| `QueueService_RetryReady_RequiereForceRetryReady` | Retry ready sin/con force. | Sin force rechaza; con force pasa a `retry_pending`. |
| `QueueService_Cancel_SoloCancelaQueuedORetryPending` | Jobs `queued` y `processing`. | Cancela solo `queued`. |
| `OperationalReport_AgrupaEstadosErroresProveedorPerfilYDuracion` | Jobs mixtos. | Agrupa estados, errores, provider, perfil y duracion. |

## E2E

Comando:

```powershell
npm.cmd --prefix Tools/e2e-agent test -- test/scrum306OcrWorker.e2e.test.js
```

El E2E debe:

- Ejecutar pruebas focales reales.
- Leer archivos reales de `MiApp.Services`, `MiApp.Repository` y `DocuArchi.Api`.
- Verificar ausencia de controller OCR publico.
- Verificar documentacion tecnica.

## Contract Tests

No aplica contrato HTTP/JSON publico porque no se crea API.

