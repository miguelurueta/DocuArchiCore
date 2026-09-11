# Secuencia

```mermaid
sequenceDiagram
  participant C as Cliente
  participant A as API
  participant P as ScopePolicy
  participant R as Repository
  C->>A: GET instrumentos (JWT)
  A->>P: ResolveAsync(alias backend)
  alt manager
    P-->>A: GLOBAL
  else restringido
    P->>R: GetActiveOrganigramaAsync(alias)
    R-->>P: organigrama activo
    P-->>A: ORGANIGRAMA
  end
  A->>R: ListAsync(scope, soloActivos, alias)
  R-->>A: filas parametrizadas
  A-->>C: AppResponses + requestId
```

