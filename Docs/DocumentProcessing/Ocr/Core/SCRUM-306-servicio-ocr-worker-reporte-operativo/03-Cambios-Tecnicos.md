# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `MiApp.Repository` | `Repositorio/DocumentProcessing/Ocr/Configuration/OcrConfigurationRepository.cs` | `IOcrJobRepository` | Extiende persistencia de jobs OCR. | `OcrJob`, filtros, alias DB, usuario. | `OcrJob`, bool, ids. | Persistencia |
| `MiApp.Services` | `Service/DocumentProcessing/Ocr/Workers/OcrWorkerModels.cs` | Modelos internos | Tipar cola, worker, retry, cancelacion y reportes. | Datos OCR internos. | Objetos internos. | Servicio interno |
| `MiApp.Services` | `Service/DocumentProcessing/Ocr/Workers/OcrWorkerServices.cs` | Servicios | Cola, worker, procesador diferido, reportes. | Requests internos. | Resultados internos. | Servicio interno |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs` | DI | Registra interfaces OCR worker/reportes. | `IServiceCollection`. | Servicios scoped. | Composicion |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/OcrWorkerServicesTests.cs` | Tests | Cubre estados, retry, cancelacion, reporte e idempotencia. | Fakes en memoria. | Tests xUnit. | Pruebas |
| `DocuArchiCore` | `Tools/e2e-agent/test/scrum306OcrWorker.e2e.test.js` | E2E | Valida pruebas, codigo, DI, docs y ausencia de controller publico. | Repo local. | Test Node. | E2E tecnico |

## Persistencia

Tabla: `ra_ocr_job`.

Columnas usadas:

- `id`
- `operation_id`
- `stable_source_id`
- `input_file_path`
- `input_file_hash`
- `input_file_size_bytes`
- `profile_config_id`
- `provider`
- `status`
- `mean_confidence`
- `text_length`
- `page_count`
- `attempt_count`
- `error_code`
- `error_message`
- `selected_config_json`
- `started_at`
- `finished_at`
- `created_at`
- `updated_at`

## Toma Atomica

El repositorio usa `UpdateDynamicWithValidationAsync` con filtro `id + status`.

No se usa `status IN (...)` en el update porque `UpdateDynamicWithValidationAsync` no soporta operador `IN`; la toma se resuelve intentando el estado esperado (`queued` o `retry_pending`) con igualdad. Si filas afectadas es 0, el worker omite el job sin error fatal.

## Sin Migracion

No se agregan columnas. `Priority` queda tipado en `CreateOcrQueueJobRequest` como preparacion de contrato interno, pero no se persiste porque `ra_ocr_job` existente no tiene columna `priority`.

