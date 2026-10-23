-- Estructura propuesta para configuracion, auditoria y trazabilidad del agente redactor de respuesta.
-- Motor objetivo observado: MySQL 5.1.37-community. Propuesta NO ejecutada.
-- Instalacion nueva: CREATE IF NOT EXISTS no migra esquemas previos.
-- JSON se valida en aplicacion y se almacena como LONGTEXT; fechas UTC las asigna la aplicacion.
-- scope_key es ambito autorizado del servidor. Validar igualdad de scope entre referencias: FK por ID no lo garantiza.
-- Retencion/purga explicita; no usar borrado en cascada para eliminar evidencia accidentalmente.
-- Prefijo obligatorio: ra_agent_.
-- Estado: propuesta arquitectonica, validar tipos contra convenciones reales antes de ejecutar.
--
-- Reglas generales:
-- - No guardar secretos, tokens, passwords, connection strings, bytes, paths fisicos ni URLs temporales.
-- - No guardar expedientes completos ni payloads completos de tools cuando contengan informacion sensible.
-- - draft_text y resumenes deben tratarse como informacion sensible y aplicar politicas de retencion/acceso.
-- - La respuesta oficial/radicada vive en el flujo institucional existente; estas tablas auditan borradores IA.

CREATE TABLE IF NOT EXISTS ra_agent_config (
    id BIGINT NOT NULL AUTO_INCREMENT,
    scope_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    agent_name VARCHAR(120) NOT NULL,
    agent_version VARCHAR(40) NOT NULL,
    model_provider VARCHAR(80) NOT NULL,
    model_name VARCHAR(160) NOT NULL,
    temperature DECIMAL(4,2) NOT NULL DEFAULT 0.20,
    max_output_tokens INT NOT NULL DEFAULT 3000,
    top_p DECIMAL(4,2) NULL,
    frequency_penalty DECIMAL(4,2) NULL,
    presence_penalty DECIMAL(4,2) NULL,
    system_prompt_version VARCHAR(80) NOT NULL,
    response_schema_version VARCHAR(80) NOT NULL,
    timeout_ms INT NOT NULL DEFAULT 60000,
    max_tool_calls INT NOT NULL DEFAULT 5,
    require_human_approval TINYINT(1) NOT NULL DEFAULT 1,
    is_active TINYINT(1) NOT NULL DEFAULT 1,
    metadata_json LONGTEXT NULL,
    created_by VARCHAR(120) NULL,
    created_at DATETIME NOT NULL,
    updated_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_agent_config_name_version (scope_key, agent_name, agent_version),
    KEY ix_ra_agent_config_active (agent_name, is_active),
    KEY ix_ra_agent_config_prompt (system_prompt_version),
    KEY ix_ra_agent_config_schema (response_schema_version)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- La seleccion de configuracion activa debe resolverse en servicio.
-- Si se requiere una unica configuracion activa por agent_name, validar con regla transaccional
-- o migracion especifica segun motor; no guardar credenciales del proveedor en esta tabla.

CREATE TABLE IF NOT EXISTS ra_agent_tool_catalog (
    id BIGINT NOT NULL AUTO_INCREMENT,
    scope_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    tool_name VARCHAR(160) NOT NULL,
    description VARCHAR(1000) NULL,
    kind VARCHAR(40) NOT NULL DEFAULT 'http',
    http_method VARCHAR(12) NULL,
    endpoint VARCHAR(500) NULL,
    request_schema_version VARCHAR(80) NULL,
    response_schema_version VARCHAR(80) NULL,
    timeout_ms INT NOT NULL DEFAULT 15000,
    retry_policy_json LONGTEXT NULL,
    requires_user_context TINYINT(1) NOT NULL DEFAULT 1,
    required_permission VARCHAR(160) NULL,
    returns_sensitive_content TINYINT(1) NOT NULL DEFAULT 0,
    audit_enabled TINYINT(1) NOT NULL DEFAULT 1,
    is_transactional TINYINT(1) NOT NULL DEFAULT 0,
    is_active TINYINT(1) NOT NULL DEFAULT 1,
    metadata_json LONGTEXT NULL,
    created_at DATETIME NOT NULL,
    updated_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_agent_tool_catalog_name (scope_key, tool_name),
    KEY ix_ra_agent_tool_catalog_kind (kind),
    KEY ix_ra_agent_tool_catalog_active (is_active),
    KEY ix_ra_agent_tool_catalog_transactional (is_transactional)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- Tools transaccionales deben permanecer deshabilitadas para el agente redactor
-- salvo aprobacion explicita y flujo human-in-the-loop fuera de estas tablas.

CREATE TABLE IF NOT EXISTS ra_agent_tool_binding (
    id BIGINT NOT NULL AUTO_INCREMENT,
    scope_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    agent_config_id BIGINT NOT NULL,
    tool_catalog_id BIGINT NOT NULL,
    tool_order INT NOT NULL DEFAULT 0,
    is_required TINYINT(1) NOT NULL DEFAULT 0,
    is_active TINYINT(1) NOT NULL DEFAULT 1,
    limits_json LONGTEXT NULL,
    created_at DATETIME NOT NULL,
    updated_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_agent_tool_binding_agent_tool (agent_config_id, tool_catalog_id),
    KEY ix_ra_agent_tool_binding_agent (agent_config_id),
    KEY ix_ra_agent_tool_binding_tool (tool_catalog_id),
    KEY ix_ra_agent_tool_binding_active (is_active),
    CONSTRAINT fk_ra_agent_tool_binding_config
        FOREIGN KEY (agent_config_id)
        REFERENCES ra_agent_config (id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_ra_agent_tool_binding_catalog
        FOREIGN KEY (tool_catalog_id)
        REFERENCES ra_agent_tool_catalog (id)
        ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE IF NOT EXISTS ra_agent_execution (
    id BIGINT NOT NULL AUTO_INCREMENT,
    scope_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    agent_config_id BIGINT NOT NULL,
    execution_id VARCHAR(120) NOT NULL,
    request_id VARCHAR(120) NULL,
    radicado VARCHAR(120) NULL,
    id_tarea_wf BIGINT NULL,
    id_solicitud BIGINT NULL,
    tramite_documento VARCHAR(150) NULL,
    requested_by VARCHAR(120) NULL,
    default_db_alias VARCHAR(120) NULL,
    status VARCHAR(40) NOT NULL DEFAULT 'pending',
    input_metadata_json LONGTEXT NULL,
    generation_options_json LONGTEXT NULL,
    context_request_ids_json LONGTEXT NULL,
    effective_config_json LONGTEXT NOT NULL,
    context_snapshot_refs_json LONGTEXT NULL,
    idempotency_key_hash CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    started_at DATETIME NOT NULL,
    finished_at DATETIME NULL,
    duration_ms INT NULL,
    error_code VARCHAR(80) NULL,
    error_message VARCHAR(1000) NULL,
    meta_status VARCHAR(40) NULL,
    created_at DATETIME NOT NULL,
    updated_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_agent_execution_execution_id (execution_id),
    UNIQUE KEY ux_ra_agent_execution_idempotency (scope_key, idempotency_key_hash),
    KEY ix_ra_agent_execution_config (agent_config_id),
    KEY ix_ra_agent_execution_request (request_id),
    KEY ix_ra_agent_execution_radicado (radicado),
    KEY ix_ra_agent_execution_tarea (id_tarea_wf),
    KEY ix_ra_agent_execution_solicitud (id_solicitud),
    KEY ix_ra_agent_execution_status (status),
    KEY ix_ra_agent_execution_started (started_at),
    CONSTRAINT fk_ra_agent_execution_config
        FOREIGN KEY (agent_config_id)
        REFERENCES ra_agent_config (id)
        ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- execution_id debe generarse de forma estable por ejecucion del agente.
-- No usar radicado/id_tarea_wf/id_solicitud como identidad unica, porque pueden existir regeneraciones.

CREATE TABLE IF NOT EXISTS ra_agent_tool_execution (
    id BIGINT NOT NULL AUTO_INCREMENT,
    scope_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    agent_execution_id BIGINT NOT NULL,
    tool_catalog_id BIGINT NULL,
    tool_name VARCHAR(160) NOT NULL,
    request_id VARCHAR(120) NULL,
    context_request_id VARCHAR(120) NULL,
    status VARCHAR(40) NOT NULL DEFAULT 'pending',
    started_at DATETIME NOT NULL,
    finished_at DATETIME NULL,
    duration_ms INT NULL,
    http_status INT NULL,
    error_code VARCHAR(80) NULL,
    error_message VARCHAR(1000) NULL,
    input_summary_json LONGTEXT NULL,
    output_summary_json LONGTEXT NULL,
    metadata_json LONGTEXT NULL,
    created_at DATETIME NOT NULL,
    updated_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    KEY ix_ra_agent_tool_exec_execution (agent_execution_id),
    KEY ix_ra_agent_tool_exec_catalog (tool_catalog_id),
    KEY ix_ra_agent_tool_exec_tool (tool_name),
    KEY ix_ra_agent_tool_exec_request (request_id),
    KEY ix_ra_agent_tool_exec_context_request (context_request_id),
    KEY ix_ra_agent_tool_exec_status (status),
    KEY ix_ra_agent_tool_exec_started (started_at),
    CONSTRAINT fk_ra_agent_tool_exec_execution
        FOREIGN KEY (agent_execution_id)
        REFERENCES ra_agent_execution (id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_ra_agent_tool_exec_catalog
        FOREIGN KEY (tool_catalog_id)
        REFERENCES ra_agent_tool_catalog (id)
        ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- input_summary_json y output_summary_json deben guardar resumenes acotados,
-- no payload completo si contiene datos personales, documentos, prompts o fragmentos extensos.

CREATE TABLE IF NOT EXISTS ra_agent_response_draft (
    id BIGINT NOT NULL AUTO_INCREMENT,
    scope_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    agent_execution_id BIGINT NOT NULL,
    agent_config_id BIGINT NOT NULL,
    draft_key VARCHAR(160) NOT NULL,
    draft_revision INT NOT NULL,
    draft_hash CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    radicado VARCHAR(120) NULL,
    id_tarea_wf BIGINT NULL,
    id_solicitud BIGINT NULL,
    tramite_documento VARCHAR(150) NULL,
    estado VARCHAR(40) NOT NULL,
    titulo_sugerido VARCHAR(500) NULL,
    resumen_solicitud MEDIUMTEXT NULL,
    draft_text MEDIUMTEXT NULL,
    nivel_confianza VARCHAR(20) NULL,
    validation_status VARCHAR(40) NULL,
    source_coverage_json LONGTEXT NULL,
    warnings_json LONGTEXT NULL,
    missing_data_json LONGTEXT NULL,
    model_provider VARCHAR(80) NULL,
    model_name VARCHAR(160) NULL,
    temperature DECIMAL(4,2) NULL,
    max_output_tokens INT NULL,
    prompt_version VARCHAR(80) NULL,
    response_schema_version VARCHAR(80) NULL,
    created_by VARCHAR(120) NULL,
    created_at DATETIME NOT NULL,
    updated_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_agent_draft_key (scope_key, draft_key, draft_revision),
    KEY ix_ra_agent_draft_execution (agent_execution_id),
    KEY ix_ra_agent_draft_config (agent_config_id),
    KEY ix_ra_agent_draft_radicado (radicado),
    KEY ix_ra_agent_draft_tarea (id_tarea_wf),
    KEY ix_ra_agent_draft_solicitud (id_solicitud),
    KEY ix_ra_agent_draft_estado (estado),
    KEY ix_ra_agent_draft_validation (validation_status),
    KEY ix_ra_agent_draft_created (created_at),
    CONSTRAINT fk_ra_agent_draft_execution
        FOREIGN KEY (agent_execution_id)
        REFERENCES ra_agent_execution (id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_ra_agent_draft_config
        FOREIGN KEY (agent_config_id)
        REFERENCES ra_agent_config (id)
        ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- draft_key debe ser deterministico por borrador, no por solicitud.
-- Ejemplo: draft:{executionId}:{sequence|guid}
-- draft_text puede contener datos personales; aplicar controles de acceso, retencion y auditoria.

CREATE TABLE IF NOT EXISTS ra_agent_response_draft_source (
    id BIGINT NOT NULL AUTO_INCREMENT,
    scope_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    draft_id BIGINT NOT NULL,
    source_type VARCHAR(40) NOT NULL,
    source_id VARCHAR(300) NULL,
    stable_source_id VARCHAR(300) NULL,
    fragment_id VARCHAR(350) NULL,
    id_respuesta_radicado BIGINT NULL,
    context_request_id VARCHAR(120) NULL,
    source_version VARCHAR(160) NULL,
    extraction_ref VARCHAR(160) NULL,
    evidence_snapshot_ref VARCHAR(160) NULL,
    usage_reason VARCHAR(1000) NULL,
    confidence VARCHAR(20) NULL,
    metadata_json LONGTEXT NULL,
    created_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    KEY ix_ra_agent_draft_source_draft (draft_id),
    KEY ix_ra_agent_draft_source_type (source_type),
    KEY ix_ra_agent_draft_source_stable (stable_source_id(191)),
    KEY ix_ra_agent_draft_source_fragment (fragment_id(191)),
    KEY ix_ra_agent_draft_source_context (context_request_id),
    KEY ix_ra_agent_draft_source_respuesta (id_respuesta_radicado),
    CONSTRAINT fk_ra_agent_draft_source_draft
        FOREIGN KEY (draft_id)
        REFERENCES ra_agent_response_draft (id)
        ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- source_type esperado:
--   solicitud, historico, solicitante, plantilla, politica, general
-- Regla: fuentes historicas y antecedentes del solicitante no son prueba automatica del caso actual.

CREATE TABLE IF NOT EXISTS ra_agent_response_draft_validation (
    id BIGINT NOT NULL AUTO_INCREMENT,
    scope_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    draft_id BIGINT NOT NULL,
    validation_status VARCHAR(40) NOT NULL,
    validated_draft_revision INT NOT NULL,
    validated_draft_hash CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    evidence_set_hash CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    validator_version VARCHAR(80) NULL,
    claims_detected INT NULL,
    claims_supported INT NULL,
    findings_json LONGTEXT NULL,
    validated_at DATETIME NOT NULL,
    metadata_json LONGTEXT NULL,
    created_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    KEY ix_ra_agent_draft_validation_draft (draft_id),
    KEY ix_ra_agent_draft_validation_status (validation_status),
    KEY ix_ra_agent_draft_validation_at (validated_at),
    CONSTRAINT fk_ra_agent_draft_validation_draft
        FOREIGN KEY (draft_id)
        REFERENCES ra_agent_response_draft (id)
        ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- Hallazgos esperados en findings_json:
-- unsupported_claim, unsupported_detail, missing_source,
-- historical_context_used_as_current_fact, weak_solicitante_match_used_as_fact,
-- legal_conclusion_without_review, medical_detail_not_supported, action_not_performed.

CREATE TABLE IF NOT EXISTS ra_agent_response_draft_event (
    id BIGINT NOT NULL AUTO_INCREMENT,
    scope_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    draft_id BIGINT NOT NULL,
    event_type VARCHAR(60) NOT NULL,
    actor_user_id VARCHAR(120) NULL,
    event_status VARCHAR(40) NOT NULL DEFAULT 'completed',
    metadata_json LONGTEXT NULL,
    created_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    KEY ix_ra_agent_draft_event_draft (draft_id),
    KEY ix_ra_agent_draft_event_type (event_type),
    KEY ix_ra_agent_draft_event_actor (actor_user_id),
    KEY ix_ra_agent_draft_event_created (created_at),
    CONSTRAINT fk_ra_agent_draft_event_draft
        FOREIGN KEY (draft_id)
        REFERENCES ra_agent_response_draft (id)
        ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- event_type esperado:
--   created, validated, edited, approved, discarded, regenerated, exported
-- La aprobacion humana registrada aqui no debe interpretarse como radicacion/envio automatico
-- si no existe integracion explicita con el flujo oficial correspondiente.

-- Revisiones de borrador inmutables: crear nueva fila al editar/regenerar; fuentes y validacion apuntan a esa fila.
-- Definir/canonizar hashes con version de algoritmo en contrato; hashes no conceden acceso.
-- effective_config_json contiene configuracion sin secretos; snapshot refs no son payloads completos.
-- evidence_snapshot_ref requiere resolver/retencion autorizados; su presencia no prueba que exista evidencia.
-- Para fuentes documentales exigir version/extraccion o snapshot verificable en aplicacion.
-- Para general/metadata no inventar job OCR. Una revision editada no hereda validacion previa.
-- La idempotency key debe incluir identidad autorizada y operacion conforme al contrato; regeneracion usa nueva clave.
-- Probar DDL, FK, indices y concurrencia en motor objetivo aislado antes de declarar compatibilidad runtime.
-- MySQL 5.1 utf8 solo admite BMP: validar/rechazar caracteres no representables con error controlado,
-- sin perdida silenciosa. Si el contrato exige Unicode suplementario, resolver almacenamiento compatible
-- o actualizacion del motor como decision explicita antes del despliegue; no usar utf8mb4 en 5.1.
-- Los indices de prefijo no garantizan unicidad de fuentes; comparar referencia completa en aplicacion.
