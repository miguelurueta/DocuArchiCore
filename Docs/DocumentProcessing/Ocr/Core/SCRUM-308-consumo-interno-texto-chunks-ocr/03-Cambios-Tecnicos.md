# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `MiApp.Models` | `Models/DocumentProcessing/Ocr/OcrTextReadModels.cs` | Modelos internos | Contratos de servicio interno para texto y chunks OCR. | Job ids, alias, paginacion. | Resultados internos tipados. | Nuevo. |
| `MiApp.Services` | `Service/DocumentProcessing/Ocr/Artifacts/DocumentProcessingOcrTextReadService.cs` | Servicio interno | Lee texto canonico, pagina chunks y reconstruye fallback. | `DocumentProcessingOcrTextRequest`, `DocumentProcessingOcrChunkPageRequest`. | `DocumentProcessingOcrTextResult`, `DocumentProcessingOcrChunkPageResult`. | Nuevo. |
| `MiApp.Repository` | `Repositorio/DocumentProcessing/Ocr/Configuration/OcrConfigurationRepository.cs` | Repository OCR chunks | Conteo y pagina de `ra_ocr_text_chunk`. | `ocrJobId`, `page`, `pageSize`, `defaultDbAlias`. | Lista de `OcrTextChunk` y total. | Extiende interfaz existente. |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection/*Extensions.cs` | DI modular | Registra servicio y repositorios. | `IServiceCollection`. | Dependencias scoped. | Actualiza composicion. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests` | Pruebas | Valida servicio interno, DI y arquitectura. | Fixtures en memoria y archivo fisico temporal. | Tests automatizados. | Nuevo/actualizado. |

## Persistencia

Tabla: `ra_ocr_text_chunk`.

Columnas leidas:

- `id`
- `ocr_job_id`
- `artifact_id`
- `chunk_index`
- `chunk_text`
- `chunk_hash`
- `char_start`
- `char_end`
- `token_count`
- `page_number`
- `created_at`

Filtros:

- `ocr_job_id = @ocrJobId`

Orden:

- `chunk_index ASC`
- `id ASC`

Paginacion:

- `QueryOptions.Limit = pageSize`
- `QueryOptions.Offset = (page - 1) * pageSize`

Conteo:

- `QueryOptions.RawSelect = COUNT(1) AS TotalRecords`

No se usa `GROUP_CONCAT` ni concatenacion SQL de texto OCR.

