# SCRUM-310 - Modelo de datos y configuracion ra_office

## Alcance

Implementa la base interna para Office Extraction sin exponer API publica:

- Modelos persistentes `Office*` para `ra_office_engine_config`, `ra_office_profile_config`, `ra_office_job`, `ra_office_artifact` y `ra_office_text_chunk`.
- DTOs internos para resolver configuracion y crear jobs preparados.
- Resolver `IOfficeConfigurationResolver` con perfil DB y fallback a `RespuestaHistoricalOfficeExtractionOptions`.
- Repositorios `IOffice*Repository` usando `DapperCrudEngine` y `QueryOptions`.
- Registro DI en `AddDocumentProcessing`.

No incluye extraccion real, worker, LibreOffice runtime, controlador ni endpoint publico.
