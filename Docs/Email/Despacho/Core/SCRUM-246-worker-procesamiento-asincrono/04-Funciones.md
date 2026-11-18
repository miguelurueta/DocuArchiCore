# Funciones y casos de uso de Email

Alcance: [43-Revision-Arquitectura-Email.md](43-Revision-Arquitectura-Email.md). Firmas, sobrecargas, DTOs, clases e interfaces: [07-Inventario-Email-Completo.md](07-Inventario-Email-Completo.md). Este cat?logo describe entradas HTTP y capacidades internas existentes; no convierte m?todos en endpoints. Tipos/retornos exactos y archivos aparecen en las tablas de trazabilidad de cada diagrama.

## UC01 ? Solicitar env?o HTTP

Actor: cliente con JWT. Endpoint: POST `/api/correo/enviar`. Precondiciones: autenticaci?n, claims alias/empresa v?lidos, opciones y cat?logos disponibles. Principal: `ControladorCorreo.EnviarAsync` ? `ServicioDespachoCorreo.SolicitarEnvioAsync` valida solicitud ? consulta cat?logos y remitente ? valida idempotencia ? `IRepositorioCorreo.RegistrarDespachoConAdjuntosAtomicoAsync` confirma Outbox/reserva/estado y adjuntos ? `IServicioColaCorreo.PublicarAsync` publica V1 ? intenta CAS a PUBLICADO. Resultado: AppResponses de solicitud aceptada, con ENVIANDO en el DTO por compatibilidad; no equivale a entrega.

Alternativos: replay en UC02, origen/remitente en UC03 y adjuntos en UC05. Errores: body nulo/CRLF/validaci?n 400; claims propios inv?lidos 401; configuraci?n de remitente 409 en c?digos mapeados; repositorio/cola 503; fallo inesperado 500. APIController/Authorize pueden responder antes del m?todo. Si la publicaci?n lanza excepci?n despu?s del registro, devuelve datos persistidos con recoveryRequired y publicationOutcome=unknown; no deshace el Outbox ni promete reenv?o inmediato. Secuencia: 06.

## UC02 ? Repetir solicitud y detectar conflicto

Actor: cliente o productor del servicio de despacho. Endpoint: el de UC01, no otro. Precondiciones: misma empresa y clave transformada por el servicio; solicitud v?lida y remitente resuelto. Principal: `ObtenerEnvioPorIdempotenciaAsync` recupera original; `IdempotencyKeyFactory.EsEquivalente` compara contenido/manifiesto; `Replay` devuelve original sin nueva publicaci?n. Resultado: FueIdempotente=true.

Alternativo: duplicado de carrera al registrar; se relee ganador en una nueva consulta y se compara. Error: contenido diferente produce EMAIL_IDEMPOTENCY_CONFLICT/409; reserva sin ganador recuperable se informa como error de repositorio. No se considera nueva entrega ni se omite el manifiesto. M?todos: `ServicioDespachoCorreo.SolicitarEnvioAsync`, `Replay`, `IdempotencyKeyFactory.Crear/EsEquivalente`; secuencia 06.

## UC03 ? Resolver alias de origen y remitente de empresa

Actor: usuario autenticado. Endpoint: UC01. Precondiciones: claim defaulalias y emp; WF solo si est? expresamente admitido. Principal: `EmailDispatchOptions.IsValid` y `ServicioDespachoCorreo.SolicitarEnvioAsync` comprueban origen; si es admitido y distinto del destino, usan DefaultDbAlias para persistencia; `ObtenerRemitentesEmpresaAsync` consulta por empresa/estado y selector opcional FromEmail; exactamente un remitente v?lido determina FromEmail/FromName persistidos.

Alternativos: alias destino directo conserva la ruta anterior; origen WF admitido conserva WF en el contexto de adjuntos y distingue origen en idempotencia. Errores: alias no admitido EMAIL_DATABASE_ALIAS_INVALID; empresa inv?lida; ning?n remitente EMAIL_SENDER_NOT_CONFIGURED; dos candidatos EMAIL_SENDER_SELECTION_REQUIRED; remitente inconsistente EMAIL_SENDER_CONFIGURATION_INVALID. El selector ambiguo no tiene mapeo especial 409 en MapStatus; coincide con REQUIRED y produce 400: se documenta el comportamiento, sin corregir l?gica. Resultado: destino/configuraci?n verificados o rechazo antes de persistir; secuencia 06.

## UC04 ? Preparar adjunto interno

Actor: productor interno confiable, no un endpoint p?blico. Precondiciones: adjuntos habilitados, volumen existente, contexto positivo/completo, fuente autorizadora y esc?ner. Principal: `FileEmailAttachmentStore.PrepareAsync` valida pol?tica ? `IEmailAttachmentSource.OpenAuthorizedAsync` abre fuente autorizada ? copia .bin con l?mite/SHA256 ? `IEmailAttachmentScanner.IsSafeAsync` analiza ? valida manifiesto y escribe .json ? devuelve referencia opaca.

Alternativos: ClamAv usa ClamD local; los defaults Denied no abren documentos ni admiten contenido. Errores: nombre/MIME/contexto/l?mite, malware, antivirus no disponible, almacenamiento o cancelaci?n. Se intenta limpiar ?nicamente los archivos nuevos de esta preparaci?n fallida. Resultado: referencia preparada o excepci?n, sin insertar a?n el Outbox. Integraci?n autorizadora con gabinete/tr?mite: diferida; no se inventa como existente. Secuencia 07.

## UC05 ? Solicitar env?o con referencias de adjuntos

Actor: cliente/servicio que ya tiene referencias preparadas. Endpoint: UC01. Precondiciones: lista no nula, pol?tica Enabled, proveedor AZURE_ACS, referencias ?nicas y contexto autenticado coincidente. Principal: `HttpEmailAttachmentContextAccessor.Get` resuelve empresa/usuario/alias origen; `IEmailAttachmentStore.DescribeAsync` compara contexto, metadatos y archivos; `EmailAttachmentManifest.Validate/Hash` valida conjunto; el servicio persiste filas de adjuntos y huella junto con el despacho.

Alternativos: lista vac?a conserva env?o sin archivos; replay exige mismo manifiesto. Errores: flags deshabilitados, fuente/proveedor no disponibles, acceso cruzado entre empresa/usuario/origen, referencia inv?lida, archivo ausente o hash alterado. Resultado: todas las referencias aceptadas como conjunto o rechazo sin nueva publicaci?n. No acepta ruta f?sica/URL y no sube archivos por esta API. Secuencias 06/07.

## UC06 ? Consumir y enviar sin adjuntos

Actor: broker/hosted Worker. Endpoint: No aplica. Precondiciones: UseAzureServiceBus, configuraci?n v?lida y sobre V1 consistente. Principal: `AzureServiceBusEmailConsumer.ConsumirAsync/ProcessMessageAsync` recibe bajo lock y crea scope ? `ProcesadorMensajeCorreo.ProcesarAsync` lee Outbox, coteja IDs/proveedor y reclama CAS ? `IEmailProviderResolver.Resolve` ? `IEmailProvider.SendAsync` ? CAS a ENVIADO ? ResultadoMensajeCorreo.Confirmar=true ? consumidor Complete.

Alternativos: ENVIADO confirma sin repetir proveedor; estado en vuelo o CAS perdido no env?a; presupuesto agotado intenta FALLIDO. Errores: lectura fallida/ausencia, estado no enviable, mismatch o proveedor no disponible. Resultado: aceptaci?n persistida o decisi?n de reintento/DLQ, nunca HTTP. ACS usa aceptaci?n inicial, no entrega final. Secuencia 02.

## UC07 ? Enviar todos los adjuntos persistidos

Actor: procesador del Worker. Endpoint: No aplica. Precondiciones: UC06 y manifiesto persistido v?lido. Principal: `ObtenerAdjuntosAsync` ? comprobar pertenencia, cantidad y hash del conjunto ? `EmailAttachmentManifest.Validate` ? `ReadVerifiedAsync` para todos los archivos en orden ? `IEmailAttachmentProvider.SendWithAttachmentsAsync` en ACS ? persistencia/settlement de UC06.

Alternativos: sin manifiesto entra a SendAsync; llamada legacy ACS con adjuntos pendientes devuelve fallo permanente para evitar omisi?n silenciosa. Errores: faltantes, integridad, l?mites, opciones deshabilitadas o proveedor sin interfaz: preparaci?n falla y no se llama al proveedor. Resultado: conjunto completo enviado a ACS o fallo; jam?s omisi?n parcial de archivos. Secuencia 02.

## UC08 ? Tratar rechazo confirmado y reintentar

Actor: procesador/broker. Endpoint: No aplica. Precondiciones: CAS ENVIANDO obtenido y rechazo conocido o fallo de preparaci?n antes del proveedor. Principal: `ProcesadorMensajeCorreo.ProcesarAsync` determina permanencia/presupuestos; persiste REINTENTO o FALLIDO mediante CAS; devuelve EnviarDlq solo si se confirm? el estado terminal requerido. El consumidor aplica delay configurado y Abandon cuando corresponde.

Alternativos: preparaci?n transitoria puede reintentarse sin incertidumbre porque no hubo llamada externa; agotamiento de entregas/versiones termina. Error: CAS no confirmado no permite confirmar ni forzar settlement terminal que depend?a de esa escritura. Resultado: decisi?n controlada, con Intento como versi?n durable, no conteo exacto de env?os. Secuencias 02/08.

## UC09 ? Aislar resultado incierto

Actor: procesador o recuperador. Endpoint: No aplica. Precondiciones: llamada al proveedor con posible aceptaci?n, persistencia de ?xito no confirmada o ENVIANDO vencido. Principal: `EmailProviderFailureDiagnostic.FromException` conserva diagn?stico controlado; procesador intenta persistir ENVIO_INCIERTO con CAS; recuperaci?n tambi?n convierte ENVIANDO vencido a ENVIO_INCIERTO sin republicar.

Alternativos: ?xito de escritura incierta permite decisi?n terminal para revisi?n; escritura no confirmada conserva cautela. Cancelaci?n solicitada se propaga y puede dejar ENVIANDO para posterior recuperaci?n conservadora. Resultado: revisi?n/conciliaci?n manual, sin reenv?o autom?tico. No hay endpoint de conciliaci?n implementado aqu?. Secuencias 02/08.

## UC10 ? Rechazar sobre inv?lido y resolver settlement

Actor: consumidor de Service Bus. Endpoint: No aplica. Precondiciones: callback del SDK con lock. Principal: `ProcessMessageAsync` verifica JSON y MessageId/CorrelationId; procesador coteja Outbox/proveedor; ResultadoMensajeCorreo decide Complete, DeadLetter o Abandon. El settlement se ejecuta fuera del catch de procesamiento.

Alternativos: payload inv?lido/mismatch se deriva a DLQ; contenci?n/lectura/ausencia agotan presupuesto de entrega; ENVIADO es replay seguro. Errores: fallo del settlement se propaga; no se intenta un segundo settlement. Resultado: decisi?n del broker, no inserci?n autom?tica en tabla ra_email_dlq por este consumidor. Los m?todos Ack/Nack del publicador Azure no se usan. Secuencia 02.

## UC11 ? Recuperar publicaciones pendientes

Actor: `EmailOutboxRecoveryWorker` peri?dico. Endpoint: No aplica. Precondiciones: alias configurado coincidente, opciones v?lidas, antig?edad m?nima y lectura de candidatos. Principal: `EmailOutboxRecoveryService.RecuperarAsync` obtiene EN_COLA/REINTENTO/PUBLICANDO/ENVIANDO; comprueba antig?edad; copia la entidad; reclama por CAS; publica recuperables y persiste PUBLICADO; retorna cantidad confirmada.

Alternativos: CAS perdido no publica; REINTENTO agotado pasa a FALLIDO; ENVIANDO vencido va a ENVIO_INCIERTO sin publicar. Error: publicaci?n fallida intenta REINTENTO con EMAIL_QUEUE_RECOVERY_ERROR; lectura fallida devuelve cero; cancelaci?n se propaga. Resultado: publicaciones recuperadas sin prometer entrega final; secuencia 08.

## UC12 ? Ejecutar y detener los hosted services

Actor: host de API. Endpoint: No aplica. Precondiciones: rama Azure registrada en DI. Principal: `EmailDispatchWorkerHostedService.ExecuteAsync` mantiene scope y consume; `AzureServiceBusEmailConsumer.ConsumirAsync` arranca processor, marca estado, espera cancelaci?n y detiene con timeout; DisposeAsync libera processor/client. RecoveryWorker crea scopes por iteraci?n y espera intervalo.

Alternativos: false registra NoOp y no hosted workers Azure; fallos de recuperaci?n se registran de forma controlada y permiten siguiente iteraci?n. Errores: configuraci?n inv?lida falla construcci?n/arranque; deadlines y cancelaci?n cortan tareas. Resultado: ciclo ligado al proceso anfitri?n, no Windows Service/IIS permanente creado por esta revisi?n. M?todos y constructores exactos en inventario.

## UC13 ? Consultar salud pasiva del Worker

Actor: infraestructura de health checks. Endpoint: No aplica como ruta nueva de Email; registro `email-worker`. Precondiciones: health check resuelto por DI. Principal: `EmailWorkerHealthCheck.CheckHealthAsync` valida opciones/estado y consulta proveedor AZURE_ACS en repositorio con timeout de cinco segundos. Resultado Healthy/Unhealthy.

Alternativos: broker deshabilitado informa Healthy/disabled; consumidor no running informa Unhealthy. Errores: lectura o timeout da Unhealthy, cancelaci?n del caller se propaga. No env?a correo ni comprueba disponibilidad real de broker/proveedor; no se afirma un sondeo Azure por este health check.

## UC14 ? Registrar env?o mediante servicio legado

Actor: consumidor interno de `IServicioCorreo`. Endpoint: No aplica. Precondiciones: solicitud v?lida con clave y alias. Principal: `ServicioCorreo.RegistrarEnvioAsync` valida y consulta idempotencia/cat?logos; `RegistrarEnvioAtomicoAsync` registra Outbox/reserva; devuelve original en replay. Resultado: registro pendiente EN_COLA.

Alternativos: duplicado concurrente relee ganador. Errores: clave/solicitud/cat?logos o transacci?n inv?lidos; cancelaci?n se propaga. No es el servicio inyectado al controlador actual y no publica por s? mismo en la cola ni aplica el circuito ampliado de adjuntos/empresa del despacho actual. No se presenta como equivalente a UC01.

## UC15 ? Acceder a trazabilidad, DLQ y evidencia por repositorio

Actor: consumidores internos de `IRepositorioCorreo`. Endpoint: No aplica. Precondiciones: alias, filtros/entidades y paginaci?n v?lidos. Principal: m?todos Obtener/Listar/Registrar/Actualizar de `RepositorioCorreo` consultan o escriben Outbox, estados, reservas, DLQ y evidencias mediante QueryOptions y motor Dapper. Resultado: AppResponses con datos o error controlado; cada firma se enumera en el inventario.

Alternativos: resultados vac?os y p?ginas limitadas; consultas por radicado, entidad, MessageId, CorrelationId y referencia funcional. Errores: validaci?n, alias, entidad, esquema o persistencia. Esta capacidad no prueba recepci?n de webhook, descarga de evidencia de Certimail ni reproceso p?blico de DLQ: no existen esos endpoints/servicios conectados en el alcance.

## UC16 ? Publicar en broker local provisional

Actor: productor con IMessageBus cuando UseAzureServiceBus=false. Endpoint: UC01 puede resolver esta rama por DI. Precondiciones: MessageId ?nico y mensaje no nulo. Principal: `MessageBus.PublishAsync<T>` conserva objeto en ConcurrentDictionary; Ack elimina y Nack no confirma nada adicional. Resultado: almacenamiento en memoria del proceso.

Alternativos: NoOpConsumidorMensajes no consume. Errores: MessageId ausente/duplicado y cancelaci?n. No es transporte durable ni ejecuci?n real del env?o; reiniciar proceso pierde el contenido de ese diccionario. Diagrama 09.

## UC17 ? Rechazar integraci?n Certimail pendiente

Actor: procesador que resuelve proveedor CERTIMAIL. Endpoint: No aplica adicional; selecci?n procede del despacho/cat?logo. Precondiciones: tipo/proveedor admitidos por cat?logos. Principal: `EmailProviderResolver.Resolve` devuelve `CertimailEmailProvider`; `SendAsync` devuelve Success=false y PermanentFailure=true, c?digo CERTIMAIL_INTEGRATION_BLOCKED. Resultado: rechazo controlado; no hay llamada al servicio Certimail.

Alternativos: ACS es la implementaci?n externa operativa; con adjuntos el servicio de despacho solo admite AZURE_ACS. Error: proveedor desconocido lanza EMAIL_PROVIDER_UNAVAILABLE. En el procesador el rechazo de proveedor se proyecta como EMAIL_PROVIDER_REJECTED, no como certificaci?n ni entrega. Diagrama 04/09.

## Correspondencia con el cat?logo anterior

CU1 ? UC06/07; CU2 ? UC10; CU3 de recuperaci?n ? UC11; cancelaci?n/apagado ? UC12. Los casos actuales separan expl?citamente rutas HTTP, internas y capacidades no conectadas. La enumeraci?n es el resultado de la revisi?n dentro del alcance, no una prueba matem?tica de exhaustividad conductual.
