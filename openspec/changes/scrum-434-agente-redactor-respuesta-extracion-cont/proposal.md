## Why

El índice de SCRUM-433 conserva referencias comunes OCR/Office, pero la consulta de solicitud aún entrega metadata. El lector documental existente verifica archivos físicos; no satisface la lectura online sin originales exigida por SCRUM-434.

## What Changes

- Incorporar ISolicitudDocumentalExtractionService/SolicitudDocumentalExtractionService en la ruta canónica DocumentExtraction: preparación de referencias para el indexador y lectura online independientes.
- Reutilizar disponibilidad, intentos, manifiestos, jobs, artefactos, ACL y consultas parametrizadas del núcleo. El nuevo lector de resultados preparados no abre originales ni artefactos físicos ni calcula hashes de contenido.
- Revalidar contexto, inventario autorizado, revisión, versión, extracción y referencias antes de entregar texto sanitizado y limitado. Conservar partial, páginas desconocidas null y summary null.
- Conservar el endpoint actual y preparar su consumo por SCRUM-435; no crear controller, cola, motor, tabla ni copia autoritativa de texto.
- Reutilizar y extender las pruebas y runners reales de SCRUM-433; conservar evidencia nueva sin reutilizar sus PASS como certificación de esta entrega.

## Capabilities

### New Capabilities
- jira-scrum-434: Adaptador autorizado de resultados compartidos para contexto de solicitud.

### Modified Capabilities
- None.

## Impact

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-434
- MiApp.Services: lector común preparado, adaptador de solicitud e integración mínima con indexador.
- DocuArchi.Api: DI modular de los servicios; ningún controller nuevo.
- DocuArchiCore: pruebas, documentación, evidencias y coordinación CI.
- MiApp.Repository, MiApp.Models, MiApp.DTOs y Abstractions: contratos y código existentes reutilizados, sin cambios previstos.
- Reglas: openspec/context/OPSXJ_BACKEND_RULES.md, DOC-01..08, LEG-01..08 y ERR-01..08.
