# Secuencia

```mermaid
sequenceDiagram
    participant C as Cliente
    participant API as Controller
    participant S as ServiceTipologias
    participant R as ContextoResolver
    participant Repo as ResolverRepository
    participant T as TipologiasRepository

    C->>API: GET tipologias-documentales
    API->>API: valida defaulalias / usuarioid
    API->>S: request + alias + requestId
    S->>R: Resolver contexto
    R->>Repo: WORKFLOW: resolver ruta por idTareaWf
    Repo-->>R: idRutaWf efectivo o error funcional
    R->>Repo: consultar fuentes segun parametros
    Repo-->>R: ContextoTipologiaResuelto
    R-->>S: contexto final + fuente
    S->>T: consultar tipologias
    T-->>S: ResponseDropdownDto[]
    S-->>API: AppResponses<List<ResponseDropdownDto>>
    API-->>C: 200 o 400 funcional
```

## Variante de error

Si el resolver no obtiene ruta workflow desde la tarea, retorna `TIPDOC-WF-ROUTE-NOT-RESOLVED`.

Si el request trae `idRutaWf > 0` y no coincide con la ruta real de la tarea, retorna `TIPDOC-WF-ROUTE-MISMATCH`.

Si el resolver no obtiene tramite, expediente, serie o subserie, el service retorna `TIPDOC-CTX-NOT-RESOLVED` y no ejecuta consulta final de tipologias.
