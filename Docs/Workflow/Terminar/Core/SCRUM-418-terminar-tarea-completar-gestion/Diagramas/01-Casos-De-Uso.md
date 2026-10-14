# Casos de uso

```mermaid
flowchart LR
  U[Usuario propietario] --> P[Consultar preview]
  U --> C[Confirmar terminación]
  P --> B[Backend calcula destino]
  C --> T[Commit atómico]
  T --> D[Responsable interno / bandeja]
  O[Operaciones] --> E[Auditar e idempotencia]
```
