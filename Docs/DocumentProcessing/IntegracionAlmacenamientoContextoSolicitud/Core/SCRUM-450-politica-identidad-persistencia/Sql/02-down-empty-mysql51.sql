-- SCRUM-450 guarded rollback: refuses nonempty, foreign-owned or externally referenced integration tables.
-- Never disables FOREIGN_KEY_CHECKS; never drops ra_docproc_job, artifacts, OCR or unrelated tables.
DELIMITER $$
CREATE PROCEDURE scrum450_storage_down()
BEGIN
  IF (SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('ra_docproc_storage_policy','ra_docproc_storage_policy_audit','ra_docproc_storage_manifest','ra_docproc_storage_manifest_file','ra_docproc_storage_intent','ra_docproc_storage_extraction_link','ra_docproc_storage_retention_reference')
      AND TABLE_COMMENT LIKE 'SCRUM-450:v1:%' AND ENGINE='InnoDB') <> 7 THEN
    CALL scrum450_rollback_requires_owned_complete_schema();
  END IF;
  IF (SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE WHERE REFERENCED_TABLE_SCHEMA=DATABASE()
      AND REFERENCED_TABLE_NAME IN ('ra_docproc_storage_policy','ra_docproc_storage_policy_audit','ra_docproc_storage_manifest','ra_docproc_storage_manifest_file','ra_docproc_storage_intent','ra_docproc_storage_extraction_link','ra_docproc_storage_retention_reference') AND (TABLE_SCHEMA<>DATABASE() OR TABLE_NAME NOT IN ('ra_docproc_storage_policy','ra_docproc_storage_policy_audit','ra_docproc_storage_manifest','ra_docproc_storage_manifest_file','ra_docproc_storage_intent','ra_docproc_storage_extraction_link','ra_docproc_storage_retention_reference'))) <> 0 THEN
    CALL scrum450_rollback_has_external_dependencies();
  END IF;
  IF (SELECT COUNT(*) FROM ra_docproc_storage_policy) <> 0
      OR (SELECT COUNT(*) FROM ra_docproc_storage_policy_audit) <> 0
      OR (SELECT COUNT(*) FROM ra_docproc_storage_manifest) <> 0
      OR (SELECT COUNT(*) FROM ra_docproc_storage_manifest_file) <> 0
      OR (SELECT COUNT(*) FROM ra_docproc_storage_intent) <> 0
      OR (SELECT COUNT(*) FROM ra_docproc_storage_extraction_link) <> 0
      OR (SELECT COUNT(*) FROM ra_docproc_storage_retention_reference) <> 0 THEN
    CALL scrum450_rollback_requires_empty_tables();
  END IF;
  DROP TABLE ra_docproc_storage_retention_reference;
  DROP TABLE ra_docproc_storage_extraction_link;
  DROP TABLE ra_docproc_storage_intent;
  DROP TABLE ra_docproc_storage_manifest_file;
  DROP TABLE ra_docproc_storage_manifest;
  DROP TABLE ra_docproc_storage_policy_audit;
  DROP TABLE ra_docproc_storage_policy;
END$$
DELIMITER ;
CALL scrum450_storage_down();
DROP PROCEDURE scrum450_storage_down;
