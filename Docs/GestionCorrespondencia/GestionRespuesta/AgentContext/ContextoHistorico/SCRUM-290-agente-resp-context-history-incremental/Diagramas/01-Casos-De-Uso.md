# Casos De Uso

```mermaid
flowchart LR
    Worker[Worker o job operativo] --> Incremental[Ejecutar lote incremental]
    Worker --> Reconciliation[Ejecutar reconciliacion]
    Admin[API administrativa futura] -. fuera de alcance .-> Incremental
    Admin -. fuera de alcance .-> Reconciliation
    Incremental --> ReadModel[Read model contexto historico]
    Reconciliation --> ReadModel
    ReadModel --> Agent[Agente de respuesta]
```

## Actores

| Actor | Responsabilidad |
|---|---|
| Worker/job operativo | Invocar el servicio incremental por agenda o cola. |
| API administrativa futura | Disparar reindexacion, reconciliacion o reintentos si se aprueba otro ticket. |
| Agente de respuesta | Consultar el read model actualizado, sin ejecutar indexacion. |

