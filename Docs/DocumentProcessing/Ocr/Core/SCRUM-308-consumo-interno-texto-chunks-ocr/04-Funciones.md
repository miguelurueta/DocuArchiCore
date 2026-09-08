# Funciones

## IDocumentProcessingOcrTextReadService.GetFullTextAsync

Ruta: `MiApp.Services/Service/DocumentProcessing/Ocr/Artifacts/DocumentProcessingOcrTextReadService.cs`

Firma:

```csharp
Task<DocumentProcessingOcrTextResult> GetFullTextAsync(
    DocumentProcessingOcrTextRequest request,
    CancellationToken cancellationToken = default);
```

Parametros:

| Campo | Tipo | Obligatorio | Regla |
|---|---|---|---|
| `DocprocJobId` | `long` | Condicional | Requerido si `OcrJobId <= 0`. |
| `OcrJobId` | `long` | Condicional | Requerido si `DocprocJobId <= 0`. |
| `DefaultDbAlias` | `string` | Si | Alias de base de datos. |

Retorno: `DocumentProcessingOcrTextResult` con `Success`, ids, `Text`, `TextLength`, `Source = plain_text`, `Artifact` portable o error controlado.

Errores principales: `DOCPROC_OCR_JOB_ID_REQUIRED`, `DOCPROC_OCR_ALIAS_REQUIRED`, `DOCPROC_OCR_JOB_NOT_FOUND`, `DOCPROC_OCR_PROCESSOR_INVALID`, `DOCPROC_OCR_PLAIN_TEXT_NOT_FOUND`, `DOCPROC_OCR_ARTIFACT_PATH_INVALID`, `DOCPROC_OCR_PLAIN_TEXT_FILE_NOT_FOUND`.

## IDocumentProcessingOcrTextReadService.GetChunksAsync

Firma:

```csharp
Task<DocumentProcessingOcrChunkPageResult> GetChunksAsync(
    DocumentProcessingOcrChunkPageRequest request,
    CancellationToken cancellationToken = default);
```

Parametros:

| Campo | Tipo | Obligatorio | Regla |
|---|---|---|---|
| `DocprocJobId` | `long` | Condicional | Requerido si `OcrJobId <= 0`. |
| `OcrJobId` | `long` | Condicional | Requerido si `DocprocJobId <= 0`. |
| `Page` | `int` | Si | Mayor o igual a 1. |
| `PageSize` | `int` | Si | Entre 1 y 200. |
| `DefaultDbAlias` | `string` | Si | Alias de base de datos. |

Retorno: `DocumentProcessingOcrChunkPageResult` con `Chunks`, `TotalRecords`, `TotalPages`, `Page` y `PageSize`.

## IDocumentProcessingOcrTextReadService.ReconstructTextFromChunksAsync

Firma:

```csharp
Task<DocumentProcessingOcrTextResult> ReconstructTextFromChunksAsync(
    DocumentProcessingOcrTextRequest request,
    CancellationToken cancellationToken = default);
```

Responsabilidad: leer chunks paginados en backend, validar secuencia y reconstruir texto evitando duplicar overlap por `char_start`/`char_end`.

Retorno: `DocumentProcessingOcrTextResult` con `Source = chunks_fallback` y `WarningCode = DOCPROC_OCR_CANONICAL_SOURCE_PLAIN_TEXT`.

## IOcrTextChunkRepository.CountByOcrJobAsync

Firma:

```csharp
Task<int> CountByOcrJobAsync(long ocrJobId, string defaultDbAlias);
```

Responsabilidad: contar registros de `ra_ocr_text_chunk` por job OCR con `DapperCrudEngine + QueryOptions`.

## IOcrTextChunkRepository.ListPageByOcrJobAsync

Firma:

```csharp
Task<IReadOnlyList<OcrTextChunk>> ListPageByOcrJobAsync(
    long ocrJobId,
    int page,
    int pageSize,
    string defaultDbAlias);
```

Responsabilidad: retornar una pagina ordenada de chunks OCR.

