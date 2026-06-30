# Contratos API

## Crear Job

- Metodo: `POST`
- Ruta: `/api/document-processing/jobs`
- Controller: `DocumentProcessingController`
- Auth: `[Authorize]`
- Claim requerido: `defaulalias`

### Request physical-path

```json
{
  "source": "physical-path",
  "filePath": "D:/ruta/controlada/documento.pdf",
  "stableSourceId": "batch:documento:9706",
  "requestedOutput": ["plain_text", "quality_report"],
  "priority": "normal",
  "metadata": {
    "operationId": "scrum-307-physical-001"
  }
}
```

### Request temporary-upload

```json
{
  "source": "temporary-upload",
  "rutaTemporalId": "usr_141_xxx",
  "archivoTemporalId": "af_xxx.pdf",
  "requestedOutput": ["plain_text", "quality_report"],
  "priority": "normal"
}
```

### Request stored-document

```json
{
  "source": "stored-document",
  "storedDocument": {
    "gabinete": "CORRESPO",
    "idDocumento": 9706,
    "alias": "DA",
    "stableSourceId": "stored:CORRESPO:9706"
  },
  "requestedOutput": ["plain_text", "quality_report"]
}
```

### Response 202

```json
{
  "success": true,
  "message": "Accepted",
  "data": {
    "jobId": 1001,
    "status": "queued",
    "processorType": "OCR",
    "accepted": true,
    "statusUrl": "/api/document-processing/jobs/1001"
  },
  "errors": []
}
```

## Consultar Job

- Metodo: `GET`
- Ruta: `/api/document-processing/jobs/{jobId}`

### Response 200

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "jobId": 1001,
    "status": "queued",
    "processorType": "OCR",
    "processorJobId": 9001,
    "stableSourceId": "stored:CORRESPO:9706",
    "deliveryTypes": [],
    "quality": null,
    "artifacts": [],
    "errors": []
  },
  "errors": []
}
```
