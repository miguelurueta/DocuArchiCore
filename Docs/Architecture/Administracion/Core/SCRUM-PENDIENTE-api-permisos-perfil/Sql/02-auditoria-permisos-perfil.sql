-- PROPUESTA ADITIVA NUEVA. No describe una tabla existente verificada.
-- Instalacion manual DBA, separada del bootstrap de permisos y del runtime API.
-- MySQL 5.1+ / InnoDB, tipos compatibles con adm_* del SQL base.
-- Ejecutar en la base revisada por DBA. DDL puede implicar COMMIT: no se promete
-- revertir este CREATE TABLE mediante ROLLBACK. No ejecutar automaticamente.
-- IF NOT EXISTS no migra ni certifica una tabla homonima existente: contrastar
-- SHOW CREATE TABLE, indices, FK, collation y columnas antes de habilitar la API.

CREATE TABLE IF NOT EXISTS adm_rbac_evento (
    id_evento BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    clave_idempotencia CHAR(36) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    huella_solicitud CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    id_perfil INT(10) UNSIGNED NOT NULL,
    id_permiso INT(10) UNSIGNED NOT NULL,
    perfil_codigo VARCHAR(80) NOT NULL,
    permiso_codigo VARCHAR(120) NOT NULL,
    id_actor INT(10) UNSIGNED NOT NULL,
    operacion VARCHAR(12) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    estado_anterior VARCHAR(8) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    estado_actual VARCHAR(8) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    cambio_aplicado TINYINT(1) NOT NULL,
    motivo VARCHAR(250) NOT NULL,
    usuarios_afectados INT UNSIGNED NOT NULL,
    request_id VARCHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    fecha_utc DATETIME NOT NULL,
    PRIMARY KEY (id_evento),
    UNIQUE KEY ux_adm_rbac_evento_idempotencia (clave_idempotencia),
    KEY ix_adm_rbac_evento_relacion (id_perfil,id_permiso,id_evento),
    KEY ix_adm_rbac_evento_actor_fecha (id_actor,fecha_utc),
    CONSTRAINT fk_adm_rbac_evento_perfil FOREIGN KEY (id_perfil)
        REFERENCES adm_perfil (id_perfil),
    CONSTRAINT fk_adm_rbac_evento_permiso FOREIGN KEY (id_permiso)
        REFERENCES adm_permiso (id_permiso),
    CONSTRAINT fk_adm_rbac_evento_actor FOREIGN KEY (id_actor)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- Append-only desde el caso de uso: una transicion/comando exitoso por key.
-- Validar estados/operacion/longitudes en aplicacion; no depender de CHECK
-- para compatibilidad con motores antiguos. No guardar JSON/cuerpos/tokens.
