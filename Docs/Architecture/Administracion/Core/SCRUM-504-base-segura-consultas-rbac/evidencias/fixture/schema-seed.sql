CREATE DATABASE IF NOT EXISTS scrum504_fixture CHARACTER SET latin1;
USE scrum504_fixture;
CREATE TABLE IF NOT EXISTS remit_dest_interno(id_Remit_Dest_Int INT(10) UNSIGNED PRIMARY KEY,Login_Usuario VARCHAR(120) NOT NULL,Estado_Usuario INT(10) UNSIGNED NOT NULL) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS ra_menu_principal(IdMenuPrincipal INT(10) UNSIGNED PRIMARY KEY) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS adm_perfil (
    id_perfil INT(10) UNSIGNED NOT NULL AUTO_INCREMENT,
    codigo VARCHAR(80) NOT NULL,
    nombre VARCHAR(120) NOT NULL,
    descripcion VARCHAR(250) DEFAULT NULL,
    activo TINYINT(1) NOT NULL DEFAULT 1,
    creado_en DATETIME NOT NULL,
    creado_por INT(10) UNSIGNED DEFAULT NULL,
    actualizado_en DATETIME DEFAULT NULL,
    actualizado_por INT(10) UNSIGNED DEFAULT NULL,
    PRIMARY KEY (id_perfil),
    UNIQUE KEY ux_adm_perfil_codigo (codigo),
    KEY ix_adm_perfil_activo (activo),
    KEY ix_adm_perfil_creado_por (creado_por),
    KEY ix_adm_perfil_actualizado_por (actualizado_por),
    CONSTRAINT fk_adm_perfil_creado_por
        FOREIGN KEY (creado_por)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int),
    CONSTRAINT fk_adm_perfil_actualizado_por
        FOREIGN KEY (actualizado_por)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS adm_permiso (
    id_permiso INT(10) UNSIGNED NOT NULL AUTO_INCREMENT,
    codigo VARCHAR(120) NOT NULL,
    nombre VARCHAR(160) NOT NULL,
    descripcion VARCHAR(250) DEFAULT NULL,
    modulo VARCHAR(80) NOT NULL,
    activo TINYINT(1) NOT NULL DEFAULT 1,
    creado_en DATETIME NOT NULL,
    creado_por INT(10) UNSIGNED DEFAULT NULL,
    actualizado_en DATETIME DEFAULT NULL,
    actualizado_por INT(10) UNSIGNED DEFAULT NULL,
    PRIMARY KEY (id_permiso),
    UNIQUE KEY ux_adm_permiso_codigo (codigo),
    KEY ix_adm_permiso_modulo (modulo),
    KEY ix_adm_permiso_activo (activo),
    KEY ix_adm_permiso_creado_por (creado_por),
    KEY ix_adm_permiso_actualizado_por (actualizado_por),
    CONSTRAINT fk_adm_permiso_creado_por
        FOREIGN KEY (creado_por)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int),
    CONSTRAINT fk_adm_permiso_actualizado_por
        FOREIGN KEY (actualizado_por)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS adm_usuario_perfil (
    id_Remit_Dest_Int INT(10) UNSIGNED NOT NULL,
    id_perfil INT(10) UNSIGNED NOT NULL,
    activo TINYINT(1) NOT NULL DEFAULT 1,
    asignado_en DATETIME NOT NULL,
    asignado_por INT(10) UNSIGNED DEFAULT NULL,
    revocado_en DATETIME DEFAULT NULL,
    revocado_por INT(10) UNSIGNED DEFAULT NULL,
    motivo VARCHAR(250) DEFAULT NULL,
    PRIMARY KEY (id_Remit_Dest_Int, id_perfil),
    KEY ix_adm_usuario_perfil_perfil (id_perfil),
    KEY ix_adm_usuario_perfil_activo (activo),
    KEY ix_adm_usuario_perfil_asignado_por (asignado_por),
    KEY ix_adm_usuario_perfil_revocado_por (revocado_por),
    CONSTRAINT fk_adm_usuario_perfil_usuario
        FOREIGN KEY (id_Remit_Dest_Int)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int),
    CONSTRAINT fk_adm_usuario_perfil_perfil
        FOREIGN KEY (id_perfil)
        REFERENCES adm_perfil (id_perfil),
    CONSTRAINT fk_adm_usuario_perfil_asignado_por
        FOREIGN KEY (asignado_por)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int),
    CONSTRAINT fk_adm_usuario_perfil_revocado_por
        FOREIGN KEY (revocado_por)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS adm_perfil_permiso (
    id_perfil INT(10) UNSIGNED NOT NULL,
    id_permiso INT(10) UNSIGNED NOT NULL,
    activo TINYINT(1) NOT NULL DEFAULT 1,
    asignado_en DATETIME NOT NULL,
    asignado_por INT(10) UNSIGNED DEFAULT NULL,
    PRIMARY KEY (id_perfil, id_permiso),
    KEY ix_adm_perfil_permiso_permiso (id_permiso),
    KEY ix_adm_perfil_permiso_activo (activo),
    KEY ix_adm_perfil_permiso_asignado_por (asignado_por),
    CONSTRAINT fk_adm_perfil_permiso_perfil
        FOREIGN KEY (id_perfil)
        REFERENCES adm_perfil (id_perfil),
    CONSTRAINT fk_adm_perfil_permiso_permiso
        FOREIGN KEY (id_permiso)
        REFERENCES adm_permiso (id_permiso),
    CONSTRAINT fk_adm_perfil_permiso_asignado_por
        FOREIGN KEY (asignado_por)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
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

INSERT INTO remit_dest_interno VALUES(141,'fixture_actor',1),(142,'fixture_destinatario',1),(143,'fixture_inactivo',0);
INSERT INTO adm_perfil(id_perfil,codigo,nombre,activo,creado_en) VALUES(1,'ADMIN_SEGURIDAD_RBAC','Seguridad',1,UTC_TIMESTAMP()),(2,'OPERADOR','Operador',1,UTC_TIMESTAMP()),(3,'SEGUNDO','Segundo',1,UTC_TIMESTAMP()),(4,'INACTIVO','Inactivo',0,UTC_TIMESTAMP());
INSERT INTO adm_permiso(id_permiso,codigo,nombre,modulo,activo,creado_en) VALUES(1,'ADM_RBAC_CONSULTAR','Consultar administracion RBAC','ADMINISTRADOR',1,UTC_TIMESTAMP());
INSERT INTO adm_permiso(id_permiso,codigo,nombre,modulo,activo,creado_en) VALUES(2,'ADM_RBAC_AUDITORIA_CONSULTAR','Consultar auditoria RBAC','ADMINISTRADOR',1,UTC_TIMESTAMP());
INSERT INTO adm_permiso(id_permiso,codigo,nombre,modulo,activo,creado_en) VALUES(3,'ADM_RBAC_USUARIO_ASIGNAR','Asignar perfiles a usuarios','ADMINISTRADOR',1,UTC_TIMESTAMP());
INSERT INTO adm_permiso(id_permiso,codigo,nombre,modulo,activo,creado_en) VALUES(4,'ADM_RBAC_USUARIO_REVOCAR','Revocar perfiles de usuarios','ADMINISTRADOR',1,UTC_TIMESTAMP());
INSERT INTO adm_permiso(id_permiso,codigo,nombre,modulo,activo,creado_en) VALUES(5,'ADM_RBAC_PERFIL_CREAR','Crear perfiles administrativos','ADMINISTRADOR',1,UTC_TIMESTAMP());
INSERT INTO adm_permiso(id_permiso,codigo,nombre,modulo,activo,creado_en) VALUES(6,'ADM_RBAC_PERFIL_EDITAR','Editar metadatos de perfiles','ADMINISTRADOR',1,UTC_TIMESTAMP());
INSERT INTO adm_permiso(id_permiso,codigo,nombre,modulo,activo,creado_en) VALUES(7,'ADM_RBAC_PERFIL_ESTADO','Activar o desactivar perfiles','ADMINISTRADOR',1,UTC_TIMESTAMP());
INSERT INTO adm_permiso(id_permiso,codigo,nombre,modulo,activo,creado_en) VALUES(8,'ADM_RBAC_ASIGNAR','Asignar','ADMINISTRADOR',1,UTC_TIMESTAMP());
INSERT INTO adm_permiso(id_permiso,codigo,nombre,modulo,activo,creado_en) VALUES(9,'ADM_RBAC_REVOCAR','Revocar','ADMINISTRADOR',1,UTC_TIMESTAMP());
INSERT INTO adm_permiso(id_permiso,codigo,nombre,modulo,activo,creado_en) VALUES(10,'ADM_MENU_VER','Ver menu','ADMINISTRADOR',1,UTC_TIMESTAMP());
INSERT INTO adm_permiso(id_permiso,codigo,nombre,modulo,activo,creado_en) VALUES(11,'gd.read','Permiso legacy','ADMINISTRADOR',1,UTC_TIMESTAMP());

INSERT INTO adm_usuario_perfil(id_Remit_Dest_Int,id_perfil,activo,asignado_en,asignado_por) VALUES(141,1,1,UTC_TIMESTAMP(),141),(142,2,1,UTC_TIMESTAMP(),141),(142,3,1,UTC_TIMESTAMP(),141),(142,4,1,UTC_TIMESTAMP(),141);
INSERT INTO adm_perfil_permiso(id_perfil,id_permiso,activo,asignado_en,asignado_por)
SELECT 1,id_permiso,1,UTC_TIMESTAMP(),141 FROM adm_permiso WHERE codigo LIKE 'ADM_RBAC%';
INSERT INTO adm_perfil_permiso(id_perfil,id_permiso,activo,asignado_en,asignado_por) VALUES(2,10,1,UTC_TIMESTAMP(),141),(3,10,1,UTC_TIMESTAMP(),141),(4,11,1,UTC_TIMESTAMP(),141);
