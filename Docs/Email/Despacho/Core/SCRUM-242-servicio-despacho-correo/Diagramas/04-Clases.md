# Dependencias de clases

Convencion: cada linea `code:` referencia un tipo o miembro que debe existir en los metadatos compilados; `[externo]` es un actor/sistema externo; `<<concepto>>` es un elemento conceptual sin resolucion contra el codigo.

<!-- code: repo=MiApp.Services type=MiApp.Services.Service.Email.IServiceDespachoCorreo member=SolicitarEnvioAsync -->
<!-- code: repo=MiApp.Services type=MiApp.Services.Service.Email.ServicioDespachoCorreo member=SolicitarEnvioAsync -->
<!-- code: repo=MiApp.Repository type=MiApp.Repository.Repositorio.Email.IRepositorioCorreo member=RegistrarDespachoAtomicoAsync -->
<!-- code: repo=MiApp.DTOs type=MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 -->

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

EmailQueueMessageV1 pertenece a MiApp.DTOs. La implementacion de IServicioColaCorreo es responsabilidad pendiente de EMAIL-05.
