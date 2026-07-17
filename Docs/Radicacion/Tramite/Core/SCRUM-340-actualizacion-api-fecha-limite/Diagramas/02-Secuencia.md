# Secuencia

```mermaid
sequenceDiagram
    participant FE as Frontend
    participant C as TramiteController
    participant S as FechaLimiteRespuestaService
    participant P as PlantillaRepository
    participant D as DiasVencimientoRepository
    participant H as FeriadosRepository

    FE->>C: GET solicitaFechaLimiteRespuesta?idTipoTramite=1&fechaBase=2026-07-16
    C->>C: ValidateClaim(defaulalias)
    C->>S: SolicitaFechaLimiteRespuesta(1, alias, fechaBase)
    S->>P: SolicitaEstructuraPlantillaRadicacionDefault(alias)
    P-->>S: idPlantilla
    S->>D: SolicitaTotalDiasVencimientoTramite(idPlantilla, idTipoTramite, alias)
    D-->>S: numero_dias_vence
    S->>H: SolicitaListaDiasFeriados(alias)
    H-->>S: feriados activos
    S->>S: CalculateBusinessDueDate(startDate, dias, feriados)
    S-->>C: AppResponses<FechaLimiteRespuestaDto>
    C-->>FE: 200 OK
```

