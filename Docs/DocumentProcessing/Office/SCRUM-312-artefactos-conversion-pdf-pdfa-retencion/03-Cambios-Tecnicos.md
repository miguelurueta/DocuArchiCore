# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Services | Service/DocumentProcessing/Office/Conversion | `OfficeDocumentConversionService` | Convertir Office a salida documental controlada | `OfficeConversionRequest` | `OfficeConversionResult` | Nuevo servicio interno |
| MiApp.Services | Service/DocumentProcessing/Office/Artifacts | `OfficeRetentionPolicyResolver` | Resolver retencion efectiva | `OfficeRetentionPolicyRequest` | `OfficeRetentionDecision` | Nuevo resolver |
| MiApp.Services | Service/DocumentProcessing/Office/Artifacts | `OfficeArtifactTypes` | Taxonomia Office | artifact type | lista permitida | Ampliado |
| DocuArchi.Api | Infrastructure/DependencyInjection | `AddDocumentProcessing` | Registrar DI modular | `IServiceCollection` | servicios scoped | Ampliado |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests | Tests Office/DI | Cobertura focal | xUnit | PASS | Ampliado |

## Conversion

Nombre: `OfficeDocumentConversionService`
Repo: MiApp.Services
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Conversion`
Funcion principal: `ConvertAsync(OfficeConversionRequest, CancellationToken)`
Responsabilidad: ejecutar conversion por perfil, escribir logs/manifiesto y devolver estado operativo.
Errores: `OFFICE_CONVERSION_DISABLED`, `OFFICE_CONVERTER_UNAVAILABLE`, `OFFICE_CONVERSION_FAILED`, `OFFICE_CONVERSION_TIMEOUT`, `OFFICE_PDFA_UNAVAILABLE`.
Fuera de alcance: validacion PDF/A real y OCR.

## Retencion

Nombre: `OfficeRetentionPolicyResolver`
Repo: MiApp.Services
Namespace: `MiApp.Services.Service.DocumentProcessing.Office.Artifacts`
Funcion principal: `Resolve(OfficeRetentionPolicyRequest)`
Responsabilidad: decidir politica efectiva, temporalidad, expiracion y conservacion de logs de fallo.
