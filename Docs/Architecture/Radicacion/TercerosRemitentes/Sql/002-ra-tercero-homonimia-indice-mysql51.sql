-- ============================================================
-- SCRUM-359 / HOMONIMIA EMPRESARIAL TERCERO
-- Indice consultable para candidatos de homonimia empresarial.
-- Compatible con MySQL 5.1.
--
-- Nota:
-- La normalizacion debe ejecutarse en backend con el mismo
-- normalizador configurado para la regla. Este script crea la
-- estructura fisica; no intenta normalizar nombres con SQL.
-- ============================================================

CREATE TABLE IF NOT EXISTS ra_tercero_homonimia_indice (
  id_indice BIGINT NOT NULL AUTO_INCREMENT,
  plantilla_validacion_id_plantilla_validacion BIGINT NOT NULL,
  id_campo_plantilla BIGINT NOT NULL,
  nombre_plantilla_validacion VARCHAR(128) NOT NULL,
  nombre_campo VARCHAR(128) NOT NULL,
  id_registro BIGINT NOT NULL,
  codigo_regla VARCHAR(100) NOT NULL,
  codigo_normalizador VARCHAR(80) NOT NULL,
  valor_normalizado VARCHAR(255) NOT NULL,
  valor_hash CHAR(64) DEFAULT NULL,
  activo TINYINT(1) NOT NULL DEFAULT 1,
  usuario_creacion VARCHAR(80) NOT NULL DEFAULT 'SQL_BASE',
  fecha_creacion DATETIME NOT NULL,
  usuario_actualizacion VARCHAR(80) DEFAULT NULL,
  fecha_actualizacion DATETIME DEFAULT NULL,
  PRIMARY KEY (id_indice),
  UNIQUE KEY uq_ra_tercero_hom_idx_regla_registro (
    plantilla_validacion_id_plantilla_validacion,
    id_campo_plantilla,
    codigo_regla,
    id_registro
  ),
  KEY ix_ra_tercero_hom_idx_lookup (
    plantilla_validacion_id_plantilla_validacion,
    id_campo_plantilla,
    codigo_regla,
    valor_normalizado,
    activo
  ),
  KEY ix_ra_tercero_hom_idx_registro (
    plantilla_validacion_id_plantilla_validacion,
    codigo_regla,
    id_registro,
    activo
  ),
  KEY ix_ra_tercero_hom_idx_mantenimiento (
    codigo_regla,
    activo,
    fecha_actualizacion
  )
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ============================================================
-- Ejemplo de operacion esperada desde backend
-- ============================================================
--
-- El backend debe hacer upsert idempotente con la llave unica:
-- plantilla_validacion_id_plantilla_validacion,
-- id_campo_plantilla,
-- codigo_regla,
-- id_registro.
--
-- INSERT INTO ra_tercero_homonimia_indice (
--   plantilla_validacion_id_plantilla_validacion,
--   id_campo_plantilla,
--   nombre_plantilla_validacion,
--   nombre_campo,
--   id_registro,
--   codigo_regla,
--   codigo_normalizador,
--   valor_normalizado,
--   valor_hash,
--   activo,
--   usuario_creacion,
--   fecha_creacion,
--   usuario_actualizacion,
--   fecha_actualizacion
-- ) VALUES (
--   @idPlantillaValidacion,
--   @idCampoPlantilla,
--   @nombrePlantillaValidacion,
--   @nombreCampo,
--   @idRegistro,
--   @codigoRegla,
--   @codigoNormalizador,
--   @valorNormalizado,
--   @valorHash,
--   1,
--   @usuario,
--   NOW(),
--   @usuario,
--   NOW()
-- )
-- ON DUPLICATE KEY UPDATE
--   nombre_plantilla_validacion = VALUES(nombre_plantilla_validacion),
--   nombre_campo = VALUES(nombre_campo),
--   codigo_normalizador = VALUES(codigo_normalizador),
--   valor_normalizado = VALUES(valor_normalizado),
--   valor_hash = VALUES(valor_hash),
--   activo = 1,
--   usuario_actualizacion = VALUES(usuario_actualizacion),
--   fecha_actualizacion = NOW();

