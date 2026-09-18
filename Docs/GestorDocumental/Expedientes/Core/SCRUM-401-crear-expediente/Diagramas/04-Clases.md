# Clases y dependencias

Convención: `[CODE]` tipo real; `[EXTERNAL]` infraestructura; `[CONCEPT]` dato/relación.

```plantuml
@startuml
class GestionExpedientesCreateModelController
interface ICrearExpedienteUseCase
class CrearExpedienteUseCase
interface IExpedienteWriteRepository
class ExpedienteWriteRepository
interface IExpedienteIndiceXmlInitializer
class ExpedienteIndiceXmlInitializer
interface IDapperCrudEngine
interface IDapperCrudTransactionalEngine
GestionExpedientesCreateModelController --> ICrearExpedienteUseCase
ICrearExpedienteUseCase <|.. CrearExpedienteUseCase
CrearExpedienteUseCase --> IExpedienteWriteRepository
CrearExpedienteUseCase --> IExpedienteIndiceXmlInitializer
IExpedienteWriteRepository <|.. ExpedienteWriteRepository
IExpedienteIndiceXmlInitializer <|.. ExpedienteIndiceXmlInitializer
ExpedienteWriteRepository --> IDapperCrudEngine
ExpedienteWriteRepository --> IDapperCrudTransactionalEngine
@enduml
```

```text
[CODE] GestionExpedientesCreateModelController
    -> [CODE] ICrearExpedienteUseCase
       -> [CODE] CrearExpedienteUseCase
          -> [CODE] ICurrentUserService
          -> [CODE] IInstrumentoArchivisticoScopePolicy
          -> [CODE] IInstrumentoArchivisticoRetencionRepository
          -> [CODE] IExpedienteWriteRepository
             -> [CODE] ExpedienteWriteRepository
                -> [CODE] IDapperCrudEngine
                -> [CODE] IDapperCrudTransactionalEngine
                -> [CODE] IDbConnectionFactory
          -> [CODE] IExpedienteIndiceXmlInitializer
             -> [CODE] ExpedienteIndiceXmlInitializer
                -> [EXTERNAL] filesystem

[CODE] CrearExpedienteRequestDto -> [CONCEPT] input sin autoridad
[CODE] CrearExpedienteResponseDto -> [CONCEPT] identidad generada backend
```

CODE-REF: MiApp.Services.Service.GestorDocumental.Expedientes.IExpedienteIndiceXmlInitializer.InitializeAsync(MiApp.Repository.Repositorio.GestorDocumental.Expedientes.ExpedienteWriteResult,MiApp.Repository.Repositorio.GestorDocumental.Expedientes.ExpedienteCreateLookup,System.Threading.CancellationToken) : System.Threading.Tasks.Task<System.String>

CODE-REF: MiApp.Services.Service.GestorDocumental.Expedientes.IExpedienteIndiceXmlInitializer.CompensateAsync(System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task
