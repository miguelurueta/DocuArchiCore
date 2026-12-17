# Consulta real después de crear la tabla — SCRUM-509

Se ejecutaron catorce intercambios: cuatro GET anónimos 401, dos logins normales y ocho GET autenticados. La cuenta 141 recibió 200 en policy/intents y 404 en intent/operation inexistentes; la cuenta 136 recibió cuatro 403. El identificador hexadecimal de operación se eligió expresamente para comprobar ausencia: no representa una operación de negocio creada.

GET operation devolvió STORAGE_PROCESSING_OPERATION_NOT_FOUND, sin STORAGE_PROCESSING_DATABASE_FAILED. La tabla creada por el usuario está vacía y las filas de procesamiento comparadas permanecieron iguales. Workers deshabilitados; host propio detenido. No hubo comandos de procesamiento, DDL, cambios de permisos ni política. Este resultado no acredita 202, checkpoint, extracción ni recuperación durable.

[Comandos](commands.json), [entradas reales](entradas-http.json), [salidas reales](salidas-http.json), [intercambios](intercambios-http.json), [SQL y resultado](resultado.json), [antes](tablas-antes.json), [después](tablas-despues.json) y [hashes](manifiesto.json).
