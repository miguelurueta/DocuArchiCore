# Compatibilidad y límites

El consumidor previo puede omitir flags; ruta, acción, códigos/HTTP/message y agent-context-v1 permanecen. La extensión data.schemaVersion v2 es aditiva y no cambia meta.ResponseVersion transversal. Un consumidor con esquema de respuesta que prohíba propiedades adicionales necesitará aceptar los campos aditivos; no se encontró uno en las fuentes UI inspeccionadas. Los errores operativos conservan envelope y diagnóstico sanitizado.

La lectura ya devuelve texto documental autorizado; el cliente debe conservar no-store y procedencia. summary=null incluso con incluirResumen=true es una limitación explícita. IncluirUrlsTemporales=true se rechaza, no hay URL/bytes/ruta física en respuesta. Se revalidan permisos/asociaciones/versión, pero la vigencia física depende de que el núcleo publique correctamente nuevas versiones; no se abre el original online.

Cobertura implica hasta200 documentos inventariados y consultas persistidas secuenciales por documento, incluso fuera de la salida. No hay SLA numérico ni prueba de carga certificada; las duraciones reales están en los intercambios E2E. MaxDocuments y presupuesto textual limitan la salida, no autorizan a leer documentos ajenos. Contadores de disponibilidad y truncamiento describen conceptos distintos. unpreparedDocuments conserva semántica conservadora heredada; no usar como censo de jobs.

4000 tokens son estimados por Rune, no un tokenizer del modelo. No hay cursor para continuar todos los fragmentos en una llamada posterior. Cambios durante la consulta producen rechazo409 sin contenido de respaldo; cancelación se propaga y puede no devolver JSON. Un documento failed se representa dentro de200 cuando la consulta funcionó.

Se mantienen separadas evidencias de SCRUM-431/432/433/434; no se reescribe su historia. No se crean tablas ni SQL ni se aplican migraciones. CI en DTOs,Services,Api y reconstrucción inmutable de Core debe acreditarse antes de integración. La validación documental es local, sin nuevos jobs CI, y su PASS estructural no demuestra por sí solo fidelidad de toda la aplicación.
