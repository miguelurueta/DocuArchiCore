-- Proposed deployment migration. MySQL >= 8.0.16. Never run against cabinet tables.
-- Apply once, with consumers stopped; verify SHOW CREATE TABLE ra_email_outbox first.
-- Existing rows remain without attachments. No initial INSERTs are required.

ALTER TABLE ra_email_outbox
 ADD COLUMN cantidad_adjuntos INT UNSIGNED NOT NULL DEFAULT 0,
 ADD COLUMN hash_manifiesto_adjuntos CHAR(64) CHARACTER SET ascii COLLATE ascii_bin DEFAULT NULL,
 ADD CONSTRAINT chk_email_outbox_manifiesto CHECK (
  (cantidad_adjuntos = 0 AND hash_manifiesto_adjuntos IS NULL)
  OR (cantidad_adjuntos BETWEEN 1 AND 100 AND hash_manifiesto_adjuntos IS NOT NULL
   AND CHAR_LENGTH(hash_manifiesto_adjuntos) = 64
   AND hash_manifiesto_adjuntos NOT REGEXP '[^0-9a-f]')
 );

CREATE TABLE ra_email_outbox_adjunto (
 id_email_outbox_adjunto BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
 id_email_outbox INT UNSIGNED NOT NULL,
 referencia_archivo VARCHAR(1024) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
 nombre_archivo VARCHAR(255) NOT NULL,
 tipo_contenido VARCHAR(255) NOT NULL,
 tamano_bytes BIGINT UNSIGNED NOT NULL,
 hash_sha256 CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
 orden INT UNSIGNED NOT NULL,
 rol_adjunto VARCHAR(20) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
 nombre_gabinete_origen VARCHAR(10) DEFAULT NULL,
 id_documento_origen BIGINT DEFAULT NULL,
 version_origen VARCHAR(100) DEFAULT NULL,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 created_by VARCHAR(50) NOT NULL,
 PRIMARY KEY (id_email_outbox_adjunto),
 UNIQUE KEY uq_email_outbox_adjunto_orden (id_email_outbox, orden),
 CONSTRAINT fk_email_outbox_adjunto_outbox
  FOREIGN KEY (id_email_outbox)
  REFERENCES ra_email_outbox (id_email_outbox)
  ON DELETE RESTRICT
  ON UPDATE RESTRICT,
 CONSTRAINT chk_email_adjunto_referencia
  CHECK (CHAR_LENGTH(TRIM(referencia_archivo)) > 0),
 CONSTRAINT chk_email_adjunto_nombre
  CHECK (CHAR_LENGTH(TRIM(nombre_archivo)) > 0),
 CONSTRAINT chk_email_adjunto_tipo
  CHECK (CHAR_LENGTH(TRIM(tipo_contenido)) > 0),
 CONSTRAINT chk_email_adjunto_hash
  CHECK (
   CHAR_LENGTH(hash_sha256) = 64
   AND hash_sha256 NOT REGEXP '[^0-9a-f]'
  ),
 CONSTRAINT chk_email_adjunto_orden
  CHECK (orden > 0),
 CONSTRAINT chk_email_adjunto_rol
  CHECK (rol_adjunto IN ('PRINCIPAL', 'ANEXO')),
 CONSTRAINT chk_email_adjunto_origen
  CHECK (
   (
    nombre_gabinete_origen IS NULL
    AND id_documento_origen IS NULL
    AND version_origen IS NULL
   )
   OR
   (
    nombre_gabinete_origen IS NOT NULL
    AND CHAR_LENGTH(TRIM(nombre_gabinete_origen)) > 0
    AND id_documento_origen IS NOT NULL
    AND id_documento_origen > 0
   )
  ),
 CONSTRAINT chk_email_adjunto_creador
  CHECK (CHAR_LENGTH(TRIM(created_by)) > 0)
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;
