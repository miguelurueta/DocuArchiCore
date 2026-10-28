# Casos de uso y correspondencia con la implementación

Todos los casos utilizan `POST /api/correo/enviar` y `ControladorCorreo.EnviarAsync(SolicitudEnvioCorreoDto?, CancellationToken)`. Actor principal: cliente HTTP autenticado. Actores de apoyo: contexto de claims, persistencia y transporte de cola. No se introduce un endpoint de consulta de estados: ConsultarEstadosAsync existe en el servicio, pero este controlador no lo expone.

## UC-01 Solicitar un nuevo despacho

Precondiciones: autenticación aceptada por ASP.NET; JSON compatible y dentro del límite; claims defaulalias no blanco y emp entero positivo; opciones válidas, catálogos activos y remitente único de esa empresa. Actores de apoyo: IClaimValidationService, ServicioDespachoCorreo, IRepositorioCorreo e IServicioColaCorreo.

Flujo principal:

1. EnviarAsync crea requestId y lee x-request-id; inicia Activity. Rechaza request null y campos con CRLF antes de consultar claims.
2. ValidateClaim<string> obtiene defaulalias y emp; no toma alias ni empresa del cuerpo. Comprueba cancelación y llama SolicitarEnvioAsync(request, alias.Trim(), idEmpresa, ct).
3. ServicioDespachoCorreo.Validate valida límites, controles, contenido y destinatarios; normaliza correos y deduplica globalmente. Si se habilita validación de existencia llama IEmailRecipientExistenceValidator.ValidateAsync; la implementación predeterminada no soporta esa validación.
4. ObtenerProcesoAsync, ObtenerProveedorAsync y ObtenerTipoEnvioAsync comprueban catálogos; aplica radicado para procesos documentales y entidad workflow_tarea/usuarios según proceso. ObtenerRemitentesEmpresaAsync busca remitente activo de emp, con FromEmail opcional como selector; FromName se obtiene de NombreRemitente, no de la entrada.
5. Construye RaEmailOutbox; genera clave `email:empresa:{idEmpresa}:` más SHA256 de la clave suministrada o generada por IIdempotencyKeyFactory.Crear. Consulta ObtenerEnvioPorIdempotenciaAsync.
6. Si no existe, crea MessageId y entidades de reserva/estado. RegistrarDespachoAtomicoAsync valida consistencia y delega a IDapperCrudDispatchTransactionEngine.InsertDispatchAtomicAsync para insertar outbox, idempotencia y estado EN_COLA. No publica antes de confirmar.
7. IServicioColaCorreo.PublicarAsync valida el envelope y delega a IMessageBus.PublishAsync<T>. El servicio cambia su entidad a ENVIANDO y llama ActualizarEstadoOutboxAsync. Si esa respuesta es success=false registra warning y mantiene éxito.
8. El controlador conserva meta.RequestId si ya existe, añade meta.Metadata.xRequestId y retorna 200. Resultado: RespuestaEnvioCorreoDto con identificadores y estado de despacho, sin garantía de entrega.

Alternativas: proveedor/tipo por defecto del proceso; generación de correlación permitida por opciones si se alcanza el servicio con valor vacío; CC/BCC vacíos; validación opcional de buzones. Atención: el DTO declara CorrelationId required y ASP.NET puede rechazar su omisión antes del servicio.

## UC-02 Repetir una solicitud

Actor y precondiciones: los de UC-01, misma empresa y clave idempotente; el servicio vuelve a validar catálogos y remitente antes de resolver el replay. Métodos: ObtenerEnvioPorIdempotenciaAsync, Replay e IIdempotencyKeyFactory.EsEquivalente.

Flujo principal: encuentra registro, compara contenido normalizado y devuelve Success(original, true, ...) sin publicar otra vez. Resultado: HTTP 200, FueIdempotente=true y estado del original (no se fuerza EN_COLA). Alternativa: contenido diferente -> EMAIL_IDEMPOTENCY_CONFLICT -> HTTP 409. Carrera concurrente: si RegistrarDespachoAtomicoAsync devuelve EMAIL_IDEMPOTENCY_DUPLICATE, consulta el ganador y aplica la misma comparación; si no puede recuperarlo termina en EMAIL_REPOSITORY_ERROR -> 503.

## UC-03 Rechazar una solicitud

Actor: cliente; precondición: llega al controlador o al servicio. Flujo: se detiene en la primera validación fallida. Null -> EMAIL_REQUEST_INVALID/400; CRLF -> EMAIL_CRLF_INVALID/400; alias -> EMAIL_ALIAS_REQUIRED/401; empresa -> EMAIL_COMPANY_REQUIRED/401. El servicio puede rechazar campos, contenido, destinatarios, proceso, radicado, entidad, proveedor, tipo, remitente o idempotencia.

Resultado: AppResponses con success=false y MapStatus sobre el primer AppError con Code no blanco. No todos los rechazos funcionales son HTTP 400: EMAIL_PROCESS_NOT_FOUND y EMAIL_SENDER_SELECTION_REQUIRED caen en el valor por defecto 500. Ver tabla exacta en 05-Contratos-Api. Si se rechaza antes del servicio no hay consulta al repositorio; dentro del servicio puede haber lecturas previas. No se afirma que todo rechazo implique ausencia de persistencia (ver UC-04).

## UC-04 Informar fallos técnicos o publicación incierta

Actores de apoyo: repositorio y cola; precondición: solicitud validada. Flujo alternativo: fallo de catálogos/persistencia -> EMAIL_REPOSITORY_ERROR/503. Fallo en la sección de publicación -> EMAIL_QUEUE_PUBLISH_ERROR/503, data con identificadores, meta.Metadata con persisted=true, recoveryRequired=true y publicationOutcome=unknown; el commit anterior permanece.

Una excepción al actualizar outbox después de publicar también entra en ese catch: el error no demuestra que el mensaje no haya llegado al broker. Si la actualización retorna success=false en vez de lanzar excepción, solo registra warning y devuelve éxito. Reintentar con la misma clave puede devolver replay sin republicar; la recuperación es otro componente y no se ejecuta en este endpoint.

Excepción inesperada del servicio -> EMAIL_SERVICE_ERROR/500; del controlador -> EMAIL_CONTROLLER_ERROR/500. Resultado HTTP con mensaje seguro. El controlador registra el objeto Exception en ILogger.LogError; esta revisión no certifica que los sinks eliminen datos sensibles de la excepción.

## UC-05 Propagar cancelación

Actor: cliente o infraestructura que cancela CancellationToken. Participantes: EnviarAsync, SolicitarEnvioAsync, métodos del repositorio y PublicarAsync. Flujo: ThrowIfCancellationRequested o una dependencia lanza OperationCanceledException; servicio y controlador la propagan. Resultado: no hay código HTTP fijo asignado por estos métodos. Si ya hubo commit no hay reversión automática; si ya se publicó el estado puede ser incierto. La traducción final depende del host y queda fuera de esta revisión.

## Fronteras del framework

`[Authorize]`, deserialización, `[ApiController]` y `[RequestSizeLimit(512000)]` actúan antes o alrededor del método. Un 401 de autenticación, un 400 de model binding o un 413 de tamaño no tienen garantizado aquí el envelope AppResponses. No se ejecutaron estas rutas contra un host HTTP en esta revisión.
