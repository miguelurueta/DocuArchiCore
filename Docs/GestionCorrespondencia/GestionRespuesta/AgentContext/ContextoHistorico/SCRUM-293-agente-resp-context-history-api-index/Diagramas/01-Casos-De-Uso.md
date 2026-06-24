# Casos de uso

```mermaid
flowchart LR
    Operador[Operador tecnico] --> Backfill[Iniciar/Reanudar backfill]
    Operador --> Reindex[Reindexar respuesta]
    Operador --> Reconcile[Reconciliar ventana]
    Operador --> Status[Consultar estado]
    Operador --> Retry[Reintentar fallidos]
    Backfill --> Indexacion[Servicio admin indexacion]
    Reindex --> Indexacion
    Reconcile --> Indexacion
    Retry --> Indexacion
    Status --> Indexacion
    Indexacion --> Eventos[(Eventos y operaciones)]
    Indexacion --> Checkpoints[(Checkpoints)]
```
