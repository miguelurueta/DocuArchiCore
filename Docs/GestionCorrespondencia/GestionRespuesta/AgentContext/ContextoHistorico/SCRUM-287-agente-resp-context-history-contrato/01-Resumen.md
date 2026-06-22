# SCRUM-287 - Agente RESP Context History Contrato

## Objetivo

Implementar el contrato base para consultar contexto historico de respuestas desde un read model preparado, sin generar respuestas, sin ejecutar acciones transaccionales y sin leer documentos fisicos durante la request HTTP.

## Repos Impactados

- `DocuArchi.Api`
- `MiApp.DTOs`
- `MiApp.Models`
- `MiApp.Services`
- `MiApp.Repository`
- `DocuArchiCore`

## Alcance

- Endpoint `POST api/GestionCorrespondencia/respuestas/contexto-historico`.
- DTOs publicos de request/response.
- Service con validaciones y limites internos.
- Repository de lectura sobre `ra_context_history_context_index` y `ra_context_history_document_index`.
- DI modular con `AddRespuestaHistoricalContext`.
- Pruebas focales de service y DI.

## Fuera De Alcance

- Backfill historico.
- Indexacion incremental.
- Extraccion documental pesada/OCR.
- Busqueda semantica o embeddings.
- APIs administrativas de indexacion.
- URLs temporales, bytes o paths fisicos como evidencia para IA.
