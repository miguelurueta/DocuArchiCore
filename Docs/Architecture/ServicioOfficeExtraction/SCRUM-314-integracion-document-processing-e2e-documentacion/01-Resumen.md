# SCRUM-314 - Integracion Office con Document Processing

SCRUM: SCRUM-314
Modulo: ServicioOfficeExtraction / Document Processing

## Objetivo

Cerrar la integracion de Office Extraction como procesador interno de Document Processing sin crear una API Office publica ni una subida de chunks paralela.

## Alcance Implementado

- Routing Document Processing hacia `OFFICE` para extensiones SCRUM-314: `.docx`, `.docm`, `.dotx`, `.dotm`, `.xlsx`, `.xlsm`, `.txt`, `.csv`, `.tsv`, `.doc`, `.rtf`, `.xls`, `.ppt`.
- Conservacion de PDF e imagenes fuera de Office para OCR/PDF.
- Resolver real `stored-document` usando metadata de gabinete, rutas activas y `IStoragePathResolver.ResolveSafePath`.
- Validacion de `physical-path` contra ruta absoluta, existencia de archivo y raiz segura.
- DI modular en `AddDocumentProcessing`.
- Pruebas focales de routing, resolver stored-document y DI.

## Repos Impactados

| Repo | Cambio |
|---|---|
| MiApp.Services | Routing, source resolvers y validacion de rutas |
| DocuArchi.Api | DI del resolver stored-document |
| DocuArchiCore | Tests, OpenSpec y documentacion |

## No Aplica

No se crea endpoint publico Office. El consumo entra por `POST /api/document-processing/jobs` o por `IDocumentProcessingService`.
