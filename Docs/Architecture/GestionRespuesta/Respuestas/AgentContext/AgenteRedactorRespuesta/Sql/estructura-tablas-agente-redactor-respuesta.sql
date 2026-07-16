-- Estructura propuesta para configuracion, auditoria y trazabilidad del agente redactor de respuesta.
-- Motor objetivo: MySQL/MariaDB.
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
    metadata_json JSON NULL,
    created_by VARCHAR(120) NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_agent_config_name_version (agent_name, agent_version),
    KEY ix_ra_agent_config_active (agent_name, is_active),
    KEY ix_ra_agent_config_prompt (system_prompt_version),
    KEY ix_ra_agent_config_schema (response_schema_version)
);

-- La seleccion de configuracion activa debe resolverse en servicio.
-- Si se requiere una unica configuracion activa por agent_name, validar con regla transaccional
-- o migracion especifica segun motor; no guardar credenciales del proveedor en esta tabla.

CREATE TABLE IF NOT EXISTS ra_agent_tool_catalog (
    id BIGINT NOT NULL AUTO_INCREMENT,
    tool_name VARCHAR(160) NOT NULL,
    description VARCHAR(1000) NULL,
    kind VARCHAR(40) NOT NULL DEFAULT 'http',
    http_method VARCHAR(12) NULL,
    endpoint VARCHAR(500) NULL,
    request_schema_version VARCHAR(80) NULL,
    response_schema_version VARCHAR(80) NULL,
    timeout_ms INT NOT NULL DEFAULT 15000,
    retry_policy_json JSON NULL,
    requires_user_context TINYINT(1) NOT NULL DEFAULT 1,
    required_permission VARCHAR(160) NULL,
    returns_sensitive_content TINYINT(1) NOT NULL DEFAULT 0,
    audit_enabled TINYINT(1) NOT NULL DEFAULT 1,
    is_transactional TINYINT(1) NOT NULL DEFAULT 0,
    is_active TINYINT(1) NOT NULL DEFAULT 1,
    metadata_json JSON NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_agent_tool_catalog_name (tool_name),
    KEY ix_ra_agent_tool_catalog_kind (kind),
    KEY ix_ra_agent_tool_catalog_active (is_active),
    KEY ix_ra_agent_tool_catalog_transactional (is_transactional)
);

-- Tools transaccionales deben permanecer deshabilitadas para el agente redactor
-- salvo aprobacion explicita y flujo human-in-the-loop fuera de estas tablas.

CREATE TABLE IF NOT EXISTS ra_agent_tool_binding (
    id BIGINT NOT NULL AUTO_INCREMENT,
    agent_config_id BIGINT NOT NULL,
    tool_catalog_id BIGINT NOT NULL,
    tool_order INT NOT NULL DEFAULT 0,
    is_required TINYINT(1) NOT NULL DEFAULT 0,
    is_active TINYINT(1) NOT NULL DEFAULT 1,
    limits_json JSON NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_agent_tool_binding_agent_tool (agent_config_id, tool_catalog_id),
    KEY ix_ra_agent_tool_binding_agent (agent_config_id),
    KEY ix_ra_agent_tool_binding_tool (tool_catalog_id),
    KEY ix_ra_agent_tool_binding_active (is_active),
    CONSTRAINT fk_ra_agent_tool_binding_config
        FOREIGN KEY (agent_config_id)
        REFERENCES ra_agent_config (id)
        ON DELETE CASCADE,
    CONSTRAINT fk_ra_agent_tool_binding_catalog
        FOREIGN KEY (tool_catalog_id)
        REFERENCES ra_agent_tool_catalog (id)
        ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS ra_agent_execution (
    id BIGINT NOT NULL AUTO_INCREMENT,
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
    input_metadata_json JSON NULL,
    generation_options_json JSON NULL,
    context_request_ids_json JSON NULL,
    started_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    finished_at DATETIME NULL,
    duration_ms INT NULL,
    error_code VARCHAR(80) NULL,
    error_message VARCHAR(1000) NULL,
    meta_status VARCHAR(40) NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_agent_execution_execution_id (execution_id),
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
);

-- execution_id debe generarse de forma estable por ejecucion del agente.
-- No usar radicado/id_tarea_wf/id_solicitud como identidad unica, porque pueden existir regeneraciones.

CREATE TABLE IF NOT EXISTS ra_agent_tool_execution (
    id BIGINT NOT NULL AUTO_INCREMENT,
    agent_execution_id BIGINT NOT NULL,
    tool_catalog_id BIGINT NULL,
    tool_name VARCHAR(160) NOT NULL,
    request_id VARCHAR(120) NULL,
    context_request_id VARCHAR(120) NULL,
    status VARCHAR(40) NOT NULL DEFAULT 'pending',
    started_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    finished_at DATETIME NULL,
    duration_ms INT NULL,
    http_status INT NULL,
    error_code VARCHAR(80) NULL,
    error_message VARCHAR(1000) NULL,
    input_summary_json JSON NULL,
    output_summary_json JSON NULL,
    metadata_json JSON NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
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
        ON DELETE CASCADE,
    CONSTRAINT fk_ra_agent_tool_exec_catalog
        FOREIGN KEY (tool_catalog_id)
        REFERENCES ra_agent_tool_catalog (id)
        ON DELETE SET NULL
);

-- input_summary_json y output_summary_json deben guardar resumenes acotados,
-- no payload completo si contiene datos personales, documentos, prompts o fragmentos extensos.

CREATE TABLE IF NOT EXISTS ra_agent_response_draft (
    id BIGINT NOT NULL AUTO_INCREMENT,
    agent_execution_id BIGINT NOT NULL,
    agent_config_id BIGINT NOT NULL,
    draft_key VARCHAR(160) NOT NULL,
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
    source_coverage_json JSON NULL,
    warnings_json JSON NULL,
    missing_data_json JSON NULL,
    model_provider VARCHAR(80) NULL,
    model_name VARCHAR(160) NULL,
    temperature DECIMAL(4,2) NULL,
    max_output_tokens INT NULL,
    prompt_version VARCHAR(80) NULL,
    response_schema_version VARCHAR(80) NULL,
    created_by VARCHAR(120) NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_agent_draft_key (draft_key),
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
        ON DELETE CASCADE,
    CONSTRAINT fk_ra_agent_draft_config
        FOREIGN KEY (agent_config_id)
        REFERENCES ra_agent_config (id)
        ON DELETE RESTRICT
);

-- draft_key debe ser deterministico por borrador, no por solicitud.
-- Ejemplo: draft:{executionId}:{sequence|guid}
-- draft_text puede contener datos personales; aplicar controles de acceso, retencion y auditoria.

CREATE TABLE IF NOT EXISTS ra_agent_response_draft_source (
    id BIGINT NOT NULL AUTO_INCREMENT,
    draft_id BIGINT NOT NULL,
    source_type VARCHAR(40) NOT NULL,
    source_id VARCHAR(300) NULL,
    stable_source_id VARCHAR(300) NULL,
    fragment_id VARCHAR(350) NULL,
    id_respuesta_radicado BIGINT NULL,
    context_request_id VARCHAR(120) NULL,
    usage_reason VARCHAR(1000) NULL,
    confidence VARCHAR(20) NULL,
    metadata_json JSON NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    KEY ix_ra_agent_draft_source_draft (draft_id),
    KEY ix_ra_agent_draft_source_type (source_type),
    KEY ix_ra_agent_draft_source_stable (stable_source_id),
    KEY ix_ra_agent_draft_source_fragment (fragment_id),
    KEY ix_ra_agent_draft_source_context (context_request_id),
    KEY ix_ra_agent_draft_source_respuesta (id_respuesta_radicado),
    CONSTRAINT fk_ra_agent_draft_source_draft
        FOREIGN KEY (draft_id)
        REFERENCES ra_agent_response_draft (id)
        ON DELETE CASCADE
);

-- source_type esperado:
--   solicitud, historico, solicitante, plantilla, politica, general
-- Regla: fuentes historicas y antecedentes del solicitante no son prueba automatica del caso actual.

CREATE TABLE IF NOT EXISTS ra_agent_response_draft_validation (
    id BIGINT NOT NULL AUTO_INCREMENT,
    draft_id BIGINT NOT NULL,
    validation_status VARCHAR(40) NOT NULL,
    validator_version VARCHAR(80) NULL,
    claims_detected INT NULL,
    claims_supported INT NULL,
    findings_json JSON NULL,
    validated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    metadata_json JSON NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    KEY ix_ra_agent_draft_validation_draft (draft_id),
    KEY ix_ra_agent_draft_validation_status (validation_status),
    KEY ix_ra_agent_draft_validation_at (validated_at),
    CONSTRAINT fk_ra_agent_draft_validation_draft
        FOREIGN KEY (draft_id)
        REFERENCES ra_agent_response_draft (id)
        ON DELETE CASCADE
);

-- Hallazgos esperados en findings_json:
-- unsupported_claim, unsupported_detail, missing_source,
-- historical_context_used_as_current_fact, weak_solicitante_match_used_as_fact,
-- legal_conclusion_without_review, medical_detail_not_supported, action_not_performed.

CREATE TABLE IF NOT EXISTS ra_agent_response_draft_event (
    id BIGINT NOT NULL AUTO_INCREMENT,
    draft_id BIGINT NOT NULL,
    event_type VARCHAR(60) NOT NULL,
    actor_user_id VARCHAR(120) NULL,
    event_status VARCHAR(40) NOT NULL DEFAULT 'completed',
    metadata_json JSON NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    KEY ix_ra_agent_draft_event_draft (draft_id),
    KEY ix_ra_agent_draft_event_type (event_type),
    KEY ix_ra_agent_draft_event_actor (actor_user_id),
    KEY ix_ra_agent_draft_event_created (created_at),
    CONSTRAINT fk_ra_agent_draft_event_draft
        FOREIGN KEY (draft_id)
        REFERENCES ra_agent_response_draft (id)
        ON DELETE CASCADE
);

-- event_type esperado:
--   created, validated, edited, approved, discarded, regenerated, exported
-- La aprobacion humana registrada aqui no debe interpretarse como radicacion/envio automatico
-- si no existe integracion explicita con el flujo oficial correspondiente.
