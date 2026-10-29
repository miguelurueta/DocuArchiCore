-- Solo lectura. Seleccionar primero la base de destino.
SELECT DATABASE() AS selected_database, VERSION() AS server_version;

-- Deben aparecer las cinco dependencias, todas InnoDB e id bigint unsigned.
SELECT t.TABLE_NAME,t.ENGINE,c.COLUMN_TYPE,c.COLUMN_KEY
FROM information_schema.TABLES t
JOIN information_schema.COLUMNS c
  ON c.TABLE_SCHEMA=t.TABLE_SCHEMA AND c.TABLE_NAME=t.TABLE_NAME AND c.COLUMN_NAME='id'
WHERE t.TABLE_SCHEMA=DATABASE()
  AND t.TABLE_NAME IN ('ra_docproc_storage_intent','ra_docproc_storage_manifest_file',
                      'ra_docproc_job','ra_ocr_job','ra_office_job')
ORDER BY t.TABLE_NAME;

-- Debe devolver cero filas. Si aparece cualquier nombre, detenerse e inventariar.
SELECT TABLE_NAME,ENGINE,TABLE_COMMENT
FROM information_schema.TABLES
WHERE TABLE_SCHEMA=DATABASE()
  AND TABLE_NAME IN ('ra_docproc_storage_dispatch_attempt','ra_docproc_storage_dispatch',
                     'ra_docproc_storage_backfill')
ORDER BY TABLE_NAME;

-- Comparar estas definiciones con las dependencias esperadas en README.md.
SHOW CREATE TABLE ra_docproc_storage_intent;
SHOW CREATE TABLE ra_docproc_storage_manifest_file;
SHOW CREATE TABLE ra_docproc_job;
SHOW CREATE TABLE ra_ocr_job;
SHOW CREATE TABLE ra_office_job;
