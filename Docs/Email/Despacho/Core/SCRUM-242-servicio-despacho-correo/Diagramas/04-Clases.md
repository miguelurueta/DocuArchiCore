# Dependencias de clases

Convencion: cada linea `code:` referencia un tipo o miembro que debe existir en los metadatos compilados; `[externo]` es un actor/sistema externo; `<<concepto>>` es un elemento conceptual sin resolucion contra el codigo.

<!-- code: repo=MiApp.Services type=MiApp.Services.Service.Email.IServiceDespachoCorreo member=SolicitarEnvioAsync -->
<!-- code: repo=MiApp.Services type=MiApp.Services.Service.Email.ServicioDespachoCorreo member=SolicitarEnvioAsync -->
<!-- code: repo=MiApp.Repository type=MiApp.Repository.Repositorio.Email.IRepositorioCorreo member=RegistrarDespachoAtomicoAsync -->
<!-- code: repo=MiApp.DTOs type=MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 -->

<!-- code: repo=MiApp.Services type=MiApp.Services.Service.Email.IIdempotencyKeyFactory -->
<!-- code: repo=MiApp.Services type=MiApp.Services.Service.Email.IdempotencyKeyFactory -->
<!-- code: repo=MiApp.Services type=MiApp.Services.Service.Email.EmailDispatchOptions -->
<!-- code: repo=MiApp.Services type=MiApp.Services.Service.Email.Queue.IServicioColaCorreo -->
<!-- code: repo=MiApp.Repository type=MiApp.Repository.Repositorio.Email.IRepositorioCorreo -->
<!-- code: repo=MiApp.Repository type=MiApp.Repository.Repositorio.Email.RepositorioCorreo -->
<!-- code: repo=MiApp.Repository type=MiApp.Repository.DataAccess.IDapperCrudDispatchTransactionEngine -->
<!-- code: repo=MiApp.Repository type=MiApp.Repository.DataAccess.DapperCrudEngine -->

```mermaid
classDiagram
    IServiceDespachoCorreo <|.. ServicioDespachoCorreo
    IIdempotencyKeyFactory <|.. IdempotencyKeyFactory
    IRepositorioCorreo <|.. RepositorioCorreo
    IDapperCrudDispatchTransactionEngine <|.. DapperCrudEngine
    ServicioDespachoCorreo --> IRepositorioCorreo
    ServicioDespachoCorreo --> IIdempotencyKeyFactory
    ServicioDespachoCorreo --> IServicioColaCorreo
    ServicioDespachoCorreo --> EmailDispatchOptions
    RepositorioCorreo --> IDapperCrudDispatchTransactionEngine
    IServicioColaCorreo ..> EmailQueueMessageV1
```

EmailQueueMessageV1 pertenece a MiApp.DTOs. ServicioColaCorreo y AzureServiceBusMessageBus implementan la publicacion compartida; su implementacion y recuperacion ya se integraron en SCRUM-245.
