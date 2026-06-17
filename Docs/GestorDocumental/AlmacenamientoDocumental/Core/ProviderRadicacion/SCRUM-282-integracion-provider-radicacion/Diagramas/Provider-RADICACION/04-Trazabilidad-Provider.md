# Trazabilidad Provider

```mermaid
sequenceDiagram
    participant Provider as RadicacionCabinetIndexProvider
    participant Strategy as Estrategia expediente
    participant Source as Source service/repository
    participant Metadata as Metadata gabinete
    participant Log as Logs API

    Provider->>Log: RADICACION provider start
    Provider->>Strategy: ResolveAsync(context)
    Strategy->>Source: Consultar fuente legacy
    Source-->>Strategy: Expediente/campos/sourceName
    Strategy-->>Provider: strategyName + idExpediente
    Provider->>Metadata: Obtener campos indexables destino
    Metadata-->>Provider: detalle_gabienete completo
    Provider->>Provider: BuildResolvedExpediente + BuildFields
    Provider->>Log: RADICACION source resolved
    Provider->>Log: RADICACION provider built
    Provider-->>Provider: StorageCabinetIndexResolution
```
