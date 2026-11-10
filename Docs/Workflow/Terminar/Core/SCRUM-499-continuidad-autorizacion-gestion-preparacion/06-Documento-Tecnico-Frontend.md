# Documento técnico frontend

Corrección backend sin cambios React. Mantener la pareja idRespuestaRadicado/idTareaWf del contexto servidor al abrir Preparación. No omitir la tarea, enviar IDs de otro usuario, sustituir claims ni cambiar contexto del navegador para evitar un rechazo.

Después de una entrega válida, B consulta con su propia sesión y permiso. A puede seguir como propietario registrado y recibe denegación si no tiene responsabilidad actual; compartir área no basta. No ocultar el modal como solución ni sumar permisos globales.

GET y respuesta permanecen compatibles: no-store, X-Request-Id, meta.RequestId y errores funcionales estables. Un 200 puede mostrar bloqueos y puedeConfirmar=false; no implica formalización habilitada ni envío realizado. Correo principal sigue de solo lectura; esta consulta no contiene listado/cantidad de anexos.

En 403 mostrar el mensaje funcional seguro sin intentar identificar al propietario/área/empresa ajenos. Un 409 indica contexto inconsistente de un actor previamente autorizado. Un 500 conserva diagnóstico sanitizado y correlación en Network; no reintentar terminación si su resultado es incierto sin leer y reconciliar. No confundir RequestId HTTP con la clave idempotente.

No se ejecutó UI React para este ticket. Las pruebas de host/E2E backend no se presentan como cobertura del modal, navegación o Console del navegador.
