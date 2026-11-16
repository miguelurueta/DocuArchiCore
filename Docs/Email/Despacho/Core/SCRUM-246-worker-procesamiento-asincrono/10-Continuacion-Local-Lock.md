# Continuación local: pérdida de lock — 2026-11-13

El usuario confirmó su equipo como entorno destino de pruebas. Se conserva la decisión de trabajar sobre el proyecto principal; no se activa Azure ni se modifica DA por esta confirmación.

Se agregó Scrum246LockLossTests con dos escenarios que ejecutan el consumidor y procesador reales, usando dobles del SDK y persistencia CAS simulada:

1. El proveedor acepta, se guarda ENVIADO y Complete falla con MessageLockLost. El callback intenta un solo settlement; la redelivery confirma sin reenviar.
2. El proveedor arroja timeout, se guarda ENVIO_INCIERTO y DeadLetter falla con MessageLockLost. La redelivery vuelve a revisión/DLQ sin llamar al proveedor.

Las pruebas verifican estado durable antes del settlement, conservación de ProviderMessageId cuando corresponde, una llamada al proveedor y ausencia del canario de secreto en el error persistido. No simulan Dapper: esta prueba usa un Repository doble de forma explícita; la carrera SQL real sigue cubierta en la suite MySQL existente.

Resultado focal (incluye apagado, cancelación e incertidumbre existentes): **9 aprobadas, 0 fallidas, 0 omitidas**. Regresión completa sobre MySQL 8.0.45 temporal: **206 aprobadas, 0 fallidas y 2 omitidas de 208**. Las omitidas requieren host/base externos.

Evidencia: [manifiesto](Evidencias/lock-loss-local/manifest.json), [TRX focal](Evidencias/lock-loss-local/lock-loss.trx), [TRX MySQL](Evidencias/lock-loss-local/email-mysql.trx).

La tarea 4.3 permanece abierta: MessageLockLost sintético no acredita expiración ni renovación de locks reales. Para 4.3/6.3 falta una cola/DLQ Azure exclusiva de pruebas, configuración segura y política MaxDeliveryCount comprobada. Para habilitar adjuntos siguen pendientes alias/base, almacenamiento, antivirus aprobado y conservación; para envío externo, destinatario autorizado. No se declara integración real ni se cambia el conteo de 49 tareas completas y 14 pendientes.
