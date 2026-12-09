-- DDL MANUAL AUTONOMO; DBA selecciona y acredita la base antes de ejecutar.
-- Requiere tablas adm_* y adm_rbac_evento historica del SQL BE-04, con sus esquemas revisados.
-- CREATE implica commit en MySQL: ROLLBACK no deshace este DDL.
-- IF NOT EXISTS no migra tablas homonimas: contrastar SHOW CREATE TABLE e indices con 00.
CREATE TABLE IF NOT EXISTS adm_rbac_serializacion (
  id TINYINT UNSIGNED NOT NULL,
  PRIMARY KEY (id)
) ENGINE=InnoDB;
INSERT INTO adm_rbac_serializacion (id) SELECT 1 FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM adm_rbac_serializacion WHERE id=1);

CREATE TABLE IF NOT EXISTS adm_rbac_gestion_evento (
  id_evento BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  clave_idempotencia CHAR(36) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  huella_solicitud CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  familia VARCHAR(20) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  operacion VARCHAR(12) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  id_perfil INT(10) UNSIGNED NOT NULL,
  perfil_codigo VARCHAR(80) NOT NULL,
  permiso_codigo VARCHAR(120) DEFAULT NULL,
  id_destinatario INT(10) UNSIGNED DEFAULT NULL,
  id_actor INT(10) UNSIGNED NOT NULL,
  estado_anterior VARCHAR(8) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  estado_actual VARCHAR(8) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  cambio_aplicado TINYINT(1) NOT NULL,
  motivo VARCHAR(250) NOT NULL,
  request_id VARCHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  fecha_utc DATETIME NOT NULL,
  estado_http SMALLINT UNSIGNED NOT NULL,
  resultado_json TEXT NOT NULL,
  PRIMARY KEY (id_evento),
  UNIQUE KEY ux_rbac_gestion_key (clave_idempotencia),
  KEY ix_rbac_gestion_fecha (fecha_utc,id_evento),
  KEY ix_rbac_gestion_perfil (id_perfil,id_evento),
  KEY ix_rbac_gestion_destinatario (id_destinatario,id_evento),
  CONSTRAINT fk_rbac_gestion_perfil FOREIGN KEY (id_perfil) REFERENCES adm_perfil(id_perfil),
  CONSTRAINT fk_rbac_gestion_actor FOREIGN KEY (id_actor) REFERENCES remit_dest_interno(id_Remit_Dest_Int),
  CONSTRAINT fk_rbac_gestion_destinatario FOREIGN KEY (id_destinatario) REFERENCES remit_dest_interno(id_Remit_Dest_Int)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- Vista de SOLO LECTURA: identidad universal es (origen,id_evento), nunca id_evento aislado.
-- No expone motivo privado, clave, huella o resultado_json. No migra ni reproduce operaciones historicas.
CREATE OR REPLACE VIEW adm_rbac_eventos_consulta AS
SELECT 'gestion' AS origen,id_evento,familia,operacion,perfil_codigo,permiso_codigo,
       id_destinatario,id_actor,estado_anterior,estado_actual,cambio_aplicado,fecha_utc,request_id
FROM adm_rbac_gestion_evento
UNION ALL
SELECT 'historico' AS origen,id_evento,'perfil_permiso' AS familia,operacion,perfil_codigo,permiso_codigo,
       NULL AS id_destinatario,id_actor,estado_anterior,estado_actual,cambio_aplicado,fecha_utc,request_id
FROM adm_rbac_evento;
