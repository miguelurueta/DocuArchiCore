-- Estructura propuesta para contexto documental de solicitud.
-- Motor objetivo: MySQL/MariaDB.
-- Prefijo obligatorio: ra_contex_solic_.
-- Estado: propuesta arquitectonica, validar tipos contra convenciones reales antes de ejecutar.

CREATE TABLE IF NOT EXISTS ra_contex_solic_context_index (
    id BIGINT NOT NULL AUTO_INCREMENT,
    context_key VARCHAR(300) NOT NULL,
    radicado VARCHAR(120) NULL,
    id_tarea_wf BIGINT NULL,
    id_solicitud BIGINT NULL,
    context_status VARCHAR(30) NOT NULL DEFAULT 'pending',
    documents_found INT NOT NULL DEFAULT 0,
    documents_indexed INT NOT NULL DEFAULT 0,
    documents_failed INT NOT NULL DEFAULT 0,
    documents_pending INT NOT NULL DEFAULT 0,
    quality_score DECIMAL(5,2) NULL,
    completeness_score DECIMAL(5,2) NULL,
    freshness_score DECIMAL(5,2) NULL,
    source_hash CHAR(64) NULL,
    source_updated_at DATETIME NULL,
    indexed_at DATETIME NULL,
    context_version INT NOT NULL DEFAULT 1,
    metadata_json JSON NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_ctx_solic_context_key (context_key),
    KEY ix_ra_ctx_solic_context_radicado (radicado),
    KEY ix_ra_ctx_solic_context_tarea (id_tarea_wf),
    KEY ix_ra_ctx_solic_context_solicitud (id_solicitud),
    KEY ix_ra_ctx_solic_context_status (context_status),
    KEY ix_ra_ctx_solic_context_indexed_at (indexed_at),
    KEY ix_ra_ctx_solic_context_src_updated (source_updated_at)
);

-- context_key debe construirse de forma deterministica y no nullable.
-- Ejemplo:
--   solicitud:{radicado|none}:{idTareaWf|0}:{idSolicitud|0}
-- No usar UNIQUE(radicado, id_tarea_wf, id_solicitud) como identidad principal,
-- porque MySQL/MariaDB permite duplicados cuando alguna columna es NULL.
-- freshness_score permite marcar contexto vigente, stale o pendiente de reproceso
-- cuando cambian anexos, metadata fuente o extracciones relacionadas.

CREATE TABLE IF NOT EXISTS ra_contex_solic_document_index (
    id BIGINT NOT NULL AUTO_INCREMENT,
    context_id BIGINT NOT NULL,
    source_type VARCHAR(40) NOT NULL DEFAULT 'solicitud',
    source_id VARCHAR(120) NULL,
    radicado VARCHAR(120) NULL,
    id_tarea_wf BIGINT NULL,
    id_solicitud BIGINT NULL,
    id_documento BIGINT NOT NULL,
    gabinete VARCHAR(120) NOT NULL,
    stable_source_id VARCHAR(250) NOT NULL,
    nombre_archivo VARCHAR(500) NULL,
    tipo_documento VARCHAR(120) NULL,
    content_type VARCHAR(120) NULL,
    extension VARCHAR(20) NULL,
    content_hash CHAR(64) NULL,
    extraction_status VARCHAR(30) NOT NULL DEFAULT 'pending',
    extraction_error_code VARCHAR(80) NULL,
    extraction_error_message VARCHAR(1000) NULL,
    summary_text MEDIUMTEXT NULL,
    metadata_json JSON NULL,
    page_count INT NULL,
    fragment_count INT NULL,
    extractor_version VARCHAR(40) NULL,
    context_version INT NOT NULL DEFAULT 1,
    indexed_at DATETIME NULL,
    source_updated_at DATETIME NULL,
    last_attempt_at DATETIME NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_ctx_solic_doc_stable_source (stable_source_id),
    KEY ix_ra_ctx_solic_doc_context (context_id),
    KEY ix_ra_ctx_solic_doc_radicado (radicado),
    KEY ix_ra_ctx_solic_doc_tarea (id_tarea_wf),
    KEY ix_ra_ctx_solic_doc_solicitud (id_solicitud),
    KEY ix_ra_ctx_solic_doc_doc_gabinete (id_documento, gabinete),
    KEY ix_ra_ctx_solic_doc_status (extraction_status),
    KEY ix_ra_ctx_solic_doc_hash (content_hash),
    KEY ix_ra_ctx_solic_doc_indexed_at (indexed_at),
    KEY ix_ra_ctx_solic_doc_src_updated (source_updated_at),
    CONSTRAINT fk_ra_ctx_solic_doc_context
        FOREIGN KEY (context_id)
        REFERENCES ra_contex_solic_context_index (id)
        ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS ra_contex_solic_document_fragment (
    id BIGINT NOT NULL AUTO_INCREMENT,
    document_context_id BIGINT NOT NULL,
    stable_source_id VARCHAR(250) NOT NULL,
    fragment_id VARCHAR(250) NOT NULL,
    page_number INT NULL,
    sequence INT NOT NULL,
    text MEDIUMTEXT NOT NULL,
    token_estimate INT NULL,
    metadata_json JSON NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_ctx_solic_frag_fragment (fragment_id),
    KEY ix_ra_ctx_solic_frag_stable_source (stable_source_id),
    KEY ix_ra_ctx_solic_frag_document (document_context_id),
    KEY ix_ra_ctx_solic_frag_sequence (document_context_id, sequence),
    CONSTRAINT fk_ra_ctx_solic_frag_document
        FOREIGN KEY (document_context_id)
        REFERENCES ra_contex_solic_document_index (id)
        ON DELETE CASCADE
);

-- stable_source_id se duplica intencionalmente en fragmentos para facilitar
-- citas RAG, auditoria y reconstruccion de fundamento sin depender solo de joins.
-- fragment_id debe derivarse de stable_source_id y sequence:
--   solicitud:{gabinete}:{idDocumento}:{sequence}
-- El texto de fragmentos debe estar sanitizado y limitado; no representa el
-- expediente completo ni reemplaza el repositorio documental oficial.

CREATE TABLE IF NOT EXISTS ra_contex_solic_document_event (
    id BIGINT NOT NULL AUTO_INCREMENT,
    context_id BIGINT NULL,
    document_context_id BIGINT NULL,
    event_type VARCHAR(80) NOT NULL,
    event_status VARCHAR(30) NOT NULL DEFAULT 'pending',
    radicado VARCHAR(120) NULL,
    id_tarea_wf BIGINT NULL,
    id_solicitud BIGINT NULL,
    stable_source_id VARCHAR(250) NULL,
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
    KEY ix_ra_ctx_solic_event_context (context_id),
    KEY ix_ra_ctx_solic_event_document (document_context_id),
    KEY ix_ra_ctx_solic_event_status (event_status),
    KEY ix_ra_ctx_solic_event_type (event_type),
    KEY ix_ra_ctx_solic_event_radicado (radicado),
    KEY ix_ra_ctx_solic_event_tarea (id_tarea_wf),
    KEY ix_ra_ctx_solic_event_created_at (created_at),
    KEY ix_ra_ctx_solic_event_processed_at (processed_at)
);

CREATE TABLE IF NOT EXISTS ra_contex_solic_checkpoint (
    id BIGINT NOT NULL AUTO_INCREMENT,
    process_name VARCHAR(120) NOT NULL,
    checkpoint_type VARCHAR(40) NOT NULL,
    last_radicado VARCHAR(120) NULL,
    last_id_tarea_wf BIGINT NULL,
    last_id_solicitud BIGINT NULL,
    last_source_id VARCHAR(120) NULL,
    last_processed_at DATETIME NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'active',
    metadata_json JSON NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_ctx_solic_checkpoint_process (process_name, checkpoint_type),
    KEY ix_ra_ctx_solic_checkpoint_status (status),
    KEY ix_ra_ctx_solic_checkpoint_radicado (last_radicado),
    KEY ix_ra_ctx_solic_checkpoint_tarea (last_id_tarea_wf),
    KEY ix_ra_ctx_solic_checkpoint_processed (last_processed_at)
);
