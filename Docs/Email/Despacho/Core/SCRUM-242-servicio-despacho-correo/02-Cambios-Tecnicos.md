# Componentes y conciliacion tecnica

El codigo funcional ya se publico en SCRUM-245. Este cierre no lo modifica. Las ampliaciones posteriores se distinguen del alcance inicial de SCRUM-242.

| Repositorio | Ruta relativa | Componente | Funcion actual |
|---|---|---|---|
| MiApp.Services | Service/Email/ServicioDespachoCorreo.cs | ServicioDespachoCorreo | Validacion, remitente empresarial, idempotencia, commit inicial, publicacion y consulta de estados. |
| MiApp.Services | Service/Email/IServiceDespachoCorreo.cs | IServiceDespachoCorreo | Sobrecarga principal con empresa y obsoleta sin empresa; consulta interna. |
| MiApp.Services | Service/Email/IdempotencyKeyFactory.cs | IdempotencyKeyFactory | Canonicalizacion y semilla SHA256; la empresa la aplica el servicio. |
| MiApp.Repository | Repositorio/Email/RepositorioCorreo.Despacho.cs | RegistrarDespachoAtomicoAsync | Una transaccion de Outbox/reserva/estado, validaciones consistentes y errores controlados. |
| MiApp.Repository | Repositorio/DataAccess/DapperCrudEngine.Dispatch.cs | InsertDispatchAtomicAsync | Motor de tres entidades de main: MySQL/InnoDB/UNIQUE, rollback y causa primaria/secundaria. No sustituye el motor legado de dos entidades. |
| MiApp.Services | Service/Email/Queue/ServicioColaCorreo.cs | PublicarAsync | Publicador comun ya implementado; delega IMessageBus. |
| MiApp.Services | Service/Email/Queue/AzureServiceBusMessageBus.cs | PublishAsync<T> | Adaptador Azure ya implementado por SCRUM-245. |
| MiApp.Services | Service/Email/Queue/EmailOutboxRecoveryService.cs | RecuperarAsync | Recuperacion post-commit con reservas condicionales y exclusiones de estados; pertenece a SCRUM-245. |
| DocuArchi.Api | Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs | AddEmailDispatchEngine | Registra repositorio, opciones, servicio, publicador y broker. UseAzureServiceBus habilita consumidor Azure y hosted services. |
| DocuArchi.Api | Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs | AddEmailDispatchService | Registra servicio/repositorio/opciones con ValidateOnStart; requiere publicador registrado por la composicion. |

La composicion actual registra IServiceDespachoCorreo incluso sin EnableDispatchService; la descripcion opt-in inicial fue superada por SCRUM-245. MessageBus en memoria no demuestra durabilidad de Azure. Providers, Worker, DLQ y recuperador se documentan en [SCRUM-245](../SCRUM-245-mensaje-cola/09-Alcance-y-Casos-De-Uso.md); no se cuentan como implementacion nueva de SCRUM-242.
