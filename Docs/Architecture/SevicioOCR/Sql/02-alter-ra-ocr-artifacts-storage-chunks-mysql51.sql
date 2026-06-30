DELIMITER $$

DROP PROCEDURE IF EXISTS sp_ra_ocr_add_column_if_missing $$
CREATE PROCEDURE sp_ra_ocr_add_column_if_missing(
  IN p_table_name VARCHAR(64),
  IN p_column_name VARCHAR(64),
  IN p_column_definition VARCHAR(1000)
)
BEGIN
  IF NOT EXISTS (
    SELECT 1
    FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = p_table_name
      AND COLUMN_NAME = p_column_name
  ) THEN
    SET @ddl = CONCAT('ALTER TABLE ', p_table_name, ' ADD COLUMN ', p_column_name, ' ', p_column_definition);
    PREPARE stmt FROM @ddl;
    EXECUTE stmt;
    DEALLOCATE PREPARE stmt;
  END IF;
END $$

DROP PROCEDURE IF EXISTS sp_ra_ocr_add_index_if_missing $$
CREATE PROCEDURE sp_ra_ocr_add_index_if_missing(
  IN p_table_name VARCHAR(64),
  IN p_index_name VARCHAR(64),
  IN p_index_definition VARCHAR(1000)
)
BEGIN
  IF NOT EXISTS (
    SELECT 1
    FROM information_schema.STATISTICS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = p_table_name
      AND INDEX_NAME = p_index_name
  ) THEN
    SET @ddl = CONCAT('ALTER TABLE ', p_table_name, ' ADD INDEX ', p_index_name, ' ', p_index_definition);
    PREPARE stmt FROM @ddl;
    EXECUTE stmt;
    DEALLOCATE PREPARE stmt;
  END IF;
END $$

DELIMITER ;

CALL sp_ra_ocr_add_column_if_missing('ra_ocr_artifact', 'storage_provider', 'VARCHAR(50) NULL');
CALL sp_ra_ocr_add_column_if_missing('ra_ocr_artifact', 'storage_root_key', 'VARCHAR(100) NULL');
CALL sp_ra_ocr_add_column_if_missing('ra_ocr_artifact', 'relative_path', 'VARCHAR(1000) NULL');

CALL sp_ra_ocr_add_index_if_missing('ra_ocr_artifact', 'ix_ra_ocr_artifact_storage', '(storage_provider, storage_root_key)');
CALL sp_ra_ocr_add_index_if_missing('ra_ocr_artifact', 'ix_ra_ocr_artifact_relative_path', '(relative_path(191))');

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

DROP PROCEDURE IF EXISTS sp_ra_ocr_add_column_if_missing;
DROP PROCEDURE IF EXISTS sp_ra_ocr_add_index_if_missing;
