# SCRUM-452 — Migración aditiva MySQL 5.1

Restricción del usuario: todas las tablas nuevas empiezan por `ra_`; no crear procedimientos almacenados. El alta usa exactamente tres `CREATE TABLE` directos, sin rutinas, triggers, eventos, DELIMITER, SQL dinámico, JSON nativo, CHECK, CTE ni SKIP LOCKED. Las fechas DATETIME se proporcionan explícitamente desde aplicación. No modifica índices ni columnas históricos.

## Ejecución manual

1. Seleccionar la base correcta en el cliente SQL y configurar detención ante el primer error; no usar modo force/continuar.
2. Ejecutar `00-preflight-mysql51.sql`. Deben existir las cinco dependencias InnoDB con PK `id BIGINT UNSIGNED` y no debe existir ninguna de las tres tablas nuevas. Revisar también las definiciones completas: intención/manifiesto de SCRUM-450 y jobs de DocumentProcessing/OCR/Office. Un preflight no conforme impide continuar.
3. En una ventana sin escritores ni cambios de esquema, ejecutar completo `01-up-mysql51.sql`, enviando cada sentencia al servidor por separado. No exige variables de sesión, procedimiento, configuración de DELIMITER ni permisos CREATE ROUTINE.
4. Ejecutar `02-verificacion-mysql51.sql`: tres tablas InnoDB con marca `SCRUM-452:v1:*`, índices esperados y seis FK con DELETE RESTRICT. Tras un alta nueva las tablas estarán vacías.

DDL hace commit implícito en MySQL 5.1: si falla un CREATE, detenerse e inventariar lo creado antes de continuar. El script omite IF NOT EXISTS para no aceptar silenciosamente una tabla con estructura distinta. No elimina ni adopta tablas previas. Crear estas tablas no activa OCR ni acredita implementado el worker.

## Tablas y contrato de aplicación

| Tabla | Propósito | Unicidad y referencias |
|---|---|---|
| ra_docproc_storage_dispatch_attempt | historial de adquisiciones y política efectiva sin sobrescribir admisión | intent_id + attempt_number; FK a intención; índice base/perfil/estado/lease |
| ra_docproc_storage_dispatch | reserva idempotente por archivo y referencias a padre/hijo | dispatch_key; intent_id + manifest_file_id; cada job no nulo único; FK a intención, archivo y jobs DocumentProcessing/OCR/Office |
| ra_docproc_storage_backfill | operación explícita y checkpoint durable | operation_key; filtros base/gabinete/estado; revisión, lease y presupuesto de lote |

`dispatch_key`: SHA256 lowercase de serialización canónica con dominio `storage-dispatch-v1`, identidad canónica de intención y descriptor de archivo (ordinal, nombre lógico, hash y tamaño). Persistir los mismos bytes canónicos como Base64 en canonical_identity y compararlos al recuperar por digest. No usar solo ids, nombre o path para deduplicar. La unicidad por intención/archivo impide dos reservas para el mismo archivo; el servidor debe comprobar además que el archivo pertenece al manifiesto de la intención. Las FK separadas no comprueban esa relación compuesta.

Creación idempotente: adquirir/bloquear la reserva, insertar padre DocumentProcessing e hijo OCR/Office y guardar referencias usando **la misma conexión y transacción InnoDB**. Configuración/resolución fuera de esa transacción; dentro solo persistencia, nunca OCR ni filesystem. Si falla antes de commit se revierte el conjunto; tras commit, replay recupera referencias y finaliza el vínculo de extracción existente. Los repositorios actuales necesitan vía transaccional: el DDL por sí solo no cierra la ventana padre/hijo. No hacer SELECT seguido de INSERT sin tratar duplicate key ni encolar fuera de transacción y asumir que la reserva basta.

`processor_type`: ocr, office o unsupported. `status` de dispatch: reserved, queued, unsupported o failed. Un job OCR exige ocr_job_id y office_job_id null; Office la regla inversa; unsupported no crea hijo. Esas validaciones y las transiciones son de aplicación, no CHECK ignorados por MySQL 5.1. Se admiten varias reservas aún sin job porque los índices únicos permiten NULL.

`dispatch_attempt`: status running/completed/failed/cancelled/expired; attempt_number positivo coincide con intent.attempts al adquirir. claim_revision y owner fijan el fencing; renovar/publicar exige propietario y revisión vigentes de la intención en la misma transacción. effective_policy_snapshot es JSON versionado y sanitizado sin configuración ejecutable sensible, secretos, paths ni texto documental. No sobrescribir intent.policy_snapshot. Para presupuesto distribuido se bloquea la política base existente en orden fijo y se cuentan reservas/trabajos activos por base/perfil. Expirar un lease no libera un cupo si su hijo sigue ejecutándose. Este contrato requiere implementación y pruebas de dos workers.

`operation_key`: SHA256 de dominio `storage-backfill-operation-v1` + scope_key + gabinete + tipo backfill + clave idempotente administrativa. canonical_request guarda Base64 del payload canónico versionado (identidad, opciones, batchSize) y se compara en replay; misma clave con otro payload es conflicto. No incluye checkpoint, reloj o revisión mutable. Autorización administrativa real antes de crear/reanudar, con actor_id/request_id auditables; el núcleo no añade ACL al procesamiento automático.

Checkpoint: upper_document_id se captura al aceptar para limitar la pasada; last_document_id inicia en cero y solo avanza hasta upper_document_id. batch_size 1..100 y revisión positiva se validan en aplicación. Persistir avance/contadores junto a la admisión idempotente de esa página, con comparación de revision y lease_owner. Estado accepted/running/paused/completed/failed/cancelled. Pausa conserva filas; reanudación recupera desde DB. No backfill al reactivar política ni reintento completo implícito. actor_id no se usa como filtro documental.

Los índices compuestos de texto se mantienen por debajo del límite histórico de 767 bytes de InnoDB con utf8 (máximo 3 bytes/carácter): presupuesto 120*3 + 80*3 + 20 + 8 = 628 bytes; recorrido de backfill 120*3 + 80*3 + 20 + 8 = 628 bytes. No necesitan prefijos truncados ni configuración large_prefix.

## Rollback operativo

Deshabilitar nuevos despachos mediante configuración/política, permitir terminar trabajos en curso y conservar tablas con datos como evidencia/retención. No se proporciona DROP automático: una tabla con reservas, intentos o checkpoint no es descartable. Una reversión física solo procede tras comprobar tablas propias vacías, ausencia de escritores/referencias externas y backup; no tocar jobs ni tablas SCRUM-450. MySQL no revierte CREATE TABLE con ROLLBACK.

## Verificación

La validación debe ejecutar el alta en una base local de prueba aislada con MySQL 5.1 y comprobar índices únicos, FK, persistencia del checkpoint y ausencia de rutinas. Resultados y límites se registran en `../Evidencias/sql-validation.json`. No ejecutar este alta automáticamente sobre la base de aplicación.
