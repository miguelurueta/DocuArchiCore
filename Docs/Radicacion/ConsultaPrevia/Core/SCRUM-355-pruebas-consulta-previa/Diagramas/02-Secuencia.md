# Secuencia De Validacion

```mermaid
sequenceDiagram
    participant Test as xUnit Architecture Tests
    participant Api as ConsultaPreviaRadicadoController
    participant Service as ConsultaPrevia Services
    participant Repo as ConsultaPrevia Repositories
    participant Docs as Documentacion Tecnica

    Test->>Api: Inspeccion reflection
    Api-->>Test: Attributes, route, AppResponses
    Test->>Service: Scan estructura carpetas
    Service-->>Test: Core/Query/Detalle/Acciones/Errors
    Test->>Repo: Scan DapperCrudEngine + QueryOptions
    Repo-->>Test: Parametros y transacciones
    Test->>Docs: Evidencia documentada
```
