# Estados

```mermaid
stateDiagram-v2
    [*] --> RequestRecibido
    RequestRecibido --> ValidationError: request invalido
    RequestRecibido --> ScopeNormalizado: request valido
    ScopeNormalizado --> ConsultaSinPaginacion: EnablePagination=false
    ScopeNormalizado --> ConsultaPaginada: EnablePagination=true/null
    ConsultaPaginada --> ConteoReal
    ConsultaSinPaginacion --> ResponseOk
    ConteoReal --> ResponseOk
    ValidationError --> [*]
    ResponseOk --> [*]
```
