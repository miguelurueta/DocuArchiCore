# Inventario técnico verificado

## Alcance

| Repositorio | Incluido |
|---|---|
| `DocuArchi.Api` | Controller, correlación y DI |
| `MiApp.Services` | Servicio, reglas y errores |
| `MiApp.Repository` | Repositorio y proyecciones internas |
| `MiApp.DTOs` | DTO público |
| `DocuArchiCore` | Pruebas, E2E, documentos y CI |

`MiApp.Models` queda fuera: no existe una entidad persistente nueva.

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Endpoint | `DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs` | `InstrumentosArchivisticosController` | `GetRetention` | `int idInstrumento`, `int idSerie`, `int? idSubSerie`, `string fechaBase` | `Task<ActionResult<AppResponses<InstrumentoArchivisticoRetencionDto>>>` | GET autenticado | Servicio, usuario actual y correlación |
| Interfaz | `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRetencionService.cs` | `IInstrumentoArchivisticoRetencionService` | `CalculateAsync` | `int`, `int`, `int?`, `string`, `string alias`, `int usuarioId`, `string requestId` | `Task<AppResponses<InstrumentoArchivisticoRetencionDto>>` | Caso de uso reutilizable | Repositorio/reglas en implementación |
| Servicio | `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionService.cs` | `InstrumentoArchivisticoRetencionService` | `CalculateAsync` | Igual a interfaz | Igual a interfaz | Valida y coordina | Repositorio, reglas, logger |
| Función | `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionRules.cs` | `InstrumentoArchivisticoRetencionRules` | `TryParseFechaBase` | `string? value`, `out DateTime fechaBase` | `bool` | Formato exacto `yyyy-MM-dd` | `DateTime.TryParseExact` |
| Función | misma ruta | misma clase | `Calculate` | `int idInstrumento`, `int idTipoInstrumento`, `int idSerie`, `int? idSubSerie`, `DateTime fechaBase`, `InstrumentoRetencionConfigurationRow configuration` | `InstrumentoArchivisticoRetencionDto` | Ramas TRD/TVD | DTO y configuración |
| Interfaz | `MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRetencionRepository.cs` | `IInstrumentoArchivisticoRetencionRepository` | `GetInstrumentAsync` | `int idInstrumento`, `string defaultAlias` | `Task<InstrumentoRetencionInstrumentRow?>` | Lee instrumento | Implementación Dapper |
| Interfaz | misma ruta | misma interfaz | `GetSeriesRetentionAsync` | `int idInstrumento`, `int idSerie`, `string defaultAlias` | `Task<InstrumentoRetencionConfigurationRow?>` | Lee serie del instrumento | Implementación Dapper |
| Interfaz | misma ruta | misma interfaz | `GetSubSeriesRetentionAsync` | `int idSerie`, `int idSubSerie`, `string defaultAlias` | `Task<InstrumentoRetencionConfigurationRow?>` | Lee subserie de serie | Implementación Dapper |
| Repositorio | `MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionRepository.cs` | `InstrumentoArchivisticoRetencionRepository` | Tres métodos públicos anteriores | Firmas de interfaz | Filas anulables | `QueryOptions`, filtros y límite 1 | `IDapperCrudEngine` |
| Clase | archivo de interfaz del repositorio | `InstrumentoRetencionInstrumentRow` | Propiedades | `int IdInstrumento`, `int IdTipoInstrumento`, `int EstadoInstrumento` | No aplica | Proyección interna | Repositorio/servicio |
| Clase | archivo de interfaz del repositorio | `InstrumentoRetencionConfigurationRow` | Propiedades | `int IdSerie`, `int? IdSubSerie`, `int TiempoRetencionGestion`, `int TiempoRetencionCentral` | No aplica | Proyección interna | Repositorio/reglas |
| DTO | `MiApp.DTOs/DTOs/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionDtos.cs` | `InstrumentoArchivisticoRetencionDto` | Propiedades | Véase tabla siguiente | No aplica | Respuesta JSON | Controller/servicio |
| Errores | `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoErrors.cs` | `InstrumentoArchivisticoErrorCatalog` | `Resolve` | `string? code` | `InstrumentoArchivisticoErrorDescriptor` | Descriptor estable | Factory |
| Errores | misma ruta | `InstrumentoArchivisticoErrorResponseFactory` | `Build<T>` | `string code`, `string? requestId`, `string? technicalDetail` | `AppResponses<T>` | Error sanitizado | Catálogo |
| Observabilidad | `DocuArchi.Api/Infrastructure/Observability/RequestCorrelationContext.cs` | `IRequestCorrelationContext` | `RequestId` | No aplica | `string` | Contrato de correlación | Implementación scoped |
| Observabilidad | misma ruta | `RequestCorrelationContext` | `RequestId` | No aplica | `string` | Header seguro, Activity o GUID | `IHttpContextAccessor` |
| DI | `DocuArchi.Api/Infrastructure/DependencyInjection/InstrumentosArchivisticosServiceCollectionExtensions.cs` | `InstrumentosArchivisticosServiceCollectionExtensions` | `AddInstrumentosArchivisticos` | `IServiceCollection`, `IConfiguration` | `IServiceCollection` | Registros scoped | Contenedor .NET |

## Endpoint y DTO

`GET /api/instrumentos-archivisticos/{idInstrumento}/retencion?idSerie={int}&idSubSerie={int?}&fechaBase={yyyy-MM-dd}` requiere `[Authorize]`, no recibe DTO de entrada y devuelve `AppResponses<InstrumentoArchivisticoRetencionDto>`.

| Propiedad JSON | Tipo | Obligatoria | Validación/regla |
|---|---|---:|---|
| `idInstrumento` | `int` | Sí | Mayor que cero |
| `idTipoInstrumento` | `int` | Sí | Backend; 1 TRD o 2 TVD |
| `tipoInstrumento` | `string` | Sí | Derivado |
| `idSerie` | `int` | Sí | Mayor que cero |
| `idSubSerie` | `int?` | No | Si existe, mayor que cero |
| `fechaBase` | `DateTime` | Sí | Entrada exacta, normalizada |
| `fechaRetencionGestion` | `DateTime?` | No | Nula en TVD o sin configuración obligatoria |
| `fechaRetencionCentral` | `DateTime?` | No | Nula cuando no puede calcularse |
| `warnings` | `List<string>` | Sí | Vacía o `INSTRUMENTO_RETENCION_NOT_CONFIGURED` |

Filtros reales: instrumento por `id_instrumento`; serie por `Id_Series` más `Ra_registro_instrumento_archivistico_id_instrumento`; subserie por `Id_SubSeries` más `Series_Documentales_Id_Series`. Todos usan `DefaultAlias` backend y `QueryOptions`.

No verificado como integración existente: no se encontró un servicio de creación de expediente que invoque `CalculateAsync`; solo está implementada y registrada la capacidad reutilizable.
