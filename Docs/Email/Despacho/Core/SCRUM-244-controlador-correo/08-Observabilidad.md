# Observabilidad

`requestId` se genera por solicitud y `xRequestId` se toma del header o usa requestId. La fase es validacion/delegacion; el resultado y error se reflejan en `metaStatus` y `errorCode`. El log registra identificadores sanitizados y la duracion de la operacion. No registra payload, contenido documental, secretos, passwords, connection strings ni SQL sensible.
