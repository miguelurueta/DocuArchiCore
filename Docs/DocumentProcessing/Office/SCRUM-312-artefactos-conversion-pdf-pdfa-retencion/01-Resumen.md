# SCRUM-312 - Artefactos, conversion PDF/PDF-A y retencion Office

SCRUM: SCRUM-312
Modulo: DocumentProcessing / Office
Objetivo: agregar contratos internos para conversion documental Office controlada, manifiestos/logs y politicas de retencion sin crear API publica Office ni invocar OCR.
Repos impactados: MiApp.Services, DocuArchi.Api, DocuArchiCore.
Rutas de codigo modificadas:
- MiApp.Services/Service/DocumentProcessing/Office/Artifacts/
- MiApp.Services/Service/DocumentProcessing/Office/Conversion/
- MiApp.Services/Service/DocumentProcessing/Office/Extraction/
- DocuArchi.Api/Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs
- DocuArchiCore/tests/TramiteDiasVencimiento.Tests/
Contratos afectados: contratos internos `IOfficeDocumentConversionService` e `IOfficeRetentionPolicyResolver`.
Funciones agregadas/modificadas: conversion Office a salida documental controlada, decision de retencion, taxonomia de artefactos Office.
Servicios agregados/modificados: `OfficeDocumentConversionService`, `OfficeRetentionPolicyResolver`, `OfficeArtifactStore`.
Repositorios agregados/modificados: no se agregan repositorios; se reutilizan `IOfficeArtifactRepository` y `IOfficeTextChunkRepository`.
Modelos/DTOs afectados: modelos internos de artefactos/conversion Office en MiApp.Services.
DI afectado: registro scoped de conversion y retencion en `AddDocumentProcessing`.
Flujo funcional: perfil Office define `output_document_mode`; el servicio convierte solo si aplica, conserva manifiesto/logs y retorna estado operativo.
Validaciones: no simular PDF/A, no ejecutar OCR, no exponer rutas fisicas como contrato publico.
Pruebas ejecutadas: `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "OfficeExtractionServicesTests|OcrDependencyInjectionTests" --no-restore` PASS.
Pruebas no ejecutadas y motivo: E2E LibreOffice real no ejecutado en esta fase; requiere binario LibreOffice y base con `ra_office_*` aplicada.
Riesgos residuales: PDF/A real queda controlado como no disponible hasta integrar validador PDF/A.
