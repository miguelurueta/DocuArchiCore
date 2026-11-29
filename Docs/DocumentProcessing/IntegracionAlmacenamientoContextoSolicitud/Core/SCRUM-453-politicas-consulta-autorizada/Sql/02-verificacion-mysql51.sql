-- Solo lectura. Comparar columnas/indices con 01-up-mysql51.sql.
SELECT TABLE_NAME,ENGINE,TABLE_COMMENT
FROM information_schema.TABLES
WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_docproc_storage_admin_operation';
SHOW CREATE TABLE ra_docproc_storage_admin_operation;
SHOW INDEX FROM ra_docproc_storage_admin_operation;
SELECT COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_docproc_storage_admin_operation'
ORDER BY ORDINAL_POSITION;
SELECT COUNT(*) AS operation_count FROM ra_docproc_storage_admin_operation;
