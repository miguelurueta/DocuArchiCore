# Funciones, parametros, retorno y errores

| Funcion | Parametros | Retorno | Efectos / errores |
|---|---|---|---|
| SolicitarEnvioAsync | SolicitudEnvioCorreoDto solicitud, string defaultDbAlias, CancellationToken ct | AppResponses de RespuestaEnvioCorreoDto | Valida, consulta catalogos, resuelve replay/conflicto, persiste tres entidades y publica tras commit. Errores funcionales sanitizados; cancelacion se propaga. |
| ConsultarEstadosAsync | string messageId, string defaultDbAlias, CancellationToken ct | AppResponses de IReadOnlyList de RaEmailEstado | Solo lectura mediante ObtenerEstadosPorMessageIdAsync; consulta fallida retorna EMAIL_REPOSITORY_ERROR. |
| IIdempotencyKeyFactory.Crear | RaEmailOutbox correo, string defaultDbAlias | string email:v1: seguido de SHA-256 hexadecimal | Se usa con contenido validado; no incluye timestamps, MessageId ni CorrelationId. No consulta DB. |
| IIdempotencyKeyFactory.EsEquivalente | Outbox original, candidato, bool strict | bool | Compara contenido canonico. JSON persistido invalido produce fallo controlado por el servicio. |
| EmailDispatchOptions.IsValid | Sin parametros | bool | Rechaza limites no positivos (Cc/Bcc permiten cero), y asunto mayor que capacidad del modelo. |
| RegistrarDespachoAtomicoAsync | Outbox, RaEmailIdempotencia, RaEmailEstado, alias, ct | AppResponses de int | Valida entidades, fija UTC, requiere motor transaccional ampliado; devuelve EMAIL_IDEMPOTENCY_DUPLICATE o error controlado. |
| InsertDispatchAtomicAsync | QueryOptions outbox/reservation/initialState, ct | QueryResult de int | Valida alias, InnoDB de las tres tablas e indice unico; commit unico o rollback. |
| IServicioColaCorreo.PublicarAsync | EmailQueueMessageV1 mensaje, ct | Task | Contrato sin implementacion en este ticket. EMAIL-05 debe propagar errores/cancelacion y definir garantia de aceptacion. |
| AddEmailDispatchService | IServiceCollection, IConfiguration | IServiceCollection | Registra opciones, repositorio, fabrica y servicio; no registra un broker ni un publicador ficticio. |

Helpers privados de ServicioDespachoCorreo: Validate valida limites/correo/CRLF y normaliza destinatarios; Reference deriva referencia funcional; Replay verifica contenido; Response/Success/Failure construyen respuestas compatibles. Los helpers Clean/Control/Required/Optional/Address son puros. No realizan SQL ni publicacion.

Canonizacion: conserva contenido de asunto/cuerpos, proceso, referencias, proveedor/tipo, certificado y grupos To/Cc/Bcc. Ordena destinatarios y normaliza direcciones a minusculas. El modo estricto incluye nombres de presentacion; el no estricto solo los ignora, nunca ignora cambios de destinatario o cuerpo. La clave generada usa modo estricto y alias; su ambito persistente es la DB resuelta por ese alias. Usar IdempotencyKey explicita cuando el cliente necesite estabilidad ante cambios de configuracion de catalogos.

MaxRecipients limita el total recibido To+Cc+Bcc antes de deduplicar. To tiene prioridad sobre Cc y Bcc al deduplicar. Con EnablePartialSuccess=false, cualquier destinatario invalido rechaza todo; con true se descartan invalidos si queda al menos un To valido. CRLF/control en cabeceras se rechaza siempre.
