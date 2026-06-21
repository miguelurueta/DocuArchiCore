-- Estructura propuesta para read model de contexto historico de respuestas.
-- Motor objetivo: MySQL/MariaDB.
-- Estado: propuesta arquitectonica, validar nombres/tipos contra convenciones reales antes de ejecutar.

CREATE TABLE IF NOT EXISTS ra_context_history_context_index (
    id BIGINT NOT NULL AUTO_INCREMENT,
    tramite_documento VARCHAR(150) NULL,
    radicado VARCHAR(120) NULL,
    id_tarea_wf BIGINT NULL,
    id_respuesta_radicado BIGINT NOT NULL,
    radicado_respuesta VARCHAR(120) NULL,
    fecha_registro DATETIME NULL,
    fecha_vence DATETIME NULL,
    fecha_respuesta DATETIME NULL,
    estado_respuesta INT NULL,
    estado_aprobacion INT NULL,
    tipo_respuesta VARCHAR(120) NULL,
    tipo_radicado VARCHAR(120) NULL,
    asunto VARCHAR(500) NULL,
    destinatario VARCHAR(500) NULL,
    area_responsable VARCHAR(250) NULL,
    usuario_responsable VARCHAR(250) NULL,
    context_status VARCHAR(30) NOT NULL DEFAULT 'pending',
    quality_score DECIMAL(5,2) NULL,
    completeness_score DECIMAL(5,2) NULL,
    freshness_score DECIMAL(5,2) NULL,
    classification_confidence VARCHAR(20) NULL,
    possible_misclassification TINYINT(1) NOT NULL DEFAULT 0,
    candidate_tramites_json JSON NULL,
    summary_text MEDIUMTEXT NULL,
    decision_hints_json JSON NULL,
    source_hash CHAR(64) NULL,
    source_updated_at DATETIME NULL,
    indexed_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    expires_at DATETIME NULL,
    version INT NOT NULL DEFAULT 1,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_ctx_hist_context_respuesta (id_respuesta_radicado),
    KEY ix_ra_ctx_hist_context_tramite (tramite_documento),
    KEY ix_ra_ctx_hist_context_radicado (radicado),
    KEY ix_ra_ctx_hist_context_tarea (id_tarea_wf),
    KEY ix_ra_ctx_hist_context_status (context_status),
    KEY ix_ra_ctx_hist_context_fecha_resp (fecha_respuesta),
    KEY ix_ra_ctx_hist_context_indexed_at (indexed_at),
    KEY ix_ra_ctx_hist_context_src_updated (source_updated_at)
);

CREATE TABLE IF NOT EXISTS ra_context_history_document_index (
    id BIGINT NOT NULL AUTO_INCREMENT,
    stable_source_id VARCHAR(300) NOT NULL,
    source_type VARCHAR(40) NOT NULL,
    id_respuesta_radicado BIGINT NULL,
    id_anexo_respuesta BIGINT NULL,
    id_documento BIGINT NOT NULL,
    gabinete VARCHAR(120) NOT NULL,
    nombre_archivo VARCHAR(500) NULL,
    tipo_documento VARCHAR(120) NULL,
    content_type VARCHAR(120) NULL,
    extension VARCHAR(20) NULL,
    content_hash CHAR(64) NULL,
    extraction_status VARCHAR(30) NOT NULL DEFAULT 'pending',
    extraction_error_code VARCHAR(80) NULL,
    extraction_error_message VARCHAR(1000) NULL,
    -- Campo interno opcional. Debe guardarse limitado y sanitizado; la API de contexto no debe devolver texto completo.
    extracted_text MEDIUMTEXT NULL,
    summary_text MEDIUMTEXT NULL,
    -- MVP compatible. Para citacion/auditoria fina usar ra_context_history_document_fragment.
    fragments_json JSON NULL,
    metadata_json JSON NULL,
    page_count INT NULL,
    fragment_count INT NULL,
    indexed_at DATETIME NULL,
    last_attempt_at DATETIME NULL,
    version INT NOT NULL DEFAULT 1,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_ctx_hist_doc_stable_source (stable_source_id),
    KEY ix_ra_ctx_hist_doc_respuesta (id_respuesta_radicado),
    KEY ix_ra_ctx_hist_doc_anexo (id_anexo_respuesta),
    KEY ix_ra_ctx_hist_doc_doc_gabinete (id_documento, gabinete),
    KEY ix_ra_ctx_hist_doc_status (extraction_status),
    KEY ix_ra_ctx_hist_doc_hash (content_hash),
    KEY ix_ra_ctx_hist_doc_indexed_at (indexed_at)
);

-- stable_source_id debe construirse de forma deterministica y no nullable.
-- Ejemplos:
--   historico:principal:{idRespuestaRadicado}:{gabinete}:{idDocumento}
--   historico:anexo:{idRespuestaRadicado}:{idAnexoRespuesta}:{gabinete}:{idDocumento}
-- No usar UNIQUE con id_anexo_respuesta nullable como identidad principal,
-- porque MySQL/MariaDB permite duplicados cuando alguna columna es NULL.

CREATE TABLE IF NOT EXISTS ra_context_history_document_fragment (
    id BIGINT NOT NULL AUTO_INCREMENT,
    document_context_id BIGINT NOT NULL,
    stable_source_id VARCHAR(300) NOT NULL,
    fragment_id VARCHAR(350) NOT NULL,
    page_number INT NULL,
    sequence INT NOT NULL,
    fragment_text MEDIUMTEXT NOT NULL,
    token_estimate INT NULL,
    metadata_json JSON NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_ctx_hist_frag_fragment (fragment_id),
    KEY ix_ra_ctx_hist_frag_document (document_context_id),
    KEY ix_ra_ctx_hist_frag_source (stable_source_id),
    KEY ix_ra_ctx_hist_frag_sequence (document_context_id, sequence),
    CONSTRAINT fk_ra_ctx_hist_frag_document
        FOREIGN KEY (document_context_id)
        REFERENCES ra_context_history_document_index (id)
        ON DELETE CASCADE
);

-- fragment_id debe construirse de forma deterministica para soportar citacion.
-- Ejemplo:
--   {stable_source_id}:frag:{sequence}

CREATE TABLE IF NOT EXISTS ra_context_history_context_events (
    id BIGINT NOT NULL AUTO_INCREMENT,
    operation_id VARCHAR(120) NULL,
    event_type VARCHAR(80) NOT NULL,
    event_status VARCHAR(30) NOT NULL DEFAULT 'pending',
    tramite_documento VARCHAR(150) NULL,
    radicado VARCHAR(120) NULL,
    id_tarea_wf BIGINT NULL,
    id_respuesta_radicado BIGINT NULL,
    id_anexo_respuesta BIGINT NULL,
    id_documento BIGINT NULL,
    gabinete VARCHAR(120) NULL,
    payload_json JSON NULL,
    error_code VARCHAR(80) NULL,
    error_message VARCHAR(1000) NULL,
    retry_count INT NOT NULL DEFAULT 0,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    processed_at DATETIME NULL,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    KEY ix_ra_ctx_hist_event_operation (operation_id),
    KEY ix_ra_ctx_hist_event_status (event_status),
    KEY ix_ra_ctx_hist_event_type (event_type),
    KEY ix_ra_ctx_hist_event_respuesta (id_respuesta_radicado),
    KEY ix_ra_ctx_hist_event_documento (id_documento, gabinete),
    KEY ix_ra_ctx_hist_event_created_at (created_at),
    KEY ix_ra_ctx_hist_event_processed_at (processed_at)
);

-- Auditoria de ejecuciones administrativas de construccion/indexacion.
-- No reemplaza eventos ni checkpoints: agrupa una ejecucion operativa
-- de backfill, reindexacion, reconciliacion, consulta de estado o reintentos.
CREATE TABLE IF NOT EXISTS ra_context_history_index_operation (
    id BIGINT NOT NULL AUTO_INCREMENT,
    operation_id VARCHAR(120) NOT NULL,
    operation_type VARCHAR(40) NOT NULL,
    operation_status VARCHAR(30) NOT NULL DEFAULT 'accepted',
    request_id VARCHAR(120) NULL,
    default_db_alias VARCHAR(120) NULL,
    triggered_by_user_id VARCHAR(120) NULL,
    triggered_by_user_name VARCHAR(250) NULL,
    reason VARCHAR(1000) NULL,
    dry_run TINYINT(1) NOT NULL DEFAULT 0,
    force TINYINT(1) NOT NULL DEFAULT 0,
    tramite_documento VARCHAR(150) NULL,
    desde_id_respuesta_radicado BIGINT NULL,
    hasta_id_respuesta_radicado BIGINT NULL,
    desde_fecha DATETIME NULL,
    hasta_fecha DATETIME NULL,
    batch_size INT NULL,
    max_registros INT NULL,
    processed_count INT NOT NULL DEFAULT 0,
    skipped_count INT NOT NULL DEFAULT 0,
    failed_count INT NOT NULL DEFAULT 0,
    stale_count INT NOT NULL DEFAULT 0,
    enqueued_count INT NOT NULL DEFAULT 0,
    previous_checkpoint_json JSON NULL,
    current_checkpoint_json JSON NULL,
    payload_json JSON NULL,
    warnings_json JSON NULL,
    error_code VARCHAR(80) NULL,
    error_message VARCHAR(1000) NULL,
    started_at DATETIME NULL,
    finished_at DATETIME NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_ctx_hist_idx_operation_id (operation_id),
    KEY ix_ra_ctx_hist_idx_operation_type (operation_type),
    KEY ix_ra_ctx_hist_idx_operation_status (operation_status),
    KEY ix_ra_ctx_hist_idx_operation_request (request_id),
    KEY ix_ra_ctx_hist_idx_operation_alias (default_db_alias),
    KEY ix_ra_ctx_hist_idx_operation_user (triggered_by_user_id),
    KEY ix_ra_ctx_hist_idx_operation_created (created_at),
    KEY ix_ra_ctx_hist_idx_operation_started (started_at),
    KEY ix_ra_ctx_hist_idx_operation_finished (finished_at)
);

-- Valores esperados:
-- operation_type: backfill, reindex, reconciliation, retry_failed, status.
-- operation_status: accepted, running, completed, failed, rejected, cancelled.
-- dry_run=true no debe avanzar checkpoints ni modificar read model.
-- force=true debe exigir reason y quedar auditado.

CREATE TABLE IF NOT EXISTS ra_context_history_context_checkpoint (
    id BIGINT NOT NULL AUTO_INCREMENT,
    process_name VARCHAR(120) NOT NULL,
    checkpoint_type VARCHAR(40) NOT NULL,
    last_id_respuesta_radicado BIGINT NULL,
    last_source_updated_at DATETIME NULL,
    last_event_id BIGINT NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'active',
    metadata_json JSON NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_ctx_hist_checkpoint_process (process_name, checkpoint_type),
    KEY ix_ra_ctx_hist_checkpoint_status (status),
    KEY ix_ra_ctx_hist_checkpoint_last_id (last_id_respuesta_radicado),
    KEY ix_ra_ctx_hist_checkpoint_last_updated (last_source_updated_at)
);

-- Requerimiento recomendado sobre tabla fuente, si se aprueba migracion:
-- ALTER TABLE ra_respuesta_radicado
--     ADD COLUMN UPDATED_AT DATETIME NULL;
--
-- CREATE INDEX ix_ra_respuesta_radicado_updated_at
--     ON ra_respuesta_radicado (UPDATED_AT);
--
-- Mientras no exista UPDATED_AT, usar checkpoint por ID_RESPUESTA_RADICADO
-- y reconciliacion periodica de ventanas antiguas.
