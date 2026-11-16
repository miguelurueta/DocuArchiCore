# Funciones y casos de uso

Los parámetros, tipos, retornos, nulabilidad, sobrecargas y rutas exactas se verifican contra ensamblados y sintaxis fuente en [07-Inventario-Tecnico.md](07-Inventario-Tecnico.md). Ese inventario incluye contratos Queue V1, Outbox/adjuntos, proveedor, consumidor, procesador, recuperación, salud e interfaces Repository. Implementaciones Repository compartidas se describen también en SCRUM-242/245.

| Función | Entradas y retorno funcional | Dependencias / errores |
|---|---|---|
| IProcesadorMensajeCorreo.ProcesarAsync | Sobre V1, entrega, alias confiable, CancellationToken; Task de ResultadoMensajeCorreo | Repository, proveedor y store opcional. Códigos controlados; no devuelve HTTP. |
| AzureServiceBusEmailConsumer.ConsumirAsync | CancellationToken; Task hasta apagado | SDK Service Bus, scope por callback, settlement manual y plazo de cierre. |
| EmailOutboxRecoveryService.RecuperarAsync | Alias configurado, CancellationToken; Task de cantidad recuperada | Repository/CAS y publicador. No republica agotados ni inciertos. |
| IEmailProvider.SendAsync | RaEmailOutbox persistida, CancellationToken; Task de EmailProviderResult | ACS o adaptador bloqueado. Excepciones con aceptación posible son inciertas. |
| IEmailAttachmentProvider.SendWithAttachmentsAsync | Outbox, contenidos verificados, CancellationToken; resultado de proveedor | Exige todos los archivos; no omite adjuntos registrados. |
| EmailWorkerHealthCheck.CheckHealthAsync | Contexto de salud y CancellationToken; Task de HealthCheckResult | Estado local y lectura Repository con timeout. Sin efectos laterales de correo. |

## CU1 — Procesar y aceptar correo

Actor: broker y Worker. Precondiciones: sobre válido, alias configurado, Outbox enviable y presupuesto disponible. Principal: leer, cotejar identidades, adquirir CAS, validar adjuntos si existen, invocar proveedor, persistir ENVIADO y completar. Alternativos: proveedor rechaza o estado ya enviado. Errores: escritura no confirmada conserva cuarentena; no se confirma envío durable. Resultado: aceptación persistida, no recepción. Métodos: ProcesarAsync/SendAsync/ProcessMessageAsync. Evidencia: EmailConsumerSafetyTests, EmailAttachmentWorkerTests y Scrum246MySqlAssertions.

## CU2 — Rechazar sobre o identidad incompatible

Actor: consumidor. Precondición: callback recibido. Principal: validar JSON y correlación broker/sobre, luego cotejar Outbox. Alternativos: referencia fuera de int positivo o identificadores fuera de longitud. Errores: DLQ con razón controlada, sin proveedor. Resultado: mensaje aislado. Métodos: ProcessMessageAsync/ProcesarAsync. Evidencia: InvalidReferenceIsDeadLetteredWithoutReadingDatabase y EnvelopeMismatchNeverSends.

## CU3 — Lectura ausente o no disponible

Actor: procesador. Precondición: sobre sintácticamente válido. Principal: leer por ID y alias. Alternativos: fila ausente, success=false o excepción. Errores: outbox_not_found frente a outbox_read_failed; reintento limitado y DLQ al límite. Resultado: ninguna llamada al proveedor. Evidencia: MissingAndUnavailableOutboxHaveDistinctBoundedOutcomes.

## CU4 — Carrera y replay

Actores: dos instancias Worker. Precondición: misma Outbox y versión observada. Principal: ambos leen, solo uno obtiene CAS y envía. Alternativos: ENVIANDO no compite; ENVIADO confirma sin reenvío; CorrelationId compartida no deduplica MessageIds distintos. Errores: CAS perdido o DB no disponible. Resultado: exclusión persistente. Evidencia: Scrum246MySqlAssertions usa dos Repository/Dapper reales y barrera de lectura; SharedCorrelationDoesNotDeduplicateDifferentMessages cubre correlación.

## CU5 — Agotamiento y recuperación

Actor: Worker de recuperación. Precondición: registro vencido. Principal: adquirir versión condicional y recuperar publicación inicial. Alternativos: REINTENTO agotado se marca FALLIDO; ENVIANDO vencido pasa a incertidumbre. Errores: CAS perdido no publica; fallo de escritura no se cuenta como recuperado. Resultado: no se renueva el presupuesto al reiniciar DeliveryCount. Métodos: RecuperarAsync/ActualizarEstadoOutboxCondicionalAsync. Evidencia: OutboxRecoverySafetyTests, PersistedBudgetCannotResetWithFreshDeliveryCount y ExhaustedRecoveryPersistsFailureAndNeverRepublishes.

## CU6 — Resultado incierto, cancelación y apagado

Actores: proveedor, host y Worker. Precondición: envío adquirido. Principal: propagar cancelación y conservar resultado durable. Alternativos: timeout/excepción exige conciliación; DB caída conserva ENVIANDO para cuarentena. Errores: nunca volver a estado enviable por liberar el lock. Resultado: sin reenvío inseguro. Evidencia: EmailUncertainOutcomeTests, ProviderExceptionOrTimeoutIsQuarantinedWithoutResend, CancellationDisposesScopeAndDoesNotSettle y ShutdownUsesBoundedIndependentTokenAndClearsHealth.

## CU7 — Salud y observabilidad

Actor: infraestructura existente de salud/telemetría. Precondición: módulo registrado. Principal: consultar estado y una lectura acotada; medir read/acquire/attachments/provider/persist. Alternativos: deshabilitado no lee; error genera diagnóstico fijo. Resultado: configuración válida no se presenta como conectividad remota. Evidencia: HealthIsPassiveAndDoesNotLeakRepositoryException, DisabledHealthDoesNotReadRepository, StageMetricsUseOnlyStageAndOutcomeDimensions y HostedConsumerFailuresDoNotLogRawSecrets.

Campos fuera de alcance: nuevos endpoints, frontend, webhooks y protocolo Certimail real — No aplica. Integración documental por trámite: diferida, sin implementación autorizadora ficticia.
