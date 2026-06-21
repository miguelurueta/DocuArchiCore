-- Estructura propuesta para contexto relacionado del solicitante.
-- Motor objetivo: MySQL/MariaDB.
-- Prefijo obligatorio: ra_context_solicitante_.
-- Estado: propuesta arquitectonica, validar nombres/tipos contra convenciones reales antes de ejecutar.
--
-- Reglas generales:
-- - No guardar documento de identidad completo, correo completo o direccion completa si solo se requieren para matching.
-- - Preferir hashes para identificadores personales usados como llave de coincidencia.
-- - No guardar historia clinica, medicamentos, secretos, tokens, passwords, connection strings, bytes, paths fisicos ni URLs temporales.
-- - Los antecedentes del solicitante no prueban automaticamente los hechos del caso actual.
-- - Regla funcional: misma persona != mismos hechos.

CREATE TABLE IF NOT EXISTS ra_context_solicitante_index (
    id BIGINT NOT NULL AUTO_INCREMENT,
    solicitante_key VARCHAR(300) NOT NULL,
    documento_identidad_hash CHAR(64) NULL,
    tipo_documento VARCHAR(30) NULL,
    nombre_normalizado VARCHAR(500) NULL,
    nombre_hash CHAR(64) NULL,
    correo_hash CHAR(64) NULL,
    direccion_hash CHAR(64) NULL,
    id_tercero BIGINT NULL,
    id_remitente BIGINT NULL,
    id_destinatario BIGINT NULL,
    match_source VARCHAR(60) NULL,
    sensitivity_level VARCHAR(30) NULL,
    metadata_json JSON NULL,
    source_hash CHAR(64) NULL,
    source_updated_at DATETIME NULL,
    indexed_at DATETIME NULL,
    context_version INT NOT NULL DEFAULT 1,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_ctx_solicitante_key (solicitante_key),
    KEY ix_ra_ctx_solicitante_doc_hash (documento_identidad_hash),
    KEY ix_ra_ctx_solicitante_nombre_hash (nombre_hash),
    KEY ix_ra_ctx_solicitante_correo_hash (correo_hash),
    KEY ix_ra_ctx_solicitante_direccion_hash (direccion_hash),
    KEY ix_ra_ctx_solicitante_tercero (id_tercero),
    KEY ix_ra_ctx_solicitante_remitente (id_remitente),
    KEY ix_ra_ctx_solicitante_destinatario (id_destinatario),
    KEY ix_ra_ctx_solicitante_indexed_at (indexed_at),
    KEY ix_ra_ctx_solicitante_src_updated (source_updated_at)
);

-- solicitante_key debe ser estable y no nullable.
-- Ejemplos:
--   solicitante:doc:{tipoDocumento}:{sha256(documentoNormalizado)}
--   solicitante:tercero:{idTercero}
--   solicitante:remitente:{idRemitente}
--   solicitante:correo:{sha256(correoNormalizado)}
-- No usar nombre libre como unica llave fuerte.

CREATE TABLE IF NOT EXISTS ra_context_solicitante_case_link (
    id BIGINT NOT NULL AUTO_INCREMENT,
    solicitante_index_id BIGINT NOT NULL,
    case_key VARCHAR(300) NOT NULL,
    radicado VARCHAR(120) NULL,
    id_tarea_wf BIGINT NULL,
    id_solicitud BIGINT NULL,
    id_respuesta_radicado BIGINT NULL,
    tramite_documento VARCHAR(150) NULL,
    asunto VARCHAR(500) NULL,
    case_status VARCHAR(60) NULL,
    fecha_caso DATETIME NULL,
    fecha_respuesta DATETIME NULL,
    relationship_reason VARCHAR(80) NOT NULL,
    confidence VARCHAR(20) NOT NULL,
    confidence_score DECIMAL(5,2) NULL,
    summary_text MEDIUMTEXT NULL,
    warnings_json JSON NULL,
    sources_json JSON NULL,
    source_hash CHAR(64) NULL,
    source_updated_at DATETIME NULL,
    indexed_at DATETIME NULL,
    context_version INT NOT NULL DEFAULT 1,
    metadata_json JSON NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_ctx_solicitante_case_key (case_key),
    KEY ix_ra_ctx_solicitante_case_index (solicitante_index_id),
    KEY ix_ra_ctx_solicitante_case_radicado (radicado),
    KEY ix_ra_ctx_solicitante_case_tarea (id_tarea_wf),
    KEY ix_ra_ctx_solicitante_case_solicitud (id_solicitud),
    KEY ix_ra_ctx_solicitante_case_respuesta (id_respuesta_radicado),
    KEY ix_ra_ctx_solicitante_case_tramite (tramite_documento),
    KEY ix_ra_ctx_solicitante_case_reason (relationship_reason),
    KEY ix_ra_ctx_solicitante_case_confidence (confidence),
    KEY ix_ra_ctx_solicitante_case_fecha (fecha_caso),
    KEY ix_ra_ctx_solicitante_case_indexed_at (indexed_at),
    CONSTRAINT fk_ra_ctx_solicitante_case_index
        FOREIGN KEY (solicitante_index_id)
        REFERENCES ra_context_solicitante_index (id)
        ON DELETE CASCADE
);

-- case_key debe ser deterministico por relacion solicitante-caso.
-- Ejemplos:
--   solicitante-case:{solicitanteKey}:radicado:{radicado}
--   solicitante-case:{solicitanteKey}:solicitud:{idSolicitud}
--   solicitante-case:{solicitanteKey}:respuesta:{idRespuestaRadicado}
--
-- relationship_reason esperado:
--   documento_identidad_exact_match
--   id_tercero_exact_match
--   id_remitente_exact_match
--   correo_exact_match
--   nombre_correo_match
--   nombre_direccion_match
--   nombre_similarity_candidate
--   radicado_linked_by_workflow
--   expediente_linked
--   manual_link
--
-- confidence esperado: alta, media, baja.
-- Coincidencias por nombre similar sin identificador fuerte deben tratarse como candidatas debiles.

CREATE TABLE IF NOT EXISTS ra_context_solicitante_event (
    id BIGINT NOT NULL AUTO_INCREMENT,
    event_type VARCHAR(80) NOT NULL,
    event_status VARCHAR(30) NOT NULL DEFAULT 'pending',
    solicitante_index_id BIGINT NULL,
    solicitante_key VARCHAR(300) NULL,
    case_link_id BIGINT NULL,
    case_key VARCHAR(300) NULL,
    radicado VARCHAR(120) NULL,
    id_tarea_wf BIGINT NULL,
    id_solicitud BIGINT NULL,
    id_respuesta_radicado BIGINT NULL,
    relationship_reason VARCHAR(80) NULL,
    confidence VARCHAR(20) NULL,
    payload_json JSON NULL,
    error_code VARCHAR(80) NULL,
    error_message VARCHAR(1000) NULL,
    retry_count INT NOT NULL DEFAULT 0,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    processed_at DATETIME NULL,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    KEY ix_ra_ctx_solicitante_event_status (event_status),
    KEY ix_ra_ctx_solicitante_event_type (event_type),
    KEY ix_ra_ctx_solicitante_event_index (solicitante_index_id),
    KEY ix_ra_ctx_solicitante_event_case (case_link_id),
    KEY ix_ra_ctx_solicitante_event_key (solicitante_key),
    KEY ix_ra_ctx_solicitante_event_case_key (case_key),
    KEY ix_ra_ctx_solicitante_event_radicado (radicado),
    KEY ix_ra_ctx_solicitante_event_tarea (id_tarea_wf),
    KEY ix_ra_ctx_solicitante_event_solicitud (id_solicitud),
    KEY ix_ra_ctx_solicitante_event_respuesta (id_respuesta_radicado),
    KEY ix_ra_ctx_solicitante_event_created_at (created_at),
    KEY ix_ra_ctx_solicitante_event_processed_at (processed_at),
    CONSTRAINT fk_ra_ctx_solicitante_event_index
        FOREIGN KEY (solicitante_index_id)
        REFERENCES ra_context_solicitante_index (id)
        ON DELETE SET NULL,
    CONSTRAINT fk_ra_ctx_solicitante_event_case
        FOREIGN KEY (case_link_id)
        REFERENCES ra_context_solicitante_case_link (id)
        ON DELETE SET NULL
);

-- payload_json debe guardar resumen operativo minimizado.
-- No guardar datos personales completos, documentos completos, fragmentos extensos,
-- paths fisicos, bytes, URLs temporales ni secretos.

CREATE TABLE IF NOT EXISTS ra_context_solicitante_checkpoint (
    id BIGINT NOT NULL AUTO_INCREMENT,
    process_name VARCHAR(120) NOT NULL,
    checkpoint_type VARCHAR(40) NOT NULL,
    last_solicitante_key VARCHAR(300) NULL,
    last_case_key VARCHAR(300) NULL,
    last_radicado VARCHAR(120) NULL,
    last_id_tarea_wf BIGINT NULL,
    last_id_solicitud BIGINT NULL,
    last_id_respuesta_radicado BIGINT NULL,
    last_source_updated_at DATETIME NULL,
    last_event_id BIGINT NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'active',
    metadata_json JSON NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_ctx_solicitante_checkpoint_process (process_name, checkpoint_type),
    KEY ix_ra_ctx_solicitante_checkpoint_status (status),
    KEY ix_ra_ctx_solicitante_checkpoint_solicitante (last_solicitante_key),
    KEY ix_ra_ctx_solicitante_checkpoint_case (last_case_key),
    KEY ix_ra_ctx_solicitante_checkpoint_radicado (last_radicado),
    KEY ix_ra_ctx_solicitante_checkpoint_tarea (last_id_tarea_wf),
    KEY ix_ra_ctx_solicitante_checkpoint_solicitud (last_id_solicitud),
    KEY ix_ra_ctx_solicitante_checkpoint_respuesta (last_id_respuesta_radicado),
    KEY ix_ra_ctx_solicitante_checkpoint_updated (last_source_updated_at)
);

-- Recomendacion de gobierno:
-- - Definir sal/pepper de hashing fuera de base de datos y fuera de estos scripts.
-- - Definir politica de retencion para summary_text y metadata_json.
-- - Validar permisos antes de retornar antecedentes en la API.
-- - Incluir siempre warnings cuando confidence sea baja o relationship_reason sea nombre_similarity_candidate.
