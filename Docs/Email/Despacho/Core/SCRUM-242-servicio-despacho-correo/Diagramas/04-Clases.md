# Dependencias de clases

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
