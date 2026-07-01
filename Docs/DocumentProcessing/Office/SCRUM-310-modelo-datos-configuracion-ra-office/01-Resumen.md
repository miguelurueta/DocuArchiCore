# SCRUM-310 - Modelo de datos y configuracion ra_office

SCRUM: SCRUM-310
Modulo: DocumentProcessing / Office
Objetivo: implementar la base de configuracion, persistencia y resolucion `ra_office_*` para Office Extraction sin ejecutar extraccion real.
Repos impactados: `MiApp.Models`, `MiApp.DTOs`, `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api`, `DocuArchiCore`.
Rutas de codigo modificadas:

- `MiApp.Models/Models/DocumentProcessing/Office/OfficePersistenceModels.cs`
- `MiApp.DTOs/DTOs/DocumentProcessing/Office/OfficeConfigurationDtos.cs`
- `MiApp.Repository/Repositorio/DocumentProcessing/Office/Configuration/OfficeConfigurationRepository.cs`
- `MiApp.Services/Service/DocumentProcessing/Office/Configuration/OfficeConfigurationModels.cs`
- `MiApp.Services/Service/DocumentProcessing/Office/Configuration/OfficeConfigurationResolver.cs`
- `DocuArchi.Api/Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs`
- `DocuArchiCore/tests/TramiteDiasVencimiento.Tests/OfficeConfigurationResolverTests.cs`

Contratos afectados: DTOs internos `ResolveOfficeConfigurationRequestDto`, `ResolveOfficeConfigurationResponseDto`, `CreateOfficeJobRequestDto`, `CreateOfficeJobResponseDto` y `OfficeConfigurationSnapshotDto`.
Funciones agregadas/modificadas: `IOfficeConfigurationResolver.ResolveAsync`, `IOfficeConfigurationResolver.CreatePreparedJobAsync`, repositorios `IOfficeConfigurationRepository`, `IOfficeJobRepository`, `IOfficeArtifactRepository`, `IOfficeTextChunkRepository`.
Servicios agregados/modificados: `OfficeConfigurationResolver`.
Repositorios agregados/modificados: `OfficeConfigurationRepository`, `OfficeJobRepository`, `OfficeArtifactRepository`, `OfficeTextChunkRepository`.
Modelos/DTOs afectados: modelos `OfficeEngineConfig`, `OfficeProfileConfig`, `OfficeJob`, `OfficeArtifact`, `OfficeTextChunk`; DTOs Office de configuracion/job.
DI afectado: `AddDocumentProcessing` registra repositorios y resolver Office.
Flujo funcional: resolver perfil DB activo por extension/perfil solicitado; si no existe, usar fallback appsettings; crear snapshot auditable; crear job `prepared`.
Validaciones: alias DB, operation id, stable source id, extension, perfil activo, motor activo y compatibilidad de extension.
Pruebas ejecutadas: build y pruebas focales documentadas en `05-Pruebas.md`.
Pruebas no ejecutadas y motivo: E2E de extraccion Office no aplica porque SCRUM-310 no ejecuta documentos reales.
Riesgos residuales: requiere DDL aplicado en la base destino; extractor real se implementa en SCRUM-311.

## Alcance

Implementa la base interna para Office Extraction sin exponer API publica:

- Modelos persistentes `Office*` para `ra_office_engine_config`, `ra_office_profile_config`, `ra_office_job`, `ra_office_artifact` y `ra_office_text_chunk`.
- DTOs internos para resolver configuracion y crear jobs preparados.
- Resolver `IOfficeConfigurationResolver` con perfil DB y fallback a `RespuestaHistoricalOfficeExtractionOptions`.
- Repositorios `IOffice*Repository` usando `DapperCrudEngine` y `QueryOptions`.
- Registro DI en `AddDocumentProcessing`.

No incluye extraccion real, worker, LibreOffice runtime, controlador ni endpoint publico.
