# Funciones

## IOcrJobQueueService.CreateQueuedJobAsync

Firma:

```csharp
Task<OcrQueuedJob?> CreateQueuedJobAsync(CreateOcrQueueJobRequest request, CancellationToken cancellationToken = default);
```

Parametros:

| Campo | Tipo | Obligatorio | Uso |
|---|---|---|---|
| `OperationId` | `string` | Si | Correlacion funcional. |
| `StableSourceId` | `string` | Si | Fuente documental estable. |
| `InputFilePath` | `string` | Si | Ruta fisica interna ya validada por Document Processing. |
| `InputFileHash` | `string?` | No | Hash de entrada. |
| `InputFileSizeBytes` | `ulong?` | No | Tamano para reporte de documentos grandes. |
| `Provider` | `string` | Si | Proveedor OCR resuelto. |
| `ProfileConfigId` | `long?` | No | Perfil OCR persistido. |
| `SelectedConfigJson` | `string?` | No | Snapshot/configuracion efectiva. |
| `Priority` | `string` | No | Preparado para orquestacion superior; no se persiste en SCRUM-306. |
| `DefaultDbAlias` | `string` | Si | Alias DB. |
| `Usuario` | `string` | No | Auditoria. |

Retorno: `OcrQueuedJob?`. Retorna `null` cuando la solicitud no cumple campos obligatorios.

## IOcrJobQueueService.GetPendingAsync

Firma:

```csharp
Task<IReadOnlyList<OcrQueuedJob>> GetPendingAsync(string defaultDbAlias, int maxBatchSize, CancellationToken cancellationToken = default);
```

Retorna jobs `queued` y `retry_pending` ordenados por `created_at` e `id`.

## IOcrJobQueueService.RetryAsync

Firma:

```csharp
Task<bool> RetryAsync(OcrRetryRequest request, CancellationToken cancellationToken = default);
```

Reglas:

- `failed -> retry_pending`
- `low_quality -> retry_pending`
- `ready -> retry_pending` solo si `ForceRetryReady=true`

## IOcrJobQueueService.CancelAsync

Firma:

```csharp
Task<bool> CancelAsync(OcrCancelRequest request, CancellationToken cancellationToken = default);
```

Reglas:

- `queued -> cancelled`
- `retry_pending -> cancelled`
- `processing` no se cancela desde esta capa.

## IOcrJobWorker.ExecuteNextAsync

Firma:

```csharp
Task<OcrWorkerExecutionResult> ExecuteNextAsync(string defaultDbAlias, string usuario, CancellationToken cancellationToken = default);
```

Flujo:

1. Consulta un job pendiente.
2. Intenta tomarlo con filtro `id + status`.
3. Ejecuta `IOcrJobProcessor`.
4. Persiste `ready`, `low_quality` o `failed`.
5. Registra logs operativos.

## IOcrJobProcessor.ProcessAsync

Firma:

```csharp
Task<OcrWorkerExecutionResult> ProcessAsync(OcrWorkerExecutionRequest request, CancellationToken cancellationToken = default);
```

`OcrDeferredJobProcessor` es implementacion por defecto y retorna `OCR_PROCESSOR_NOT_CONFIGURED`. No implementa motor OCR real.

## IOcrOperationalReportService.GetReportAsync

Firma:

```csharp
Task<OcrOperationalReport> GetReportAsync(OcrOperationalReportRequest request, CancellationToken cancellationToken = default);
```

Retorno:

- `Total`
- `StatusSummary`
- `ErrorsByCode`
- `ByProvider`
- `ByProfile`
- `AverageDurationMs`
- `LargeDocuments`
- `GeneratedAt`

