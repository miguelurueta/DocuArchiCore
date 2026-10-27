-- SCRUM-450 v1. MySQL 5.1/InnoDB. Run only against an explicitly selected database.
-- No document content or production activation. DDL commits implicitly; a partial run requires inventory before resuming.
-- The deliberately undefined guard procedures abort with error 1305 on MySQL 5.1 (SIGNAL is unavailable).
DELIMITER $$
CREATE PROCEDURE scrum450_storage_up()
BEGIN
  IF (SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('ra_docproc_storage_policy','ra_docproc_storage_policy_audit','ra_docproc_storage_manifest','ra_docproc_storage_manifest_file','ra_docproc_storage_intent','ra_docproc_storage_extraction_link','ra_docproc_storage_retention_reference')) <> 0 THEN
    CALL scrum450_migration_name_collision();
  END IF;
  IF (SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('ra_docproc_job','ra_docproc_artifact') AND ENGINE='InnoDB') <> 2 THEN
    CALL scrum450_requires_existing_innodb_docproc();
  END IF;
  IF (SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('ra_docproc_job','ra_docproc_artifact') AND COLUMN_NAME='id' AND COLUMN_TYPE LIKE 'bigint%unsigned') <> 2 THEN
    CALL scrum450_requires_unsigned_bigint_docproc_ids();
  END IF;
  CREATE TABLE ra_docproc_storage_policy (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    created_at DATETIME NOT NULL,
    scope_key VARCHAR(120) NOT NULL, cabinet VARCHAR(80) NOT NULL, policy_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    mode VARCHAR(10) CHARACTER SET ascii COLLATE ascii_bin NOT NULL, profile_key VARCHAR(80) NULL, max_bytes BIGINT UNSIGNED NULL,
    max_pages INT UNSIGNED NULL, paused TINYINT NOT NULL DEFAULT 0, revision BIGINT UNSIGNED NOT NULL,
    updated_at DATETIME NULL, updated_by INT NOT NULL, request_id VARCHAR(120) NOT NULL,
    UNIQUE KEY s450_policy_key (policy_key),
    PRIMARY KEY (id)
  ) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_bin COMMENT='SCRUM-450:v1:policy';
  CREATE TABLE ra_docproc_storage_policy_audit (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    created_at DATETIME NOT NULL,
    policy_id BIGINT UNSIGNED NOT NULL, revision BIGINT UNSIGNED NOT NULL, snapshot LONGTEXT NOT NULL,
    actor_id INT NOT NULL, request_id VARCHAR(120) NOT NULL, UNIQUE KEY s450_policy_revision (policy_id,revision),
    CONSTRAINT s450_audit_policy FOREIGN KEY (policy_id) REFERENCES ra_docproc_storage_policy(id) ON DELETE RESTRICT,
    PRIMARY KEY (id)
  ) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_bin COMMENT='SCRUM-450:v1:policy_audit';
  CREATE TABLE ra_docproc_storage_manifest (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    created_at DATETIME NOT NULL,
    scope_key VARCHAR(120) NOT NULL, cabinet VARCHAR(80) NOT NULL, document_id BIGINT UNSIGNED NOT NULL,
    manifest_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL, content_version CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    canonical_manifest LONGTEXT NOT NULL, confirmation_token VARCHAR(120) NOT NULL,
    UNIQUE KEY s450_manifest_key (manifest_key), KEY s450_manifest_document (scope_key,cabinet,document_id),
    PRIMARY KEY (id)
  ) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_bin COMMENT='SCRUM-450:v1:manifest';
  CREATE TABLE ra_docproc_storage_manifest_file (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    created_at DATETIME NOT NULL,
    manifest_id BIGINT UNSIGNED NOT NULL, ordinal INT UNSIGNED NOT NULL, logical_file_id VARCHAR(200) NOT NULL,
    file_hash CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL, size_bytes BIGINT UNSIGNED NOT NULL,
    UNIQUE KEY s450_file_ordinal (manifest_id,ordinal), UNIQUE KEY s450_file_logical (manifest_id,logical_file_id),
    CONSTRAINT s450_file_manifest FOREIGN KEY (manifest_id) REFERENCES ra_docproc_storage_manifest(id) ON DELETE RESTRICT,
    PRIMARY KEY (id)
  ) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_bin COMMENT='SCRUM-450:v1:manifest_file';
  CREATE TABLE ra_docproc_storage_intent (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    created_at DATETIME NOT NULL,
    scope_key VARCHAR(120) NOT NULL, cabinet VARCHAR(80) NOT NULL, document_id BIGINT UNSIGNED NOT NULL,
    admission_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL, admission_identity LONGTEXT NOT NULL,
    dedupe_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NULL, canonical_identity LONGTEXT NULL,
    manifest_id BIGINT UNSIGNED NULL, content_version CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NULL,
    operation VARCHAR(80) NOT NULL, profile_key VARCHAR(80) NOT NULL, profile_version CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    extractor_version VARCHAR(120) NOT NULL, policy_snapshot LONGTEXT NOT NULL, request_id VARCHAR(120) NOT NULL,
    status VARCHAR(40) CHARACTER SET ascii COLLATE ascii_bin NOT NULL, revision BIGINT UNSIGNED NOT NULL, attempts INT UNSIGNED NOT NULL DEFAULT 0,
    lease_owner VARCHAR(120) NULL, lease_until DATETIME NULL, next_attempt_at DATETIME NULL, last_error_code VARCHAR(100) NULL,
    duplicate_of_id BIGINT UNSIGNED NULL, updated_at DATETIME NULL,
    UNIQUE KEY s450_admission_key (admission_key), UNIQUE KEY s450_dedupe_key (dedupe_key),
    KEY s450_dispatch (status,next_attempt_at,id), KEY s450_intent_document (scope_key,cabinet,document_id),
    CONSTRAINT s450_intent_manifest FOREIGN KEY (manifest_id) REFERENCES ra_docproc_storage_manifest(id) ON DELETE RESTRICT,
    CONSTRAINT s450_intent_duplicate FOREIGN KEY (duplicate_of_id) REFERENCES ra_docproc_storage_intent(id) ON DELETE RESTRICT,
    PRIMARY KEY (id)
  ) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_bin COMMENT='SCRUM-450:v1:intent';
  CREATE TABLE ra_docproc_storage_extraction_link (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    created_at DATETIME NOT NULL,
    intent_id BIGINT UNSIGNED NOT NULL, manifest_file_id BIGINT UNSIGNED NOT NULL, docproc_job_id BIGINT UNSIGNED NOT NULL,
    docproc_artifact_id BIGINT UNSIGNED NULL, link_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL, canonical_identity LONGTEXT NOT NULL,
    UNIQUE KEY s450_link_key (link_key), KEY s450_link_job (docproc_job_id),
    CONSTRAINT s450_link_intent FOREIGN KEY (intent_id) REFERENCES ra_docproc_storage_intent(id) ON DELETE RESTRICT,
    CONSTRAINT s450_link_file FOREIGN KEY (manifest_file_id) REFERENCES ra_docproc_storage_manifest_file(id) ON DELETE RESTRICT,
    CONSTRAINT s450_link_job FOREIGN KEY (docproc_job_id) REFERENCES ra_docproc_job(id) ON DELETE RESTRICT,
    CONSTRAINT s450_link_artifact FOREIGN KEY (docproc_artifact_id) REFERENCES ra_docproc_artifact(id) ON DELETE RESTRICT,
    PRIMARY KEY (id)
  ) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_bin COMMENT='SCRUM-450:v1:extraction_link';
  CREATE TABLE ra_docproc_storage_retention_reference (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    created_at DATETIME NOT NULL,
    extraction_link_id BIGINT UNSIGNED NOT NULL, reference_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    consumer VARCHAR(80) NOT NULL, external_reference VARCHAR(200) NOT NULL, released_at DATETIME NULL, released_by INT NULL, release_request_id VARCHAR(120) NULL,
    UNIQUE KEY s450_reference_key (reference_key), KEY s450_active_reference (extraction_link_id,released_at),
    CONSTRAINT s450_reference_link FOREIGN KEY (extraction_link_id) REFERENCES ra_docproc_storage_extraction_link(id) ON DELETE RESTRICT,
    PRIMARY KEY (id)
  ) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_bin COMMENT='SCRUM-450:v1:retention_reference';
END$$
DELIMITER ;
CALL scrum450_storage_up();
DROP PROCEDURE scrum450_storage_up;
