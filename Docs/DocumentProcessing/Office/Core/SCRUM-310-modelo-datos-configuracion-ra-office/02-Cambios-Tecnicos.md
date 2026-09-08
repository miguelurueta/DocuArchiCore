# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `MiApp.Models` | `Models/DocumentProcessing/Office/OfficePersistenceModels.cs` | Persistence models | Representar tablas `ra_office_*`. | Filas DB. | Modelos `Office*`. | Nuevo modelo de datos. |
| `MiApp.DTOs` | `DTOs/DocumentProcessing/Office/OfficeConfigurationDtos.cs` | DTOs internos | Contratos internos para resolucion de configuracion y job preparado. | Operation id, stable source id, extension, alias DB. | Snapshot, provider, profile, job id. | Contratos internos, no API publica. |
| `MiApp.Repository` | `Repositorio/DocumentProcessing/Office/Configuration/OfficeConfigurationRepository.cs` | Repositories | Acceso `ra_office_*` con `DapperCrudEngine` + `QueryOptions`. | Alias DB, filtros, modelos. | Perfil, engine, job, artifact, chunks. | Persistencia Office. |
| `MiApp.Services` | `Service/DocumentProcessing/Office/Configuration/OfficeConfigurationResolver.cs` | Service | Resolver configuracion efectiva y crear job `prepared`. | DTO request, repositorios, fallback options. | DTO response/snapshot. | Configuracion Office. |
| `MiApp.Services` | `Service/DocumentProcessing/Office/Configuration/OfficeConfigurationModels.cs` | Internal models | Snapshot/configuracion efectiva. | Perfil DB o fallback appsettings. | Modelo serializable. | Auditoria de configuracion. |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs` | DI | Registrar repositorios/resolver Office. | `IServiceCollection`, configuration. | Servicios scoped. | Wiring modular. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/OfficeConfigurationResolverTests.cs` | Tests | Validar DB/fallback/job preparado. | Repositorios mock. | Pruebas verdes. | Cobertura focal. |
| `DocuArchiCore` | `Docs/Architecture/ServicioOfficeExtraction/Sql/01-create-ra-office-mysql51.sql` | SQL | DDL MySQL 5.1 para `ra_office_*`. | Script SQL. | Tablas e indices. | Base de datos. |

## Decisiones

- Perfil DB activo tiene prioridad sobre `appsettings`.
- Sin perfil/motor compatible se usa fallback controlado.
- El job queda `prepared`; no dispara extraccion.
- Artefactos soportan `storage_provider`, `storage_root_key` y `relative_path`.
- Texto extraido se guarda en `ra_office_text_chunk`, no en `ra_ocr_*`.

## Detalle Por Pieza

Nombre: `OfficeConfigurationResolver`
Repo: `MiApp.Services`
Ubicacion dentro del repo: `Service/DocumentProcessing/Office/Configuration/OfficeConfigurationResolver.cs`
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Configuration`
Clase/interfaz: `IOfficeConfigurationResolver`, `OfficeConfigurationResolver`
Funcion o metodo principal: `ResolveAsync`, `CreatePreparedJobAsync`
Firma: `Task<ResolveOfficeConfigurationResponseDto> ResolveAsync(...)`; `Task<CreateOfficeJobResponseDto> CreatePreparedJobAsync(...)`
Responsabilidad: construir configuracion efectiva Office desde DB o fallback y crear jobs preparados.
Parametros: DTO request, usuario y token de cancelacion.
Retorno: DTO response con provider/profile/snapshot o job id.
Errores/excepciones: respuesta funcional `OFFICE_CONFIG_*` ante request invalido o fallo de resolucion.
Validaciones: operation id, stable source id, extension y alias DB.
Dependencias: `IOfficeConfigurationRepository`, `IOfficeJobRepository`, `RespuestaHistoricalOfficeExtractionOptions`.
Observabilidad: logs de resolucion, fallback y job preparado.
Alcance: preparacion/configuracion; no extrae documentos reales.
Fuera de alcance: OCR, LibreOffice runtime, worker.
Pruebas que lo cubren: `OfficeConfigurationResolverTests`.

Nombre: `OfficeConfigurationRepository`
Repo: `MiApp.Repository`
Ubicacion dentro del repo: `Repositorio/DocumentProcessing/Office/Configuration/OfficeConfigurationRepository.cs`
Namespace: `MiApp.Repository.Repositorio.DocumentProcessing.Office.Configuration`
Clase/interfaz: `IOfficeConfigurationRepository`, `IOfficeJobRepository`, `IOfficeArtifactRepository`, `IOfficeTextChunkRepository`
Funcion o metodo principal: `GetActiveProfileAsync`, `GetActiveEngineAsync`, `CreatePreparedJobAsync`, `CreateQueuedJobAsync`, `CreateArtifactAsync`, `CreateManyAsync`
Responsabilidad: persistencia de configuracion, jobs, artefactos y chunks Office.
Parametros: alias DB, modelos Office, filtros por extension/perfil/job.
Retorno: modelos Office o ids creados.
Errores/excepciones: `InvalidOperationException` si `DapperCrudEngine` retorna fallo.
Validaciones: alias DB requerido, ids positivos, status esperado para transiciones.
Dependencias: `IDapperCrudEngine`, `QueryOptions`.
Observabilidad: delegada a servicios consumidores.
Alcance: tablas `ra_office_engine_config`, `ra_office_profile_config`, `ra_office_job`, `ra_office_artifact`, `ra_office_text_chunk`.
Fuera de alcance: reglas de negocio y SQL concatenado.
Pruebas que lo cubren: pruebas focales del resolver y build.
