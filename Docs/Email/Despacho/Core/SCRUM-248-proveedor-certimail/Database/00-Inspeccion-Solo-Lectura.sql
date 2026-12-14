-- SCRUM-248: inspeccion de metadata de la base seleccionada por el operador.
-- Solo lectura. No contiene credenciales ni modifica tablas.
-- Seleccionar la conexion/base autorizada antes de ejecutar. No fija DA ni una base de pruebas.

-- environment
SHOW VARIABLES WHERE Variable_name IN ('version','version_comment','tx_isolation','transaction_isolation','sql_mode','lower_case_table_names','character_set_server','collation_server');

-- tables
SELECT TABLE_NAME,ENGINE,TABLE_COLLATION FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('ra_email_outbox','ra_email_evidencia_certificada','ra_email_idempotencia','ra_email_estado') ORDER BY TABLE_NAME;

-- columns
SELECT TABLE_NAME,COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE,COALESCE(COLUMN_DEFAULT,'<NULL>'),COALESCE(CHARACTER_SET_NAME,''),COALESCE(COLLATION_NAME,''),EXTRA FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('ra_email_outbox','ra_email_evidencia_certificada','ra_email_idempotencia','ra_email_estado') ORDER BY TABLE_NAME,ORDINAL_POSITION;

-- indexes
SELECT TABLE_NAME,INDEX_NAME,NON_UNIQUE,SEQ_IN_INDEX,COLUMN_NAME,COALESCE(SUB_PART,0),INDEX_TYPE FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('ra_email_outbox','ra_email_evidencia_certificada','ra_email_idempotencia','ra_email_estado') ORDER BY TABLE_NAME,INDEX_NAME,SEQ_IN_INDEX;

-- foreign_keys
SELECT TABLE_NAME,COLUMN_NAME,CONSTRAINT_NAME,REFERENCED_TABLE_NAME,REFERENCED_COLUMN_NAME FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('ra_email_outbox','ra_email_evidencia_certificada','ra_email_idempotencia','ra_email_estado') AND REFERENCED_TABLE_NAME IS NOT NULL ORDER BY TABLE_NAME,CONSTRAINT_NAME,ORDINAL_POSITION;

SHOW CREATE TABLE `ra_email_estado`;

SHOW CREATE TABLE `ra_email_evidencia_certificada`;

SHOW CREATE TABLE `ra_email_idempotencia`;

SHOW CREATE TABLE `ra_email_outbox`;
