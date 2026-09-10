# Casos de uso

```mermaid
flowchart LR
    Cliente[Consumidor interno] --> Solicitar[Solicitar despacho]
    Cliente --> Consultar[Consultar estados]
    Solicitar --> Validar[Validar solicitud y catalogos]
    Solicitar --> Replay[Recuperar solicitud idempotente]
    Solicitar --> Persistir[Persistir tres entidades]
    Persistir --> Contrato[IServicioColaCorreo]
    Contrato -. pendiente EMAIL-05 .-> Broker[Broker real]
    Consultar --> Repo[IRepositorioCorreo]
```
