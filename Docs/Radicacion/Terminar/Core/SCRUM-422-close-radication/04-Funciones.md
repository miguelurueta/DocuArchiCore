# Funciones

| Función | Entrada y salida | Responsabilidad / fallos |
|---|---|---|
| Controller.Close | Ruta, body, header; AppResponses y HTTP | Extrae claims y contexto del servidor. Delega; no accede a SQL. |
| CloseRadicationModelValidationAttribute | ModelState inválido → 400 | Sustituye solo en esta acción los errores de binding por contrato seguro, sin reflejar body ni excepciones. |
| Service.CloseAsync | ID, identidad/alias confiables, solicitud, llave, RequestId e IP → AppResponses | Valida forma, calcula hash, invoca persistencia con evaluación pura y produce logs correlacionados. |
| Repository.CloseAsync | CloseRadicationCommand, predicado de elegibilidad y CancellationToken → CloseRadicationResult | Autoriza bajo lock, resuelve replay, coordina escrituras y rollback. Lanza CloseRadicationException tipada con causa interna. |
| TopologyGate.VerifyAsync | Conexión/transacción/CT → tarea completada o fallo | Comprueba capacidades antes de reservar; no modifica el esquema. |
| RadicationCompletionPolicyRules.Evaluate | Registro de clasificación → modo o fallo | Matriz compartida por GET y comando; no hace consultas ni transiciones Workflow. |
| CloseRadicationSanitizacion | Código/etapa/contexto → vocabulario seguro | Descripciones controladas antes de salida; código desconocido se convierte en UNEXPECTED_FAILURE. |

Cancelación antes de commit provoca rollback. Si rollback también falla, se conserva esa causa separadamente y se devuelve fallo controlado; no se promete reversión confirmada. El diagnóstico de commit incierto no declara cierre fallido ni exitoso sin evidencia durable.
