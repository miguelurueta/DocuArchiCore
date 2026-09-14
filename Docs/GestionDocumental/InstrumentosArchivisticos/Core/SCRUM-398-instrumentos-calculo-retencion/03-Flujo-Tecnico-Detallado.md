# Flujo técnico detallado

```text
┌────────────────────────────────────────────────────────────────────────────┐
│ CLIENTE HTTP                                                               │
│ GET /api/instrumentos-archivisticos/{idInstrumento}/retencion              │
│ ?idSerie=int&idSubSerie=int?&fechaBase=yyyy-MM-dd                           │
│ Authorization: Bearer JWT; X-Correlation-ID opcional y seguro              │
└──────────────────────┬─────────────────────────────────────────────────────┘
                       ▼
              ┌──────────────────┐     no ───────────────▶ 401
              │ ¿JWT válido?     │
              └────────┬─────────┘
                       │ sí
                       ▼
┌────────────────────────────────────────────────────────────────────────────┐
│ CONTROLLER: InstrumentosArchivisticosController.GetRetention              │
│ Parámetros: int idInstrumento, int idSerie, int? idSubSerie, string fechaBase│
│ Resuelve alias/usuario con ICurrentUserService y requestId con              │
│ IRequestCorrelationContext. No SQL, no cálculo y no permiso manager.       │
└──────────────────────┬─────────────────────────────────────────────────────┘
                       ▼
┌────────────────────────────────────────────────────────────────────────────┐
│ SERVICE: IInstrumentoArchivisticoRetencionService.CalculateAsync           │
│ (idInstrumento,idSerie,idSubSerie,fechaBase,alias,usuarioId,requestId)       │
│ Valida IDs > 0; fecha exacta yyyy-MM-dd; alias no vacío; usuarioId > 0.     │
└──────────┬───────────────────────────────────────────────┬─────────────────┘
           │ válido                                        │ inválido → 400
           ▼                                               │ contexto → 403
┌────────────────────────────────────────────────────────────────────────────┐
│ REPOSITORY: GetInstrumentAsync(idInstrumento, alias)                        │
│ Tabla ra_registro_instrumento_archivistico; filtro id_instrumento.          │
└──────────┬──────────────────────────────┬──────────────────────────────────┘
           │ existe                       └──────────────▶ 404 NOT_FOUND
           ▼
   ┌──────────────────┐
   │ tipo 1 TRD / 2 TVD│── otro ─────────────────────────▶ 422 TYPE_UNSUPPORTED
   └────────┬─────────┘
            ▼
┌────────────────────────────────────────────────────────────────────────────┐
│ GetSeriesRetentionAsync(idInstrumento,idSerie,alias)                        │
│ series_documentales: Id_Series + relación id_instrumento.                   │
│ Sin fila → 404 SERIES_NOT_FOUND. Esto protege también el camino subserie.   │
└──────────┬─────────────────────────────────────────────────────────────────┘
           │
           ├── idSubSerie null → usar configuración de serie
           │
           └── idSubSerie informado
                 ▼
       GetSubSeriesRetentionAsync(idSerie,idSubSerie,alias)
       subseries_documentales: Id_SubSeries + Series_Documentales_Id_Series
       Sin fila → 404 SUBSERIES_NOT_FOUND
                 │
                 ▼
┌────────────────────────────────────────────────────────────────────────────┐
│ RULES: InstrumentoArchivisticoRetencionRules.Calculate                     │
│ TRD: gestión=fechaBase+añosGestión; central=gestión+añosCentral.            │
│ TVD: gestión=null; central=fechaBase+añosCentral.                            │
│ Tiempo obligatorio <=0: fechas null + warning, sin inventar información.    │
└──────────────────────┬─────────────────────────────────────────────────────┘
                       ▼
┌────────────────────────────────────────────────────────────────────────────┐
│ RESPUESTA AppResponses<InstrumentoArchivisticoRetencionDto>                 │
│ 200 success/warning; data incluye IDs, tipo, fechaBase, fechas y warnings.  │
│ meta.RequestId coincide con X-Correlation-ID y logs estructurados.          │
│ Excepción de repositorio → 500 sanitizado, nunca SQL/ex.Message al cliente. │
└────────────────────────────────────────────────────────────────────────────┘

CAPACIDAD INTERNA DISPONIBLE (sin llamador de creación verificado)
Servicio backend ──▶ IInstrumentoArchivisticoRetencionService.CalculateAsync(...)
  ──▶ mismas validaciones, repositorio y reglas; sin atravesar el controller.
```

## Decisiones y seguridad

No existe bifurcación por rol manager. El endpoint requiere autenticación, mientras que un consumidor interno debe aportar contexto backend confiable. La API recibe `fechaBase`; no existe aún una integración verificada con creación de expediente. El alias nunca entra desde query/body y todos los filtros son parámetros de `QueryOptions`.

| Condición | HTTP | Código |
|---|---:|---|
| JWT ausente/inválido | 401 | middleware |
| IDs o formato de fecha inválidos | 400 | descriptor específico |
| contexto backend irresoluble | 403 | `INSTRUMENTO_CONTEXT_UNRESOLVED` |
| instrumento/serie/subserie inexistente o no relacionada | 404 | descriptor específico |
| tipo distinto de TRD/TVD | 422 | `INSTRUMENTO_TYPE_UNSUPPORTED` |
| configuración con tiempo obligatorio en cero | 200 warning | `INSTRUMENTO_RETENCION_NOT_CONFIGURED` |
| fallo de datos | 500 | `INSTRUMENTO_RETENCION_READ_FAILED` |
| cálculo válido | 200 | `success` |
