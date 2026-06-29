# Observabilidad

## Eventos obligatorios

| Evento | Emisor | Campos |
|---|---|---|
| `ocr_artifact_created` | `OcrArtifactStore` | `operationId`, `stableSourceId`, `ocrJobId`, `artifactType`, `internalPath`, `artifactHash`, `sizeBytes`, `retentionPolicy`. |
| `ocr_pdfa_requested` | `OcrPdfDeliveryPolicy` | `operationId`, `stableSourceId`, `ocrJobId`, `pdfaVersion`, `validatePdfa`. |
| `ocr_pdfa_ready` | `OcrPdfaValidator` | `pdfaPath`, `pdfaVersion`, `validationTool`. |
| `ocr_pdfa_validation_failed` | `OcrPdfDeliveryPolicy` | `operationId`, `stableSourceId`, `ocrJobId`, `pdfaFailureAction`, `validationError`. |
| `ocr_artifact_retention_applied` | Retention consumer futuro | Politica y decision aplicada. |

## Sanitizacion

No se deben registrar:

- Tokens.
- Passwords.
- Connection strings.
- SQL sensible.
- Contenido documental.

Nota: `internalPath` se registra para operacion tecnica interna. No debe copiarse a respuestas publicas.

## Codigos de error

| Codigo | Escenario |
|---|---|
| `OCR_ARTIFACT_REQUEST_REQUIRED` | Request interno nulo. |
| `OCR_ARTIFACT_JOB_REQUIRED` | `ocrJobId` no informado o invalido. |
| `OCR_ARTIFACT_OPERATION_REQUIRED` | `operationId` vacio. |
| `OCR_ARTIFACT_SOURCE_REQUIRED` | `stableSourceId` vacio. |
| `OCR_ARTIFACT_TYPE_INVALID` | Tipo no permitido. |
| `OCR_ARTIFACT_FILE_NOT_FOUND` | Archivo fisico no existe. |
| `OCR_ARTIFACT_ALIAS_REQUIRED` | Alias DB vacio. |
| `OCR_ARTIFACT_STORE_FAILED` | Fallo no controlado al persistir. |
| `OCR_PDFA_VALIDATION_FAILED` | PDF/A solicitado no valido y accion requiere fallo. |
