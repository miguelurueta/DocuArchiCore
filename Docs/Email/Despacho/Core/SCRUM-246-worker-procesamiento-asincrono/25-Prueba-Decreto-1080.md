# Prueba real con DECRETO 1080

Por instruccion expresa del usuario se envio el archivo **DECRETO 1080 DEL 26 DE MAYO DE 2015.pdf**, seleccionado de su carpeta PROMPT_SERVICIOEMAIL, al mismo destinatario de pruebas configurado. Se uso una copia privada exacta, sin comprimir ni modificar el original.

| Dato | Resultado |
|---|---|
| Asunto | DocuArchi SCRUM-246 - Prueba DECRETO 1080 |
| Bytes | 5.192.571 (dentro del limite local de 5 MiB) |
| Paginas verificadas con lector PDF real | 236 |
| Antivirus | PDF aceptado; control EICAR en memoria detectado |
| Outbox | 18, ENVIADO |
| Operacion ACS | 87bc44e3-ebc9-4a51-8d58-eff85946af01 |
| Estado ACS | Succeeded |
| Worker | Detenido al terminar |
| Cola | Cero activos; dos DLQ historicas conservadas |

SHA256 original, copia preparada y archivo persistido: `e5afb0a374de6a7f88446ef69ceac17bed441c96c27a439c037da601a1522356`. Se verifico de nuevo el original de OneDrive despues del envio: conserva el mismo hash. [Envio](Evidencias/decreto1080-local/send-result.json), [verificacion del documento](Evidencias/decreto1080-local/document-verification.json), [integridad posterior y respaldo local](Evidencias/decreto1080-local/integrity-and-backup.json).

La prueba recorre almacenamiento, scanner, persistencia atomica, Service Bus, Worker y ACS reales; no utiliza el endpoint HTTP. El archivo seleccionado esta vinculado a nombre, origen de prueba, hash y contexto autorizados; no se habilito un lector generico de rutas ni el adaptador documental de tramites. Catorce pruebas focales de la fuente/fixture pasaron, incluida la denegacion de identidades y contextos diferentes. El origen de produccion sigue denegado por defecto.

La inspeccion independiente verifico los cinco Outbox anteriores sin cambiar identidad ni estado y creo respaldo de la nueva copia en el mismo disco. No se borraron archivos ni se reenviaron mensajes historicos. El diario exclusivo `acs-attachment-decreto1080-journal.json` bloquea repeticiones; `--inspect-local-decreto-test` permite verificar sin enviar otro correo. El respaldo en el mismo disco no certifica recuperacion ante desastre.

La apertura correcta del PDF sintetico de 4 MiB anterior ya fue confirmada por el usuario y quedo registrada por separado. **El usuario confirmo la recepcion y apertura correcta del DECRETO 1080 enviado.** [Confirmacion independiente](Evidencias/decreto1080-local/receipt-confirmation.json). Queda comprobada esta prueba hasta el buzon y la apertura del documento; el resultado original de ACS se conserva. El ensayo no cambia el conteo de 56 tareas completas y 7 pendientes ni publica los commits preparados.
