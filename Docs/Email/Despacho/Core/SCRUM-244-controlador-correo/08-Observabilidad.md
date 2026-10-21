# Observabilidad

Controlador: ActivitySource MiApp.Email.Controller, operación EmailController.RequestDispatch; tags request_id, x_request_id, correlation_id y metaStatus al retornar el servicio. Cancelación marca EMAIL_CANCELLED y se propaga. No hay durationMs ni tags codigo_proceso/numero_radicado en este controlador.

ServicioDespachoCorreo registra requestId, stage, errorCode, metaStatus y duración en finally; añade email.message_id tras persistencia. ServicioColaCorreo registra identificadores de cola. Ver firmas y fuentes en inventario.

LogError(ex, ...) entrega el objeto Exception al logger. La respuesta no devuelve ex.Message, pero no se certifica sanitización de sinks, exportadores o retención. x-request-id procede del cliente y no tiene validación específica de controles/longitud en la acción. Estos riesgos no se corrigen modificando lógica en esta entrega.
