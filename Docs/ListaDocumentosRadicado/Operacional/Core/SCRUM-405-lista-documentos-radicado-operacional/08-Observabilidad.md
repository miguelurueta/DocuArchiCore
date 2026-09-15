# Observabilidad

El servicio registra eventos estructurados de inicio/finalización/rechazo con `requestId`, `usuarioId`, resolver, fuente, ruta/tarea, cantidad de filas, filas eliminables, duración, HTTP y código funcional. El radicado se registra mediante hash en el resolver de contexto.

No se registran JWT, Authorization, contraseñas, cadenas de conexión, contenido documental ni SQL. Las excepciones quedan en logging interno; el contrato HTTP usa mensajes sanitizados.

`HttpContext.TraceIdentifier` se propaga como correlación de esta operación. No constituye identidad, autorización ni dato de negocio.
