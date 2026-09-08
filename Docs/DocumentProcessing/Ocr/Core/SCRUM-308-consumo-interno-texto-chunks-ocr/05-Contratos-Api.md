# Contratos

No hay API publica nueva.

## Contrato Interno De Servicio

### Lectura De Texto Completo

Ejemplo de consumo interno:

```csharp
var result = await ocrTextReadService.GetFullTextAsync(new DocumentProcessingOcrTextRequest
{
    DocprocJobId = 12345,
    DefaultDbAlias = "DA"
}, cancellationToken);
```

Respuesta success:

```json
{
  "success": true,
  "docprocJobId": 12345,
  "ocrJobId": 67890,
  "textLength": 15234,
  "source": "plain_text",
  "artifact": {
    "artifactId": 55,
    "artifactType": "plain_text",
    "storageProvider": "FileSystem",
    "storageRootKey": "OCR_ARTIFACTS",
    "relativePath": "OCR/2026/06/30/DOCUMENT_PROCESSING/0000067890/plain_text.txt",
    "mimeType": "text/plain"
  }
}
```

### Lectura De Chunks

Ejemplo:

```csharp
var page = await ocrTextReadService.GetChunksAsync(new DocumentProcessingOcrChunkPageRequest
{
    OcrJobId = 67890,
    Page = 1,
    PageSize = 50,
    DefaultDbAlias = "DA"
}, cancellationToken);
```

Respuesta success:

```json
{
  "success": true,
  "docprocJobId": 12345,
  "ocrJobId": 67890,
  "page": 1,
  "pageSize": 50,
  "totalRecords": 4,
  "totalPages": 1,
  "chunks": [
    {
      "id": 1,
      "chunkIndex": 0,
      "charStart": 0,
      "charEnd": 4000,
      "tokenCount": 610,
      "chunkHash": "sha256",
      "chunkText": "..."
    }
  ]
}
```

### Reconstruccion Fallback

```csharp
var fallback = await ocrTextReadService.ReconstructTextFromChunksAsync(new DocumentProcessingOcrTextRequest
{
    DocprocJobId = 12345,
    DefaultDbAlias = "DA"
}, cancellationToken);
```

Respuesta success:

```json
{
  "success": true,
  "source": "chunks_fallback",
  "warningCode": "DOCPROC_OCR_CANONICAL_SOURCE_PLAIN_TEXT",
  "warningMessage": "plain_text.txt es la fuente canonica; la reconstruccion por chunks es fallback interno."
}
```

Restriccion: frontend no consume este contrato directamente.

