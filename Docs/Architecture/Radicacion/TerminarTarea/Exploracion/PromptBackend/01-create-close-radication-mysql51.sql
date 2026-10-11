-- CloseRadication - persistencia de idempotencia y auditoria.
-- Compatible con MySQL 5.1.
-- Ejecutar exclusivamente sobre la base efectiva de Radicacion allowlisted.
-- No usa JSON nativo, CHECK, utf8mb4, columnas generadas ni precision fraccional.
-- Las fechas son asignadas explicitamente en UTC por el backend.

CREATE TABLE IF NOT EXISTS ra_cierre_radicacion_idempotencia
(
    id_cierre_idempotencia BIGINT NOT NULL AUTO_INCREMENT,
    id_estado_radicado BIGINT NOT NULL,
    id_usuario_gestion INT NOT NULL,
    operacion VARCHAR(32) NOT NULL,
    client_request_id VARCHAR(128) NOT NULL,
    payload_hash CHAR(64) NOT NULL,
    estado VARCHAR(16) NOT NULL,
    codigo_resultado VARCHAR(128) NULL,
    resultado_canonico LONGTEXT NULL,
    id_cierre_auditoria BIGINT NULL,
    fecha_creacion DATETIME NOT NULL,
    fecha_actualizacion DATETIME NOT NULL,
    PRIMARY KEY (id_cierre_idempotencia),
    UNIQUE KEY UX_ra_cierre_idem_intencion
        (id_estado_radicado, id_usuario_gestion, operacion, client_request_id),
    KEY IX_ra_cierre_idem_auditoria (id_cierre_auditoria)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE IF NOT EXISTS ra_cierre_radicacion_auditoria
(
    id_cierre_auditoria BIGINT NOT NULL AUTO_INCREMENT,
    id_cierre_idempotencia BIGINT NOT NULL,
    id_estado_radicado BIGINT NOT NULL,
    estado_anterior INT NOT NULL,
    estado_nuevo INT NOT NULL,
    id_usuario_gestion INT NOT NULL,
    id_usuario_radicacion INT NOT NULL,
    operacion VARCHAR(32) NOT NULL,
    policy_version VARCHAR(64) NOT NULL,
    request_id VARCHAR(128) NOT NULL,
    client_request_id VARCHAR(128) NOT NULL,
    payload_hash CHAR(64) NOT NULL,
    codigo_resultado VARCHAR(128) NOT NULL,
    ip_transaccion VARCHAR(64) NOT NULL,
    fecha_evento_utc DATETIME NOT NULL,
    PRIMARY KEY (id_cierre_auditoria),
    UNIQUE KEY UX_ra_cierre_audit_idempotencia (id_cierre_idempotencia),
    KEY IX_ra_cierre_audit_radicado_fecha (id_estado_radicado, fecha_evento_utc),
    KEY IX_ra_cierre_audit_usuario_fecha (id_usuario_gestion, fecha_evento_utc),
    CONSTRAINT FK_ra_cierre_audit_idempotencia
        FOREIGN KEY (id_cierre_idempotencia)
        REFERENCES ra_cierre_radicacion_idempotencia (id_cierre_idempotencia)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- Contrato de estados administrado por el backend:
-- ra_cierre_radicacion_idempotencia.estado: RESERVED | COMPLETED
-- ra_cierre_radicacion_auditoria.operacion: CLOSE_RADICATION
-- La auditoria es append-only; no debe exponerse UPDATE/DELETE al runtime ordinario.
-- La idempotencia COMPLETED y su auditoria se conservan permanentemente. No existe
-- expiracion ni cleanup ordinario: un id_estado_radicado solo admite un cierre fisico.
-- Una fila RESERVED no debe sobrevivir a un rollback; si existe, el runtime falla
-- cerrado y requiere diagnostico operativo, nunca reciclaje automatico.
-- No se declara FK contra ra_rad_estados_modulo_radicacion porque el tipo fisico de
-- su PK puede variar entre instalaciones legacy. El backend valida la referencia
-- dentro de la misma transaccion del cierre.
-- id_cierre_auditoria en idempotencia se completa despues del INSERT de auditoria.
-- No se agrega FK inversa para evitar una dependencia circular.

-- Verificacion posterior no destructiva:
-- SHOW CREATE TABLE ra_cierre_radicacion_idempotencia;
-- SHOW CREATE TABLE ra_cierre_radicacion_auditoria;
-- SHOW INDEX FROM ra_cierre_radicacion_idempotencia;
-- SHOW INDEX FROM ra_cierre_radicacion_auditoria;
-- SELECT ENGINE, TABLE_COLLATION
-- FROM information_schema.TABLES
-- WHERE TABLE_SCHEMA = DATABASE()
--   AND TABLE_NAME IN
--       ('ra_cierre_radicacion_idempotencia', 'ra_cierre_radicacion_auditoria');
