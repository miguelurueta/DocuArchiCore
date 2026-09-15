# Casos de uso

Convencion: `code:` identifica simbolos verificables contra metadatos compilados; `[externo]` identifica actores fuera del repositorio y `<<concepto>>` elementos conceptuales.

<!-- code: repo=MiApp.Services type=MiApp.Services.Service.Email.IServiceDespachoCorreo member=SolicitarEnvioAsync -->
<!-- code: repo=MiApp.Services type=MiApp.Services.Service.Email.IServiceDespachoCorreo member=ConsultarEstadosAsync -->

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
