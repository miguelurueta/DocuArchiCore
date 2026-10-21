# Integración frontend

Consumir la política GET existente. Cuando Mode sea CloseRadication, presentar la confirmación y enviar el POST a NextAction.CommandUri con policyVersion y confirmed=true. Mantener la misma Idempotency-Key durante reintentos de una intención, especialmente ante timeout o resultado de commit incierto. No sustituir el comando por una terminación Workflow.

Mostrar errors[].UserMessage; usar errors[].Code para clasificación y meta.RequestId para soporte. El diagnóstico seguro está en meta.Metadata; su existencia no implica que el navegador lo escriba automáticamente en consola. No mostrar detalles técnicos como mensaje funcional.

Tras éxito o replay, refrescar la lista/estado del radicado. Un 409 de concurrencia requiere consultar el estado, no interpretar que el cierre propio tuvo éxito. No enviar identidad, alias ni datos adicionales en el body.

Se buscó `CloseRadication`, `close-radication` y `politica-terminacion` en los 986 archivos enumerados bajo `D:/imagenesda/React/DocuArchiCore.react/src`, incluyendo búsqueda sin ignores en JS/JSX/TS/TSX; no se encontró consumidor específico con esos identificadores. No se modificó React ni se declara compatibilidad runtime del flujo de interfaz. El contrato backend se contrasta con el prompt Front 13; la ejecución UI queda pendiente del consumidor.
