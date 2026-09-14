# Casos de uso

Convención: `CODE:` tipo compilado; `EXT:` actor/sistema externo; `CONCEPT:` elemento explicativo. Solo `CODE:` se resuelve contra assemblies.

```mermaid
flowchart LR
    CLIENT["EXT: Cliente JWT"] --> CTRL["CODE: InstrumentosArchivisticosController"]
    INTERNAL["EXT: Servicio backend"] --> SVC["CODE: IInstrumentoArchivisticoRetencionService"]
    CTRL --> SVC
    SVC --> REPO["CODE: IInstrumentoArchivisticoRetencionRepository"]
    SVC --> RULES["CODE: InstrumentoArchivisticoRetencionRules"]
    REPO --> DB["EXT: MySQL"]
    RULES --> DTO["CODE: InstrumentoArchivisticoRetencionDto"]
    DTO --> RESULT["CONCEPT: AppResponses"]
```

## UC-01 Consulta HTTP

- Actor: cliente autenticado.
- Precondiciones: JWT, IDs positivos, fecha exacta y contexto resoluble.
- Principal: `GetRetention` → `CalculateAsync` → repositorio → `Calculate` → `AppResponses<T>`.
- Alternos: TRD; TVD; 200 warning sin fechas cuando falta tiempo obligatorio.
- Errores: 400, 403, 404, 422, 500; autenticación genera 401.

## UC-02 Consumo interno

- Actor: servicio backend.
- Precondición: alias, usuarioId, requestId y fecha base confiables.
- Principal: resolver `IInstrumentoArchivisticoRetencionService` por DI y ejecutar `CalculateAsync`.
- Estado: capacidad implementada; no existe un llamador de creación de expediente verificado en este alcance.
