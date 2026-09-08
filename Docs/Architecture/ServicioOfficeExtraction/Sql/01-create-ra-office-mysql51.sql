-- Servicio Office Extraction - Modelo ra_office_
-- Compatible con MySQL 5.1
-- No usa JSON nativo, CHECK constraints ni features modernas.

CREATE TABLE IF NOT EXISTS ra_office_engine_config (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  engine_key VARCHAR(80) NOT NULL,
  provider VARCHAR(60) NOT NULL,
  display_name VARCHAR(160) NOT NULL,
  supported_extensions VARCHAR(300) NOT NULL DEFAULT '*',
  timeout_seconds INT NOT NULL DEFAULT 60,
  max_parallel_jobs INT NOT NULL DEFAULT 1,
  executable_config_json LONGTEXT NULL,
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  created_at DATETIME NOT NULL,
  updated_at DATETIME NULL,
  PRIMARY KEY (id),
  UNIQUE KEY ux_ra_office_engine_key (engine_key),
  KEY ix_ra_office_engine_provider (provider),
  KEY ix_ra_office_engine_active (is_active)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE IF NOT EXISTS ra_office_profile_config (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  profile_key VARCHAR(100) NOT NULL,
  engine_config_id BIGINT UNSIGNED NOT NULL,
  file_extensions VARCHAR(300) NOT NULL,
  enable_text_extraction TINYINT(1) NOT NULL DEFAULT 1,
  enable_legacy_conversion TINYINT(1) NOT NULL DEFAULT 0,
  max_chars INT NOT NULL DEFAULT 120000,
  max_worksheets INT NULL,
  max_rows_per_sheet INT NULL,
  max_cells_per_row INT NULL,
  max_converted_file_bytes BIGINT UNSIGNED NULL,
  conversion_timeout_seconds INT NOT NULL DEFAULT 60,
  output_document_mode VARCHAR(20) NOT NULL DEFAULT 'none',
  pdfa_version VARCHAR(20) NULL,
  conversion_failure_action VARCHAR(40) NOT NULL DEFAULT 'fail_job',
  retry_policy_json LONGTEXT NULL,
  artifact_policy VARCHAR(60) NOT NULL DEFAULT 'default',
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  created_at DATETIME NOT NULL,
  updated_at DATETIME NULL,
  PRIMARY KEY (id),
  UNIQUE KEY ux_ra_office_profile_key (profile_key),
  KEY ix_ra_office_profile_engine (engine_config_id),
  CONSTRAINT fk_ra_office_profile_engine
    FOREIGN KEY (engine_config_id)
    REFERENCES ra_office_engine_config (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE IF NOT EXISTS ra_office_job (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  operation_id VARCHAR(120) NOT NULL,
  stable_source_id VARCHAR(300) NOT NULL,
  input_file_path VARCHAR(1000) NOT NULL,
  input_file_hash CHAR(64) NULL,
  input_file_size_bytes BIGINT UNSIGNED NULL,
  profile_config_id BIGINT UNSIGNED NULL,
  provider VARCHAR(60) NOT NULL,
  status VARCHAR(40) NOT NULL,
  text_length INT NULL,
  sheet_count INT NULL,
  page_count INT NULL,
  converted_file_path VARCHAR(1000) NULL,
  attempt_count INT NOT NULL DEFAULT 0,
  error_code VARCHAR(100) NULL,
  error_message LONGTEXT NULL,
  selected_config_json LONGTEXT NULL,
  started_at DATETIME NULL,
  finished_at DATETIME NULL,
  created_at DATETIME NOT NULL,
  updated_at DATETIME NULL,
  PRIMARY KEY (id),
  KEY ix_ra_office_job_operation (operation_id),
  KEY ix_ra_office_job_source (stable_source_id(191)),
  KEY ix_ra_office_job_status (status),
  KEY ix_ra_office_job_profile (profile_config_id),
  KEY ix_ra_office_job_created (created_at),
  CONSTRAINT fk_ra_office_job_profile
    FOREIGN KEY (profile_config_id)
    REFERENCES ra_office_profile_config (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE IF NOT EXISTS ra_office_artifact (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  office_job_id BIGINT UNSIGNED NOT NULL,
  artifact_type VARCHAR(60) NOT NULL,
  artifact_path VARCHAR(1000) NOT NULL,
  storage_provider VARCHAR(60) NULL,
  storage_root_key VARCHAR(80) NULL,
  relative_path VARCHAR(1000) NULL,
  artifact_hash CHAR(64) NULL,
  size_bytes BIGINT UNSIGNED NULL,
  mime_type VARCHAR(120) NULL,
  retention_policy VARCHAR(60) NOT NULL DEFAULT 'default',
  created_at DATETIME NOT NULL,
  PRIMARY KEY (id),
  KEY ix_ra_office_artifact_job (office_job_id),
  KEY ix_ra_office_artifact_type (artifact_type),
  KEY ix_ra_office_artifact_hash (artifact_hash),
  KEY ix_ra_office_artifact_path (artifact_path(191)),
  KEY ix_ra_office_artifact_relative (relative_path(191)),
  CONSTRAINT fk_ra_office_artifact_job
    FOREIGN KEY (office_job_id)
    REFERENCES ra_office_job (id)
    ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE IF NOT EXISTS ra_office_text_chunk (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  office_job_id BIGINT UNSIGNED NOT NULL,
  artifact_id BIGINT UNSIGNED NOT NULL,
  chunk_index INT NOT NULL,
  chunk_text LONGTEXT NOT NULL,
  chunk_hash CHAR(64) NULL,
  char_start INT NULL,
  char_end INT NULL,
  token_count INT NULL,
  page_number INT NULL,
  created_at DATETIME NOT NULL,
  PRIMARY KEY (id),
  KEY ix_ra_office_chunk_job (office_job_id),
  KEY ix_ra_office_chunk_artifact (artifact_id),
  KEY ix_ra_office_chunk_index (office_job_id, chunk_index),
  KEY ix_ra_office_chunk_hash (chunk_hash),
  CONSTRAINT fk_ra_office_chunk_job
    FOREIGN KEY (office_job_id)
    REFERENCES ra_office_job (id)
    ON DELETE CASCADE,
  CONSTRAINT fk_ra_office_chunk_artifact
    FOREIGN KEY (artifact_id)
    REFERENCES ra_office_artifact (id)
    ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO ra_office_engine_config (
  engine_key, provider, display_name, supported_extensions, timeout_seconds, max_parallel_jobs, executable_config_json, is_active, created_at
)
SELECT 'openxml-direct-default', 'OpenXmlDirect', 'OpenXML directo Word/PowerPoint', '.docx,.docm,.dotx,.dotm,.txt,.csv,.tsv', 60, 1, '{}', 1, NOW()
FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM ra_office_engine_config WHERE engine_key = 'openxml-direct-default');

INSERT INTO ra_office_engine_config (
  engine_key, provider, display_name, supported_extensions, timeout_seconds, max_parallel_jobs, executable_config_json, is_active, created_at
)
SELECT 'closedxml-direct-default', 'ClosedXmlDirect', 'ClosedXML directo Excel', '.xlsx,.xlsm,.xltx,.xltm', 60, 1, '{}', 1, NOW()
FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM ra_office_engine_config WHERE engine_key = 'closedxml-direct-default');

INSERT INTO ra_office_engine_config (
  engine_key, provider, display_name, supported_extensions, timeout_seconds, max_parallel_jobs, executable_config_json, is_active, created_at
)
SELECT 'libreoffice-headless-default', 'LibreOfficeHeadless', 'LibreOffice headless conversion',
  '.doc,.rtf,.xls,.ppt,.pps,.pot,.odt,.ott,.ods,.ots,.odp,.otp', 120, 1,
  '{"libreOfficeExecutablePath":"C:\\\\Program Files\\\\LibreOffice\\\\program\\\\soffice.exe"}', 1, NOW()
FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM ra_office_engine_config WHERE engine_key = 'libreoffice-headless-default');

INSERT INTO ra_office_profile_config (
  profile_key, engine_config_id, file_extensions, enable_text_extraction, enable_legacy_conversion,
  max_chars, max_worksheets, max_rows_per_sheet, max_cells_per_row, max_converted_file_bytes,
  conversion_timeout_seconds, output_document_mode, pdfa_version, conversion_failure_action,
  artifact_policy, is_active, created_at
)
SELECT 'word-openxml-default', e.id, '.docx,.docm,.dotx,.dotm', 1, 0,
  120000, NULL, NULL, NULL, NULL,
  60, 'none', NULL, 'fail_job', 'default', 1, NOW()
FROM ra_office_engine_config e
WHERE e.engine_key = 'openxml-direct-default'
  AND NOT EXISTS (SELECT 1 FROM ra_office_profile_config WHERE profile_key = 'word-openxml-default');

INSERT INTO ra_office_profile_config (
  profile_key, engine_config_id, file_extensions, enable_text_extraction, enable_legacy_conversion,
  max_chars, max_worksheets, max_rows_per_sheet, max_cells_per_row, max_converted_file_bytes,
  conversion_timeout_seconds, output_document_mode, pdfa_version, conversion_failure_action,
  artifact_policy, is_active, created_at
)
SELECT 'excel-openxml-default', e.id, '.xlsx,.xlsm,.xltx,.xltm', 1, 0,
  120000, 25, 500, 100, NULL,
  60, 'none', NULL, 'fail_job', 'default', 1, NOW()
FROM ra_office_engine_config e
WHERE e.engine_key = 'closedxml-direct-default'
  AND NOT EXISTS (SELECT 1 FROM ra_office_profile_config WHERE profile_key = 'excel-openxml-default');

INSERT INTO ra_office_profile_config (
  profile_key, engine_config_id, file_extensions, enable_text_extraction, enable_legacy_conversion,
  max_chars, max_worksheets, max_rows_per_sheet, max_cells_per_row, max_converted_file_bytes,
  conversion_timeout_seconds, output_document_mode, pdfa_version, conversion_failure_action,
  artifact_policy, is_active, created_at
)
SELECT 'legacy-office-conversion-default', e.id, '.doc,.rtf,.xls,.ppt,.pps,.pot', 1, 1,
  120000, 25, 500, 100, 10485760,
  120, 'docx', NULL, 'fail_job', 'failure_diagnostic', 1, NOW()
FROM ra_office_engine_config e
WHERE e.engine_key = 'libreoffice-headless-default'
  AND NOT EXISTS (SELECT 1 FROM ra_office_profile_config WHERE profile_key = 'legacy-office-conversion-default');

INSERT INTO ra_office_profile_config (
  profile_key, engine_config_id, file_extensions, enable_text_extraction, enable_legacy_conversion,
  max_chars, max_worksheets, max_rows_per_sheet, max_cells_per_row, max_converted_file_bytes,
  conversion_timeout_seconds, output_document_mode, pdfa_version, conversion_failure_action,
  artifact_policy, is_active, created_at
)
SELECT 'text-tabular-default', e.id, '.txt,.csv,.tsv', 1, 0,
  120000, NULL, 10000, 200, NULL,
  60, 'none', NULL, 'fail_job', 'default', 1, NOW()
FROM ra_office_engine_config e
WHERE e.engine_key = 'openxml-direct-default'
  AND NOT EXISTS (SELECT 1 FROM ra_office_profile_config WHERE profile_key = 'text-tabular-default');

INSERT INTO ra_office_profile_config (
  profile_key, engine_config_id, file_extensions, enable_text_extraction, enable_legacy_conversion,
  max_chars, max_worksheets, max_rows_per_sheet, max_cells_per_row, max_converted_file_bytes,
  conversion_timeout_seconds, output_document_mode, pdfa_version, conversion_failure_action,
  artifact_policy, is_active, created_at
)
SELECT 'opendocument-conversion-default', e.id, '.odt,.ott,.ods,.ots,.odp,.otp', 1, 1,
  120000, 25, 500, 100, 10485760,
  120, 'none', NULL, 'fail_job', 'failure_diagnostic', 1, NOW()
FROM ra_office_engine_config e
WHERE e.engine_key = 'libreoffice-headless-default'
  AND NOT EXISTS (SELECT 1 FROM ra_office_profile_config WHERE profile_key = 'opendocument-conversion-default');

-- Validacion rapida:
-- SELECT * FROM ra_office_engine_config;
-- SELECT * FROM ra_office_profile_config;
