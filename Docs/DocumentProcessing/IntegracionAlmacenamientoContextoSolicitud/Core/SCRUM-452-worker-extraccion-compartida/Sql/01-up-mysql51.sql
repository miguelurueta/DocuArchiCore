-- SCRUM-452 v1. MySQL 5.1, InnoDB, utf8.
-- Seleccionar la base de destino y revisar 00-preflight-mysql51.sql primero.
-- Ejecutar cada sentencia por separado y detenerse ante el primer error.
-- DDL no transaccional. No volver a ejecutar sobre una migracion parcial.
-- Dependencias existentes: ra_docproc_storage_intent, ra_docproc_storage_manifest_file,
-- ra_docproc_job, ra_ocr_job y ra_office_job, InnoDB con id BIGINT UNSIGNED.
-- Alta aditiva: no modifica tablas anteriores, no crea rutinas ni activa OCR.

CREATE TABLE ra_docproc_storage_dispatch_attempt (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  intent_id BIGINT UNSIGNED NOT NULL,
  attempt_number INT UNSIGNED NOT NULL,
  scope_key VARCHAR(120) NOT NULL,
  profile_key VARCHAR(80) NOT NULL,
  owner VARCHAR(120) NOT NULL,
  claim_revision BIGINT UNSIGNED NOT NULL,
  lease_until DATETIME NOT NULL,
  status VARCHAR(20) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  effective_policy_snapshot LONGTEXT NOT NULL,
  request_id VARCHAR(120) NOT NULL,
  last_error_code VARCHAR(100) CHARACTER SET ascii COLLATE ascii_bin NULL,
  started_at DATETIME NOT NULL,
  finished_at DATETIME NULL,
  PRIMARY KEY (id),
  UNIQUE KEY s452_attempt_number (intent_id,attempt_number),
  KEY s452_attempt_budget (scope_key,profile_key,status,lease_until),
  CONSTRAINT s452_attempt_intent FOREIGN KEY (intent_id)
    REFERENCES ra_docproc_storage_intent(id) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_bin COMMENT='SCRUM-452:v1:dispatch_attempt';

CREATE TABLE ra_docproc_storage_dispatch (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  intent_id BIGINT UNSIGNED NOT NULL,
  manifest_file_id BIGINT UNSIGNED NOT NULL,
  dispatch_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  canonical_identity LONGTEXT NOT NULL,
  processor_type VARCHAR(20) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  docproc_job_id BIGINT UNSIGNED NULL,
  ocr_job_id BIGINT UNSIGNED NULL,
  office_job_id BIGINT UNSIGNED NULL,
  status VARCHAR(20) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  revision BIGINT UNSIGNED NOT NULL DEFAULT 1,
  created_at DATETIME NOT NULL,
  updated_at DATETIME NULL,
  PRIMARY KEY (id),
  UNIQUE KEY s452_dispatch_key (dispatch_key),
  UNIQUE KEY s452_dispatch_file (intent_id,manifest_file_id),
  UNIQUE KEY s452_dispatch_docproc (docproc_job_id),
  UNIQUE KEY s452_dispatch_ocr (ocr_job_id),
  UNIQUE KEY s452_dispatch_office (office_job_id),
  KEY s452_dispatch_recovery (status,id),
  KEY s452_dispatch_manifest_file (manifest_file_id),
  CONSTRAINT s452_dispatch_intent FOREIGN KEY (intent_id)
    REFERENCES ra_docproc_storage_intent(id) ON DELETE RESTRICT,
  CONSTRAINT s452_dispatch_file FOREIGN KEY (manifest_file_id)
    REFERENCES ra_docproc_storage_manifest_file(id) ON DELETE RESTRICT,
  CONSTRAINT s452_dispatch_docproc FOREIGN KEY (docproc_job_id)
    REFERENCES ra_docproc_job(id) ON DELETE RESTRICT,
  CONSTRAINT s452_dispatch_ocr FOREIGN KEY (ocr_job_id)
    REFERENCES ra_ocr_job(id) ON DELETE RESTRICT,
  CONSTRAINT s452_dispatch_office FOREIGN KEY (office_job_id)
    REFERENCES ra_office_job(id) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_bin COMMENT='SCRUM-452:v1:dispatch';

CREATE TABLE ra_docproc_storage_backfill (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  operation_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  canonical_request LONGTEXT NOT NULL,
  scope_key VARCHAR(120) NOT NULL,
  cabinet VARCHAR(80) NOT NULL,
  status VARCHAR(20) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  checkpoint_version INT UNSIGNED NOT NULL DEFAULT 1,
  last_document_id BIGINT UNSIGNED NOT NULL DEFAULT 0,
  upper_document_id BIGINT UNSIGNED NOT NULL,
  batch_size INT UNSIGNED NOT NULL,
  processed_count BIGINT UNSIGNED NOT NULL DEFAULT 0,
  skipped_count BIGINT UNSIGNED NOT NULL DEFAULT 0,
  failed_count BIGINT UNSIGNED NOT NULL DEFAULT 0,
  revision BIGINT UNSIGNED NOT NULL DEFAULT 1,
  attempts INT UNSIGNED NOT NULL DEFAULT 0,
  lease_owner VARCHAR(120) NULL,
  lease_until DATETIME NULL,
  next_attempt_at DATETIME NULL,
  last_error_code VARCHAR(100) CHARACTER SET ascii COLLATE ascii_bin NULL,
  actor_id INT NOT NULL,
  request_id VARCHAR(120) NOT NULL,
  created_at DATETIME NOT NULL,
  updated_at DATETIME NULL,
  finished_at DATETIME NULL,
  PRIMARY KEY (id),
  UNIQUE KEY s452_backfill_operation (operation_key),
  KEY s452_backfill_scope (scope_key,cabinet,status,id),
  KEY s452_backfill_resume (status,next_attempt_at,id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_bin COMMENT='SCRUM-452:v1:backfill';
