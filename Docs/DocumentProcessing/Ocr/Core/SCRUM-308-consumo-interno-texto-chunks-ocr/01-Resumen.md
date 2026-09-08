# SCRUM-308 - Consumo interno de texto y chunks OCR

SCRUM: SCRUM-308
Modulo: DocumentProcessing/Ocr
Objetivo: permitir que servicios backend internos consuman texto OCR canonico y chunks persistidos sin exponer una API OCR publica.

Repos impactados:

| Repo | Responsabilidad |
|---|---|
| `MiApp.Models` | Modelos internos de solicitud, resultado, chunk y ubicacion portable del artefacto. |
| `MiApp.Services` | Servicio interno `IDocumentProcessingOcrTextReadService`. |
| `MiApp.Repository` | Paginacion y conteo de `ra_ocr_text_chunk` con `DapperCrudEngine + QueryOptions`. |
| `DocuArchi.Api` | Registro DI modular en extensiones existentes. |
| `DocuArchiCore` | OpenSpec, pruebas, E2E y documentacion. |

Fuera de alcance:

- No se crea `OcrController`.
- No se agrega endpoint publico en `DocumentProcessingController`.
- No se implementan embeddings ni vectorizacion.
- No se usa `GROUP_CONCAT`.

Fuente canonica: `plain_text.txt` registrado en `ra_ocr_artifact` con `artifact_type = plain_text`.
Fallback: reconstruccion backend desde `ra_ocr_text_chunk`, solo para consumo interno cuando se requiera.

