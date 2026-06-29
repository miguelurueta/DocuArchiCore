# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `MiApp.Models` | `Models/DocumentProcessing/Ocr/OcrPersistenceModels.cs` | Modelos | Representar tablas `ra_ocr_*` | Filas DB | Modelos C# | Persistencia |
| `MiApp.DTOs` | `DTOs/DocumentProcessing/Ocr/OcrConfigurationDtos.cs` | DTOs internos | Solicitar/responder configuracion y job preparado | operationId, stableSourceId, extension, alias | DTO response/snapshot | Contrato interno |
| `MiApp.Repository` | `Repositorio/DocumentProcessing/Ocr/Configuration/OcrConfigurationRepository.cs` | Repositories | Consultar perfiles/motores y crear jobs/artifacts | alias, sourceKind, extension, job | Modelos/ids | DapperCrudEngine + QueryOptions |
| `MiApp.Services` | `Service/DocumentProcessing/Ocr/Configuration/OcrConfigurationResolver.cs` | Resolver | Resolver DB o fallback y crear snapshot | request interno | respuesta interna | Sin ejecutar OCR |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs` | DI | Registrar interfaces OCR | IConfiguration | servicios scoped | Modular |

## Persistencia

Los repositorios usan `DapperCrudEngine` y `QueryOptions`. Las lecturas usan `GetAllAsync<T>` con columnas aliasadas. Las inserciones de tablas `snake_case` usan `InsertDynamicWithValidationAsync` para no depender del nombre PascalCase de propiedades C#.

## Compatibilidad

`RespuestaHistoricalOcrOptions` sigue siendo fallback. No se elimina configuracion existente de appsettings y no se cambia el motor OCR actual.
