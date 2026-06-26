-- Servicio Document Processing - Modelo ra_docproc_
-- Compatible con MySQL 5.1
-- No usa JSON nativo, CHECK constraints ni features modernas.

CREATE TABLE IF NOT EXISTS ra_docproc_job (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  operation_id VARCHAR(120) NOT NULL,
  source_type VARCHAR(40) NOT NULL,
  ruta_temporal_id VARCHAR(160) NULL,
  archivo_temporal_id VARCHAR(200) NULL,
  stored_gabinete VARCHAR(80) NULL,
  stored_id_documento BIGINT NULL,
  stored_alias VARCHAR(40) NULL,
  stable_source_id VARCHAR(360) NOT NULL,
  input_file_path VARCHAR(1000) NOT NULL,
  input_file_hash CHAR(64) NULL,
  input_file_size_bytes BIGINT UNSIGNED NULL,
  file_extension VARCHAR(30) NOT NULL,
  detected_mime_type VARCHAR(120) NULL,
  processor_type VARCHAR(40) NOT NULL,
  processor_job_id BIGINT UNSIGNED NULL,
  status VARCHAR(40) NOT NULL,
  priority VARCHAR(20) NOT NULL DEFAULT 'normal',
  requested_output_json LONGTEXT NULL,
  metadata_json LONGTEXT NULL,
  error_code VARCHAR(100) NULL,
  error_message LONGTEXT NULL,
  created_by_usuario_id INT NULL,
  started_at DATETIME NULL,
  finished_at DATETIME NULL,
  created_at DATETIME NOT NULL,
  updated_at DATETIME NULL,
  PRIMARY KEY (id),
  KEY ix_ra_docproc_job_operation (operation_id),
  KEY ix_ra_docproc_job_source (stable_source_id(191)),
  KEY ix_ra_docproc_job_status (status),
  KEY ix_ra_docproc_job_processor (processor_type, processor_job_id),
  KEY ix_ra_docproc_job_upload (ruta_temporal_id, archivo_temporal_id),
  KEY ix_ra_docproc_job_stored (stored_gabinete, stored_id_documento),
  KEY ix_ra_docproc_job_created (created_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE IF NOT EXISTS ra_docproc_artifact (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  docproc_job_id BIGINT UNSIGNED NOT NULL,
  processor_type VARCHAR(40) NOT NULL,
  processor_artifact_id BIGINT UNSIGNED NULL,
  artifact_type VARCHAR(60) NOT NULL,
  artifact_path VARCHAR(1000) NOT NULL,
  artifact_hash CHAR(64) NULL,
  size_bytes BIGINT UNSIGNED NULL,
  mime_type VARCHAR(120) NULL,
  access_policy VARCHAR(60) NOT NULL DEFAULT 'owner',
  created_at DATETIME NOT NULL,
  PRIMARY KEY (id),
  KEY ix_ra_docproc_artifact_job (docproc_job_id),
  KEY ix_ra_docproc_artifact_type (artifact_type),
  KEY ix_ra_docproc_artifact_hash (artifact_hash),
  KEY ix_ra_docproc_artifact_path (artifact_path(191)),
  CONSTRAINT fk_ra_docproc_artifact_job
    FOREIGN KEY (docproc_job_id)
    REFERENCES ra_docproc_job (id)
    ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE IF NOT EXISTS ra_docproc_event (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  docproc_job_id BIGINT UNSIGNED NOT NULL,
  event_type VARCHAR(80) NOT NULL,
  event_status VARCHAR(40) NOT NULL,
  message VARCHAR(500) NULL,
  error_code VARCHAR(100) NULL,
  metadata_json LONGTEXT NULL,
  created_at DATETIME NOT NULL,
  PRIMARY KEY (id),
  KEY ix_ra_docproc_event_job (docproc_job_id),
  KEY ix_ra_docproc_event_type (event_type),
  KEY ix_ra_docproc_event_status (event_status),
  CONSTRAINT fk_ra_docproc_event_job
    FOREIGN KEY (docproc_job_id)
    REFERENCES ra_docproc_job (id)
    ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- Inserts de referencia operativa opcionales se manejan en codigo/configuracion.
-- Estas tablas son transaccionales y no requieren seed obligatorio para operar.

-- Validacion rapida:
-- SHOW TABLES LIKE 'ra_docproc_%';
-- SHOW INDEX FROM ra_docproc_job;
