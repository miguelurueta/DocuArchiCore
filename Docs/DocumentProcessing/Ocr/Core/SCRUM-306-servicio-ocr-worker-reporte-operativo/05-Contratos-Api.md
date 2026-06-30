# Contratos API

## No Aplica API Publica

SCRUM-306 no crea controller, no agrega endpoint HTTP y no modifica Swagger/OpenAPI.

Frontend y clientes externos no deben consumir:

- `IOcrJobQueueService`
- `IOcrJobWorker`
- `IOcrJobProcessor`
- `IOcrOperationalReportService`

El consumo externo debe entrar por la API Document Processing definida en:

`Docs/Architecture/ServicioDocumentProcessing/README.md`

## Ejemplo Interno No HTTP

```csharp
var queued = await queueService.CreateQueuedJobAsync(new CreateOcrQueueJobRequest
{
    OperationId = "docproc-123",
    StableSourceId = "stored:CORRESPO:987",
    InputFilePath = "D:/secure/input.pdf",
    InputFileHash = "sha256...",
    InputFileSizeBytes = 10485760,
    Provider = "OcrMyPdfLocal",
    ProfileConfigId = 1,
    SelectedConfigJson = "{\"ProfileKey\":\"pdf-default\"}",
    Priority = "normal",
    DefaultDbAlias = "DA",
    Usuario = "system"
});
```

No debe exponerse `InputFilePath` ni rutas de artefactos al frontend.

