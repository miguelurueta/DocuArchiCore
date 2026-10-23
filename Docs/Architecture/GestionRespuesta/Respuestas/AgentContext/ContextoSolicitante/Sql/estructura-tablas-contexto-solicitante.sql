-- PROPUESTA 2026-10-22; NO migracion ejecutada.
-- Instalacion nueva con capacidades MySQL 5.1/InnoDB: validar motor real.
-- CREATE IF NOT EXISTS no modifica tablas existentes; prompt 02 exige
-- migracion aditiva/backfill/lectores/rollback para datos o hashes legacy.
-- UTC proporcionado por aplicacion. JSON serializado LONGTEXT y validado.
-- IDs publicos opacos; scope_key/case_key/namespace_key son claves internas.
-- No secretos, cedulas, correo/direccion crudos ni OCR copiado.
-- Mantener prefijo ra_context_solicitante_.
-- HMAC de matching es dato sensible, no anonimizado; nunca loguearlo.

CREATE TABLE IF NOT EXISTS ra_context_solicitante_index (
    id BIGINT NOT NULL AUTO_INCREMENT,
    scope_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    subject_key VARCHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    identity_status VARCHAR(30) NOT NULL DEFAULT 'unresolved',
    inventory_complete TINYINT NOT NULL DEFAULT 0,
    metadata_json LONGTEXT NULL,
    indexed_at DATETIME NULL,
    source_updated_at DATETIME NULL,
    revision BIGINT NOT NULL DEFAULT 1,
    created_at DATETIME NOT NULL,
    updated_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY ux_solicitante_scope_subject (scope_key, subject_key),
    KEY ix_solicitante_scope_status (scope_key, identity_status)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- subject_key opaca estable, asignada por aplicacion, independiente de HMAC.
-- No concluir identidad confirmada por la mera existencia de esta fila.
-- metadata_json solo lista permitida, sin PII cruda ni tokens/secretos.

CREATE TABLE IF NOT EXISTS ra_context_solicitante_identity (
    id BIGINT NOT NULL AUTO_INCREMENT,
    solicitante_index_id BIGINT NOT NULL,
    scope_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    identity_kind VARCHAR(40) NOT NULL,
    identity_namespace VARCHAR(300) NOT NULL,
    namespace_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    normalizer_version VARCHAR(40) NOT NULL,
    key_version VARCHAR(40) NOT NULL,
    identity_token CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    source_record_ref VARCHAR(500) NOT NULL,
    verification_status VARCHAR(30) NOT NULL DEFAULT 'candidate',
    active TINYINT NOT NULL DEFAULT 1,
    created_at DATETIME NOT NULL,
    updated_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY ux_solicitante_identity_observation
        (solicitante_index_id, identity_kind, namespace_key,
         normalizer_version, key_version, identity_token),
    KEY ix_solicitante_identity_lookup
        (scope_key, namespace_key, normalizer_version, key_version, identity_token),
    CONSTRAINT fk_solicitante_identity_subject FOREIGN KEY (solicitante_index_id)
        REFERENCES ra_context_solicitante_index (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- Namespace incluye tipo/origen/rol o emisor segun contrato y ambito HMAC.
-- namespace_key digest de namespace canonico; verificar original ante colision.
-- identity_token HMAC-SHA-256 de entrada canonica con tipo/namespace/ambito.
-- Fuente record_ref controlada, sin cedula/correo embebidos.
-- Lookup NO es unico entre sujetos: duplicado puede indicar conflicto.
-- Validar scope del padre en transaccion. Nunca fusionar por violacion SQL.
-- Rotar tokens desde fuente autorizada; no transformar hash legacy a HMAC
-- sin recuperar identificador autorizado. Secretos fuera de DB.

CREATE TABLE IF NOT EXISTS ra_context_solicitante_case_link (
    id BIGINT NOT NULL AUTO_INCREMENT,
    solicitante_index_id BIGINT NOT NULL,
    scope_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    case_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    case_ref VARCHAR(500) NOT NULL,
    source_origin VARCHAR(160) NOT NULL,
    source_link_ref VARCHAR(500) NOT NULL,
    participant_role VARCHAR(60) NOT NULL,
    radicado VARCHAR(120) NULL,
    id_tarea_wf BIGINT NULL,
    id_solicitud BIGINT NULL,
    id_respuesta_radicado BIGINT NULL,
    tramite_documento VARCHAR(150) NULL,
    case_status VARCHAR(60) NULL,
    fecha_caso DATETIME NULL,
    fecha_respuesta DATETIME NULL,
    relationship_reason VARCHAR(80) NOT NULL,
    confidence VARCHAR(20) NOT NULL,
    matching_version VARCHAR(40) NOT NULL,
    link_status VARCHAR(30) NOT NULL DEFAULT 'candidate',
    source_revision VARCHAR(160) NULL,
    summary_text MEDIUMTEXT NULL,
    summary_source_ref VARCHAR(500) NULL,
    sources_json LONGTEXT NULL,
    warnings_json LONGTEXT NULL,
    metadata_json LONGTEXT NULL,
    indexed_at DATETIME NULL,
    source_updated_at DATETIME NULL,
    revision BIGINT NOT NULL DEFAULT 1,
    created_at DATETIME NOT NULL,
    updated_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY ux_solicitante_case_association (solicitante_index_id, case_key),
    KEY ix_solicitante_case_scope (scope_key, case_key),
    KEY ix_solicitante_case_radicado (scope_key, radicado),
    KEY ix_solicitante_case_tarea (scope_key, id_tarea_wf),
    KEY ix_solicitante_case_solicitud (scope_key, id_solicitud),
    KEY ix_solicitante_case_respuesta (scope_key, id_respuesta_radicado),
    KEY ix_solicitante_case_status (scope_key, link_status, confidence),
    CONSTRAINT fk_solicitante_case_subject FOREIGN KEY (solicitante_index_id)
        REFERENCES ra_context_solicitante_index (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- case_key deriva del caso canonico resuelto dentro del ambito, NO de persona.
-- Varias personas por caso permitidas. Consolidar solicitud/tarea/respuesta.
-- Un mismo sujeto con varios roles tiene una asociacion: participant_role
-- puede expresar multiple; sources_json enumera roles y vinculos comprobados,
-- sin sobrescribir una relacion previa. Verificar identidad de caso original.
-- No inferir idSolicitud desde idRespuesta. No inventar fecha de emision.
-- sources_json schema acotado: referencias metadata con revision o documentos
-- con stableSourceId/sourceVersion/extractionRef/fragmentId; NO texto OCR.
-- summary_text nullable requiere summary_source_ref y productor autorizado;
-- no generarlo por este componente. Sanitizar/minimizar su contenido.
-- Repositorio valida scope del padre y protege cambios con revision.

CREATE TABLE IF NOT EXISTS ra_context_solicitante_event (
    id BIGINT NOT NULL AUTO_INCREMENT,
    scope_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    event_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    solicitante_index_id BIGINT NULL,
    case_link_id BIGINT NULL,
    event_type VARCHAR(80) NOT NULL,
    event_status VARCHAR(30) NOT NULL DEFAULT 'pending',
    payload_json LONGTEXT NULL,
    error_code VARCHAR(80) NULL,
    error_message VARCHAR(1000) NULL,
    retry_count INT NOT NULL DEFAULT 0,
    next_attempt_at DATETIME NULL,
    lease_owner VARCHAR(120) NULL,
    lease_until DATETIME NULL,
    created_at DATETIME NOT NULL,
    processed_at DATETIME NULL,
    updated_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY ux_solicitante_event_dedupe (scope_key, event_key),
    KEY ix_solicitante_event_dispatch (scope_key, event_status, next_attempt_at),
    KEY ix_solicitante_event_subject (solicitante_index_id),
    KEY ix_solicitante_event_case (case_link_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- event_key incluye evento upstream + asociacion/operacion; no solo upstream.
-- Validar scope de referencias. Sin cascada para no perder auditoria.
-- Payload controlado de refs y revisiones, sin PII/HMAC/secretos/texto documental.
-- Retencion de auditoria se define explicitamente, no indefinida por defecto.

CREATE TABLE IF NOT EXISTS ra_context_solicitante_checkpoint (
    id BIGINT NOT NULL AUTO_INCREMENT,
    scope_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    partition_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    process_name VARCHAR(80) NOT NULL,
    checkpoint_type VARCHAR(40) NOT NULL,
    source_origin VARCHAR(160) NOT NULL,
    cursor_json LONGTEXT NULL,
    last_processed_at DATETIME NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'active',
    revision BIGINT NOT NULL DEFAULT 1,
    metadata_json LONGTEXT NULL,
    created_at DATETIME NOT NULL,
    updated_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY ux_solicitante_checkpoint_partition
        (scope_key, partition_key, process_name, checkpoint_type),
    KEY ix_solicitante_checkpoint_status (scope_key, status)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- Particion incluye origen/plantilla/tipo donde corresponda, no usuario final.
-- Cursor determinista se confirma despues del lote; revision evita sobrescritura.
-- Probar crash/retry/concurrencia en motor real; no suponer SKIP LOCKED.
-- Las tablas no implementan ACL: permisos actuales antes de servir cualquier
-- caso, documento, snippet, conteo o estadistica; existencia no es autorizacion.
