-- SCRUM-377 / MySQL 5.1. Ejecutar sobre la base WF efectiva allowlisted.
-- Repetible: no reemplaza ni corrige silenciosamente una tabla D-05 incompatible.
CREATE TABLE IF NOT EXISTS workflow_terminaciones_idempotencia
(
    id_terminacion_idempotencia BIGINT NOT NULL AUTO_INCREMENT,
    inicio_tareas_workflow_id_tarea BIGINT NOT NULL,
    id_usuario_workflow INT NOT NULL,
    operacion INT NOT NULL,
    client_request_id VARCHAR(128) NOT NULL,
    payload_hash CHAR(64) NOT NULL,
    estado VARCHAR(16) NOT NULL,
    id_estado_cerrado BIGINT NULL,
    id_tarea_sucesora BIGINT NULL,
    id_log_workflow BIGINT NULL,
    radicacion_actualizada TINYINT(1) NOT NULL DEFAULT 0,
    codigo_resultado VARCHAR(128) NULL,
    resultado_canonico LONGTEXT NULL,
    fecha_creacion DATETIME NOT NULL,
    fecha_actualizacion DATETIME NOT NULL,
    fecha_expiracion DATETIME NOT NULL,
    PRIMARY KEY (id_terminacion_idempotencia),
    UNIQUE KEY UX_wf_terminacion_idempotencia_intencion
        (inicio_tareas_workflow_id_tarea, id_usuario_workflow, operacion, client_request_id)
) ENGINE=InnoDB;

-- Precondiciones consultadas fail-closed por MySqlWorkflowTopologyMetadataReader:
-- tablas WF/DA InnoDB; 16 columnas D-05; índice único anterior en ese orden;
-- SELECT/INSERT/UPDATE en idempotencia y escrituras requeridas sobre WF/DA.
