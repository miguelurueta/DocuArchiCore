# Integración Azure del Email Dispatch Engine

## Configuración

La implementación usa `Azure.Messaging.ServiceBus` y `Azure.Communication.Email`. El nombre lógico es `email-dispatch`; `EmailDispatch:Broker:QueueName` contiene el nombre físico. `UseAzureServiceBus`, `ConnectionString`, `MaxRetries` y `RetryDelaySeconds` deben llegar desde variables de entorno o un secret manager. No se guardan secretos en el repositorio.

ACS requiere `EmailDispatch:AzureAcs:ConnectionString` o `Endpoint` + `AccessKey`. El remitente se obtiene exclusivamente de `RaEmailOutbox.FromEmail`; se rechazan valores vacios, invalidos o con caracteres de control. `SenderAddress` se conserva como opcion heredada y no sustituye el snapshot empresarial.

## Flujo implementado

`ServicioDespachoCorreo` confirma Outbox/reserva/estado y publica `EmailQueueMessageV1`. `AzureServiceBusMessageBus` publica el sobre con `MessageId`, `CorrelationId`, `providerCode` e `idEmailOutbox`. `AzureServiceBusEmailConsumer` recibe con el lock del SDK y delega a `ProcesadorMensajeCorreo`, que consulta el snapshot, valida identidad/estado y gana una reserva condicional antes de resolver el proveedor. Complete exige ENVIADO persistido o reconocer una reentrega ya enviada. Los rechazos se marcan REINTENTO o FALLIDO según DeliveryCount >= MaxRetries; el fallo agotado va a DLQ solo tras persistirse. Un resultado incierto se concilia y no se reenvía automáticamente. El settlement se realiza fuera del catch de procesamiento. Ver [secuencia exacta](Diagramas/05-Flujo-Tecnico-Completo.md).

## Proveedores

`AZURE_ACS` usa el SDK oficial de Azure Communication Services Email. `CERTIMAIL` existe como adapter, pero devuelve `CERTIMAIL_INTEGRATION_BLOCKED` porque el repositorio no contiene contrato oficial, endpoint ni autenticación de Certimail. No se inventó una integración.

## Validación

La API y la herramienta compilan sin errores. La suite final tiene 126 aprobadas, 0 fallidas y 2 opt-in omitidas. Publicacion, ciclo del broker, consumidor y recuperacion MySQL/Azure tienen evidencia real del 2026-10-27 en 05-Pruebas.md. El mensaje construido por ACS se verifica con el SDK simulado; no se acredita envio real ni entrega ACS.
## Dependencia externa Certimail pendiente

Para habilitar `CERTIMAIL` se requiere recibir del proveedor: endpoint oficial, método de autenticación, contrato de solicitud y respuesta, reglas de destinatarios y adjuntos, códigos de error, límites, timeout, política de idempotencia, mecanismo de consulta de estado y documentación de ambientes. También se necesita confirmar si el envío certificado exige campos o evidencias adicionales.

Mientras esa información no exista, `CertimailEmailProvider` devuelve `CERTIMAIL_INTEGRATION_BLOCKED`. El resolver y el flujo de cola ya soportan el código `CERTIMAIL`, pero ningún mensaje se marca como enviado por ese adapter.

## Restriccion de base por cola - validada 2026-10-28

Cada instancia y cola atiende una sola base, definida por `EmailDispatch:DefaultDbAlias` (predeterminado DA). API, consumidor y recuperador comparten `IOptions<EmailDispatchOptions>`; la comparacion del alias ignora mayusculas y espacios extremos. El servicio rechaza otro alias antes de consultar, guardar o publicar; la recuperacion manual tambien lo rechaza. Para otra base se requiere otra instancia/cola configurada consistentemente. V1 no agrega enrutamiento entre bases. Varias empresas dentro de la misma base siguen soportadas.

No cambiar el alias con mensajes pendientes: vaciar la cola de forma controlada y reiniciar las instancias con configuracion consistente. No se usa recarga dinamica del alias. Los cambios de constructor requieren recompilar los dependientes. El E2E opcional de segunda empresa sigue excluido por decision del usuario.

## Opciones utilizadas y opciones sin efecto implementado

Las rutas de esta tabla son claves de configuración, no endpoints. Fuente: `MiApp.Services/Service/Email/Queue/EmailQueueOptions.cs`, `EmailDispatchOptions.cs`, `AzureCommunicationServicesEmailProvider.cs`, consumidor y Workers inventariados.

| Clave | Predeterminado | Uso real |
|---|---|---|
| EmailDispatch:DefaultDbAlias | DA | Base única compartida por despacho, consumidor y recuperación. El registro legado y la consulta interna conservan sus contratos propios. |
| EmailDispatch:Broker:UseAzureServiceBus | false | Selecciona transporte y registra Workers solo cuando true. |
| EmailDispatch:Broker:LogicalQueueName | email-dispatch | IsValid exige este valor; no crea la cola. |
| EmailDispatch:Broker:QueueName | vacío | Cola física enviada al SDK; obligatoria en modo Azure. |
| EmailDispatch:Broker:ConnectionString | null | Autenticación Azure implementada. Send para publicar y Listen para consumir; no se almacenan claves en los documentos. |
| EmailDispatch:Broker:FullyQualifiedNamespace | null | Propiedad existente sin uso de conexión implementado. No hay selección de Managed Identity en CreateClient. |
| EmailDispatch:Broker:DeadLetterQueueName | vacío | Propiedad existente sin enrutamiento implementado. El consumidor usa DeadLetterMessageAsync sobre la cola recibida. |
| EmailDispatch:Broker:MaxRetries | null | Requerido >=0 por IsValid en modo Azure; handler compara DeliveryCount >= valor (1 si null en llamada directa). No es un contador independiente de reintentos. |
| EmailDispatch:Broker:RetryDelaySeconds | null | Requerido >=0 en modo Azure; espera fija antes de Abandon. No implementa backoff exponencial ni mensajes programados. |
| EmailDispatch:Broker:PrefetchCount | 16 | Se usa como MaxConcurrentCalls; el prefetch real del SDK está fijado en 0. |
| EmailDispatch:Broker:RecoveryIntervalSeconds | 30 | Intervalo entre ciclos del Worker de recuperación. |
| EmailDispatch:Broker:RecoveryStaleAfterSeconds | 900 | Edad mínima de candidato según LastAttemptAt o CreatedAt; mínimo válido 60. |
| EmailDispatch:Broker:RecoveryPageSize | 50 | Límite de candidatos tras combinar consultas por estado. |
| EmailDispatch:AzureAcs:ConnectionString | null | Opción de credencial ACS preferida si está presente. |
| EmailDispatch:AzureAcs:Endpoint y AccessKey | null | Alternativa de credencial cuando falta ConnectionString. |
| EmailDispatch:AzureAcs:SenderAddress | null | Heredada; no es remitente alternativo ni requisito de IsValid. |
| EmailDispatch:EnableDispatchService | no valor predeterminado en el módulo | Si true, agrega registro/validación de AddEmailDispatchService. El engine ya registra IServiceDespachoCorreo aunque sea false. |

Las políticas del recurso Azure (MaxDeliveryCount, duplicate detection, dominio autorizado ACS, etc.) no se configuran ni verifican con estas propiedades. El SDK puede tener comportamiento adicional; esta documentación solo atribuye al código las decisiones implementadas. Los nombres visibles del remitente y destinatarios no se trasladan al EmailMessage ACS actual.
