# Contratos API

No aplica API publica.

OCR queda como servicio interno seleccionado por Document Processing. No se crea controller, ruta HTTP, Swagger ni contrato frontend consumible directamente.

## Contratos Internos

### ResolveOcrConfigurationRequestDto

```json
{
  "operationId": "op-1",
  "stableSourceId": "src-1",
  "fileExtension": "pdf",
  "sourceKind": "pdf",
  "requestedProfileKey": "pdf-standard",
  "fileSizeBytes": 120000,
  "pageCount": 3,
  "defaultDbAlias": "DA",
  "metadata": {}
}
```

### ResolveOcrConfigurationResponseDto

```json
{
  "success": true,
  "provider": "OcrMyPdfLocal",
  "profileKey": "pdf-standard",
  "engineConfigId": 10,
  "profileConfigId": 20,
  "usedFallback": false,
  "snapshot": {
    "outputPdfMode": "pdf",
    "validatePdfa": false
  }
}
```

### CreateOcrJobRequestDto

Incluye `operationId`, `stableSourceId`, `inputFilePath`, hash/tamano opcional, extension, sourceKind, alias y perfil solicitado opcional.

### CreateOcrJobResponseDto

Retorna `ocrJobId`, estado `prepared`, provider, profileKey, bandera fallback y error funcional si aplica.
