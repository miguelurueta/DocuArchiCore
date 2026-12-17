# Plan concreto E2E-D de PROTOCOLO — SCRUM-509

Estado actualizado: autorizado por el usuario mediante «continua» tras este plan y su pregunta concreta; ejecutado con siete escenarios/106 HTTP. El original anterior a ejecutar está archivado con su SHA256 en la evidencia. La creación de la tabla informada por el usuario resuelve un prerrequisito de esquema; la autorización de procesamiento se verifica por separado según D-10.

## Ámbito y datos existentes

| Elemento | Alcance propuesto |
|---|---|
| Servidor/base | Local, `docuarchi:3306`, alias DA, empresa 2/módulo 12 del login normal |
| API | Host propio en Production; configuración mediante variables del proceso; appsettings conservados |
| Scope | Nuevo scope exclusivo con prefijo `scrum509-e2ed-protocolo-`; su valor exacto se fija y conserva antes de la primera escritura |
| Gabinete | PROTOCOLO completo: exactamente cuatro filas, IDs 5006, 5007, 5008 y 5009; 17 páginas según metadatos |
| Originales | TIF/XML y componentes existentes inventariados; conservar hashes y bytes; sin crear o reemplazar documentos originales |
| Actor de comandos | Cuenta administrativa 141, `IdUsuarioDa=4`, con las tres capacidades Storage existentes |
| Lectores | Cuenta 136 (`IdUsuarioDa=8`, ACL permitida, sin capacidades Storage); cuenta 140 (`IdUsuarioDa=3`, sin ACL PROTOCOLO) |
| Perfil/proveedor | Reutilizar `image-raster-default` / TesseractLocal si siguen activos y compatibles con los originales; sin modificar configuración global del motor |
| Límite de ejecución | Un backfill nuevo, página de tamaño 1, hasta cuatro documentos; replays sobre la misma clave, una reanudación y como máximo un retry apto con su replay |
| Tiempo | Hasta 15 minutos de ejecución; detener host propio al vencer; conservar estado durable observado |

La API existente recorre el gabinete hasta su máximo, no acepta un rango de IDs. Se elige este gabinete completo porque tiene cuatro filas. Si cambia la selección, aparece un quinto documento o no se pueden verificar los originales, no se inicia el backfill. No se añade ningún parámetro, endpoint, tabla o Jira de mejora.

## Precondiciones antes de escribir

1. Verificar de nuevo tabla de operaciones, login/claims/ACL, cuenta de documentos y hashes de originales, perfil y ejecutable nativo.
2. Capturar políticas, auditoría, operaciones, backfills, intenciones, manifiestos, dispatch, vínculos y jobs/resultados; incluir las filas anteriores ajenas al scope para comprobar su conservación.
3. Verificar ausencia de trabajos ajenos en `queued`/`retry_pending` de OCR y Office. La consulta del 2026-12-17 los encontró en cero. Los workers nativos eligen trabajos por alias, por lo que la ejecución requiere una ventana sin otros productores de trabajos en DA. Si no se garantiza, se mantiene pendiente la fase de workers.
4. Fijar scope, claves de idempotencia, directorios privados y PID del host propio en `commands.json`. Ningún secreto, token o texto documental se publica en Git.

## Recorrido que se propone autorizar

1. Login normal de las tres cuentas. Confirmar denegación administrativa de 136, lectura documental permitida de 136 y denegación documental de 140.
2. Con 141, configurar únicamente el override de PROTOCOLO en el nuevo scope mediante `PUT /policy`, con revisión observada, y activar pausa mediante `PUT /pause`. Verificar revisión/CAS, auditoría y cambios precisos; probar un conflicto de revisión sin sobrescribir estado.
3. `POST /backfills` de PROTOCOLO con `batchSize=1` y una clave propia. Registrar 202, Location/statusUrl y las filas de operación/backfill. Consultar su estado pausado y repetir la solicitud para verificar replay sin duplicados.
4. Quitar la pausa y reanudar mediante la API existente, usando su revisión real. Habilitar el worker OCR únicamente en el host propio y alias DA, con el nuevo scope para integración. Conservar Office deshabilitado: los originales seleccionados son imágenes.
5. Observar avance/checkpoint del backfill y jobs reales. Reiniciar solamente el host propio cuando exista un punto durable observado; comprobar continuidad sin crear otra operación ni invocar workers manualmente.
6. Para retry, usar una intención fallida apta del propio recorrido. Si se requiere reproducir el fallo, reutilizar el mecanismo E2E-R que suspende temporalmente un único proceso proveedor nativo descendiente del host propio para obtener un timeout real. Verificar pertenencia del PID y límites antes de hacerlo; no modificar estados en tablas ni sustituir el proveedor. Si no se puede identificar y controlar ese proceso con certeza, no se induce el fallo y el caso queda pendiente.
7. Invocar retry y replay por HTTP sobre la revisión real, verificar la aceptación durable y seguir la recuperación. Registrar los resultados efectivos, incluidos fallos o casos no aptos, sin convertir 202 en finalización.
8. Consultar texto/búsqueda con 141 y 136 y el rechazo con 140. Verificar versiones y disponibilidad reales. El texto de negocio permanece privado; se publican contrato saneado, cantidades, hashes y correlación. Un resultado vacío o `excluded` no acredita extracción.

## Persistencia y restauración

Se esperan nuevas filas propias en `ra_docproc_storage_policy`, `policy_audit`, `admin_operation`, `backfill`, `intent`, `manifest`, `manifest_file`, `dispatch`/`dispatch_attempt`, `extraction_link` y jobs/resultados OCR/Core que el producto admita realmente. Confirmar nombres y relaciones contra el esquema antes de capturar. No se modifican concesiones RBAC, ACL ni las filas documentales originales.

Antes de restaurar, capturar todas las entradas/salidas HTTP y SQL antes/después, fuentes/binarios, estados/checkpoints, archivos derivados y auditoría. Restaurar únicamente la política propia a inherit/sin pausa mediante revisión esperada; conservar el registro y sus eventos. Si la revisión cambió concurrentemente, detener la restauración y registrar el conflicto.

Detener el host y cualquier proceso proveedor propio suspendido. Conservar las filas derivadas, auditoría y archivos referenciados como historia de la ejecución; no borrar originales ni dejar referencias persistidas a archivos eliminados. Verificar hashes y filas previas ajenas. Esta restauración no promete borrar la historia del procesamiento efectuado.

La autorización debe cubrir este gabinete, las cuatro filas, la ventana exclusiva de DA y los efectos persistentes propios descritos. El plan no certifica éxito antes de ejecutarse; cualquier caso no apto conserva su bloqueo original.

## Resultado observado

## E2E-D ejecutado — 2026-12-17

[Resultado real de PROTOCOLO](../Evidencias/E2E/D/scrum509-e2ed-751992b03c8c47d08336f555411d89f5/README.md): siete escenarios/106 HTTP/tres logins normales. Backfill/replay/reinicio/checkpoint/resume y timeout nativo/retry completados; jobs 230/130 conservados, intentos 1→2, mismo snapshot de configuración. Texto 5009 ready y búsqueda positiva con 141/136; 140 recibe 404 por ACL. Backfill completed con uno procesado y tres fallos de formato ya identificados en los conjuntos .00000; no se afirma extracción de los cuatro documentos ni se amplía el contrato. Política propia restaurada a inherit/sin pausa/revisión 5; cinco eventos auditados, huellas de filas previas y originales iguales, host detenido y derivados conservados. Los dos intentos previos de preflight se conservan separados, con cero HTTP y ninguna escritura.

Los E2E-R/A/D ya tienen ejecución; aprobación OpenSpec, publicación, integración y full_reconstruct final permanecen pendientes.
