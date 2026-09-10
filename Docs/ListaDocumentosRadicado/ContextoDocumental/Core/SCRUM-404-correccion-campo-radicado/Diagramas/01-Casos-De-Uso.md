# Casos de uso

```mermaid
flowchart LR
  C[Consumidor autenticado] --> G[Resolver contexto]
  C --> P[Listar documentos]
  G --> M[Validar metadata ENLASE]
  P --> R[Revalidar contexto]
  R --> M
```
