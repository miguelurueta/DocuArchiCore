# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Services | Service/DocumentProcessing/Office/Conversion | `OfficeDocumentConversionService` | Convertir Office a salida documental controlada | `OfficeConversionRequest` | `OfficeConversionResult` | Nuevo servicio interno |
| MiApp.Services | Service/DocumentProcessing/Office/Conversion | `IOfficeDocumentConverter` / `LibreOfficeDocumentConverter` | Ejecutar conversion Office mediante adaptador reemplazable | `OfficeDocumentConverterRequest` | `OfficeDocumentConverterResult` | Nuevo contrato/adaptador |
| MiApp.Services | Service/DocumentProcessing/Office/Conversion | `IOfficePdfaValidator` / `ExternalProcessOfficePdfaValidator` | Validar PDF/A mediante proceso/servicio externo configurable | `OfficePdfaValidationRequest` | `OfficePdfaValidationResult` | Nuevo contrato/adaptador |
| MiApp.Services | Service/DocumentProcessing/Office/Artifacts | `OfficeRetentionPolicyResolver` | Resolver retencion efectiva | `OfficeRetentionPolicyRequest` | `OfficeRetentionDecision` | Nuevo resolver |
| MiApp.Services | Service/DocumentProcessing/Office/Artifacts | `OfficeArtifactTypes` | Taxonomia Office | artifact type | lista permitida | Ampliado |
| DocuArchi.Api | Infrastructure/DependencyInjection | `AddDocumentProcessing` | Registrar DI modular | `IServiceCollection` | servicios scoped | Ampliado |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests | Tests Office/DI | Cobertura focal | xUnit | PASS | Ampliado |

## Conversion

Nombre: `OfficeDocumentConversionService`
Repo: MiApp.Services
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Conversion`
Funcion principal: `ConvertAsync(OfficeConversionRequest, CancellationToken)`
Responsabilidad: orquestar conversion por perfil, delegar conversion/validacion, escribir manifiesto y devolver estado operativo.
Errores: `OFFICE_CONVERSION_DISABLED`, `OFFICE_CONVERTER_UNAVAILABLE`, `OFFICE_CONVERSION_FAILED`, `OFFICE_CONVERSION_TIMEOUT`, `OFFICE_PDFA_UNAVAILABLE`, `OFFICE_PDFA_VALIDATION_FAILED`.
Regla PDF/A: si `OutputDocumentMode = pdfa`, el flujo exige `IOfficePdfaValidator`; no marca `PdfaValidated = true` sin resultado valido del validador.
Fuera de alcance: OCR.

Nombre: `LibreOfficeDocumentConverter`
Repo: MiApp.Services
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Conversion`
Funcion principal: `ConvertAsync(OfficeDocumentConverterRequest, CancellationToken)`
Responsabilidad: adaptador local de conversion Office usando proceso externo. Es reemplazable por otro servicio que implemente `IOfficeDocumentConverter`.

Nombre: `ExternalProcessOfficePdfaValidator`
Repo: MiApp.Services
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Conversion`
Funcion principal: `ValidateAsync(OfficePdfaValidationRequest, CancellationToken)`
Responsabilidad: ejecutar validador PDF/A configurable y conservar reporte. Es reemplazable por otro servicio que implemente `IOfficePdfaValidator`.

## Retencion

Nombre: `OfficeRetentionPolicyResolver`
Repo: MiApp.Services
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Artifacts`
Funcion principal: `Resolve(OfficeRetentionPolicyRequest)`
Responsabilidad: decidir politica efectiva, temporalidad, expiracion y conservacion de logs de fallo.
