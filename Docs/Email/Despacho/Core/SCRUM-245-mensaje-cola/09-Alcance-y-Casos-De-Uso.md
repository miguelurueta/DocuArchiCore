# Alcance, convenciones y casos de uso SCRUM-245

Revisión del código existente al 2026-10-28. La revisión documental no modifica lógica, datos, configuración de ejecución ni credenciales. Se inspeccionaron fuentes antes de actualizar los diagramas; las firmas se contrastan con ensamblados compilados y Roslyn.

## Módulos y repositorios

| Repositorio | Módulo / rutas relativas a su raíz | Alcance |
|---|---|---|
| DocuArchi.Api | `Controllers/Email/Despacho/ControladorCorreo.cs`, `Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs` | Endpoint de despacho y registro del engine. `Program.cs:108` invoca AddEmailDispatchEngine; el resto del arranque no está inventariado. |
| MiApp.Services | `Service/Email/*.cs`, `Service/Email/Queue/*.cs` | Despacho, idempotencia, registro legado, transporte local/Azure, consumidor, recuperación, proveedores y opciones. |
| MiApp.Services | `Service/Seguridad/Autorizacion/CurrentClaim/ClaimValidationService.cs`, `CurrentUserService.cs` | Contratos y lectura de claims usados por el controlador; no revisa emisión ni criptografía del token. |
| MiApp.Repository | `Repositorio/Email/IRepositorioCorreo.cs`, `RepositorioCorreo.cs` y sus partials, `RepositorioCorreoHealthCheck.cs` | Inventario de todos sus miembros declarados. Revisión funcional del despacho, consultas de catálogos/remitentes/idempotencia/estados, registro legado y reservas condicionales. |
| MiApp.Models | `Models/Email/RaEmailOutbox.cs`, `RaEmailIdempotencia.cs`, `RaEmailEstado.cs`, `RaEmailConfiguracionEmpresa.cs`, `RaEmailProceso.cs`, `RaEmailProveedor.cs`, `RaEmailTipoEnvio.cs` | Modelos usados en el flujo revisado. |
| MiApp.Models | `Models/Email/RaEmailEstadoCatalogo.cs`, `RaEmailDlq.cs`, `RaEmailEvidenciaCertificada.cs` | Modelos de frontera de las firmas del repositorio; inventario estructural, sin revisión funcional de sus otros consumidores. |
| MiApp.DTOs | `DTOs/Email/Core/SolicitudEnvioCorreoDto.cs`, `RespuestaEnvioCorreoDto.cs`, `CorreoDestinatarioDto.cs`, `DTOs/Email/Queue/EmailQueueMessageV1.cs` | DTOs HTTP y de cola con propiedades, tipos, nulabilidad y validaciones. |
| MiApp.DTOs | `DTOs/Utilidades/AppResponses.cs`, `DTOs/Errors/AppError.cs` | Contratos de respuesta, meta y error usados por el endpoint. |
| DocuArchiCore | `Docs/Email/Despacho/Core/SCRUM-245-mensaje-cola/`, `tests/EmailRepository.Tests/`, `Tools/documentation-tests/`, `.github/workflows/` | Documentación, validador y CI. No implementa el transporte de la aplicación. |

La lista exhaustiva de tipos y archivos está en [review-scope.json](review-scope.json). [07-Inventario-Tecnico.md](07-Inventario-Tecnico.md) inventaría sus símbolos; [diagram-contract.json](diagram-contract.json) vincula esos símbolos con ocho diagramas requeridos. Los métodos de partials apuntan al archivo que los declara. Un tipo no queda funcionalmente revisado en todos sus usos por aparecer en una firma.

Fuera de revisión funcional: endpoints y DTOs de webhook, evidencias y administración/reproceso DLQ; motor SQL genérico y proveedores de conexión; autenticación global/login; frontend; infraestructura Azure provisionada y sus políticas; comportamiento interno de SDKs. Los métodos relacionados existentes en IRepositorioCorreo/RepositorioCorreo permanecen inventariados, pero su inventario no demuestra revisión de esos casos de uso. No se declara cobertura de todo el sistema de correo.

## Convención explícita de diagramas

| Categoría | Convención | Resolución |
|---|---|---|
| Símbolo de código | ID `code_...`, etiqueta `NombreTipo [code]` | FQN, repositorio y archivo en el manifiesto; comprobación contra metadatos compilados. Los genéricos conservan su nombre de metadatos en la etiqueta; el ID sustituye el acento grave por `_`. |
| Actor o dependencia externa | ID `external_...`, etiqueta y mensajes `[external]` | Usuario, host o SDK/broker. No se resuelve como código de estos repositorios. No se afirma implementar internamente sus métodos. |
| Concepto / decisión / estado | ID `concept_...`, etiqueta o nota `[concept]` | Casos de uso, valores VARCHAR, decisiones, resultados o conciliación operativa. No es una clase ni un método nuevo. |
| Llamada de código | Flecha hacia participante de código y firma exacta, con parámetros nombrados/tipados y retorno | Se valida propietario, nombre, orden, tipos, nulabilidad, genéricos, ref/out y opcionalidad. El manifiesto incluye además identidad CLR con nombres de tipos completos para métodos/constructores, evitando confundir tipos homónimos. `Task<T>` documenta el contrato async; el resultado awaited es T. |
| Relaciones de clase | `..\|>` implementación, `--\|>` herencia, `-->` dependencia directa por constructor | Se contrastan con interfaces, BaseType y parámetros de constructor compilados. Flechas conceptuales de otros diagramas describen flujo y no se presentan como herencia. |

Las notas y resultados `[concept]` explican condiciones implementadas; no permiten omitir una llamada de código identificada como tal. Cada diagrama contiene una tabla de trazabilidad a sus fuentes; las tablas de firmas también incluyen el archivo concreto de cada método. No se ocultan firmas en comentarios Mermaid. Las llamadas a interfaces expresan despacho a la implementación registrada, no una ejecución adicional.

## Casos de uso implementados

Los nombres abreviados de métodos siguientes se corresponden con sus firmas completas y archivos en el inventario y los diagramas. Solo UC-01/02 tienen entrada HTTP en este controlador. Para el resto: verbo HTTP, ruta y autorización HTTP, **No aplica**; son contratos internos, no endpoints inventados.

### UC-01 Solicitar despacho con remitente empresarial

Actor: cliente autenticado. Endpoint: `POST /api/correo/enviar`, `[Authorize]`, `[ApiController]`, límite declarado de 512000 bytes. Entrada SolicitudEnvioCorreoDto; salida AppResponses de RespuestaEnvioCorreoDto.

Precondiciones: claims `defaulalias` y `emp` entero positivo; alias igual al configurado para esta instancia/cola; catálogos y remitente empresarial activos; repositorio disponible. La empresa procede del token, nunca del cuerpo.

Flujo principal:

1. ControladorCorreo.EnviarAsync rechaza request nulo e inyección CR/LF en los campos de cabecera comprobados; lee ambos claims con IClaimValidationService.ValidateClaim<T>.
2. ServicioDespachoCorreo.SolicitarEnvioAsync valida empresa, opciones, alias, contenido, referencias y To/Cc/Bcc completos. Normaliza y deduplica direcciones; un inválido rechaza todo. Los límites y propiedades están en el inventario.
3. Consulta proceso, proveedor y tipo; aplica radicado y entidad según proceso. Consulta hasta dos remitentes por empresa activa y selector opcional. Exige uno y copia FromEmail/FromName desde configuración.
4. Calcula clave de empresa y consulta replay (UC-02). Para solicitud nueva, RepositorioCorreo.RegistrarDespachoAtomicoAsync valida y confirma Outbox, reserva y estado EN_COLA en una transacción.
5. Tras commit invoca ServicioColaCorreo.PublicarAsync (UC-03); confirma PUBLICADO con comparación condicional de estado/intento. No sobrescribe una transición posterior del consumidor.
6. Responde HTTP 200. Por compatibilidad, la respuesta inicial contiene ENVIANDO; no prueba que el proveedor haya recibido el correo ni que el destinatario lo haya recibido.

Alternativas y errores:

| Condición | Resultado real |
|---|---|
| Request nulo, CRLF, opciones/alias/contenido/destinatarios inválidos, requisitos incumplidos | 400 por códigos INVALID/REQUIRED; rechazo antes de guardar/publicar. Claims ausentes o empresa inválida: 401. |
| Existencia de buzón habilitada | Llama IEmailRecipientExistenceValidator.ValidateAsync. Implementación predeterminada no soportada: 503 EMAIL_RECIPIENT_VALIDATION_UNAVAILABLE. Dirección inexistente reportada: 400 EMAIL_RECIPIENT_NOT_FOUND. No consulta directorio por defecto. |
| Ningún remitente activo / configuración inválida | 409 EMAIL_SENDER_NOT_CONFIGURED / EMAIL_SENDER_CONFIGURATION_INVALID. Varios sin selección: 400 EMAIL_SENDER_SELECTION_REQUIRED. |
| Proceso inexistente | EMAIL_PROCESS_NOT_FOUND; MapStatus actual lo deja en **500**, no 404. Se documenta el comportamiento existente. |
| Error de repositorio o commit no confirmado | 503 EMAIL_REPOSITORY_ERROR; no se publica. Duplicado transaccional consulta al ganador y aplica UC-02. |
| Excepción al publicar tras commit | 503 EMAIL_QUEUE_PUBLISH_ERROR, con data e indicadores persisted/recoveryRequired/publicationOutcome unknown. El correo puede haber quedado publicado; requiere recuperación controlada. |
| Publicó pero no confirmó PUBLICADO | Log de advertencia; respuesta exitosa conservada. La recuperación y las reservas condicionales gestionan el estado persistido. |
| Cancelación | OperationCanceledException se propaga; no se promete un HTTP específico. Puede existir commit previo. |
| Excepción no prevista | EMAIL_SERVICE_ERROR o EMAIL_CONTROLLER_ERROR; 500. |

Fuentes: ControladorCorreo.cs, ServicioDespachoCorreo.cs, RepositorioCorreo.Despacho.cs y RepositorioCorreo.Remitentes.cs. Diagrama: [02-Secuencia](Diagramas/02-Secuencia.md).

### UC-02 Repetir una solicitud o detectar conflicto

Actor: cliente autenticado o llamador interno; entrada HTTP compartida con UC-01. Precondición: solicitud válida y remitente resuelto antes de consultar reserva. ServicioDespachoCorreo genera `email:empresa:<id>:<SHA256(clave)>`; una llamada interna sin clave usa IdempotencyKeyFactory.Crear. La API sigue requiriendo IdempotencyKey por DataAnnotations.

Flujo: ObtenerEnvioPorIdempotenciaAsync recupera el original; IdempotencyKeyFactory.EsEquivalente compara contenido canónico; devuelve original con FueIdempotente=true, sin persistir ni publicar. La correlación y timestamps generados no forman parte de la equivalencia. Estricto compara también nombres del remitente/destinatarios; ambos modos comparan contenido de entrega.

Alternativas: contenido/remitente cambiado produce 409 EMAIL_IDEMPOTENCY_CONFLICT. En carrera por clave, el perdedor de RegistrarDespachoAtomicoAsync consulta al ganador y vuelve a comparar; fallo de consulta/orfandad se informa como error de repositorio en este servicio. No migra claves históricas sin prefijo de empresa. Una configuración actual inválida puede impedir llegar al replay porque el remitente se resuelve primero.

Resultado: un replay equivalente no republica. No demuestra idempotencia remota del proveedor ni exactly-once. Fuentes: ServicioDespachoCorreo.cs, IdempotencyKeyFactory.cs, RepositorioCorreo.Transactions.cs. Diagrama: [02-Secuencia](Diagramas/02-Secuencia.md).

### UC-03 Publicar una referencia al Outbox

Actor: servicio de despacho o recuperación. Precondición del flujo: commit previo; el publicador solo comprueba IdEmailOutbox positivo e IDs no vacíos, no consulta SQL para demostrarlo.

Flujo: ServicioColaCorreo.PublicarAsync valida/cancela y llama IMessageBus.PublishAsync<T>. Con Azure, AzureServiceBusMessageBus serializa V1, fija MessageId, CorrelationId, Subject=email-dispatch y propiedades providerCode/idEmailOutbox, y llama al SDK. Con modo local, MessageBus guarda en ConcurrentDictionary por MessageId.

Alternativas: null/IDs inválidos producen excepciones; Azure exige V1; duplicado local falla; cancelación y errores de transporte se propagan. AckAsync/NackAsync del publicador Azure lanzan NotSupportedException: el settlement lo hace el consumidor con el lock. MessageBus.AckAsync elimina en memoria y NackAsync no realiza trabajo. No hay consumidor durable en modo local.

Resultado: solicitud de publicación completada, sin prueba de entrega de correo. V1 no lleva alias, remitente ni cuerpo; una base configurada por cola/instancia. Fuentes: ServicioColaCorreo.cs, MessageBus.cs, AzureServiceBusMessageBus.cs, EmailQueueMessageV1.cs.

### UC-04 Consumir, persistir y aplicar settlement

Actores: broker Azure y Worker. Precondiciones: Azure habilitado, configuración válida, Send/Listen según proceso, Outbox recuperable en la base configurada. No hay autorización HTTP en este contrato interno.

Flujo: AzureServiceBusEmailConsumer.ProcessMessageAsync deserializa y verifica IDs del sobre. IProcesadorMensajeCorreo.ProcesarAsync, implementado por ProcesadorMensajeCorreo, comprueba ID en rango INT, identidad/proveedor y estado del Outbox. Gana reserva ENVIANDO incrementando Intento mediante ActualizarEstadoOutboxCondicionalAsync; resuelve proveedor y ejecuta UC-06. Solo un éxito con ENVIADO persistido habilita Complete. Una reentrega ya ENVIADO permite Complete sin reenviar.

Alternativas:

| Condición | Decisión |
|---|---|
| JSON inválido, IDs del sobre distintos, ID fuera de rango, identidad/proveedor distinto del Outbox | DLQ explícita, sin enviar. |
| Outbox no encontrado/fallo consulta, reserva perdida, ENVIANDO existente | Abandon; no envía. |
| ENVIO_INCIERTO, FALLIDO o estado no enviable | DLQ / revisión manual. |
| Rechazo del proveedor | REINTENTO antes del umbral; FALLIDO al agotar según DeliveryCount >= MaxRetries. DLQ solo tras confirmar persistencia del fallo agotado. |
| Proveedor aceptó pero no confirmó escritura | Intenta ENVIO_INCIERTO; sin ACK. Si DB sigue caída puede quedar ENVIANDO hasta vencer. |
| Excepción del proveedor distinta de cancelación solicitada | Intenta ENVIO_INCIERTO; DLQ solo si pudo persistirlo. |
| Excepción de procesamiento no prevista | consumer_failed; sin ACK, aplica Abandon tras espera. |
| Cancelación solicitada | Se propaga. Un error de settlement se propaga sin intentar un segundo settlement en el catch. |

Resultado: Complete, DeadLetter o Task.Delay fijo + Abandon. El `PrefetchCount` configurado se usa como MaxConcurrentCalls, mientras el prefetch real del SDK es cero. No hay heartbeat de reserva implementado. La DLQ es la subcola estándar del broker, no una tabla escrita automáticamente por este consumidor. Fuentes: AzureServiceBusEmailConsumer.cs, ProcesadorMensajeCorreo.cs, RepositorioCorreo.OutboxRecovery.cs. Diagramas: [05-Flujo-Tecnico-Completo](Diagramas/05-Flujo-Tecnico-Completo.md), [03-Estados](Diagramas/03-Estados.md).

### UC-05 Recuperar publicación pendiente o poner envío incierto en cuarentena

Actor: EmailOutboxRecoveryWorker o llamador interno autorizado operativamente. Precondiciones: alias configurado, vencimiento >=60 segundos, repositorio y cola disponibles. No existe endpoint público de recuperación en este alcance.

Flujo: Worker abre scope y llama EmailOutboxRecoveryService.RecuperarAsync. El repositorio consulta EN_COLA, REINTENTO, PUBLICANDO y ENVIANDO en páginas por estado, combina, ordena por CreatedAt y limita. El servicio omite registros con LastAttemptAt (o CreatedAt) más reciente que el vencimiento. Copia y reserva por estado/intento anterior. Para EN_COLA/REINTENTO/PUBLICANDO vencido: incrementa intento, guarda PUBLICANDO, publica IDs originales y confirma PUBLICADO condicionalmente. Aumenta el contador solo si la última escritura se confirma.

Alternativas: error de consulta devuelve cero; competidor que pierde reserva no publica. ENVIANDO vencido incrementa versión y guarda ENVIO_INCIERTO, sin republicar. Excepción de publicación intenta REINTENTO; cancelación solicitada se propaga. Un fallo final de actualización deja registro de advertencia; no se afirma que esa publicación no haya ocurrido. El Worker registra errores y repite tras RecoveryIntervalSeconds.

Resultado: pendientes recuperados o cuarentena; una versión tardía del proveedor no puede sobrescribir la nueva reserva. PUBLICADO no se consulta para recuperación. No se proporciona endpoint de conciliación/reenvío. Fuentes: EmailOutboxRecoveryWorker.cs, EmailOutboxRecoveryService.cs, RepositorioCorreo.OutboxRecovery.cs. Diagrama: [06-Recuperacion](Diagramas/06-Recuperacion.md).

### UC-06 Resolver proveedor y construir solicitud de envío

Actor: ProcesadorMensajeCorreo. Precondiciones: Outbox reservado. EmailProviderResolver.Resolve selecciona por ProviderCode sin distinguir mayúsculas. Código desconocido lanza InvalidOperationException, que el procesador trata como resultado externo desconocido.

ACS: AzureCommunicationServicesEmailProvider.SendAsync comprueba cancelación y credenciales (ConnectionString o Endpoint+AccessKey), valida FromEmail persistido sin fallback global y valida todos los destinatarios JSON. Acepta arrays de strings u objetos Email/email; To debe contener direcciones. Construye EmailMessage con FromEmail, Subject, HtmlBody y TextBody; llama SendAsync del SDK con WaitUntil.Started y devuelve operación aceptada. No usa FromName ni Name de destinatarios en la construcción actual del mensaje; su persistencia no demuestra uso por ACS.

Alternativas: configuración ausente, remitente inválido/con control, JSON/dirección inválida o To vacío devuelven EmailProviderResult.Success=false con código de adapter. Excepciones SDK se propagan al procesador. El código del adapter no se conserva necesariamente en ErrorCode del Outbox: el handler registra EMAIL_PROVIDER_REJECTED para un rechazo.

Certimail: CertimailEmailProvider.SendAsync devuelve Success=false/CERTIMAIL_INTEGRATION_BLOCKED sin llamar a red. El adapter registrado no constituye una integración certificada implementada.

Resultado: aceptación o rechazo, sin demostrar entrega final ni idempotencia remota. Fuentes: IEmailProvider.cs, CertimailEmailProvider.cs, AzureCommunicationServicesEmailProvider.cs. Diagrama: [07-Proveedores](Diagramas/07-Proveedores.md).

### UC-07 Consultar estados internamente

Actor: llamador interno de IServiceDespachoCorreo. Precondiciones: messageId no vacío max80 y alias no vacío max120, sin control. ServicioDespachoCorreo.ConsultarEstadosAsync llama ObtenerEstadosPorMessageIdAsync y devuelve AppResponses de IReadOnlyList de RaEmailEstado; sin filas devuelve lista vacía.

Alternativas: validación EMAIL_REQUEST_INVALID; fallo de consulta/excepción EMAIL_REPOSITORY_ERROR; cancelación propagada. Este método no aplica la comparación de alias configurado usada por SolicitarEnvioAsync/RecuperarAsync. No existe GET de estados ni verificación empresarial adicional en este método. El llamador debe proveer el contexto permitido. Consultar ra_email_estado no implica que el consumidor haya insertado allí cada transición: el handler actual actualiza el Outbox.

Resultado: estados registrados consultados, no estado remoto actualizado del proveedor. Fuentes: IServiceDespachoCorreo.cs, ServicioDespachoCorreo.cs, RepositorioCorreo.cs.

### UC-08 Registrar envío mediante servicio legado

Actor: llamador interno de IServicioCorreo. Precondiciones: alias, clave explícita max180, referencias, remitente en request, destinatarios, asunto y cuerpo válidos.

Flujo: ServicioCorreo.RegistrarEnvioAsync consulta reserva, catálogos y confirma Outbox + reserva mediante RegistrarEnvioAtomicoAsync; devuelve EN_COLA. Replay recupera el original. Un duplicado concurrente consulta ganador después del rollback.

Alternativas: códigos EMAIL_REQUEST_REQUIRED, EMAIL_REPOSITORY_DB_ALIAS_REQUIRED, EMAIL_IDEMPOTENCY_KEY_REQUIRED/TOO_LONG, EMAIL_REQUEST_INVALID, errores de catálogo, EMAIL_IDEMPOTENCY_ORPHAN o EMAIL_SERVICE_FAILED; cancelación se propaga.

Resultado: registro sin publicar. No aplica selección empresarial, prefijo por empresa, comparación de contenido del replay ni restricción de alias de ServicioDespachoCorreo. Está registrado por DI; no es el endpoint HTTP de UC-01 y no debe atribuírsele ese contrato. Fuentes: ServicioCorreo.cs, RepositorioCorreo.Transactions.cs.

### UC-09 Comprobar configuración o disponibilidad de repositorio

Actor: llamador interno / infraestructura de health. QueueHealthCheck.CheckHealthAsync verifica bus/opciones y EmailQueueOptions.IsValid; no hace I/O de broker. RepositorioCorreoHealthCheck.CheckAsync llama ObtenerProveedorAsync con AZURE_ACS y refleja response.success; no requiere response.data presente para reportar éxito.

Alternativas: opciones inválidas devuelven Unhealthy; fallo de consulta devuelve respuesta no exitosa; cancelación se propaga. Resultado: validación local o éxito de consulta. No se halló endpoint de health ni registro de QueueHealthCheck en el engine revisado; RepositorioCorreoHealthCheck sí se registra como servicio scoped. No se documenta una URL de salud inexistente.

### UC-10 Configurar transporte y ejecutar Workers

Actor: host .NET. Program invoca EmailServiceCollectionExtensions.AddEmailDispatchEngine. El módulo registra repositorio, cola, handler, recovery, proveedores, resolver y servicios. Los proveedores se agregan con TryAddEnumerable. UseAzureServiceBus selecciona MessageBus + NoOp o AzureServiceBusMessageBus + AzureServiceBusEmailConsumer y dos hosted services. Las opciones del broker se validan al arranque según la condición del código. EnableDispatchService agrega AddEmailDispatchService y validación de EmailDispatchOptions; **no** es un interruptor que quite el servicio previamente registrado.

Flujo: EmailDispatchWorkerHostedService.ExecuteAsync crea scope y ejecuta IConsumidorMensajes.ConsumirAsync; ante fallo espera 10s y reinicia. El consumidor inicia/espera/detiene el processor; DisposeAsync libera processor y cliente. El Worker de recuperación crea su propio scope e intervalo. Todos reciben el snapshot IOptions de DefaultDbAlias; no existe enrutamiento multibase en V1.

Alternativas: configuración inválida impide arranque/creación; modo local no inicia estos hosted services; cancelación termina los ciclos. No cambiar de alias con mensajes pendientes. Antes de activar Workers deben disponerse explícitamente tres EN_COLA históricos ya inventariados; esta revisión no los modifica.

Resultado: composición de componentes, sin afirmar despliegue ni operación remota aprobados. Diagrama: [08-Configuracion](Diagramas/08-Configuracion.md).

## Límites de validación y pendientes

La prueba documental valida existencia, sintaxis y correspondencia estructural de las referencias. **No demuestra por sí sola fidelidad completa del comportamiento, cobertura de todos los casos de uso, corrección de las condiciones ni comportamiento externo de Azure.** El análisis manual y las pruebas funcionales aportan evidencia complementaria con su alcance específico.

Pendientes/no verificados: entrega real ACS y autorización del dominio/remitente; contrato e integración real Certimail; idempotencia remota; heartbeat/exactly-once; endpoints externos al alcance; CI remota sobre commits finales. El E2E HTTP de segunda empresa fue excluido expresamente por el usuario, no ejecutado y no bloqueante para este cierre. No se vuelve a presentar como requisito pendiente.

Los informes históricos conservan sus hallazgos y fecha; [10-Revision-Final-2026-10-28.md](10-Revision-Final-2026-10-28.md) contiene su resolución posterior. Esta revisión documental no aprueba publicación, despliegue ni cierre Jira. Resultados reproducibles y evidencia: [11-Validacion-Documental.md](11-Validacion-Documental.md).

## Esquema textual posterior del recorrido HTTP

[05-Flujo-Tecnico-Completo.txt](Diagramas/05-Flujo-Tecnico-Completo.txt) representa las decisiones del endpoint con cajas y flechas, el orden real de validaciones, filtros, transacción, replay, publicación y respuesta. No existe bifurcación por rol en esta operación. Identifica aparte la continuación asíncrona y los rechazos del host cuyo cuerpo/configuración no se verificaron.

Para ese esquema se inspeccionaron adicionalmente `MiApp.Repository/Repositorio/DataAccess/DapperCrudEngine.Despacho.cs` y `DapperCrudEngine.Transactions.cs`, solo para la transacción invocada por RegistrarDespachoAtomicoAsync. Sus condiciones MySQL/InnoDB/UNIQUE, rollback y códigos internos se documentan sin atribuir esos números directamente al HTTP. El resto del motor sigue fuera de revisión funcional y estas dos fuentes no amplían el inventario estructural de 61 tipos.


Integracion de publicacion sobre main (2026-10-28): se preservan la sobrecarga obsoleta sin empresa (rechazada con empresa cero), el parametro opcional ct y EMAIL_COMPANY_REQUIRED como codigo publico existente. El motor transaccional es DapperCrudEngine.Dispatch.cs de main; los informes de la revision local previa conservan su snapshot historico. Inventario vigente: 61 tipos / 598 simbolos. Ver 12-Publicacion.md para el estado real de PR, CI y revision ERR-01..ERR-08.
