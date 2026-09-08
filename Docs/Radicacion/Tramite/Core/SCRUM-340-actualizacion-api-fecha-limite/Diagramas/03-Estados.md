# Estados

```mermaid
stateDiagram-v2
    [*] --> ValidandoEntrada
    ValidandoEntrada --> ErrorValidacion: idTipoTramite <= 0
    ValidandoEntrada --> ValidandoAlias: entrada valida
    ValidandoAlias --> ConsultandoPlantilla: alias valido
    ValidandoAlias --> ErrorControlado: alias invalido
    ConsultandoPlantilla --> SinResultados: sin plantilla
    ConsultandoPlantilla --> ConsultandoDias: plantilla encontrada
    ConsultandoDias --> SinResultados: dias <= 0
    ConsultandoDias --> ConsultandoFeriados: dias > 0
    ConsultandoFeriados --> CalculandoFecha
    CalculandoFecha --> Exitoso
    ConsultandoPlantilla --> ErrorControlado: excepcion
    ConsultandoDias --> ErrorControlado: excepcion
    ConsultandoFeriados --> ErrorControlado: excepcion
    ErrorValidacion --> [*]
    ErrorControlado --> [*]
    SinResultados --> [*]
    Exitoso --> [*]
```

