# Prueba real de correo con PDF de 4 MiB

El usuario solicito una prueba con un adjunto mas pesado. Se envio un unico mensaje nuevo al destinatario de pruebas ya configurado, con un PDF sintetico de **4.194.304 bytes (4 MiB)**. La politica local permite hasta 5 MiB por archivo y 9 MiB de mensaje codificado; no se aumentaron esos limites.

Asunto: **DocuArchi SCRUM-246 - Prueba PDF pesado 4 MiB**.

Resultado: Outbox **17**, estado **ENVIADO**; operacion ACS `d64499db-b279-44b3-972b-553b46cd7100`, completada con estado **Succeeded**. El Worker se detuvo y la cola quedo con cero activos y las dos DLQ historicas originales. [Resultado de envio](Evidencias/large-attachment-local/send-result.json).

El archivo conserva una pagina legible de prueba y contiene comentarios PDF sinteticos dentro del stream para alcanzar el peso exacto, sin datos de negocio ni contenido activo. Se verificaron su estructura, pagina y texto mediante un lector PDF real; el scanner ClamAV lo analizo y el control EICAR en memoria confirmo deteccion. Se conservaron la fuente autorizada de prueba, el almacenamiento real, la transaccion de adjuntos, Service Bus y el consumidor/procesador/proveedor ACS existentes. La frontera HTTP no participa en este ensayo.

SHA256: `88175968a6d1bc844c8f5e49565c4b8f9f2fdbfa58aa70e93e8313eab144f767`. Referencia preparada: `7ea5ad924e3f4ec5821cb2d56b5554a2`. Una inspeccion independiente posterior al proceso del Worker verifico manifiesto y bytes y creo un respaldo en el mismo disco. Los cuatro Outbox anteriores mantienen identidad y estado; no se eliminaron archivos ni se modificaron registros. [Integridad y respaldo](Evidencias/large-attachment-local/integrity-and-backup.json).

Trece pruebas focales aprobadas (lectura del PDF de 4 MiB y autorizacion de la fuente); el PDF anterior sigue midiendo 714 bytes. [Resultado focal](Evidencias/large-attachment-local/fixture-tests.log). La fixture pesada y su copia almacenada se conservan bajo .local/email-tests; el respaldo local no equivale a recuperacion ante desastre.

La nueva prueba utiliza su propio diario `acs-attachment-4mib-journal.json`, que impide repetir el envio automaticamente. El diario del envio anterior y sus evidencias se preservan. `--inspect-local-large-attachment-test` verifica el archivo sin enviar correo; `--send-local-large-attachment-test` es un modo explicito de un solo envio. No se activaron los adjuntos de forma general ni un Worker permanente.

**El usuario confirmo que recibio y puede abrir correctamente el PDF de 4 MiB.** La confirmacion independiente se registra en [receipt-confirmation.json](Evidencias/large-attachment-local/receipt-confirmation.json); el resultado original del proveedor se conserva. El conteo de tareas SCRUM-246 permanece en 56 completas y 7 pendientes; este ensayo amplia la evidencia sin crear una tarea completada adicional. Los commits preparados para publicacion permanecen independientes de esta ampliacion operativa posterior.
