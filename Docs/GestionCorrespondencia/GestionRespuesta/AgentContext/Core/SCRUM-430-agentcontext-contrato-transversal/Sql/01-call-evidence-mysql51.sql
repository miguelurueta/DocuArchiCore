-- SCRUM-430. Seleccionar base, inventariar colisiones y detenerse ante errores.
-- Solo referencias tecnicas y hashes: no texto documental, filtros o prompts.
CREATE TABLE ra_context_history_call_evidence (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  scope_key VARCHAR(120) NOT NULL,
  context_call_id VARCHAR(36) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  schema_version VARCHAR(40) NOT NULL,
  request_id VARCHAR(120) NOT NULL,
  actor_id INT NULL,
  reference_set_json LONGTEXT NOT NULL,
  payload_digest CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  truncated TINYINT NOT NULL,
  created_at DATETIME NOT NULL,
  expires_at DATETIME NOT NULL,
  PRIMARY KEY (id),
  UNIQUE KEY ux_s430_scope_call (scope_key,context_call_id),
  KEY ix_s430_expires (expires_at,id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_bin COMMENT='SCRUM-430:v1:call_evidence';
