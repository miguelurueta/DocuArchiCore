# Cambios Tecnicos

## DTOs

Archivo:

`MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Indexacion/RespuestaHistoricalIndexacionDtos.cs`

Cambios:

- `RespuestaHistoricalDocumentExtractionRunRequestDto.IncludeOcr`.
- `RespuestaHistoricalDocumentExtractionRunRequestDto.OcrProvider`.
- Contadores `OcrProcessed`, `OcrReady`, `OcrPending`, `OcrFailed` en respuesta.
- Campos por item `OcrAttempted`, `OcrProvider`, `OcrMeanConfidence`.

## Models

Archivo:

`MiApp.Models/Models/GestionCorrespondencia/AgentContext/ContextoHistorico/RespuestaHistoricalDocumentExtractionModels.cs`

Cambios:

- Opciones internas `IncludeOcr` y `OcrProvider`.
- Contadores OCR de lote.
- Metadata OCR por item.

## Services

Nueva carpeta:

`MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/Ocr/`

Componentes:

- `IRespuestaHistoricalOcrEngine`.
- `RespuestaHistoricalOcrOptions`.
- `RespuestaHistoricalOcrRequest`.
- `RespuestaHistoricalOcrResult`.
- `RespuestaHistoricalOcrQualityEvaluator`.
- `TesseractRespuestaHistoricalOcrEngine`.

La clase `TesseractRespuestaHistoricalOcrEngine` conserva el nombre historico, pero ahora resuelve dos rutas:

- `TesseractLocal`: OCR directo para imagenes.
- `OcrMyPdfLocal`: OCR de PDF escaneado con `ocrmypdf`, lectura posterior con iText.

Integracion:

- `IRespuestaHistoricalDocumentExtractionService` invoca OCR cuando el documento cae en imagen/digitalizado o baja calidad textual y `IncludeOcr=true`.
- `IRespuestaHistoricalDocumentExtractionAdminService` propaga parametros administrativos y contadores.

## API

Archivo:

`DocuArchi.Api/Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs`

Cambios:

- `services.Configure<RespuestaHistoricalOcrOptions>(configuration.GetSection("RespuestaHistoricalContext:DocumentExtraction:Ocr"))`.
- `services.AddScoped<IRespuestaHistoricalOcrEngine, TesseractRespuestaHistoricalOcrEngine>()`.

## Configuracion

```json
{
  "RespuestaHistoricalContext": {
    "DocumentExtraction": {
      "Ocr": {
        "Enabled": true,
        "Provider": "TesseractLocal",
        "TesseractExecutablePath": "C:\\Program Files\\Tesseract-OCR\\tesseract.exe",
        "OcrMyPdfExecutablePath": "C:\\Python314\\Scripts\\ocrmypdf.exe",
        "GhostscriptExecutablePath": "C:\\Program Files\\gs\\gs10.07.1\\bin\\gswin64c.exe",
        "Languages": "spa+eng",
        "ArtifactsRootPath": "App_Data/AgentContext/ContextoHistorico/OcrArtifacts",
        "TimeoutSeconds": 120,
        "MinMeanConfidence": 60,
        "MinTextLength": 80,
        "OcrMyPdfJobs": 2,
        "OcrMyPdfOptimize": 1,
        "OcrMyPdfDeskew": true,
        "OcrMyPdfForceOcr": true,
        "OcrMyPdfRedoOcr": true,
        "OcrMyPdfSkipText": true,
        "KeepArtifactsOnSuccess": false,
        "KeepArtifactsOnFailure": true
      }
    }
  }
}
```
