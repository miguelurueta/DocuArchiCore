# Casos de uso

```mermaid
flowchart LR
  U[Usuario Consulta] --> C[Resolver contexto por radicado]
  C --> R[Fuente Radicación]
  C --> W[Fuente Workflow]
  C --> L[Consultar lista de documentos]
  L --> V[Visualizar filas paginadas]
  C --> E[Recibir error controlado]
```
