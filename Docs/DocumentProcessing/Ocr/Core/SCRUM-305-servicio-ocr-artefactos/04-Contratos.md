# Contratos internos

No existen contratos HTTP nuevos en SCRUM-305. Los contratos son clases internas de servicio.

## OcrArtifactDescriptor

| Campo | Tipo | Descripcion |
|---|---|---|
| `ArtifactId` | `long?` | Id de `ra_ocr_artifact` cuando ya fue persistido. |
| `OcrJobId` | `long` | Job OCR propietario. |
| `ArtifactType` | `string` | Tipo controlado. |
| `InternalPath` | `string` | Ruta fisica interna, prohibida para clientes externos. |
| `ArtifactHash` | `string?` | SHA-256 si fue calculado. |
| `SizeBytes` | `ulong?` | Tamano en bytes. |
| `MimeType` | `string?` | MIME informado. |
| `RetentionPolicy` | `string` | Politica asociada. |
| `IsPubliclyAddressable` | `bool` | Siempre `false` en este servicio. |
| `CreatedAt` | `DateTime` | Fecha de creacion. |

## OcrArtifactStoreRequest

Campos: `OcrJobId`, `OperationId`, `StableSourceId`, `ArtifactType`, `SourceFilePath`, `RetentionPolicy`, `MimeType`, `Metadata`, `DefaultDbAlias`.

## OcrPdfDeliveryPolicyRequest

Campos: `OcrJobId`, `OperationId`, `StableSourceId`, `OutputPdfMode`, `PdfaVersion`, `ValidatePdfa`, `PdfaFailureAction`, `OcrPdfPath`, `PlainTextPath`, `QualityReportPath`, `PdfaValidation`.

## Acciones ante fallo PDF/A

| Valor | Resultado |
|---|---|
| `fail_job` | El job queda fallido con `OCR_PDFA_VALIDATION_FAILED`. |
| `deliver_pdf_with_alert` | Se entrega PDF normal con alerta `pdfa_validation_failed`. |
| `keep_text_only` | Solo se mantienen `plain_text` y `quality_report`. |

## Seguridad de contrato

`InternalPath` solo puede viajar entre servicios internos. Cualquier exposicion externa debe mapearse a descriptor seguro o endpoint autorizado de Document Processing.
