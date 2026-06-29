CREATE TABLE IF NOT EXISTS ra_ocr_engine_config (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  engine_key VARCHAR(80) NOT NULL,
  provider VARCHAR(80) NOT NULL,
  display_name VARCHAR(160) NOT NULL,
  languages VARCHAR(80) NOT NULL DEFAULT 'spa+eng',
  timeout_seconds INT NOT NULL DEFAULT 120,
  max_parallel_jobs INT NOT NULL DEFAULT 1,
  executable_config_json JSON NULL,
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at DATETIME NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY ux_ra_ocr_engine_key (engine_key),
  KEY ix_ra_ocr_engine_provider (provider),
  KEY ix_ra_ocr_engine_active (is_active)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS ra_ocr_profile_config (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  profile_key VARCHAR(120) NOT NULL,
  engine_config_id BIGINT UNSIGNED NOT NULL,
  source_kind VARCHAR(60) NOT NULL,
  file_extensions VARCHAR(255) NOT NULL DEFAULT '*',
  force_ocr TINYINT(1) NOT NULL DEFAULT 1,
  redo_ocr TINYINT(1) NOT NULL DEFAULT 0,
  skip_text TINYINT(1) NOT NULL DEFAULT 0,
  deskew TINYINT(1) NOT NULL DEFAULT 1,
  optimize_level INT NOT NULL DEFAULT 1,
  min_text_length INT NOT NULL DEFAULT 80,
  min_mean_confidence DECIMAL(5,2) NOT NULL DEFAULT 60.00,
  max_file_bytes BIGINT UNSIGNED NULL,
  max_pages INT NULL,
  output_pdf_mode VARCHAR(40) NOT NULL DEFAULT 'pdf',
  pdfa_version VARCHAR(20) NULL,
  validate_pdfa TINYINT(1) NOT NULL DEFAULT 0,
  pdfa_failure_action VARCHAR(60) NOT NULL DEFAULT 'fallback_pdf',
  retry_policy_json JSON NULL,
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at DATETIME NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY ux_ra_ocr_profile_key (profile_key),
  KEY ix_ra_ocr_profile_engine (engine_config_id),
  KEY ix_ra_ocr_profile_source (source_kind),
  KEY ix_ra_ocr_profile_created (created_at),
  CONSTRAINT fk_ra_ocr_profile_engine FOREIGN KEY (engine_config_id)
    REFERENCES ra_ocr_engine_config (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS ra_ocr_job (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  operation_id VARCHAR(80) NOT NULL,
  stable_source_id VARCHAR(160) NOT NULL,
  input_file_path VARCHAR(1024) NULL,
  input_file_hash VARCHAR(128) NULL,
  input_file_size_bytes BIGINT UNSIGNED NULL,
  profile_config_id BIGINT UNSIGNED NULL,
  provider VARCHAR(80) NOT NULL,
  status VARCHAR(40) NOT NULL DEFAULT 'prepared',
  mean_confidence DECIMAL(5,2) NULL,
  text_length INT NULL,
  page_count INT NULL,
  attempt_count INT NOT NULL DEFAULT 0,
  error_code VARCHAR(120) NULL,
  error_message VARCHAR(512) NULL,
  selected_config_json JSON NULL,
  started_at DATETIME NULL,
  finished_at DATETIME NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at DATETIME NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY ix_ra_ocr_job_operation (operation_id),
  KEY ix_ra_ocr_job_source (stable_source_id),
  KEY ix_ra_ocr_job_status (status),
  KEY ix_ra_ocr_job_profile (profile_config_id),
  KEY ix_ra_ocr_job_created (created_at),
  CONSTRAINT fk_ra_ocr_job_profile FOREIGN KEY (profile_config_id)
    REFERENCES ra_ocr_profile_config (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS ra_ocr_artifact (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  ocr_job_id BIGINT UNSIGNED NOT NULL,
  artifact_type VARCHAR(80) NOT NULL,
  artifact_path VARCHAR(1024) NULL,
  artifact_hash VARCHAR(128) NULL,
  size_bytes BIGINT UNSIGNED NULL,
  mime_type VARCHAR(160) NULL,
  retention_policy VARCHAR(80) NOT NULL DEFAULT 'default',
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY ix_ra_ocr_artifact_job (ocr_job_id),
  KEY ix_ra_ocr_artifact_type (artifact_type),
  KEY ix_ra_ocr_artifact_hash (artifact_hash),
  CONSTRAINT fk_ra_ocr_artifact_job FOREIGN KEY (ocr_job_id)
    REFERENCES ra_ocr_job (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

INSERT INTO ra_ocr_engine_config (
  engine_key, provider, display_name, languages, timeout_seconds, max_parallel_jobs, executable_config_json, is_active
) VALUES (
  'ocrmypdf-local', 'OcrMyPdfLocal', 'OCRmyPDF local', 'spa+eng', 180, 2,
  JSON_OBJECT('binaryPolicy', 'appsettings-env-fallback', 'ocrmypdf', null, 'tesseract', null, 'ghostscript', null),
  1
) ON DUPLICATE KEY UPDATE
  provider = VALUES(provider),
  display_name = VALUES(display_name),
  languages = VALUES(languages),
  timeout_seconds = VALUES(timeout_seconds),
  max_parallel_jobs = VALUES(max_parallel_jobs),
  updated_at = CURRENT_TIMESTAMP;

INSERT INTO ra_ocr_profile_config (
  profile_key, engine_config_id, source_kind, file_extensions, force_ocr, redo_ocr, skip_text,
  deskew, optimize_level, min_text_length, min_mean_confidence, max_file_bytes, max_pages,
  output_pdf_mode, pdfa_version, validate_pdfa, pdfa_failure_action, retry_policy_json, is_active
) SELECT
  'pdf-standard', id, 'pdf', 'pdf', 1, 0, 0,
  1, 1, 80, 60.00, NULL, NULL,
  'pdf', NULL, 0, 'fallback_pdf', JSON_OBJECT('maxAttempts', 1), 1
FROM ra_ocr_engine_config
WHERE engine_key = 'ocrmypdf-local'
ON DUPLICATE KEY UPDATE
  engine_config_id = VALUES(engine_config_id),
  source_kind = VALUES(source_kind),
  file_extensions = VALUES(file_extensions),
  updated_at = CURRENT_TIMESTAMP;
