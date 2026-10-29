# Funciones, parametros, retorno y errores

Las rutas son relativas a cada repositorio. [Inventario](07-Inventario-Tecnico.md) y [trazabilidad](11-Cierre-Y-Trazabilidad.md) identifican las fuentes y pruebas.

| Clase/interfaz | Metodo exacto | Parametros | Retorno | Comportamiento |
|---|---|---|---|---|
| IServiceDespachoCorreo / ServicioDespachoCorreo | SolicitarEnvioAsync | solicitud: SolicitudEnvioCorreoDto; defaultDbAlias: string; idEmpresa: int; ct: CancellationToken = default | Task<AppResponses<RespuestaEnvioCorreoDto>> | Firma principal. Valida antes de efectos, resuelve remitente/empresa e idempotencia; persiste tres entidades y publica despues del commit. |
| IServiceDespachoCorreo / ServicioDespachoCorreo | SolicitarEnvioAsync (obsoleta) | solicitud: SolicitudEnvioCorreoDto; defaultDbAlias: string; cancellationToken: CancellationToken | Task<AppResponses<RespuestaEnvioCorreoDto>> | Delega con idEmpresa=0 y devuelve EMAIL_COMPANY_REQUIRED; no es una entrada valida para producir despachos. |
| IServiceDespachoCorreo / ServicioDespachoCorreo | ConsultarEstadosAsync | messageId: string; defaultDbAlias: string; ct: CancellationToken | Task<AppResponses<IReadOnlyList<RaEmailEstado>>> | Valida presencia/longitud/controles; ObtenerEstadosPorMessageIdAsync; no escribe ni publica. No atribuirle filtrado por empresa ni una ruta HTTP. |
| IIdempotencyKeyFactory / IdempotencyKeyFactory | Crear | correo: RaEmailOutbox; defaultDbAlias: string | string | email:v1: + SHA256 de alias y contenido canonico; excluye IDs generados y timestamps. El servicio vuelve a hashear esta semilla bajo el prefijo empresarial. |
| IIdempotencyKeyFactory / IdempotencyKeyFactory | EsEquivalente | original: RaEmailOutbox; candidato: RaEmailOutbox; strict: bool | bool | Compara contenido canonico; strict=false ignora nombres de presentacion, no cuerpos ni direcciones. |
| EmailDispatchOptions | IsValid | No aplica | bool | Valida limites y opciones configuradas. |
| IRepositorioCorreo / RepositorioCorreo | RegistrarDespachoAtomicoAsync | outbox: RaEmailOutbox; reservation: RaEmailIdempotencia; initialState: RaEmailEstado; defaultDbAlias: string; ct: CancellationToken = default | Task<AppResponses<int>> | Una transaccion via IDapperCrudDispatchTransactionEngine.InsertDispatchAtomicAsync. Preserva registro legado de dos entidades. |
| IServicioColaCorreo / ServicioColaCorreo | PublicarAsync | mensaje: EmailQueueMessageV1; ct: CancellationToken | Task | Valida IDs y delega IMessageBus.PublishAsync. La aceptacion del publicador no equivale a entrega del correo. |
| EmailServiceCollectionExtensions | AddEmailDispatchEngine / AddEmailDispatchService | services: IServiceCollection; configuration: IConfiguration | IServiceCollection | Composicion modular vigente; ver 02-Cambios-Tecnicos.md. |

OperationCanceledException se propaga. Error de repositorio -> EMAIL_REPOSITORY_ERROR; conflicto -> EMAIL_IDEMPOTENCY_CONFLICT; fallo de publicacion post-commit -> EMAIL_QUEUE_PUBLISH_ERROR con identidad persistida. Los errores conservan Code/UserMessage/requestId y metadatos tecnicos controlados. No se devuelve la excepcion cruda.
