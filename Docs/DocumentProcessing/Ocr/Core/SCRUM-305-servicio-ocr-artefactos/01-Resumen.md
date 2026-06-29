# SCRUM-305 - Servicio OCR artefactos

## Objetivo

Implementar la gestion interna de artefactos OCR para registrar salidas en `ra_ocr_artifact`, aplicar politica de entrega PDF/PDF-A y resolver retencion sin exponer rutas fisicas al cliente.

## Alcance

| Item | Decision |
|---|---|
| API publica | No aplica. No se crea controller OCR ni endpoint de descarga directa. |
| Servicio | `MiApp.Services/Service/DocumentProcessing/Ocr/Artifacts/` |
| Repositorio | Se extiende `OcrArtifactRepository` con consulta por job usando `DapperCrudEngine + QueryOptions`. |
| DI | Registro modular en `RespuestaHistoricalContextServiceCollectionExtensions`. |
| Tabla | Reutiliza `ra_ocr_artifact`; no crea DDL nuevo. |
| Frontend | No consume directamente. Document Processing debe reflejar artefactos seguros cuando exista API publica superior. |

## Repos impactados

| Repo | Cambio |
|---|---|
| `MiApp.Services` | Nuevos modelos internos y servicios de artefactos OCR. |
| `MiApp.Repository` | Consulta `ListByJobAsync` para artefactos de un job OCR. |
| `DocuArchi.Api` | DI modular de servicios OCR de artefactos. |
| `DocuArchiCore` | Tests, E2E, OpenSpec y documentacion tecnica. |

## Tipos oficiales de artefacto

- `ocr_pdf`
- `pdfa_pdf`
- `plain_text`
- `quality_report`
- `artifact_manifest`
- `stdout_log`
- `stderr_log`
- `normalized_image`
- `pdfa_validation_report`

## Riesgos residuales

- La validacion PDF/A completa depende de una herramienta runtime como `ocrmypdf` o veraPDF. Si no esta instalada, el servicio solo valida existencia del archivo y la evidencia E2E deja constancia de no ejecucion completa.
- La exposicion externa de artefactos queda fuera de alcance y debe pasar por Document Processing con permisos y descriptor seguro.
