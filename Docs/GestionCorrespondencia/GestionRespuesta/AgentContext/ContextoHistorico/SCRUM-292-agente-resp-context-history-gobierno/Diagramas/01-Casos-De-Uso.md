# Diagrama - Casos de Uso

```mermaid
flowchart LR
    U[Agente / API contexto] --> G[GovernanceService]
    O[Operador tecnico] --> A[API administrativa opcional]
    G --> R[Read model historico]
    G --> E[Eventos de gobierno]
    A --> RI[Reindexacion / reconciliacion]
    RI --> R
```

## Casos

- Evaluar contexto historico.
- Calcular estado y scores.
- Detectar posible mala clasificacion.
- Auditar evento de gobierno.
- Reindexar o reconciliar si hay atraso.

