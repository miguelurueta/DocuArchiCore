# Inventario tecnico verificable

Alcance: `MiApp.Services`, `MiApp.Repository`, `MiApp.DTOs` y la extension DI de `DocuArchi.Api`. No se agregan endpoints HTTP en este cambio.

| Tipo | Repositorio / ruta relativa | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Servicio | MiApp.Services / `Service/Email/ServicioDespachoCorreo.cs` | `ServicioDespachoCorreo` | `SolicitarEnvioAsync` | `SolicitudEnvioCorreoDto, string, int idEmpresa, CancellationToken = default` | `Task<AppResponses<RespuestaEnvioCorreoDto>>` | Valida, consulta catálogos, persiste las tres entidades y publica después del commit | `IRepositorioCorreo`, `IServicioColaCorreo`, `IIdempotencyKeyFactory`, `IOptions<EmailDispatchOptions>` |
| Servicio | MiApp.Services / `Service/Email/ServicioDespachoCorreo.cs` | `ServicioDespachoCorreo` | `ConsultarEstadosAsync` | `string, string, CancellationToken` | `Task<AppResponses<IReadOnlyList<RaEmailEstado>>>` | Consulta estados por MessageId | `IRepositorioCorreo` |
| Contrato | MiApp.Services / `Service/Email/IServiceDespachoCorreo.cs` | `IServiceDespachoCorreo` | `SolicitarEnvioAsync` | `SolicitudEnvioCorreoDto, string, int idEmpresa, CancellationToken = default` | `Task<AppResponses<RespuestaEnvioCorreoDto>>` | Contrato del despacho | `ServicioDespachoCorreo` |
| Contrato | MiApp.Services / `Service/Email/IServiceDespachoCorreo.cs` | `IServiceDespachoCorreo` | `ConsultarEstadosAsync` | `string, string, CancellationToken` | `Task<AppResponses<IReadOnlyList<RaEmailEstado>>>` | Contrato de consulta | `ServicioDespachoCorreo` |
| Contrato | MiApp.Services / `Service/Email/Queue/IServicioColaCorreo.cs` | `IServicioColaCorreo` | `PublicarAsync` | `EmailQueueMessageV1, CancellationToken` | `Task` | Contrato de publicación; implementación real pertenece a EMAIL-05/SCRUM-245 | EMAIL-03 |
| Repositorio | MiApp.Repository / `Repositorio/Email/IRepositorioCorreo.cs` | `IRepositorioCorreo` | `RegistrarDespachoAtomicoAsync` | `RaEmailOutbox, RaEmailIdempotencia, RaEmailEstado, string, CancellationToken` | `Task<AppResponses<int>>` | Registra las tres entidades en una transacción | `IDapperCrudDispatchTransactionEngine` |
| DTO | MiApp.DTOs / `DTOs/Email/Queue/EmailQueueMessageV1.cs` | `EmailQueueMessageV1` | Propiedades de mensaje | `long IdEmailOutbox`, trazabilidad `string`, `int RequiereCertificado`, `DateTime CreatedAtUtc` | No aplica | Contrato versionable de publicación | EMAIL-01, EMAIL-05 |
| DTO | MiApp.DTOs / `DTOs/Email/Core/SolicitudEnvioCorreoDto.cs` | `SolicitudEnvioCorreoDto` | Propiedades de solicitud | Propiedades `required` y listas de destinatarios; validación adicional en runtime | No aplica | Entrada del servicio | `ServicioDespachoCorreo` |
| Implementacion | MiApp.Services / `Service/Email/IdempotencyKeyFactory.cs` | `IdempotencyKeyFactory` | `Crear` | `RaEmailOutbox, string` | `string` | Genera huella canonica de idempotencia | `IIdempotencyKeyFactory` |
| Configuracion | MiApp.Services / `Service/Email/EmailDispatchOptions.cs` | `EmailDispatchOptions` | `IsValid` | No aplica | `bool` | Valida limites configurados del despacho | `IOptions<EmailDispatchOptions>` |
| Implementacion | MiApp.Repository / `Repositorio/Email/RepositorioCorreo.Despacho.cs` | `RepositorioCorreo` | `RegistrarDespachoAtomicoAsync` | `RaEmailOutbox, RaEmailIdempotencia, RaEmailEstado, string, CancellationToken` | `Task<AppResponses<int>>` | Delega la transaccion de las tres entidades | `IDapperCrudDispatchTransactionEngine` |
| DI | DocuArchi.Api / `Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs` | `EmailServiceCollectionExtensions` | `AddEmailDispatchService` | `IServiceCollection, IConfiguration` | `IServiceCollection` | Registra servicio y opciones con validacion; el modulo AddEmailDispatchEngine tambien registra el servicio | `IServiceDespachoCorreo`; requiere publicador EMAIL-05 |

Endpoints HTTP, autorización y DTOs de endpoint nuevos: **No aplica**.


Las filas anteriores inventarian las entradas del servicio, no todos sus helpers privados. El inventario compilado completo del componente compartido y sus DTOs/interfaces/implementaciones esta en [SCRUM-245/07-Inventario-Tecnico.md](../SCRUM-245-mensaje-cola/07-Inventario-Tecnico.md). La sobrecarga obsoleta de tres parametros delega con empresa cero y rechaza; no es equivalente funcional a la principal. El alias, empresa, FromEmail y reglas de listas se detallan en 05-Contratos-Api.md. No se agregan endpoints en SCRUM-242.
