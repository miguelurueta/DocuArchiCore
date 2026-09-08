# Contratos Internos

No existen contratos HTTP nuevos en SCRUM-306. Los contratos son clases internas de servicio.

## CreateOcrQueueJobRequest

| Campo | Tipo | Descripcion |
|---|---|---|
| `OperationId` | `string` | Correlacion. |
| `StableSourceId` | `string` | Fuente documental estable. |
| `InputFilePath` | `string` | Ruta interna segura. |
| `InputFileHash` | `string?` | Hash de entrada. |
| `InputFileSizeBytes` | `ulong?` | Tamano de entrada. |
| `Provider` | `string` | Proveedor OCR. |
| `ProfileConfigId` | `long?` | Perfil persistido. |
| `SelectedConfigJson` | `string?` | Snapshot de configuracion. |
| `Priority` | `string` | Prioridad logica no persistida en SCRUM-306. |
| `DefaultDbAlias` | `string` | Alias DB. |
| `Usuario` | `string` | Usuario/auditoria. |

## OcrWorkerExecutionResult

| Campo | Tipo | Descripcion |
|---|---|---|
| `OcrJobId` | `long` | Job OCR. |
| `FinalStatus` | `string` | `ready`, `low_quality` o `failed`. |
| `MeanConfidence` | `decimal?` | Confianza media. |
| `TextLength` | `int?` | Longitud texto OCR. |
| `PageCount` | `int?` | Paginas. |
| `ErrorCode` | `string?` | Codigo funcional si falla. |
| `ErrorMessage` | `string?` | Mensaje sanitizado. |
| `Duration` | `TimeSpan` | Duracion. |
| `ArtifactIds` | `IReadOnlyList<long>` | Artefactos generados por procesador. |

## OcrOperationalReportRequest

Filtros:

- `DateFrom`
- `DateTo`
- `Status`
- `Provider`
- `ProfileKey`
- `ErrorCode`
- `OperationId`
- `StableSourceId`
- `DefaultDbAlias`
- `LargeDocumentThresholdBytes`

