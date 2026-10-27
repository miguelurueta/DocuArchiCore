# Secuencia

```mermaid
sequenceDiagram
    participant O as Orchestrator
    participant A as AdmissionService
    participant T as TransactionCoordinator
    participant DB as Base documental
    participant FS as Fase fisica
    O->>A: Preparar politica y hashes fuera de transaccion
    O->>T: Ejecutar con identidad reservada
    T->>DB: BEGIN e insertar documento
    T->>A: Enlist con misma conexion y transaccion
    A->>DB: Insertar intencion waiting
    T->>DB: COMMIT conjunto
    O->>FS: Copiar archivos y XML propio
    O->>A: Confirmar conjunto completo
    A->>DB: Manifiesto y materializacion con revision
    Note over O,A: Fallo de confirmacion conserva exito y pendiente durable
```
