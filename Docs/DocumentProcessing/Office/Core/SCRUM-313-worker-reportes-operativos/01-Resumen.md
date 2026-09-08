# SCRUM-313 - Worker y reportes operativos Office

SCRUM: SCRUM-313
Modulo: DocumentProcessing/Office

## Objetivo

Implementar procesamiento asincronico Office alineado con Document Processing para que documentos Office grandes o costosos no bloqueen HTTP.

## Alcance

- Worker alojado `OfficeWorkerHostedService`.
- Cola, retry, cancelacion y reportes Office.
- Coordinacion con `ra_docproc_job`.
- Reflejo de artefactos Office en `ra_docproc_artifact`.
- Configuracion `DocumentProcessing:OfficeWorker`.

## Repos Impactados

| Repo | Cambio |
|---|---|
| DocuArchi.Api | Hosted service, DI, appsettings, web.config |
| MiApp.Services | Worker, cola, reportes, adapter y coordinator |
| MiApp.Repository | Operaciones retry/cancel/reporting sobre `ra_office_job` |
| DocuArchiCore | Tests, OpenSpec y documentacion |

## Rutas de codigo modificadas

- `DocuArchi.Api/Infrastructure/HostedServices/OfficeWorkerHostedService.cs`
- `DocuArchi.Api/Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs`
- `DocuArchi.Api/appsettings.json`
- `DocuArchi.Api/appsettings.Development.json`
- `DocuArchi.Api/web.config`
- `MiApp.Services/Service/DocumentProcessing/Core/DocumentProcessingServices.cs`
- `MiApp.Services/Service/DocumentProcessing/Core/DocumentProcessingOfficeServices.cs`
- `MiApp.Services/Service/DocumentProcessing/Office/Extraction/OfficeExtractionModels.cs`
- `MiApp.Services/Service/DocumentProcessing/Office/Workers/OfficeWorkerModels.cs`
- `MiApp.Services/Service/DocumentProcessing/Office/Workers/OfficeWorkerServices.cs`
- `MiApp.Repository/Repositorio/DocumentProcessing/Office/Configuration/OfficeConfigurationRepository.cs`
- `tests/TramiteDiasVencimiento.Tests/*Office*`
- `Tools/iis-deploy/*`

## Resumen tecnico obligatorio

- Contratos afectados: contratos internos de `IOfficeJobQueueService`, `IOfficeJobWorker`, `IOfficeOperationalReportService`, `IDocumentProcessingOfficeWorkerCoordinator`.
- Funciones agregadas/modificadas: documentadas en `04-Funciones.md`.
- Servicios agregados/modificados: worker, cola, procesador, reportes, adapter y coordinator Office.
- Repositorios agregados/modificados: `IOfficeJobRepository`/`OfficeJobRepository`.
- Modelos/DTOs afectados: modelos internos Office worker; no hay DTO publico.
- DI afectado: `AddDocumentProcessing`.
- Flujo funcional: Document Processing selecciona Office, encola job, worker procesa, artefactos/chunks se guardan, coordinator refleja estado global.
- Validaciones: estados seguros de retry/cancel, toma atomica, `DefaultDbAlias` requerido, `Enabled=false` no procesa.
- Pruebas ejecutadas: build API, tests focales Office/DocumentProcessing/OCR, opsxdeploy.
- Pruebas no ejecutadas y motivo: E2E real pendiente por falta de ambiente MySQL/archivo Office controlado.
- Riesgos residuales: documentados en `09-Riesgos-Y-Compatibilidad.md`.

## No Aplica

No se crea API publica Office. El consumo entra por `IDocumentProcessingService` y el worker interno.
