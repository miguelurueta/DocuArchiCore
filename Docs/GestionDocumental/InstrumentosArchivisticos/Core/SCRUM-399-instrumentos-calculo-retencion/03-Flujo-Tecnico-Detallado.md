# Flujo técnico detallado

Fuente de verdad: código compilable inspeccionado en `DocuArchi.Api`, `MiApp.Services`, `MiApp.Repository` y `MiApp.DTOs`. Este documento describe el estado implementado; no usa nombres propuestos.

```text
┌──────────────────────────────────────────────────────────────────────────────┐
│ 1. CLIENTE HTTP                                                              │
│ GET /api/instrumentos-archivisticos/{idInstrumento:int}/retencion            │
│   ?idSerie={int}&idSubSerie={int?}&fechaBase={string yyyy-MM-dd}              │
│ Headers: Authorization: Bearer <JWT>; X-Correlation-ID opcional              │
└──────────────────────────────────────┬───────────────────────────────────────┘
                                       ▼
                         ┌──────────────────────────┐
                         │ ¿[Authorize] acepta JWT?│
                         └───────────┬────────┬─────┘
                                     │ sí     │ no ───────────────▶ HTTP 401
                                     ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ 2. CONTROLLER                                                               │
│ InstrumentosArchivisticosController.GetRetention(                           │
│   int idInstrumento, int idSerie, int? idSubSerie, string fechaBase)         │
│ Retorno: Task<ActionResult<AppResponses<InstrumentoArchivisticoRetencionDto>>>│
│                                                                              │
│ requestId = IRequestCorrelationContext.RequestId, o Activity.TraceId,        │
│             o HttpContext.TraceIdentifier.                                   │
│ alias = ICurrentUserService.ResolveAliasOrThrow()                            │
│ usuarioId = ICurrentUserService.ResolveUsuarioIdOrThrow()                    │
│ No consulta permisos GA_MANAGER_GESTION; no ejecuta SQL ni calcula fechas.   │
└───────────────────────┬───────────────────────────────┬──────────────────────┘
                        │ contexto resoluble            │ claim inválido
                        │                               └──▶ SecurityException
                        │                                    antes del servicio;
                        │                                    mapeo HTTP global
                        │                                    no verificado aquí
                        ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ 3. SERVICE                                                                  │
│ IInstrumentoArchivisticoRetencionService.CalculateAsync(                    │
│   int idInstrumento, int idSerie, int? idSubSerie, string fechaBase,         │
│   string alias, int usuarioId, string requestId)                             │
│ Retorno: Task<AppResponses<InstrumentoArchivisticoRetencionDto>>             │
│ Implementación: InstrumentoArchivisticoRetencionService.CalculateAsync      │
└──────────────────────────────────────┬───────────────────────────────────────┘
                                       ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ 4. VALIDACIONES DEL SERVICE                                                 │
│ idInstrumento <= 0                    → 400 INSTRUMENTO_ID_INVALID           │
│ idSerie <= 0                          → 400 INSTRUMENTO_SERIE_ID_INVALID     │
│ idSubSerie informado y <= 0           → 400 INSTRUMENTO_SUBSERIE_ID_INVALID │
│ fechaBase null/vacía                  → 400 INSTRUMENTO_FECHA_BASE_REQUIRED  │
│ TryParseFechaBase exacto yyyy-MM-dd   → 400 INSTRUMENTO_FECHA_BASE_INVALID   │
│ alias vacío o usuarioId <= 0          → 403 INSTRUMENTO_CONTEXT_UNRESOLVED   │
│ Válido: DateTime sin hora; Rules normaliza Kind=Unspecified.                 │
└──────────────────────────────────────┬───────────────────────────────────────┘
                                       ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ 5. REPOSITORY — INSTRUMENTO                                                 │
│ GetInstrumentAsync(int idInstrumento, string defaultAlias)                  │
│ Retorno: Task<InstrumentoRetencionInstrumentRow?>                           │
│ Tabla: ra_registro_instrumento_archivistico; Limit=1                        │
│ Filtro QueryOptions: id_instrumento = idInstrumento                         │
│ Columnas: id, tipo y estado. DefaultAlias proviene del backend.              │
└───────────────────┬───────────────────────────────┬──────────────────────────┘
                    │ fila                           │ null ──▶ HTTP 404
                    ▼                                          INSTRUMENTO_NOT_FOUND
             ┌─────────────────────┐
             │ ¿IdTipoInstrumento?│
             └──────┬──────┬──────┘
                    │ 1 TRD │ 2 TVD       otro ─────▶ HTTP 422
                    │       │                          INSTRUMENTO_TYPE_UNSUPPORTED
                    └───┬───┘
                        ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ 6. REPOSITORY — CONFIGURACIÓN DE SERIE                                      │
│ GetSeriesRetentionAsync(int idInstrumento, int idSerie, string defaultAlias)│
│ Retorno: Task<InstrumentoRetencionConfigurationRow?>                        │
│ Tabla: series_documentales; Limit=1                                         │
│ Filtros: Id_Series=idSerie AND                                              │
│ Ra_registro_instrumento_archivistico_id_instrumento=idInstrumento           │
│ Resultado null ─────────────────────────────────▶ HTTP 404                    │
│                                                   INSTRUMENTO_SERIE_NOT_FOUND│
└──────────────────────────────────────┬───────────────────────────────────────┘
                                       ▼
                         ┌────────────────────────┐
                         │ ¿idSubSerie informado?│
                         └──────────┬─────────┬───┘
                                    │ no      │ sí
                                    │         ▼
                                    │  GetSubSeriesRetentionAsync(
                                    │    int idSerie, int idSubSerie,
                                    │    string defaultAlias)
                                    │  Retorno: Task<...ConfigurationRow?>
                                    │  Tabla: subseries_documentales; Limit=1
                                    │  Filtros: Id_SubSeries=idSubSerie AND
                                    │  Series_Documentales_Id_Series=idSerie
                                    │  null ──▶ HTTP 404
                                    │            INSTRUMENTO_SUBSERIE_NOT_FOUND
                                    └─────────┬───────────────────────────────
                                              ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ 7. REGLA DE NEGOCIO                                                        │
│ InstrumentoArchivisticoRetencionRules.Calculate(                            │
│   int idInstrumento, int idTipoInstrumento, int idSerie, int? idSubSerie,   │
│   DateTime fechaBase, InstrumentoRetencionConfigurationRow configuration)   │
│ Retorno: InstrumentoArchivisticoRetencionDto                                │
│                                                                              │
│ TRD (tipo 1):                                                               │
│   gestión <= 0 → fechas null + warning INSTRUMENTO_RETENCION_NOT_CONFIGURED │
│   gestión > 0  → gestión = fechaBase.AddYears(tiempoGestion)                │
│   central > 0  → central = gestión.AddYears(tiempoCentral)                  │
│   central <= 0 → central null, sin warning adicional implementado           │
│ TVD (tipo 2):                                                               │
│   central <= 0 → fechas null + warning                                      │
│   central > 0  → gestión null; central=fechaBase.AddYears(tiempoCentral)     │
└──────────────────────────────────────┬───────────────────────────────────────┘
                                       ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ 8. RESPUESTA                                                               │
│ AppResponses<InstrumentoArchivisticoRetencionDto>                           │
│ success=true; HTTP 200; errors=[]; meta.RequestId=requestId                  │
│ Sin warnings: message="OK", meta.Status="success"                         │
│ Con warnings: message="La serie o subserie no registra tiempos...",        │
│               meta.Status="warning"                                        │
│ data: IDs, tipo TRD/TVD, fechaBase, fechas calculadas y Warnings.            │
│                                                                              │
│ Cualquier excepción del repository/cálculo:                                 │
│ HTTP 500 INSTRUMENTO_RETENCION_READ_FAILED; detalle público sanitizado.      │
│ Controller.ResolveHttpStatus(response) obtiene HTTP desde ErrorCatalog.      │
└──────────────────────────────────────────────────────────────────────────────┘

CONSUMO INTERNO DISPONIBLE
Componente backend ──▶ IInstrumentoArchivisticoRetencionService.CalculateAsync
                    ──▶ mismas validaciones, repositorio, reglas y respuesta.
No existe en el código inspeccionado un llamador desde creación de expediente.
```

## Correlación y seguridad implementadas

`RequestCorrelationContext` acepta `X-Correlation-ID` únicamente si cumple `^[A-Za-z0-9._-]{1,128}$`; en caso contrario usa `Activity.TraceId` o un GUID. Actualiza `HttpContext.TraceIdentifier` y devuelve el mismo valor en el header de respuesta. El endpoint requiere autenticación, pero no exige un rol o permiso manager. El alias de base de datos y `usuarioId` proceden de claims, nunca del query string.

`InstrumentoArchivisticoErrorResponseFactory.Build<T>` expone solo `UserMessage`, `Code`, `Field`, `meta.Status` y `meta.RequestId`. Aunque recibe `technicalDetail`, no lo incorpora a la respuesta. El servicio registra observabilidad estructurada con `RequestId`, `UsuarioId`, `Stage`, `DurationMs`, `ErrorCode` y `MetaStatus`.

## Trazabilidad al código

| Bloque | Repositorio y archivo real | Símbolos comprobados |
|---|---|---|
| Controller | `DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs` | `GetRetention`, `ResolveHttpStatus` |
| Correlación | `DocuArchi.Api/Infrastructure/Observability/RequestCorrelationContext.cs` | `IRequestCorrelationContext.RequestId`, `RequestCorrelationContext.Resolve` |
| Claims | `MiApp.Services/Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs` | `ResolveAliasOrThrow`, `ResolveUsuarioIdOrThrow` |
| Servicio | `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRetencionService.cs` | `CalculateAsync` |
| Servicio | `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionService.cs` | `CalculateAsync`, `Validate`, `Complete`, `Failure` |
| Reglas | `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionRules.cs` | `TryParseFechaBase`, `Calculate` |
| Errores | `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoErrors.cs` | `InstrumentoArchivisticoErrorCatalog`, `InstrumentoArchivisticoErrorResponseFactory` |
| Repositorio | `MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRetencionRepository.cs` | tres métodos públicos y filas internas |
| Repositorio | `MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionRepository.cs` | `GetInstrumentAsync`, `GetSeriesRetentionAsync`, `GetSubSeriesRetentionAsync` |
| DTO | `MiApp.DTOs/DTOs/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionDtos.cs` | `InstrumentoArchivisticoRetencionDto` |
| DI | `DocuArchi.Api/Infrastructure/DependencyInjection/InstrumentosArchivisticosServiceCollectionExtensions.cs` | `AddInstrumentosArchivisticos` |

## Salidas verificadas estructuralmente

| Condición implementada | HTTP | Código funcional |
|---|---:|---|
| JWT ausente o rechazado por autenticación | 401 | Gestionado por middleware |
| ID o fecha inválidos | 400 | Descriptor específico del campo |
| Contexto inválido entregado directamente al servicio | 403 | `INSTRUMENTO_CONTEXT_UNRESOLVED` |
| Instrumento, serie o subserie no encontrados/relacionados | 404 | Descriptor específico |
| Tipo diferente de 1/TRD o 2/TVD | 422 | `INSTRUMENTO_TYPE_UNSUPPORTED` |
| Tiempo obligatorio no configurado | 200 warning | `INSTRUMENTO_RETENCION_NOT_CONFIGURED` en `Warnings` |
| Excepción de datos o cálculo | 500 | `INSTRUMENTO_RETENCION_READ_FAILED` |
| Cálculo válido | 200 | `success` |

## Pendientes expresamente no afirmados

- No se verificó un consumidor desde el caso de uso de creación de expediente.
- No se verificó en este documento el middleware global que transforma la `SecurityException` lanzada al resolver claims; por ello no se asigna aquí un HTTP inventado a ese camino previo al servicio.
- La reconciliación final debe repetirse si SCRUM-399 modifica posteriormente alguna firma o regla descrita.
