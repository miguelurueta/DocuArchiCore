# Modelo De Requerimientos

## Requisitos Funcionales

| ID | Requisito | Evidencia |
|---|---|---|
| R1 | Office se invoca solo desde Document Processing | `DocumentProcessingService.SelectProcessor` |
| R2 | No se invoca OCR cuando Office aplica | `CreateJob_OfficeScrum314Extensions_EncolaOfficeSinInvocarOcr` |
| R3 | `stored-document` procesa documento existente sin re-upload | `StoredDocumentDocumentProcessingResolver` |
| R4 | `physical-path` es interno y valida raiz segura | `PhysicalPathDocumentProcessingSourceResolver` |
| R5 | No hay endpoint Office publico nuevo | Sin controller Office nuevo |

## Requisitos No Funcionales

- No registrar contenido documental.
- No exponer rutas fisicas en DTOs de respuesta.
- Mantener detalle especializado en `ra_office_*`.
- Reflejar descriptores comunes en `ra_docproc_artifact`.
- Usar DI en extension method modular.

## OPSXJ

Este cambio aplica `openspec/context/OPSXJ_BACKEND_RULES.md` y la revision arquitectonica backend.
