# SCRUM-307 - Servicio OCR Integracion E2E Documentacion

## Objetivo

Integrar OCR como procesador interno de Document Processing, sin exponer una API OCR separada.

## Alcance implementado

| Repo | Alcance |
|---|---|
| MiApp.Models | Modelos `DocumentProcessingJob`, `DocumentProcessingArtifact`, `DocumentProcessingEvent` para `ra_docproc_*`. |
| MiApp.Repository | `IDocumentProcessingRepository` con `DapperCrudEngine + QueryOptions`. |
| MiApp.Services | `IDocumentProcessingService`, resolvers de fuente, adapter OCR, mappers y reflejo de artefactos. |
| MiApp.DTOs | DTOs publicos de Document Processing. |
| DocuArchi.Api | `DocumentProcessingController` y DI modular `AddDocumentProcessing`. |
| DocuArchiCore | Pruebas focales, E2E agent, OpenSpec y documentacion. |

## Fuentes

- `physical-path`: consumo interno controlado.
- `temporary-upload`: reutiliza `IStorageLargeUploadService` e `IStorageUploadPathResolver`.
- `stored-document`: contrato extensible `IDocumentProcessingStoredDocumentResolver`; el resolver productivo debe conectarse al servicio/repositorio oficial de gabinete del entorno.

## Limites

- No se implementa motor OCR base.
- No se crea API OCR publica.
- No se crea nueva API chunk.
- No se re-suben documentos almacenados.
