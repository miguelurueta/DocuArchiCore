# Funciones

## IOcrArtifactStore.StoreAsync

Firma:

```csharp
Task<OcrArtifactStoreResult> StoreAsync(OcrArtifactStoreRequest request, CancellationToken cancellationToken = default);
```

Parametros:

| Parametro | Tipo | Requerido | Regla |
|---|---|---|---|
| `request.OcrJobId` | `long` | Si | Debe ser mayor que cero. |
| `request.OperationId` | `string` | Si | Se usa en observabilidad. |
| `request.StableSourceId` | `string` | Si | Se usa en trazabilidad. |
| `request.ArtifactType` | `string` | Si | Debe estar en la lista controlada. |
| `request.SourceFilePath` | `string` | Si | Debe existir en disco. |
| `request.RetentionPolicy` | `string` | Si | Politica aplicada al artefacto. |
| `request.MimeType` | `string?` | No | Se guarda si viene informado. |
| `request.Metadata` | `Dictionary<string,string>?` | No | Reservado para extensiones internas. |

Retorno: `OcrArtifactStoreResult`.

Errores funcionales: `OCR_ARTIFACT_REQUEST_REQUIRED`, `OCR_ARTIFACT_JOB_REQUIRED`, `OCR_ARTIFACT_OPERATION_REQUIRED`, `OCR_ARTIFACT_SOURCE_REQUIRED`, `OCR_ARTIFACT_TYPE_INVALID`, `OCR_ARTIFACT_FILE_NOT_FOUND`, `OCR_ARTIFACT_ALIAS_REQUIRED`, `OCR_ARTIFACT_STORE_FAILED`.

Observabilidad: `ocr_artifact_created` con `operationId`, `stableSourceId`, `ocrJobId`, `artifactType`, `internalPath`, `hash`, `sizeBytes`, `retentionPolicy`.

## IOcrArtifactStore.BuildManifestAsync

Firma:

```csharp
Task<OcrArtifactManifest> BuildManifestAsync(long ocrJobId, string operationId, string stableSourceId, string defaultDbAlias, CancellationToken cancellationToken = default);
```

Retorno: `OcrArtifactManifest` con artefactos registrados para el job.

Validaciones: `ocrJobId > 0` y alias DB requerido por repository.

## IOcrPdfaValidator.ValidateAsync

Firma:

```csharp
Task<OcrPdfaValidationResult> ValidateAsync(OcrPdfaValidationRequest request, CancellationToken cancellationToken = default);
```

Parametros:

| Campo | Tipo | Uso |
|---|---|---|
| `PdfaPath` | `string` | Ruta interna del PDF/A candidato. |
| `PdfaVersion` | `string?` | Version solicitada: `pdfa`, `pdfa-1`, `pdfa-2`, `pdfa-3`. |
| `ValidationTool` | `string?` | Herramienta externa cuando exista. |

Retorno: `OcrPdfaValidationResult`.

Nota: si no hay herramienta externa disponible, la implementacion solo valida existencia del archivo y documenta la limitacion.

## IOcrPdfDeliveryPolicy.Resolve

Firma:

```csharp
OcrPdfDeliveryPolicyResult Resolve(OcrPdfDeliveryPolicyRequest request, IReadOnlyList<OcrArtifactDescriptor> artifacts);
```

Estados de salida:

| Estado | Condicion |
|---|---|
| `ready` | PDF normal o PDF/A no solicitado. |
| `pdfa_ready` | PDF/A solicitado y artefacto `pdfa_pdf` valido disponible. |
| `failed` | Fallo PDF/A con accion `fail_job`. |
| `ready_with_alert` | Fallo PDF/A con accion `deliver_pdf_with_alert`. |
| `text_only` | Fallo PDF/A con accion `keep_text_only`. |

## IOcrRetentionPolicyResolver.Resolve

Firma:

```csharp
OcrRetentionDecision Resolve(string? retentionPolicy, bool jobSucceeded);
```

Politicas:

| Politica | Comportamiento |
|---|---|
| `default` | Conserva artefactos principales; logs solo si falla. |
| `success_minimal` | En exito conserva PDF OCR/PDF-A; elimina temporales. |
| `failure_diagnostic` | En fallo conserva logs, texto y reportes. |
| `audit_full` | Conserva todos los artefactos. |
