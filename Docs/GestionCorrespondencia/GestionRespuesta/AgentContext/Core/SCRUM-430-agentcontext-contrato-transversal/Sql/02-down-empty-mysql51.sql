-- SCRUM-430. Ejecutar todo en una misma conexion, sin escritores concurrentes.
-- Si hay datos o referencias externas, devuelve BLOCKED y no ejecuta DROP.
SET @s430_owned = (SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE()
  AND TABLE_NAME='ra_context_history_call_evidence' AND ENGINE='InnoDB' AND TABLE_COMMENT='SCRUM-430:v1:call_evidence');
SET @s430_allowed = (@s430_owned=1 AND (SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE
  WHERE REFERENCED_TABLE_SCHEMA=DATABASE() AND REFERENCED_TABLE_NAME='ra_context_history_call_evidence')=0);
SET @s430_sql = IF(@s430_allowed,'SET @s430_allowed = ((SELECT COUNT(*) FROM ra_context_history_call_evidence)=0)','SELECT ''SCRUM430_DOWN_BLOCKED''');
PREPARE s430_statement FROM @s430_sql;
EXECUTE s430_statement;
DEALLOCATE PREPARE s430_statement;
SET @s430_sql = IF(@s430_allowed,'DROP TABLE ra_context_history_call_evidence','SELECT ''SCRUM430_DOWN_BLOCKED''');
PREPARE s430_statement FROM @s430_sql;
EXECUTE s430_statement;
DEALLOCATE PREPARE s430_statement;
