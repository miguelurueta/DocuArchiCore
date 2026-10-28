-- Solo lectura. Revisar tres tablas propias, sus indices y seis FK restrictivas.
SELECT TABLE_NAME,ENGINE,TABLE_COLLATION,TABLE_COMMENT
FROM information_schema.TABLES
WHERE TABLE_SCHEMA=DATABASE()
  AND TABLE_NAME IN ('ra_docproc_storage_dispatch_attempt','ra_docproc_storage_dispatch',
                     'ra_docproc_storage_backfill')
ORDER BY TABLE_NAME;

SELECT TABLE_NAME,INDEX_NAME,NON_UNIQUE,SEQ_IN_INDEX,COLUMN_NAME,SUB_PART
FROM information_schema.STATISTICS
WHERE TABLE_SCHEMA=DATABASE()
  AND TABLE_NAME IN ('ra_docproc_storage_dispatch_attempt','ra_docproc_storage_dispatch',
                     'ra_docproc_storage_backfill')
ORDER BY TABLE_NAME,INDEX_NAME,SEQ_IN_INDEX;

SELECT TABLE_NAME,CONSTRAINT_NAME,REFERENCED_TABLE_NAME,DELETE_RULE,UPDATE_RULE
FROM information_schema.REFERENTIAL_CONSTRAINTS
WHERE CONSTRAINT_SCHEMA=DATABASE()
  AND TABLE_NAME IN ('ra_docproc_storage_dispatch_attempt','ra_docproc_storage_dispatch',
                     'ra_docproc_storage_backfill')
ORDER BY TABLE_NAME,CONSTRAINT_NAME;

SELECT 'ra_docproc_storage_dispatch_attempt' AS table_name,COUNT(*) AS row_count
FROM ra_docproc_storage_dispatch_attempt
UNION ALL
SELECT 'ra_docproc_storage_dispatch',COUNT(*) FROM ra_docproc_storage_dispatch
UNION ALL
SELECT 'ra_docproc_storage_backfill',COUNT(*) FROM ra_docproc_storage_backfill;
