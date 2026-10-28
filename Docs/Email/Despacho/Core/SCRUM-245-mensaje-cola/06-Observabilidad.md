# Observabilidad
ServicioColaCorreo crea ActivitySource MiApp.Email.Queue y registra MessageId, CorrelationId y CodigoProceso.

La resolución institucional se identifica con stage=sender en el servicio. El publicador añade email.codigo_proceso, email.numero_radicado y queue.publish_result; no registra el correo del remitente, nombre ni cuerpos. La etapa de cola no consulta configuración empresarial.

`queue.name=correo.enviar.v1` es una etiqueta fija de ServicioColaCorreo; no determina la cola física, que procede de EmailDispatch:Broker:QueueName. Los mensajes del publicador Azure registran MessageId/CorrelationId; el adapter ACS registra MessageId y ProviderOperationId. El consumidor registra fallos de procesamiento con MessageId y códigos sanitizados; los Workers registran excepciones de su ciclo. El módulo revisado no registra un endpoint de health ni demuestra una política global de retención/redacción de logs.
