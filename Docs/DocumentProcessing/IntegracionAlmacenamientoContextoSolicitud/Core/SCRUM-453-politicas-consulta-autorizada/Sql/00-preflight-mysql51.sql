-- Solo lectura. Seleccionar la base de destino antes de revisar.
SELECT DATABASE() AS selected_database, VERSION() AS server_version;

-- Las dos dependencias deben existir con InnoDB e id BIGINT UNSIGNED.
SELECT t.TABLE_NAME,t.ENGINE,c.COLUMN_TYPE,c.COLUMN_KEY
FROM information_schema.TABLES t
JOIN information_schema.COLUMNS c
  ON c.TABLE_SCHEMA=t.TABLE_SCHEMA AND c.TABLE_NAME=t.TABLE_NAME AND c.COLUMN_NAME='id'
WHERE t.TABLE_SCHEMA=DATABASE()
  AND t.TABLE_NAME IN ('ra_docproc_storage_intent','ra_docproc_storage_backfill')
ORDER BY t.TABLE_NAME;

-- Debe devolver cero filas antes de alta. Una tabla previa exige inventario,
-- nunca CREATE IF NOT EXISTS que oculte un contrato incompatible.
SELECT TABLE_NAME,ENGINE,TABLE_COMMENT
FROM information_schema.TABLES
WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_docproc_storage_admin_operation';

SHOW CREATE TABLE ra_docproc_storage_intent;
SHOW CREATE TABLE ra_docproc_storage_backfill;
