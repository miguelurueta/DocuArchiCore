-- SCRUM-450 v2 guarded rollback, MySQL 5.1. Run the entire file in one connection.
-- No stored routines or custom delimiter. BLOCKED means no table is dropped.
-- Never disables FOREIGN_KEY_CHECKS or drops existing jobs, artifacts or unrelated tables.
SET @scrum450_down_allowed = (
  DATABASE() IS NOT NULL
  AND (SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE()
    AND TABLE_NAME IN ('ra_docproc_storage_policy','ra_docproc_storage_policy_audit','ra_docproc_storage_manifest','ra_docproc_storage_manifest_file','ra_docproc_storage_intent','ra_docproc_storage_extraction_link','ra_docproc_storage_retention_reference')
    AND TABLE_COMMENT LIKE 'SCRUM-450:v1:%' AND ENGINE='InnoDB') = 7
  AND (SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE WHERE REFERENCED_TABLE_SCHEMA=DATABASE()
    AND REFERENCED_TABLE_NAME IN ('ra_docproc_storage_policy','ra_docproc_storage_policy_audit','ra_docproc_storage_manifest','ra_docproc_storage_manifest_file','ra_docproc_storage_intent','ra_docproc_storage_extraction_link','ra_docproc_storage_retention_reference')
    AND (TABLE_SCHEMA<>DATABASE() OR TABLE_NAME NOT IN ('ra_docproc_storage_policy','ra_docproc_storage_policy_audit','ra_docproc_storage_manifest','ra_docproc_storage_manifest_file','ra_docproc_storage_intent','ra_docproc_storage_extraction_link','ra_docproc_storage_retention_reference'))) = 0
);
SET @scrum450_sql = IF(@scrum450_down_allowed,
'SET @scrum450_down_allowed = ((SELECT COUNT(*) FROM ra_docproc_storage_policy) = 0 AND (SELECT COUNT(*) FROM ra_docproc_storage_policy_audit) = 0 AND (SELECT COUNT(*) FROM ra_docproc_storage_manifest) = 0 AND (SELECT COUNT(*) FROM ra_docproc_storage_manifest_file) = 0 AND (SELECT COUNT(*) FROM ra_docproc_storage_intent) = 0 AND (SELECT COUNT(*) FROM ra_docproc_storage_extraction_link) = 0 AND (SELECT COUNT(*) FROM ra_docproc_storage_retention_reference) = 0)',
'SELECT ''SCRUM450_DOWN_BLOCKED: require seven owned InnoDB tables and no external references'' AS migration_status');
PREPARE scrum450_statement FROM @scrum450_sql;
EXECUTE scrum450_statement;
DEALLOCATE PREPARE scrum450_statement;

SET @scrum450_sql = IF(@scrum450_down_allowed,
'DROP TABLE ra_docproc_storage_retention_reference',
'SELECT ''SCRUM450_DOWN_BLOCKED: require seven owned empty tables without external references'' AS migration_status');
PREPARE scrum450_statement FROM @scrum450_sql;
EXECUTE scrum450_statement;
DEALLOCATE PREPARE scrum450_statement;

SET @scrum450_sql = IF(@scrum450_down_allowed,
'DROP TABLE ra_docproc_storage_extraction_link',
'SELECT ''SCRUM450_DOWN_BLOCKED: require seven owned empty tables without external references'' AS migration_status');
PREPARE scrum450_statement FROM @scrum450_sql;
EXECUTE scrum450_statement;
DEALLOCATE PREPARE scrum450_statement;

SET @scrum450_sql = IF(@scrum450_down_allowed,
'DROP TABLE ra_docproc_storage_intent',
'SELECT ''SCRUM450_DOWN_BLOCKED: require seven owned empty tables without external references'' AS migration_status');
PREPARE scrum450_statement FROM @scrum450_sql;
EXECUTE scrum450_statement;
DEALLOCATE PREPARE scrum450_statement;

SET @scrum450_sql = IF(@scrum450_down_allowed,
'DROP TABLE ra_docproc_storage_manifest_file',
'SELECT ''SCRUM450_DOWN_BLOCKED: require seven owned empty tables without external references'' AS migration_status');
PREPARE scrum450_statement FROM @scrum450_sql;
EXECUTE scrum450_statement;
DEALLOCATE PREPARE scrum450_statement;

SET @scrum450_sql = IF(@scrum450_down_allowed,
'DROP TABLE ra_docproc_storage_manifest',
'SELECT ''SCRUM450_DOWN_BLOCKED: require seven owned empty tables without external references'' AS migration_status');
PREPARE scrum450_statement FROM @scrum450_sql;
EXECUTE scrum450_statement;
DEALLOCATE PREPARE scrum450_statement;

SET @scrum450_sql = IF(@scrum450_down_allowed,
'DROP TABLE ra_docproc_storage_policy_audit',
'SELECT ''SCRUM450_DOWN_BLOCKED: require seven owned empty tables without external references'' AS migration_status');
PREPARE scrum450_statement FROM @scrum450_sql;
EXECUTE scrum450_statement;
DEALLOCATE PREPARE scrum450_statement;

SET @scrum450_sql = IF(@scrum450_down_allowed,
'DROP TABLE ra_docproc_storage_policy',
'SELECT ''SCRUM450_DOWN_BLOCKED: require seven owned empty tables without external references'' AS migration_status');
PREPARE scrum450_statement FROM @scrum450_sql;
EXECUTE scrum450_statement;
DEALLOCATE PREPARE scrum450_statement;
