# Guia de implementacion tecnica — SCRUM-398

## Proposito y obligatoriedad

Este documento es contexto normativo de implementacion para el endpoint de
calculo de retencion archivistica. Debe leerse antes de modificar API, DTOs,
servicios, reglas, repositorios, DI, pruebas o documentacion de SCRUM-398.

Las firmas y componentes descritos a continuación fueron contrastados con el
código compilable actual. El consumo desde creación de expediente permanece
como integración disponible pero no tiene un llamador implementado verificado.

## Flujo tecnico de referencia

```text
┌──────────────────────────────────────────────────────────────────────────────┐
│ 1A. CLIENTE HTTP                                                            │
│ GET /api/instrumentos-archivisticos/{idInstrumento}/retencion                │
│     ?idSerie={int}&idSubSerie={int?}&fechaBase={yyyy-MM-dd}                  │
│ Headers: Authorization: Bearer <JWT>; X-Correlation-ID: opcional             │
│ Requiere autenticacion; no requiere GA_MANAGER_GESTION.                     │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                         ┌──────────────────────┐
                         │ ¿JWT valido?         │
                         └───────┬────────┬─────┘
                                 │ Si     │ No ───────────────▶ HTTP 401
                                 ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ 1B. CORRELACION TRANSVERSAL                                                 │
│ RequestCorrelationContext / IRequestCorrelationContext                      │
│ 1. Lee y valida X-Correlation-ID (longitud, caracteres, sin CR/LF).          │
│ 2. Si falta o es invalido usa Activity.Current?.TraceId o genera uno.        │
│ 3. Sincroniza HttpContext.TraceIdentifier y el header de respuesta.          │
│ 4. Devuelve el mismo valor en X-Correlation-ID y AppResponses.meta.RequestId.│
│ Nunca usa requestId para autorizacion, idempotencia o identidad de negocio.  │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ 2. CONTROLLER                                                               │
│ InstrumentosArchivisticosController.GetRetention(...)                       │
│ Parametros: idInstrumento, idSerie, idSubSerie, fechaBase.                   │
│ Contexto: alias, usuarioId y requestId resueltos por backend.                │
│ Delega en IInstrumentoArchivisticoRetencionService.                          │
│ No consulta permisos manager, repository o SQL; no calcula fechas.          │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                      ┌────────────────────────────┐
                      │ ¿Contexto resoluble?       │
                      └────────┬─────────────┬─────┘
                               │ Si          │ No ─────────▶ HTTP 403
                               │                    INSTRUMENTO_CONTEXT_UNRESOLVED
                               ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ 3A. CAPACIDAD DE CONSUMO INTERNO (SIN LLAMADOR VERIFICADO)                  │
│ Otro service/use case inyecta IInstrumentoArchivisticoRetencionService.      │
│ No atraviesa HTTP y entrega alias, usuarioId y requestId ya resueltos.       │
│ Reutiliza las mismas validaciones y reglas; no inventa contexto.             │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    │
                     HTTP ──────────┤
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ 3B. SERVICE / CASO DE USO                                                   │
│ InstrumentoArchivisticoRetencionService.CalculateAsync(...)                 │
│ Recibe idInstrumento, idSerie, idSubSerie, fechaBase, alias, usuarioId,      │
│ requestId. Colabora con repository, rules y error factory.                   │
│ No usa InstrumentoArchivisticoScopePolicy ni GA_MANAGER_GESTION.             │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ 4. VALIDACION Y NORMALIZACION                                               │
│ idInstrumento > 0; idSerie > 0; idSubSerie null o > 0.                      │
│ fechaBase requerida y ParseExact yyyy-MM-dd con InvariantCulture.           │
│ Normaliza a DateTime.Date con DateTimeKind.Unspecified.                      │
│ alias no vacio; usuarioId > 0; requestId ya normalizado.                    │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ 5. REPOSITORY: INSTRUMENTO Y RELACION DOCUMENTAL                            │
│ IInstrumentoArchivisticoRetencionRepository                                 │
│ GetInstrumentAsync(idInstrumento, defaultAlias).                            │
│ Valida existencia de instrumento, serie, subserie y pertenencia entre ellos. │
│ Usa IDapperCrudEngine + QueryOptions, DefaultAlias resuelto por backend y    │
│ parametros; nunca concatena input del usuario ni recibe alias del frontend.  │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                   ┌────────────────────────────────┐
                   │ ¿Existe relacion completa?    │
                   └──────────┬─────────────┬───────┘
                              │ Si          │ No ─────────▶ HTTP 404
                              ▼
                       ┌──────────────────┐
                       │ Tipo instrumento│
                       └──────┬───────┬───┘
                              │ TRD   │ TVD
                ┌─────────────▼─┐   ┌─▼─────────────────────┐
                │ Config. TRD   │   │ Config. TVD           │
                │ gestion y     │   │ central; gestion      │
                │ central       │   │ puede quedar null     │
                └──────────┬────┘   └──────┬────────────────┘
                           └────────┬───────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ 6. CONFIGURACION DE RETENCION                                               │
│ Equivalencia obligatoria con los metodos legacy:                            │
│ ClassGaExpediente.Retorna_tiempos_de_retencion_tablas_retencion             │
│ ClassGaExpediente.Retorna_tiempos_de_retencion_tablas_de_valoracion         │
│ Filtros base: idInstrumento, idSerie, idSubSerie/null.                       │
│ Tablas/columnas confirmadas: instrumento, series_documentales y subseries.   │
│ No hardcodear tiempos ni inventar fechas cuando no exista configuracion.     │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                         ┌──────────────────────┐
                         │ ¿Existe config.?     │
                         └───────┬────────┬─────┘
                                 │ Si     │ No ─────────▶ HTTP 200 + warning
                                 │                       fechas null
                                 ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ 7. REGLAS DE NEGOCIO                                                       │
│ InstrumentoArchivisticoRetencionRules                                       │
│ TryParseFechaBase(...) y Calculate(...).                                    │
│ TRD: calcula gestion y central exclusivamente desde configuracion.           │
│ TVD: calcula central; gestion permanece null si legacy no la calcula.        │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ 8. RESPUESTA                                                               │
│ AppResponses<InstrumentoArchivisticoRetencionDto>                           │
│ data: IdInstrumento, IdTipoInstrumento, TipoInstrumento, IdSerie,           │
│ IdSubSerie, FechaBase, FechaRetencionGestion, FechaRetencionCentral,        │
│ Warnings. meta: Status y RequestId.                                         │
│ Invariante: log.RequestId == meta.RequestId == X-Correlation-ID.             │
└──────────────────────────────────────────────────────────────────────────────┘
```

## Contratos y firmas objetivo

### Frontera HTTP implementada

```csharp
Task<ActionResult<AppResponses<InstrumentoArchivisticoRetencionDto>>> GetRetention(
    int idInstrumento,
    int idSerie,
    int? idSubSerie,
    string fechaBase);
```

El controller resuelve el contexto y delega:

```csharp
Task<AppResponses<InstrumentoArchivisticoRetencionDto>> CalculateAsync(
    int idInstrumento,
    int idSerie,
    int? idSubSerie,
    string fechaBase,
    string alias,
    int usuarioId,
    string requestId);
```

La implementación usa exactamente estas firmas.

## Clases existentes que deben reutilizarse

| Capa | Clase o contrato real | Uso en SCRUM-398 |
|---|---|---|
| Controller | `InstrumentosArchivisticosController` | Extender la ruta existente; mantener `[ApiController]` y `[Authorize]` |
| Seguridad | `ICurrentUserService` | Resolver alias y usuario desde claims; no aplicar permiso manager |
| Servicio | `InstrumentoArchivisticoQueryService` | Referencia del patron `AppResponses<T>`; no alojar el calculo nuevo aqui |
| Repositorio | `InstrumentoArchivisticoRepository` | Referencia de `IDapperCrudEngine` y `QueryOptions` |
| Errores | `InstrumentoArchivisticoErrorCatalog` | Ampliar con codigos estables de retencion |
| Errores | `InstrumentoArchivisticoErrorResponseFactory` | Construir y sanitizar errores |
| DI | `AddInstrumentosArchivisticos()` | Registrar servicio/repository/correlacion modularmente |

`InstrumentoArchivisticoScopePolicy.ResolveAsync()` existe, pero el calculo de
retencion no debe bifurcar por `GA_MANAGER_GESTION` ni filtrar por areas. Solo se
reutilizara si una decision funcional posterior lo exige expresamente.

## Clases implementadas

| Capa | Clase o contrato |
|---|---|
| DTO | `InstrumentoArchivisticoRetencionDto` |
| Controller | `InstrumentosArchivisticosController.GetRetention(...)` |
| Servicio | `IInstrumentoArchivisticoRetencionService` |
| Servicio | `InstrumentoArchivisticoRetencionService` |
| Reglas | `InstrumentoArchivisticoRetencionRules` |
| Repository | `IInstrumentoArchivisticoRetencionRepository` |
| Repository | `InstrumentoArchivisticoRetencionRepository` |
| Correlacion | `IRequestCorrelationContext` y `RequestCorrelationContext` |
| Datos internos | `InstrumentoRetencionInstrumentRow` y `InstrumentoRetencionConfigurationRow` |

## Matriz de decisiones y salidas

| Condicion | HTTP en frontera web | Codigo/resultado |
|---|---:|---|
| JWT ausente, invalido o expirado | 401 | Middleware de autenticacion |
| `X-Correlation-ID` ausente o invalido | Continua | Servidor genera requestId seguro |
| Alias o usuario no resoluble | 403 | `INSTRUMENTO_CONTEXT_UNRESOLVED` |
| Falta `GA_MANAGER_GESTION` | No aplica | El endpoint no exige ese permiso |
| `idInstrumento <= 0` | 400 | `INSTRUMENTO_ID_INVALID` |
| `idSerie <= 0` | 400 | `INSTRUMENTO_SERIE_ID_INVALID` |
| `idSubSerie <= 0` cuando se informa | 400 | `INSTRUMENTO_SUBSERIE_ID_INVALID` |
| `fechaBase` ausente | 400 | `INSTRUMENTO_FECHA_BASE_REQUIRED` |
| `fechaBase` con formato diferente de `yyyy-MM-dd` | 400 | `INSTRUMENTO_FECHA_BASE_INVALID` |
| Instrumento inexistente | 404 | `INSTRUMENTO_NOT_FOUND` |
| Serie inexistente | 404 | `INSTRUMENTO_SERIE_NOT_FOUND` |
| Subserie inexistente | 404 | `INSTRUMENTO_SUBSERIE_NOT_FOUND` |
| Serie no pertenece al instrumento | 404 | `INSTRUMENTO_SERIE_NOT_FOUND` |
| Subserie no pertenece a la serie | 404 | `INSTRUMENTO_SUBSERIE_NOT_FOUND` |
| Configuracion valida pero ausente | 200 | Fechas null y warning documentado |
| Tipo diferente de TRD/TVD | 422 | `INSTRUMENTO_TYPE_UNSUPPORTED` |
| Falla de repository/Dapper | 500 | `INSTRUMENTO_RETENCION_READ_FAILED` sanitizado |
| Calculo valido | 200 | `success=true`, `meta.Status=success` |

## Reglas de correlacion

- `HttpContext.TraceIdentifier` es un valor sincronizado por el pipeline, no la
  fuente primaria leida directamente por cada accion.
- El controller consume `IRequestCorrelationContext.RequestId` o la abstraccion
  transversal equivalente ya aprobada por la solucion.
- Un correlation ID del cliente se valida antes de reflejarlo o escribirlo en
  logs. No se aceptan CR/LF, caracteres de control ni longitudes ilimitadas.
- La fabrica de errores recibe el requestId resuelto. Su fallback es solo una
  defensa final y no debe producir silenciosamente otra correlacion normal.
- Logs, `AppResponses.meta.RequestId` y `X-Correlation-ID` deben coincidir.

## Seguridad y acceso a datos

- `[Authorize]` protege exclusivamente la frontera HTTP; consumidores internos
  deben aportar un contexto autenticado ya resuelto.
- No se exige `GA_MANAGER_GESTION` ni se concede un bypass global por rol.
- Alias, usuarioId y requestId nunca proceden de query/body del frontend.
- Se usan `DapperCrudEngine`, `QueryOptions`, filtros y parametros.
- Se prohibe concatenar SQL, aceptar nombres de tabla/columna desde el cliente,
  registrar SQL sensible o propagar `ex.Message` al frontend.

## Verificacion obligatoria

- Tests unitarios de parseo/normalizacion y reglas TRD/TVD.
- Tests de contrato HTTP y `AppResponses<T>`.
- Tests de DI para todos los contratos nuevos.
- Tests de sanitizacion y equivalencia de requestId entre header, respuesta y log.
- Runner vivo `scrum398RetencionInstrumentos.live.e2e.test.js` con JWT real,
  configuracion real, casos positivos/negativos y evidencia sin `skip`.
