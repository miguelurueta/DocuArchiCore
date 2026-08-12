# Casos de uso

```mermaid
flowchart LR
  O[Operador] --> E[Registrar evidencia]
  O --> R[Reanudar archive]
  R --> C[Consultar checks]
  C -->|PASS y AutoMerge| M[Merge archive]
  M --> V[Verificar origin/main]
  V --> J[Confirmar Jira]
```
