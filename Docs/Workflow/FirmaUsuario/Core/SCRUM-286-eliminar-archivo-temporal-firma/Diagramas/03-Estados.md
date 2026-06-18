# Estados

```mermaid
stateDiagram-v2
    [*] --> Created: archivo generado
    Created --> Active: token en cache
    Active --> Downloaded: descarga exitosa
    Downloaded --> Active: reutilizable hasta TTL
    Active --> Evicted: token sale del cache
    Active --> OrphanAfterRestart: reinicio pierde cache
    Evicted --> Deleted: callback elimina archivo
    OrphanAfterRestart --> Deleted: cleanup global vencido
    Deleted --> [*]
```
