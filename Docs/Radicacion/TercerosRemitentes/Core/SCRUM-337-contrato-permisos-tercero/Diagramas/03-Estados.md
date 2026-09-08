# Estados

```mermaid
stateDiagram-v2
  [*] --> RequestRecibido
  RequestRecibido --> AliasInvalido: falta defaulalias
  RequestRecibido --> PermisoValidado: alias valido
  PermisoValidado --> Forbidden: permiso faltante
  PermisoValidado --> CasoDeUso: permiso presente
  CasoDeUso --> Success: operacion correcta
  CasoDeUso --> ErrorFuncional: validacion/datos
  CasoDeUso --> ErrorTecnico: repository/unexpected
  AliasInvalido --> [*]
  Forbidden --> [*]
  Success --> [*]
  ErrorFuncional --> [*]
  ErrorTecnico --> [*]
```
