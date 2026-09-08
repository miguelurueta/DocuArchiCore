-- SCRUM-375 - Clasificación persistida de transiciones Workflow
-- Compatible con MySQL 5.1.
--
-- IMPORTANTE:
-- Los INSERT reales dependen de la matriz funcional aprobada. No se inventan
-- rutas, actividades ni conectores. Sustituir la sección de carga cuando el
-- dueño funcional entregue los identificadores definitivos.

CREATE TABLE IF NOT EXISTS wf_transicion_clasificacion (
    id_wf_transicion_clasificacion BIGINT NOT NULL AUTO_INCREMENT,
    id_ruta INT NOT NULL,
    id_actividad_origen INT NOT NULL,
    connector_source VARCHAR(10) NOT NULL,
    id_conector INT NOT NULL,
    transition_kind VARCHAR(20) NOT NULL,
    id_actividad_destino INT NULL,
    version_config INT NOT NULL DEFAULT 1,
    functional_owner VARCHAR(150) NOT NULL,
    evidence VARCHAR(500) NULL,
    enabled TINYINT(1) NOT NULL DEFAULT 1,
    approved TINYINT(1) NOT NULL DEFAULT 0,
    created_at DATETIME NOT NULL,
    updated_at DATETIME NULL,
    PRIMARY KEY (id_wf_transicion_clasificacion),
    UNIQUE KEY uq_wf_transicion_clasificacion (
        id_ruta,
        id_actividad_origen,
        connector_source,
        id_conector,
        version_config
    ),
    KEY ix_wf_transicion_clasificacion_lookup (
        id_ruta,
        id_actividad_origen,
        connector_source,
        id_conector,
        enabled,
        approved
    )
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- Valores permitidos por contrato. MySQL 5.1 no requiere CHECK confiable;
-- la validación autoritativa debe permanecer también en el backend.

-- CARGA DE DATOS
-- Ejecutar únicamente después de reemplazar los valores con la matriz aprobada.
-- Cada fila debe tener approved = 1 sólo después de la aprobación funcional.
--
-- INSERT INTO wf_transicion_clasificacion
-- (
--     id_ruta, id_actividad_origen, connector_source, id_conector,
--     transition_kind, id_actividad_destino, version_config,
--     functional_owner, evidence, enabled, approved, created_at
-- ) VALUES
-- (12, 35, 'Ruta', 801, 'Normal', 41, 1,
--  'Workflow', 'Matriz SCRUM-375 aprobada', 1, 1, NOW()),
-- (12, 35, 'Ruta', 802, 'Final', NULL, 1,
--  'GestionDocumental', 'Actividad final aprobada D-03', 1, 1, NOW()),
-- (12, 35, 'Flujo', 803, 'Automatico', 41, 1,
--  'Workflow', 'Destino gestionado aprobado', 1, 1, NOW());

-- Reasignacion se registra sólo si la matriz la modela explícitamente; por
-- diseño no debe confundirse con un conector ordinario de terminación.
