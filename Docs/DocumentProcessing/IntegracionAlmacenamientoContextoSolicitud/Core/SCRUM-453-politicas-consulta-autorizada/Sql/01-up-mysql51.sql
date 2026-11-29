-- SCRUM-453 v1. MySQL 5.1/InnoDB/utf8. Ejecutar preflight antes.
-- Alta aditiva; no modifica ni activa politica/worker ni borra evidencia.
-- Detenerse ante el primer error; DDL no transaccional.
-- backfill_id referencia ejecucion existente, sin duplicar su checkpoint.
CREATE TABLE ra_docproc_storage_admin_operation (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  operation_id CHAR(32) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  operation_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  canonical_request LONGTEXT NOT NULL,
  scope_key VARCHAR(120) NOT NULL,
  cabinet VARCHAR(80) NOT NULL,
  kind VARCHAR(20) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  target_id BIGINT UNSIGNED NULL,
  backfill_id BIGINT UNSIGNED NULL,
  expected_revision BIGINT UNSIGNED NOT NULL,
  status VARCHAR(20) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  actor_id INT NOT NULL,
  request_id VARCHAR(120) NOT NULL,
  created_at DATETIME NOT NULL,
  updated_at DATETIME NULL,
  PRIMARY KEY (id),
  UNIQUE KEY s453_admin_operation_id (operation_id),
  UNIQUE KEY s453_admin_operation_key (operation_key),
  KEY s453_admin_operation_scope (scope_key,cabinet,id),
  KEY s453_admin_operation_backfill (backfill_id),
  CONSTRAINT s453_admin_operation_backfill_fk FOREIGN KEY (backfill_id)
    REFERENCES ra_docproc_storage_backfill(id) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_bin COMMENT='SCRUM-453:v1:admin_operation';
