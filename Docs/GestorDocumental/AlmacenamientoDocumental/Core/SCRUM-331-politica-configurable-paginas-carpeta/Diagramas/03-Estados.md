# Estados

```mermaid
stateDiagram-v2
    [*] --> Evaluando
    Evaluando --> NoRota: NUMPAG_CARP + paginas <= MaxPaginasPorCarpeta
    Evaluando --> Rota: NUMPAG_CARP + paginas > MaxPaginasPorCarpeta
    Rota --> Warning: carpetaNueva >= WarnNumeroCarpetaDesde
    Rota --> Bloqueado: carpetaNueva > MaxNumeroCarpeta
    NoRota --> Reservado
    Warning --> Reservado
    Bloqueado --> [*]
    Reservado --> [*]
```
