# Observabilidad

Eventos obligatorios:

| Evento | Clase | Campos permitidos |
|---|---|---|
| `docproc_ocr_text_read_started` | `DocumentProcessingOcrTextReadService` | `docprocJobId`, `ocrJobId`. |
| `docproc_ocr_text_read_completed` | `DocumentProcessingOcrTextReadService` | `docprocJobId`, `ocrJobId`, `artifactId`, `textLength`. |
| `docproc_ocr_text_read_failed` | `DocumentProcessingOcrTextReadService` | `docprocJobId`, `ocrJobId`. |
| `docproc_ocr_chunks_read_completed` | `DocumentProcessingOcrTextReadService` | `docprocJobId`, `ocrJobId`, `page`, `pageSize`, `totalRecords`, `returned`. |
| `docproc_ocr_chunks_reconstruct_completed` | `DocumentProcessingOcrTextReadService` | `docprocJobId`, `ocrJobId`, `chunkCount`, `textLength`. |

No permitido en logs:

- Texto OCR.
- `chunk_text`.
- Tokens.
- Rutas absolutas.
- SQL.
- Secretos o connection strings.

