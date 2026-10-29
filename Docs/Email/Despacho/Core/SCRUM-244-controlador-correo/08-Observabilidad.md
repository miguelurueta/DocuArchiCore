# Observabilidad verificada

ControladorCorreo utiliza ActivitySource `MiApp.Email.Controller`, operación `EmailController.RequestDispatch`, tags request_id, x_request_id, correlation_id y metaStatus cuando retorna el servicio. Los rechazos tempranos no asignan todos esos tags; la cancelación marca EMAIL_CANCELLED y se propaga. No hay medición explícita durationMs ni tags codigo_proceso/numero_radicado en este controlador.

ServicioDespachoCorreo utiliza ActivitySource `MiApp.Email.Service`, operación `EmailService.RequestDispatch`; registra requestId, stage, errorCode, metaStatus y duración mediante Stopwatch en finally. Tras persistir añade email.message_id. ServicioColaCorreo utiliza `MiApp.Email.Queue`/`EmailQueue.Publish` y tags de identificadores, cola, proceso y radicado.

El controlador llama `logger.LogError(ex, ...)`: entrega el objeto Exception al logger junto con requestId, xRequestId y errorCode. La respuesta no expone ex.Message, pero no corresponde afirmar que las excepciones nunca se registran o que el sink las sanitiza. x-request-id procede del cliente y no tiene validación específica de longitud/controles en este método. No se modifica este comportamiento.

No se inspeccionaron configuración de exportadores, sinks ni retención de logs de producción. Las pruebas de documentación validan símbolos y firmas, no captura real de trazas ni ausencia de datos sensibles en cada dependencia.
