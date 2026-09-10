# Secuencia

```mermaid
sequenceDiagram
    participant C as Consumidor
    participant S as ServicioDespachoCorreo
    participant R as RepositorioCorreo
    participant DB as MySQL
    participant Q as IServicioColaCorreo (EMAIL-05 pendiente)
    C->>S: SolicitarEnvioAsync
    S->>R: Catalogos e idempotencia
    alt Solicitud existente equivalente
        R-->>S: Outbox original
        S-->>C: Replay con IDs originales
    else Nueva solicitud
        S->>R: RegistrarDespachoAtomicoAsync
        R->>DB: Transaccion Outbox + Idempotencia + Estado
        alt Falla cualquier insercion
            DB-->>R: Rollback
            R-->>S: Error
            S-->>C: Error sanitizado sin publicacion
        else Commit
            DB-->>R: ID Outbox
            R-->>S: Persistido
            S->>Q: PublicarAsync
            Q-->>S: Confirmacion o error
            S-->>C: Resultado con identidad persistida
        end
    end
```
