# Compatibilidad frontend

El POST conserva request, selección exclusiva, primer errors[], Code, UserMessage y significado de message. Cambio observable autorizado: rechazos documentales antes mal clasificados como 503 pasan a 422 (incumplimiento) o 409 (configuración). Los demás HTTP/Code permanecen.

Metadata y detalles posteriores al primer error son aditivos. Mostrar UserMessage; usar Code para clasificar, RequestId para soporte y Metadata para diagnóstico seguro. No mostrar directamente ex.Message ni exigir que el frontend interprete nombres internos.

No se encontró consumidor específico de este POST en React. Se ejecutó el helper real src/shared/api/appResponseError.ts contra respuestas E2E capturadas: obtiene primer mensaje, Code y RequestId. Clienteaxios rechaza errores y no implementa reintento automático; esto no prueba un formulario o una política específica de mutación inexistente. No se modificó React ni se realizó prueba de navegador.

Cada replay puede llevar otro X-Correlation-ID conservando Idempotency-Key y payload; no generar una nueva intención de forma ciega por una respuesta incierta. La alarma posterior al commit no equivale a fallo del registro. Console en Production no es automática por añadir Metadata.

La ampliación RQ-12 también corrige el fallo técnico de la segunda consulta de conectores: deja de mostrarse como ConnectorUnavailable/409 y se conserva como error técnico 500. El adaptador sólo se usa por este comando en los consumidores runtime encontrados; el preview conserva su resultado tipado.
