-- SCRUM-432: instalacion nueva; aplicacion manual reservada al usuario.
-- PREPARADO, NO EJECUTADO NI VALIDADO CONTRA UN MOTOR REAL POR EL AGENTE.
-- Primero ejecutar 001-inventario-esquema-contexto-solicitud.sql.
-- Aplicar este archivo SOLO si las cinco tablas estan ausentes.
-- Si existe cualquier objeto, NO aplicar: preparar migracion con su DDL real.
-- CREATE IF NOT EXISTS no compara ni migra estructuras existentes.
-- Seleccionar la base de negocio en el cliente; no se fija USE ni credenciales.
-- Cuerpo DDL tomado sin cambios de la propuesta compartida:
-- Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Sql/estructura-tablas-contexto-documental-solicitud.sql
-- Objetivo del diseno: MySQL 5.1/InnoDB; validacion de servidor pendiente.
-- Sin DML ni cambios en tablas fuente. Fechas UTC aportadas por la aplicacion.

CREATE TABLE IF NOT EXISTS ra_contex_solic_context_index (
    id BIGINT NOT NULL AUTO_INCREMENT,
    scope_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    context_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    solicitud_identity VARCHAR(500) NOT NULL,
    radicado VARCHAR(120) NULL,
    id_tarea_wf BIGINT NULL,
    id_solicitud BIGINT NULL,
    context_status VARCHAR(30) NOT NULL DEFAULT 'pending',
    inventory_complete TINYINT NOT NULL DEFAULT 0,
    documents_found INT NOT NULL DEFAULT 0,
    documents_indexed INT NOT NULL DEFAULT 0,
    documents_ready INT NOT NULL DEFAULT 0,
    documents_pending INT NOT NULL DEFAULT 0,
    documents_processing INT NOT NULL DEFAULT 0,
    documents_paused INT NOT NULL DEFAULT 0,
    documents_excluded INT NOT NULL DEFAULT 0,
    documents_partial INT NOT NULL DEFAULT 0,
    documents_failed INT NOT NULL DEFAULT 0,
    documents_unsupported INT NOT NULL DEFAULT 0,
    documents_stale INT NOT NULL DEFAULT 0,
    quality_score DECIMAL(5,2) NULL,
    completeness_score DECIMAL(5,2) NULL,
    freshness_score DECIMAL(5,2) NULL,
    source_hash CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NULL,
    source_updated_at DATETIME NULL,
    indexed_at DATETIME NULL,
    context_version BIGINT NOT NULL DEFAULT 1,
    metadata_json LONGTEXT NULL,
    created_at DATETIME NOT NULL,
    updated_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_ctx_solic_context_key (scope_key, context_key),
    KEY ix_ra_ctx_solic_context_radicado (scope_key, radicado),
    KEY ix_ra_ctx_solic_context_tarea (scope_key, id_tarea_wf),
    KEY ix_ra_ctx_solic_context_solicitud (scope_key, id_solicitud),
    KEY ix_ra_ctx_solic_context_status (scope_key, context_status)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- context_key deriva de ambito + identidad NORMALIZADA de solicitud:
-- resolver equivalencias radicado/idSolicitud/idTareaWf, no concatenar
-- los valores opcionales del request sin normalizarlos.
-- context_version es revision optimista de proyeccion; no source_version.
-- documents_indexed cuenta metadata; no implica documentos listos.
-- Los contadores de estado son excluyentes. La API los filtra por permisos.

CREATE TABLE IF NOT EXISTS ra_contex_solic_document_index (
    id BIGINT NOT NULL AUTO_INCREMENT,
    context_id BIGINT NOT NULL,
    source_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    source_type VARCHAR(40) NOT NULL DEFAULT 'solicitud',
    id_documento BIGINT NOT NULL,
    gabinete VARCHAR(120) NOT NULL,
    stable_source_id VARCHAR(500) NOT NULL,
    source_version VARCHAR(500) NULL,
    extraction_ref VARCHAR(500) NULL,
    nombre_archivo VARCHAR(500) NULL,
    tipo_documento VARCHAR(120) NULL,
    content_type VARCHAR(120) NULL,
    extension VARCHAR(20) NULL,
    content_hash CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NULL,
    extraction_status VARCHAR(30) NOT NULL DEFAULT 'pending',
    availability_reason VARCHAR(100) NULL,
    extraction_error_code VARCHAR(80) NULL,
    extraction_error_message VARCHAR(1000) NULL,
    policy_version VARCHAR(120) NULL,
    metadata_json LONGTEXT NULL,
    page_count INT NULL,
    fragment_count INT NULL,
    context_version BIGINT NOT NULL DEFAULT 1,
    indexed_at DATETIME NULL,
    source_updated_at DATETIME NULL,
    created_at DATETIME NOT NULL,
    updated_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_ctx_solic_doc_context_source (context_id, source_key),
    KEY ix_ra_ctx_solic_doc_source (source_key),
    KEY ix_ra_ctx_solic_doc_doc_gabinete (id_documento, gabinete),
    KEY ix_ra_ctx_solic_doc_status (context_id, extraction_status),
    CONSTRAINT fk_ra_ctx_solic_doc_context FOREIGN KEY (context_id)
        REFERENCES ra_contex_solic_context_index (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- Una asociacion actual por contexto + documento; version y extraction_ref
-- son punteros al resultado compartido. El nucleo retiene sus versiones.
-- Actualizar punteros y referencias de fragmentos atomicamente usando revision.
-- source_key incluye ambito + gabinete + idDocumento, NO version ni solicitud.
-- stable_source_id no es UNIQUE global: varias solicitudes comparten documento.
-- Sin source_version/extraction_ref confirmadas no asociar fragmentos.
-- No existe summary_text nuevo: OCR no produce resumen semantico.
-- Si una instalacion legacy lo contiene, preservar/migrar sin DROP implicito.

CREATE TABLE IF NOT EXISTS ra_contex_solic_document_fragment (
    id BIGINT NOT NULL AUTO_INCREMENT,
    document_context_id BIGINT NOT NULL,
    fragment_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    extraction_ref VARCHAR(500) NOT NULL,
    fragment_id VARCHAR(500) NOT NULL,
    source_file_ref VARCHAR(500) NULL,
    page_number INT NULL,
    selection_order INT NOT NULL,
    token_estimate INT NULL,
    metadata_json LONGTEXT NULL,
    created_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_ctx_solic_frag_association (document_context_id, fragment_key),
    KEY ix_ra_ctx_solic_frag_order (document_context_id, selection_order),
    CONSTRAINT fk_ra_ctx_solic_frag_document FOREIGN KEY (document_context_id)
        REFERENCES ra_contex_solic_document_index (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- fragment_key deriva de referencia de extraccion + fragmentId comunes;
-- verificar pertenencia y misma extraction_ref de la asociacion en transaccion.
-- Referencias, NO copia de texto ni generacion de IDs por sequence local.
-- selection_order organiza seleccion; no significa pagina del original.
-- Recuperar text por lector comun limitado y autorizado. PageNumber null si
-- no se conoce. La cascada elimina asociaciones, nunca artefactos comunes.
-- Retencion/auditoria de refs anteriores en eventos, sin texto documental.

CREATE TABLE IF NOT EXISTS ra_contex_solic_document_event (
    id BIGINT NOT NULL AUTO_INCREMENT,
    scope_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    event_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    context_id BIGINT NULL,
    document_context_id BIGINT NULL,
    source_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NULL,
    source_version VARCHAR(500) NULL,
    extraction_ref VARCHAR(500) NULL,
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
    UNIQUE KEY ux_ra_ctx_solic_event_key (scope_key, event_key),
    KEY ix_ra_ctx_solic_event_context (context_id),
    KEY ix_ra_ctx_solic_event_document (document_context_id),
    KEY ix_ra_ctx_solic_event_dispatch (scope_key, event_status, next_attempt_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- event_key incluye id de evento upstream + asociacion objetivo + operacion;
-- NO solo id upstream: el mismo evento puede actualizar varias solicitudes.
-- Errores y payload sanitizados; solo refs/metadata controlada, nunca texto.
-- Sin cascada de eventos: borrado de proyeccion no destruye auditoria.
-- Repositorio valida scope al referenciar context_id/document_context_id.

CREATE TABLE IF NOT EXISTS ra_contex_solic_checkpoint (
    id BIGINT NOT NULL AUTO_INCREMENT,
    scope_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    partition_key CHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    process_name VARCHAR(80) NOT NULL,
    checkpoint_type VARCHAR(40) NOT NULL,
    cursor_json LONGTEXT NULL,
    last_processed_at DATETIME NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'active',
    revision BIGINT NOT NULL DEFAULT 1,
    metadata_json LONGTEXT NULL,
    created_at DATETIME NOT NULL,
    updated_at DATETIME NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY ux_ra_ctx_solic_checkpoint_process
        (scope_key, partition_key, process_name, checkpoint_type),
    KEY ix_ra_ctx_solic_checkpoint_status (scope_key, status)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- partition_key identifica gabinete/particion autorizada de reconciliacion;
-- nunca un cursor global compartido entre ambitos. Actualizar cursor solo tras
-- confirmar lote; revision evita perdida de avance con dos coordinadores.
-- CHECK/JSON nativo/SKIP LOCKED no se presuponen. Validar invariantes en servicio
-- y repositorio transaccional, con pruebas concurrentes sobre motor real.

-- Verificacion de existencia/motor tras la aplicacion. Volver a ejecutar 001
-- para comprobar columnas, indices y FK; esta consulta no certifica por si sola
-- que todas las sentencias anteriores hayan terminado correctamente.
SELECT TABLE_NAME AS tabla, TABLE_TYPE AS tipo, ENGINE AS motor, TABLE_COLLATION AS collation_tabla
FROM information_schema.TABLES
WHERE TABLE_SCHEMA = DATABASE()
  AND TABLE_NAME IN ('ra_contex_solic_context_index', 'ra_contex_solic_document_index', 'ra_contex_solic_document_fragment', 'ra_contex_solic_document_event', 'ra_contex_solic_checkpoint')
ORDER BY TABLE_NAME;
