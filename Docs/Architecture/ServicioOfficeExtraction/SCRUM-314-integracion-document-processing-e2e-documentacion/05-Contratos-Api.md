# Contratos API

## API Publica

No aplica API Office publica.

SCRUM-314 usa la API existente:

```text
POST /api/document-processing/jobs
GET  /api/document-processing/jobs/{jobId}
```

## Entrada `stored-document`

```json
{
  "source": "stored-document",
  "storedDocument": {
    "gabinete": "CORRESPO",
    "idDocumento": 9706,
    "alias": "DA",
    "stableSourceId": "historico:CORRESPO:9706"
  },
  "requestedOutput": ["plain_text", "quality_report"]
}
```

## Entrada `physical-path`

```json
{
  "source": "physical-path",
  "filePath": "D:/ruta/controlada/documento.docx",
  "metadata": {
    "allowedPhysicalPathRoot": "D:/ruta/controlada"
  }
}
```

La respuesta comun no expone `filePath`.
