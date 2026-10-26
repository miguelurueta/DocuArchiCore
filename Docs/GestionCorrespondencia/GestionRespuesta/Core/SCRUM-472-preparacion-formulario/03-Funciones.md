# Funciones y dependencias

| Función / repo | Parámetros y retorno | Errores y efectos |
|---|---|---|
| Controller `Get` / API | respuesta en ruta, tarea en query, CancellationToken; AppResponses de preparación | 400/401/403/409/500; no-store y X-Request-Id. Sin SQL ni escrituras. |
| `IPreparacionRespuestaService.Preparar` / Services | respuesta/tarea, ActorPreparacion construido del servidor, requestId y cancelación | Autoriza antes de divulgar. Retorna datos/bloqueos funcionales o fallo seguro con causa disponible. |
| `IPoliticaPreparacionRespuesta.Resolver` / Services | proyección nullable de configuración; política y bloqueos | Pura, sin dependencias externas; valores desconocidos no habilitan opciones. |
| `Contexto`, `Identidad`, `Politica` / Repository | IDs/contexto y alias confiable; proyecciones o ausencia | QueryOptions parametrizados; discrepancia de empresa rechazada; errores tipados sin texto de proveedor. |
| `Solicitudes`, `UltimoFirmante`, `Documentos` / Repository | respuesta y alias; lecturas de solicitudes/selección/contexto editor | Sin escritura. Un conjunto truncado de solicitudes nunca demuestra ausencia de pendientes. HTML solo para huella interna. |
| Sobrecargas de correo/firmas/tipos / Repository | parámetros existentes y DatabaseOperationDiagnostics | Mantienen consumidores originales; preparación recibe ausencia/configuración/fallo distintos. |
| `PreparacionRespuestaErrorResponseFactory.Failure` / Services | código permitido, correlación, operación interna y causa opcional | Proyecta diagnóstico controlado; reutiliza clasificador tipado existente de proveedores; no copia texto crudo. |

No hay transacción de escritura, llamada externa de firma/correo, worker, reintento automático de negocio ni operación durable. Recuperación: usuario puede repetir GET; tras corrección autorizada del principal, recargar. 06 deberá repetir autorización/lecturas y rechazar referencia relevante cambiada.
