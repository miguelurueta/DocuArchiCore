-- Servicio OCR - Modelo ra_ocr_
-- Compatible con MySQL 5.1
-- No usa JSON nativo, CHECK constraints ni features modernas.

CREATE TABLE IF NOT EXISTS ra_ocr_engine_config (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  engine_key VARCHAR(80) NOT NULL,
  provider VARCHAR(60) NOT NULL,
  display_name VARCHAR(160) NOT NULL,
  languages VARCHAR(120) NOT NULL DEFAULT 'spa+eng',
  timeout_seconds INT NOT NULL DEFAULT 120,
  max_parallel_jobs INT NOT NULL DEFAULT 2,
  executable_config_json LONGTEXT NULL,
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  created_at DATETIME NOT NULL,
  updated_at DATETIME NULL,
  PRIMARY KEY (id),
  UNIQUE KEY ux_ra_ocr_engine_key (engine_key),
  KEY ix_ra_ocr_engine_provider (provider),
  KEY ix_ra_ocr_engine_active (is_active)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE IF NOT EXISTS ra_ocr_profile_config (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  profile_key VARCHAR(100) NOT NULL,
  engine_config_id BIGINT UNSIGNED NOT NULL,
  source_kind VARCHAR(40) NOT NULL,
  file_extensions VARCHAR(300) NOT NULL,
  force_ocr TINYINT(1) NOT NULL DEFAULT 0,
  redo_ocr TINYINT(1) NOT NULL DEFAULT 0,
  skip_text TINYINT(1) NOT NULL DEFAULT 1,
  deskew TINYINT(1) NOT NULL DEFAULT 1,
  optimize_level INT NOT NULL DEFAULT 1,
  min_text_length INT NOT NULL DEFAULT 80,
  min_mean_confidence DECIMAL(6,2) NOT NULL DEFAULT 60.00,
  max_file_bytes BIGINT UNSIGNED NULL,
  max_pages INT NULL,
  output_pdf_mode VARCHAR(20) NOT NULL DEFAULT 'pdf',
  pdfa_version VARCHAR(20) NULL,
  validate_pdfa TINYINT(1) NOT NULL DEFAULT 0,
  pdfa_failure_action VARCHAR(40) NOT NULL DEFAULT 'deliver_pdf_with_alert',
  retry_policy_json LONGTEXT NULL,
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  created_at DATETIME NOT NULL,
  updated_at DATETIME NULL,
  PRIMARY KEY (id),
  UNIQUE KEY ux_ra_ocr_profile_key (profile_key),
  KEY ix_ra_ocr_profile_engine (engine_config_id),
  KEY ix_ra_ocr_profile_source (source_kind),
  CONSTRAINT fk_ra_ocr_profile_engine
    FOREIGN KEY (engine_config_id)
    REFERENCES ra_ocr_engine_config (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE IF NOT EXISTS ra_ocr_job (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  operation_id VARCHAR(120) NOT NULL,
  stable_source_id VARCHAR(300) NOT NULL,
  input_file_path VARCHAR(1000) NOT NULL,
  input_file_hash CHAR(64) NULL,
  input_file_size_bytes BIGINT UNSIGNED NULL,
  profile_config_id BIGINT UNSIGNED NULL,
  provider VARCHAR(60) NOT NULL,
  status VARCHAR(40) NOT NULL,
  mean_confidence DECIMAL(6,2) NULL,
  text_length INT NULL,
  page_count INT NULL,
  attempt_count INT NOT NULL DEFAULT 0,
  error_code VARCHAR(100) NULL,
  error_message LONGTEXT NULL,
  selected_config_json LONGTEXT NULL,
  started_at DATETIME NULL,
  finished_at DATETIME NULL,
  created_at DATETIME NOT NULL,
  updated_at DATETIME NULL,
  PRIMARY KEY (id),
  KEY ix_ra_ocr_job_operation (operation_id),
  KEY ix_ra_ocr_job_source (stable_source_id(191)),
  KEY ix_ra_ocr_job_status (status),
  KEY ix_ra_ocr_job_profile (profile_config_id),
  KEY ix_ra_ocr_job_created (created_at),
  CONSTRAINT fk_ra_ocr_job_profile
    FOREIGN KEY (profile_config_id)
    REFERENCES ra_ocr_profile_config (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE IF NOT EXISTS ra_ocr_artifact (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  ocr_job_id BIGINT UNSIGNED NOT NULL,
  artifact_type VARCHAR(60) NOT NULL,
  artifact_path VARCHAR(1000) NOT NULL,
  storage_provider VARCHAR(50) NULL,
  storage_root_key VARCHAR(100) NULL,
  relative_path VARCHAR(1000) NULL,
  artifact_hash CHAR(64) NULL,
  size_bytes BIGINT UNSIGNED NULL,
  mime_type VARCHAR(120) NULL,
  retention_policy VARCHAR(60) NOT NULL DEFAULT 'default',
  created_at DATETIME NOT NULL,
  PRIMARY KEY (id),
  KEY ix_ra_ocr_artifact_job (ocr_job_id),
  KEY ix_ra_ocr_artifact_type (artifact_type),
  KEY ix_ra_ocr_artifact_hash (artifact_hash),
  KEY ix_ra_ocr_artifact_path (artifact_path(191)),
  KEY ix_ra_ocr_artifact_storage (storage_provider, storage_root_key),
  KEY ix_ra_ocr_artifact_relative_path (relative_path(191)),
  CONSTRAINT fk_ra_ocr_artifact_job
    FOREIGN KEY (ocr_job_id)
    REFERENCES ra_ocr_job (id)
    ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE IF NOT EXISTS ra_ocr_text_chunk (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  ocr_job_id BIGINT UNSIGNED NOT NULL,
  artifact_id BIGINT UNSIGNED NOT NULL,
  chunk_index INT NOT NULL,
  chunk_text MEDIUMTEXT NOT NULL,
  chunk_hash CHAR(64) NULL,
  char_start INT NULL,
  char_end INT NULL,
  token_count INT NULL,
  page_number INT NULL,
  created_at DATETIME NOT NULL,
  PRIMARY KEY (id),
  KEY ix_ra_ocr_text_chunk_job (ocr_job_id),
  KEY ix_ra_ocr_text_chunk_artifact (artifact_id),
  KEY ix_ra_ocr_text_chunk_job_index (ocr_job_id, chunk_index),
  CONSTRAINT fk_ra_ocr_text_chunk_job
    FOREIGN KEY (ocr_job_id)
    REFERENCES ra_ocr_job (id)
    ON DELETE CASCADE,
  CONSTRAINT fk_ra_ocr_text_chunk_artifact
    FOREIGN KEY (artifact_id)
    REFERENCES ra_ocr_artifact (id)
    ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO ra_ocr_engine_config (
  engine_key,
  provider,
  display_name,
  languages,
  timeout_seconds,
  max_parallel_jobs,
  executable_config_json,
  is_active,
  created_at
)
SELECT
  'ocrmypdf-local-default',
  'OcrMyPdfLocal',
  'OCRmyPDF local + Tesseract',
  'spa+eng',
  120,
  2,
  '{"tesseractExecutablePath":"C:\\\\Program Files\\\\Tesseract-OCR\\\\tesseract.exe","ocrMyPdfExecutablePath":"C:\\\\Python314\\\\Scripts\\\\ocrmypdf.exe","ghostscriptExecutablePath":"C:\\\\Program Files\\\\gs\\\\gs10.07.1\\\\bin\\\\gswin64c.exe"}',
  1,
  NOW()
FROM DUAL
WHERE NOT EXISTS (
  SELECT 1 FROM ra_ocr_engine_config WHERE engine_key = 'ocrmypdf-local-default'
);

INSERT INTO ra_ocr_engine_config (
  engine_key,
  provider,
  display_name,
  languages,
  timeout_seconds,
  max_parallel_jobs,
  executable_config_json,
  is_active,
  created_at
)
SELECT
  'tesseract-local-image-default',
  'TesseractLocal',
  'Tesseract local imagenes',
  'spa+eng',
  120,
  2,
  '{"tesseractExecutablePath":"C:\\\\Program Files\\\\Tesseract-OCR\\\\tesseract.exe"}',
  1,
  NOW()
FROM DUAL
WHERE NOT EXISTS (
  SELECT 1 FROM ra_ocr_engine_config WHERE engine_key = 'tesseract-local-image-default'
);

INSERT INTO ra_ocr_profile_config (
  profile_key,
  engine_config_id,
  source_kind,
  file_extensions,
  force_ocr,
  redo_ocr,
  skip_text,
  deskew,
  optimize_level,
  min_text_length,
  min_mean_confidence,
  max_file_bytes,
  max_pages,
  output_pdf_mode,
  pdfa_version,
  validate_pdfa,
  pdfa_failure_action,
  retry_policy_json,
  is_active,
  created_at
)
SELECT
  'pdf-scanned-or-corrupt-default',
  e.id,
  'pdf',
  '.pdf',
  1,
  0,
  0,
  1,
  1,
  80,
  60.00,
  32212254720,
  NULL,
  'pdf',
  NULL,
  0,
  'deliver_pdf_with_alert',
  '{"maxAttempts":2,"retryStatuses":["failed","low_quality"]}',
  1,
  NOW()
FROM ra_ocr_engine_config e
WHERE e.engine_key = 'ocrmypdf-local-default'
  AND NOT EXISTS (
    SELECT 1 FROM ra_ocr_profile_config p
    WHERE p.profile_key = 'pdf-scanned-or-corrupt-default'
  );

INSERT INTO ra_ocr_profile_config (
  profile_key,
  engine_config_id,
  source_kind,
  file_extensions,
  force_ocr,
  redo_ocr,
  skip_text,
  deskew,
  optimize_level,
  min_text_length,
  min_mean_confidence,
  max_file_bytes,
  max_pages,
  output_pdf_mode,
  pdfa_version,
  validate_pdfa,
  pdfa_failure_action,
  retry_policy_json,
  is_active,
  created_at
)
SELECT
  'pdf-pdfa-preservation-default',
  e.id,
  'pdf',
  '.pdf',
  1,
  0,
  0,
  1,
  1,
  80,
  60.00,
  32212254720,
  NULL,
  'pdfa',
  'pdfa-2',
  1,
  'deliver_pdf_with_alert',
  '{"maxAttempts":2,"retryStatuses":["failed","pdfa_generation_failed","pdfa_validation_failed"]}',
  1,
  NOW()
FROM ra_ocr_engine_config e
WHERE e.engine_key = 'ocrmypdf-local-default'
  AND NOT EXISTS (
    SELECT 1 FROM ra_ocr_profile_config p
    WHERE p.profile_key = 'pdf-pdfa-preservation-default'
  );

INSERT INTO ra_ocr_profile_config (
  profile_key,
  engine_config_id,
  source_kind,
  file_extensions,
  force_ocr,
  redo_ocr,
  skip_text,
  deskew,
  optimize_level,
  min_text_length,
  min_mean_confidence,
  max_file_bytes,
  max_pages,
  output_pdf_mode,
  pdfa_version,
  validate_pdfa,
  pdfa_failure_action,
  retry_policy_json,
  is_active,
  created_at
)
SELECT
  'image-raster-default',
  e.id,
  'image',
  '.jpg,.jpeg,.png,.tif,.tiff,.bmp',
  0,
  0,
  0,
  0,
  0,
  80,
  60.00,
  32212254720,
  NULL,
  'none',
  NULL,
  0,
  'keep_text_only',
  '{"maxAttempts":2,"retryStatuses":["failed","low_quality"]}',
  1,
  NOW()
FROM ra_ocr_engine_config e
WHERE e.engine_key = 'tesseract-local-image-default'
  AND NOT EXISTS (
    SELECT 1 FROM ra_ocr_profile_config p
    WHERE p.profile_key = 'image-raster-default'
  );

-- Validacion rapida:
-- SELECT * FROM ra_ocr_engine_config;
-- SELECT * FROM ra_ocr_profile_config;
