| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Services | Service/Email/ | IServiceDespachoCorreo y ServicioDespachoCorreo | Validacion y orquestacion de despacho; consulta de estados | Solicitud, alias, CancellationToken | AppResponses | Nuevo servicio optativo |
| MiApp.Services | Service/Email/ | IIdempotencyKeyFactory e IdempotencyKeyFactory | Clave determinista y comparacion de contenido | Outbox normalizado, alias, modo estricto | Clave SHA-256 / equivalencia | Sin nueva columna de huella |
| MiApp.Services | Service/Email/ | EmailDispatchOptions | Limites y opciones funcionales | Seccion EmailDispatch | Opciones validadas | No configura broker |
| MiApp.Services | Service/Email/Queue/ | IServicioColaCorreo | Contrato compartido de publicacion | EmailQueueMessageV1 y CancellationToken | Task | Implementacion pendiente de EMAIL-05 |
| MiApp.Repository | Repositorio/Email/ | IRepositorioCorreo y RepositorioCorreo.Despacho | Validacion y escritura atomica de tres entidades | Outbox, reserva, estado, alias | AppResponses de ID | Nuevo metodo, preserva legado |
| MiApp.Repository | Repositorio/DataAccess/ | DapperCrudEngine.Despacho y Transactions | Transaccion comun con tercer registro opcional | QueryOptions | QueryResult | InnoDB y unicidad persistente |
| DocuArchi.Api | Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs | AddEmailDispatchService | Composicion optativa y validacion de opciones | IConfiguration y dependencias externas | IServiceCollection | Sin endpoint ni cambios directos en Program.cs |
| DocuArchiCore | tests/EmailRepository.Tests/ | Pruebas servicio, DI y persistencia | Comportamiento, regresion, rollback y concurrencia | Dobles de prueba / MySQL desechable | TRX | No usa broker real |

El motor conserva InsertRelatedAtomicAsync para dos registros y agrega IDapperCrudDispatchTransactionEngine sin ampliar IDapperCrudEngine. RegistrarDespachoAtomicoAsync invoca una sola transaccion y valida identidades/trazabilidad consistentes; no llama RegistrarEstadoAsync despues del commit. No se crean tablas ni migraciones.

El DTO EmailQueueMessageV1 permanece en MiApp.DTOs con IdEmailOutbox long. No se modifican SolicitudEnvioCorreoDto ni RespuestaEnvioCorreoDto. PartialSuccess se representa en metadata existente.
