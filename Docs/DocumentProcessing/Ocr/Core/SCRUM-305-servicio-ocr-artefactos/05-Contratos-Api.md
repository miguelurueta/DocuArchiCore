# Contratos API

## No aplica API publica

SCRUM-305 no crea controller OCR, no agrega ruta HTTP y no modifica Swagger/OpenAPI.

Motivo tecnico:

- El servicio de artefactos OCR es una pieza interna del pipeline Document Processing.
- La descarga o consulta externa de artefactos debe pasar por Document Processing, con permisos y sin exponer `InternalPath`.
- Crear endpoint directo OCR romperia la separacion definida en `Docs/Architecture/ServicioDocumentProcessing/README.md`.

## Consumo esperado por servicios internos

```csharp
var result = await artifactStore.StoreAsync(new OcrArtifactStoreRequest
{
    OcrJobId = 123,
    OperationId = "docproc-20260629-001",
    StableSourceId = "stored-document:9001",
    ArtifactType = OcrArtifactTypes.PdfaPdf,
    SourceFilePath = "D:/secure/ocr/123/document.pdfa.pdf",
    RetentionPolicy = "default",
    MimeType = "application/pdf",
    DefaultDbAlias = "DefaultConnection"
});
```

Respuesta interna:

```json
{
  "success": true,
  "artifact": {
    "artifactId": 456,
    "ocrJobId": 123,
    "artifactType": "pdfa_pdf",
    "internalPath": "D:/secure/ocr/123/document.pdfa.pdf",
    "artifactHash": "sha256",
    "sizeBytes": 20480,
    "mimeType": "application/pdf",
    "retentionPolicy": "default",
    "isPubliclyAddressable": false
  }
}
```

Nota: el JSON anterior es ilustrativo para documentar shape interno; no es contrato HTTP.
