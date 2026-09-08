# Secuencia

```mermaid
sequenceDiagram
  autonumber
  participant FE as React AppTable
  participant C as ConsultaPreviaRadicadoController
  participant F as ConsultaPreviaRadicadoService
  participant Q as ConsultaPreviaRadicadoQueryService
  participant E as ConsultaPreviaRadicadoEstructuraService
  participant R as ConsultaPreviaRadicadoRepository
  participant DB as DB Radicacion

  FE->>C: POST /api/radicacion/consulta-previa/query
  C->>C: Resolver requestId
  C->>C: Validar defaulalias y usuarioid
  alt claims invalidos
    C-->>FE: 400 CONSULTA_PREVIA_QUERY_CLAIM_REQUIRED
  else claims validos
    C->>F: QueryAsync(request, alias, usuarioId, requestId)
    F->>Q: QueryAsync(...)
    Q->>Q: ValidateQueryRequest
    alt request invalido
      Q-->>F: AppResponses error catalogado
      F-->>C: AppResponses error
      C-->>FE: 400
    else request valido
      Q->>E: GetEstructuraAsync(idPlantilla, tipo, alias, usuarioId, requestId)
      E->>DB: QueryOptions detalle_plantilla_radicado
      DB-->>E: metadata visible/consultable
      E-->>Q: AppResponses<ConsultaPreviaRadicadoEstructuraDto>
      Q->>Q: BuildAllowedFields
      Q->>Q: NormalizeFiltros + NormalizeSort
      alt filtro/sort invalido
        Q-->>F: AppResponses error QUERY_*
        F-->>C: AppResponses error
        C-->>FE: 400
      else filtro/sort valido
        Q->>R: QueryRadicadosAsync(query normalizado)
        R->>DB: QueryOptions rows parametrizado
        DB-->>R: filas
        R->>DB: QueryOptions count parametrizado
        DB-->>R: total
        R-->>Q: ConsultaPreviaRadicadoQueryResult
        Q->>Q: BuildDynamicTable
        Q-->>F: AppResponses<DynamicUiTableDto>
        F-->>C: AppResponses<DynamicUiTableDto>
        C-->>FE: 200 OK
      end
    end
  end
```

