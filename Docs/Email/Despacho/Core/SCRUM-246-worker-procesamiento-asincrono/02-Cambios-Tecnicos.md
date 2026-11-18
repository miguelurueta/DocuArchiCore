# Cambios técnicos del Worker

> Estado documental 2026-11-18: este documento conserva la evidencia y condiciones de su etapa. Arquitectura vigente: [43-Revision-Arquitectura-Email.md](43-Revision-Arquitectura-Email.md); prueba documental actual: [44-Prueba-Automatica-Documentacion.md](44-Prueba-Automatica-Documentacion.md). La operaci?n local manual y sus l?mites se documentan en [40-Worker-DA-Manual-Verificado.md](40-Worker-DA-Manual-Verificado.md). Las cifras hist?ricas no se suman con las pruebas actuales.


## Decisiones implementadas

| Área | Comportamiento |
|---|---|
| Sobre | MessageId/CorrelationId se cotejan con broker y Outbox; identificadores vacíos, de control o fuera de longitud se rechazan. IdEmailOutbox debe ser int positivo. El alias procede de configuración confiable. |
| Lectura | `success=false` y excepción producen `outbox_read_failed`; una consulta exitosa vacía produce `outbox_not_found`. Ninguna llama al proveedor y ambas tienen límite local de entregas. |
| Proveedor | `PermanentFailure` es una propiedad no posicional; conserva constructor y Deconstruct de cuatro valores. Certimail, proveedor desconocido y validaciones locales ACS son definitivos. El resultado heredado `false` conserva fallback transitorio limitado. |
| Incertidumbre | Excepción o timeout de un envío posible conserva ENVIO_INCIERTO o ENVIANDO si la escritura no puede confirmarse. Cancelación durante envío conserva la reserva para cuarentena. No se reenvía automáticamente. |
| Presupuesto | `MaxRetries` mantiene su significado histórico de umbral de entregas, incluyendo la primera. Cero/uno permiten una entrega. `MaxProcessingAttempts` limita versiones persistentes; por defecto usa MaxRetries. Intento cuenta también reservas de recuperación, no llamadas puras al proveedor. |
| Recuperación | REINTENTO agotado pasa condicionalmente a FALLIDO sin republicar. ENVIANDO vencido se pone en ENVIO_INCIERTO. Publicación inicial se sigue recuperando. El presupuesto es conservador y puede agotarse antes de N envíos. |
| Settlement | Complete, Abandon y DeadLetter son excluyentes, fuera del catch de procesamiento. Fallo del settlement no produce un segundo intento. El límite local de contención/lectura no reemplaza una escritura requerida fallida por una confirmación terminal. |
| Scopes | El consumidor recibe IServiceScopeFactory y resuelve IProcesadorMensajeCorreo en AsyncServiceScope por callback. No captura un procesador scoped compartido. |
| Salud | `email-worker` comprueba estado de ejecución y una lectura Repository con límite de cinco segundos. Deshabilitado no consulta DB. No publica, consume ni envía; no acredita conectividad remota. Registro repetido conserva una única entrada. |
| Diagnóstico | Hosted services y callback usan códigos controlados, sin excepción cruda. ActivitySource/Meter registran resultados y duraciones por etapa; dimensiones `stage`/`outcome`, sin MessageId, usuario o radicado. traceparent disponible se propaga sin alterar V1. |

## Opciones

Ruta: `EmailDispatch:Broker`. Se validan al resolver las opciones y al iniciar el host.

| Opción | Default / compatibilidad | Restricción |
|---|---|---|
| MaxConcurrentCalls | Si falta, usa PrefetchCount legacy | 1..1024 |
| BrokerPrefetchCount | 0 si falta; activa prefetch real explícitamente | 0..10000 |
| MaxProcessingAttempts | MaxRetries; mínimo efectivo 1 | Si explícito, 1..10000 |
| HandlerTimeoutSeconds | 120 | 1..3600 |
| MaxAutoLockRenewalSeconds | 180 | Al menos HandlerTimeoutSeconds, máximo 7200 |
| ShutdownTimeoutSeconds | 30 | 1..120 |
| RetryDelaySeconds | Configuración previa | Debe caber dentro de HandlerTimeoutSeconds |

PrefetchCount mantiene su semántica histórica de fallback de concurrencia; no habilita prefetch real por sí solo. El límite de procesamiento usa cancelación cooperativa; ningún timeout permite volver a enviar una operación de resultado incierto. La verificación real de renovación/pérdida del lock y MaxDeliveryCount remoto sigue pendiente de recursos Azure exclusivos de pruebas.

## Contrato SDK contrastado

Paquetes del checkout: Azure.Communication.Email 1.1.0 y Azure.Messaging.ServiceBus 7.20.2. Se inspeccionaron XML instalados, firmas compiladas y documentación oficial.

`WaitUntil.Started` devuelve tras iniciar la operación; se conserva esa aceptación como límite del adaptador. Ningún error remoto se convierte por intuición en rechazo seguro. Las excepciones remotas siguen como resultado incierto. Fuente: [EmailClient.SendAsync](https://learn.microsoft.com/en-us/dotnet/api/azure.communication.email.emailclient.sendasync?view=azure-dotnet).

El cliente ACS creado por el adaptador usa Retry.MaxRetries=0 para evitar reintentos de envío adicionales al presupuesto del Outbox. No se modifica el cliente suministrado explícitamente por pruebas. Las propiedades de concurrencia, prefetch y renovación se asignan por separado según [ServiceBusProcessorOptions](https://learn.microsoft.com/en-us/dotnet/api/azure.messaging.servicebus.servicebusprocessoroptions?view=azure-dotnet).

## Límites de despliegue

La migración DA, scanner operativo, almacenamiento compartido, retención/limpieza, actualización de Workers y recepción real requieren los datos indicados en [habilitación](06-Habilitacion-Real.md). No se inicia el Worker ni se aplica DDL sobre una base habitual para validar este cambio.
