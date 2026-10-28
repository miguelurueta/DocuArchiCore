# Observabilidad

El GET existente registra requestId del TraceIdentifier de servidor, stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando est? resuelto. Usa descripciones conocidas y el sanitizador existente, sin pasar excepciones al logger. Un fallo del logger no sustituye la respuesta primaria.

Dispatcher/backfill registran c?digos controlados e identificadores de intenci?n/operaci?n, sin contenido, rutas, SQL ni credenciales. Los intentos persistidos contienen el snapshot efectivo separado del snapshot original; owner, revisi?n, lease y c?digo final permiten reconstruir la recuperaci?n. Los hosts conservan scopes por iteraci?n y recorren aliases configurados/validados por servidor.

Consulta operativa: usar el [script de verificaci?n de solo lectura](Sql/02-verificacion-mysql51.sql), estado de intenci?n, dispatch_attempt y backfill. Un hijo queued con intenci?n dispatched no equivale a texto listo. Un artefacto desaparecido se informa partial en la lectura; los registros hist?ricos no se purgan autom?ticamente.

Las pruebas HTTP de Production capturan logs y verifican correlaci?n con la respuesta. Los resultados y hashes finales se registran en architecture-review.json; un PASS documental no sustituye esa evidencia.

La fase de coordinaci?n se identifica mediante stage; publicaci?n y backfill conservan sus c?digos y cursores. El reintento de un timeout del hijo usa retry_waiting, pr?xima fecha y el mismo job; al alcanzar MaxTransientAttempts queda fallido.
