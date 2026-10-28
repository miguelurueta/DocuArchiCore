CREATE TABLE ra_email_proveedor (
 id_email_proveedor INT UNSIGNED NOT NULL AUTO_INCREMENT,
 codigo VARCHAR(50) NOT NULL,
 descripcion_proveedor VARCHAR(150) NOT NULL,
 detalle_proveedor VARCHAR(500) DEFAULT NULL,
 permite_certificado INT NOT NULL DEFAULT 0,
 estado INT NOT NULL DEFAULT 1,
 orden INT DEFAULT 0,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_proveedor),
 UNIQUE KEY uq_email_proveedor_codigo (codigo)
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE ra_email_tipo_envio (
 id_email_tipo_envio INT UNSIGNED NOT NULL AUTO_INCREMENT,
 codigo VARCHAR(50) NOT NULL,
 descripcion_tipo_envio VARCHAR(150) NOT NULL,
 detalle_tipo_envio VARCHAR(500) DEFAULT NULL,
 estado INT NOT NULL DEFAULT 1,
 orden INT DEFAULT 0,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_tipo_envio),
 UNIQUE KEY uq_email_tipo_envio_codigo (codigo)
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE ra_email_estado_catalogo (
 id_email_estado_catalogo INT UNSIGNED NOT NULL AUTO_INCREMENT,
 codigo VARCHAR(50) NOT NULL,
 descripcion_estado VARCHAR(150) NOT NULL,
 detalle_estado VARCHAR(500) DEFAULT NULL,
 es_estado_final INT NOT NULL DEFAULT 0,
 estado INT NOT NULL DEFAULT 1,
 orden INT DEFAULT 0,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_estado_catalogo),
 UNIQUE KEY uq_email_estado_catalogo_codigo (codigo)
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE ra_email_proceso (
 id_email_proceso INT UNSIGNED NOT NULL AUTO_INCREMENT,
 codigo VARCHAR(80) NOT NULL,
 descripcion_proceso VARCHAR(150) NOT NULL,
 detalle_proceso VARCHAR(500) DEFAULT NULL,
 proveedor_envio_defecto VARCHAR(50) NOT NULL DEFAULT 'AZURE_ACS',
 tipo_envio_defecto VARCHAR(50) NOT NULL DEFAULT 'NORMAL',
 requiere_certificado INT NOT NULL DEFAULT 0,
 requiere_radicado INT NOT NULL DEFAULT 0,
 referencia_principal VARCHAR(50) DEFAULT NULL,
 entidad_negocio_sugerida VARCHAR(100) DEFAULT NULL,
 estado INT NOT NULL DEFAULT 1,
 orden INT DEFAULT 0,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_proceso),
 UNIQUE KEY uq_email_proceso_codigo (codigo),
 KEY idx_email_proceso_proveedor (proveedor_envio_defecto),
 KEY idx_email_proceso_tipo_envio (tipo_envio_defecto),
 CONSTRAINT fk_email_proceso_proveedor_codigo
  FOREIGN KEY (proveedor_envio_defecto)
  REFERENCES ra_email_proveedor (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT,
 CONSTRAINT fk_email_proceso_tipo_envio
  FOREIGN KEY (tipo_envio_defecto)
  REFERENCES ra_email_tipo_envio (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE ra_email_outbox (
 id_email_outbox INT UNSIGNED NOT NULL AUTO_INCREMENT,
 id_email_proceso INT UNSIGNED DEFAULT NULL,
 codigo_proceso VARCHAR(80) DEFAULT NULL,
 entidad_negocio VARCHAR(100) DEFAULT NULL,
 id_entidad_negocio VARCHAR(100) DEFAULT NULL,
 numero_radicado VARCHAR(80) DEFAULT NULL,
 referencia_funcional VARCHAR(150) DEFAULT NULL,
 message_id VARCHAR(80) NOT NULL,
 correlation_id VARCHAR(120) NOT NULL,
 idempotency_key VARCHAR(180) DEFAULT NULL,
 proveedor_envio VARCHAR(50) NOT NULL DEFAULT 'AZURE_ACS',
 tipo_envio VARCHAR(50) NOT NULL DEFAULT 'NORMAL',
 requiere_certificado INT NOT NULL DEFAULT 0,
 from_email VARCHAR(255) NOT NULL,
 from_name VARCHAR(255) DEFAULT NULL,
 to_emails TEXT NOT NULL,
 cc_emails TEXT DEFAULT NULL,
 bcc_emails TEXT DEFAULT NULL,
 subject VARCHAR(500) NOT NULL,
 html_body LONGTEXT DEFAULT NULL,
 text_body LONGTEXT DEFAULT NULL,
 estado_envio VARCHAR(50) NOT NULL DEFAULT 'EN_COLA',
 intento INT NOT NULL DEFAULT 0,
 provider_message_id VARCHAR(150) DEFAULT NULL,
 queued_at DATETIME DEFAULT NULL,
 last_attempt_at DATETIME DEFAULT NULL,
 sent_at DATETIME DEFAULT NULL,
 delivered_at DATETIME DEFAULT NULL,
 failed_at DATETIME DEFAULT NULL,
 error_code VARCHAR(120) DEFAULT NULL,
 error_message TEXT DEFAULT NULL,
 id_email_outbox_origen INT UNSIGNED DEFAULT NULL,
 message_id_origen VARCHAR(80) DEFAULT NULL,
 tipo_operacion VARCHAR(30) NOT NULL DEFAULT 'ENVIO',
 estado INT NOT NULL DEFAULT 1,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_outbox),
 UNIQUE KEY uq_email_outbox_message_id (message_id),
 KEY idx_email_outbox_correlation_id (correlation_id),
 KEY idx_email_outbox_numero_radicado (numero_radicado),
 KEY idx_email_outbox_entidad (entidad_negocio, id_entidad_negocio),
 KEY idx_email_outbox_referencia_funcional (referencia_funcional),
 KEY idx_email_outbox_codigo_proceso (codigo_proceso),
 KEY idx_email_outbox_estado_envio (estado_envio),
 KEY idx_email_outbox_idempotency_key (idempotency_key),
 KEY idx_email_outbox_proceso (id_email_proceso),
 KEY idx_email_outbox_origen (id_email_outbox_origen),
 KEY idx_email_outbox_message_origen (message_id_origen),
 KEY idx_email_outbox_tipo_operacion (tipo_operacion),
 CONSTRAINT fk_email_outbox_proceso
  FOREIGN KEY (id_email_proceso)
  REFERENCES ra_email_proceso (id_email_proceso),
 CONSTRAINT fk_email_outbox_origen
  FOREIGN KEY (id_email_outbox_origen)
  REFERENCES ra_email_outbox (id_email_outbox),
 CONSTRAINT fk_email_outbox_proveedor
  FOREIGN KEY (proveedor_envio)
  REFERENCES ra_email_proveedor (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT,
 CONSTRAINT fk_email_outbox_tipo_envio
  FOREIGN KEY (tipo_envio)
  REFERENCES ra_email_tipo_envio (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE ra_email_idempotencia (
 id_email_idempotencia INT UNSIGNED NOT NULL AUTO_INCREMENT,
 id_email_outbox INT UNSIGNED DEFAULT NULL,
 idempotency_key VARCHAR(180) NOT NULL,
 message_id VARCHAR(80) NOT NULL,
 correlation_id VARCHAR(120) NOT NULL,
 codigo_proceso VARCHAR(80) DEFAULT NULL,
 entidad_negocio VARCHAR(100) DEFAULT NULL,
 id_entidad_negocio VARCHAR(100) DEFAULT NULL,
 numero_radicado VARCHAR(80) DEFAULT NULL,
 referencia_funcional VARCHAR(150) DEFAULT NULL,
 estado INT NOT NULL DEFAULT 1,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_idempotencia),
 UNIQUE KEY uq_email_idempotencia_key (idempotency_key),
 KEY idx_email_idempotencia_outbox (id_email_outbox),
 KEY idx_email_idempotencia_message_id (message_id),
 KEY idx_email_idempotencia_correlation_id (correlation_id),
 KEY idx_email_idempotencia_numero_radicado (numero_radicado),
 KEY idx_email_idempotencia_entidad (entidad_negocio, id_entidad_negocio),
 CONSTRAINT fk_email_idempotencia_outbox
  FOREIGN KEY (id_email_outbox)
  REFERENCES ra_email_outbox (id_email_outbox)
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE ra_email_estado (
 id_email_estado INT UNSIGNED NOT NULL AUTO_INCREMENT,
 id_email_outbox INT UNSIGNED DEFAULT NULL,
 message_id VARCHAR(80) NOT NULL,
 correlation_id VARCHAR(120) NOT NULL,
 codigo_proceso VARCHAR(80) DEFAULT NULL,
 entidad_negocio VARCHAR(100) DEFAULT NULL,
 id_entidad_negocio VARCHAR(100) DEFAULT NULL,
 numero_radicado VARCHAR(80) DEFAULT NULL,
 referencia_funcional VARCHAR(150) DEFAULT NULL,
 estado_envio VARCHAR(50) NOT NULL,
 proveedor_envio VARCHAR(50) DEFAULT NULL,
 tipo_envio VARCHAR(50) DEFAULT NULL,
 provider_message_id VARCHAR(150) DEFAULT NULL,
 intento INT DEFAULT NULL,
 error_code VARCHAR(120) DEFAULT NULL,
 error_message TEXT DEFAULT NULL,
 observacion VARCHAR(500) DEFAULT NULL,
 estado INT NOT NULL DEFAULT 1,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_estado),
 KEY idx_email_estado_outbox (id_email_outbox),
 KEY idx_email_estado_message_id (message_id),
 KEY idx_email_estado_correlation_id (correlation_id),
 KEY idx_email_estado_numero_radicado (numero_radicado),
 KEY idx_email_estado_entidad (entidad_negocio, id_entidad_negocio),
 KEY idx_email_estado_referencia_funcional (referencia_funcional),
 KEY idx_email_estado_estado_envio (estado_envio),
 CONSTRAINT fk_email_estado_outbox
  FOREIGN KEY (id_email_outbox)
  REFERENCES ra_email_outbox (id_email_outbox),
 CONSTRAINT fk_email_estado_proveedor
  FOREIGN KEY (proveedor_envio)
  REFERENCES ra_email_proveedor (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT,
 CONSTRAINT fk_email_estado_tipo_envio
  FOREIGN KEY (tipo_envio)
  REFERENCES ra_email_tipo_envio (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE ra_email_dlq (
 id_email_dlq INT UNSIGNED NOT NULL AUTO_INCREMENT,
 id_email_outbox INT UNSIGNED DEFAULT NULL,
 message_id VARCHAR(80) NOT NULL,
 correlation_id VARCHAR(120) NOT NULL,
 codigo_proceso VARCHAR(80) DEFAULT NULL,
 entidad_negocio VARCHAR(100) DEFAULT NULL,
 id_entidad_negocio VARCHAR(100) DEFAULT NULL,
 numero_radicado VARCHAR(80) DEFAULT NULL,
 referencia_funcional VARCHAR(150) DEFAULT NULL,
 proveedor_envio VARCHAR(50) DEFAULT NULL,
 tipo_envio VARCHAR(50) DEFAULT NULL,
 payload LONGTEXT NOT NULL,
 intento INT NOT NULL DEFAULT 0,
 error_code VARCHAR(120) DEFAULT NULL,
 error_message TEXT DEFAULT NULL,
 fallido_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 reprocesado INT NOT NULL DEFAULT 0,
 reprocesado_at DATETIME DEFAULT NULL,
 reprocesado_by VARCHAR(50) DEFAULT NULL,
 estado INT NOT NULL DEFAULT 1,
 created_at DATETIME DEFAULT NULL,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_dlq),
 KEY idx_email_dlq_outbox (id_email_outbox),
 KEY idx_email_dlq_message_id (message_id),
 KEY idx_email_dlq_correlation_id (correlation_id),
 KEY idx_email_dlq_numero_radicado (numero_radicado),
 KEY idx_email_dlq_entidad (entidad_negocio, id_entidad_negocio),
 KEY idx_email_dlq_reprocesado (reprocesado),
 CONSTRAINT fk_email_dlq_outbox
  FOREIGN KEY (id_email_outbox)
  REFERENCES ra_email_outbox (id_email_outbox),
 CONSTRAINT fk_email_dlq_proveedor
  FOREIGN KEY (proveedor_envio)
  REFERENCES ra_email_proveedor (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT,
 CONSTRAINT fk_email_dlq_tipo_envio
  FOREIGN KEY (tipo_envio)
  REFERENCES ra_email_tipo_envio (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE ra_email_evidencia_certificada (
 id_email_evidencia_certificada INT UNSIGNED NOT NULL AUTO_INCREMENT,
 id_email_outbox INT UNSIGNED DEFAULT NULL,
 message_id VARCHAR(80) NOT NULL,
 correlation_id VARCHAR(120) NOT NULL,
 codigo_proceso VARCHAR(80) DEFAULT NULL,
 entidad_negocio VARCHAR(100) DEFAULT NULL,
 id_entidad_negocio VARCHAR(100) DEFAULT NULL,
 numero_radicado VARCHAR(80) DEFAULT NULL,
 referencia_funcional VARCHAR(150) DEFAULT NULL,
 certimail_message_id VARCHAR(150) DEFAULT NULL,
 destinatario_original VARCHAR(255) NOT NULL,
 destinatario_certificado VARCHAR(300) NOT NULL,
 ruta_acuse_pdf VARCHAR(500) DEFAULT NULL,
 ruta_cadena_custodia_xml VARCHAR(500) DEFAULT NULL,
 hash_acuse_pdf VARCHAR(128) DEFAULT NULL,
 hash_cadena_custodia_xml VARCHAR(128) DEFAULT NULL,
 fecha_envio DATETIME DEFAULT NULL,
 fecha_entrega DATETIME DEFAULT NULL,
 fecha_apertura DATETIME DEFAULT NULL,
 fecha_estampado_legal DATETIME DEFAULT NULL,
 estado_traza_smtp VARCHAR(120) DEFAULT NULL,
 estado_evidencia VARCHAR(50) NOT NULL DEFAULT 'PENDIENTE',
 observacion VARCHAR(500) DEFAULT NULL,
 estado INT NOT NULL DEFAULT 1,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_evidencia_certificada),
 KEY idx_email_evidencia_outbox (id_email_outbox),
 KEY idx_email_evidencia_message_id (message_id),
 KEY idx_email_evidencia_correlation_id (correlation_id),
 KEY idx_email_evidencia_numero_radicado (numero_radicado),
 KEY idx_email_evidencia_entidad (entidad_negocio, id_entidad_negocio),
 KEY idx_email_evidencia_certimail (certimail_message_id),
 KEY idx_email_evidencia_estado (estado_evidencia),
 CONSTRAINT fk_email_evidencia_outbox
  FOREIGN KEY (id_email_outbox)
  REFERENCES ra_email_outbox (id_email_outbox)
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE ra_email_webhook_evento (
 id_email_webhook_evento INT UNSIGNED NOT NULL AUTO_INCREMENT,
 proveedor_envio VARCHAR(50) NOT NULL,
 event_id VARCHAR(150) NOT NULL,
 event_type VARCHAR(150) DEFAULT NULL,
 message_id VARCHAR(80) DEFAULT NULL,
 correlation_id VARCHAR(120) DEFAULT NULL,
 provider_message_id VARCHAR(150) DEFAULT NULL,
 certimail_message_id VARCHAR(150) DEFAULT NULL,
 estado_externo VARCHAR(100) DEFAULT NULL,
 estado_interno VARCHAR(50) DEFAULT NULL,
 payload LONGTEXT DEFAULT NULL,
 procesado INT NOT NULL DEFAULT 0,
 procesado_at DATETIME DEFAULT NULL,
 error_code VARCHAR(120) DEFAULT NULL,
 error_message TEXT DEFAULT NULL,
 estado INT NOT NULL DEFAULT 1,
 created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at DATETIME DEFAULT NULL,
 created_by VARCHAR(50) DEFAULT NULL,
 PRIMARY KEY (id_email_webhook_evento),
 UNIQUE KEY uq_email_webhook_evento_provider_event (proveedor_envio, event_id),
 KEY idx_email_webhook_message_id (message_id),
 KEY idx_email_webhook_correlation_id (correlation_id),
 KEY idx_email_webhook_provider_message (provider_message_id),
 KEY idx_email_webhook_certimail (certimail_message_id),
 KEY idx_email_webhook_estado_interno (estado_interno),
 CONSTRAINT fk_email_webhook_proveedor
  FOREIGN KEY (proveedor_envio)
  REFERENCES ra_email_proveedor (codigo)
  ON UPDATE CASCADE
  ON DELETE RESTRICT
)
ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- Configuracion de remitentes por empresa (MySQL).
-- Ejecutar en la base que contiene empresa_gestion_documental.
-- Requiere tabla padre InnoDB con ID_EMPRESA INT UNSIGNED e indexado.
-- Este DDL no modifica ni renombra columnas de una tabla existente.
CREATE TABLE IF NOT EXISTS ra_email_configuracion_empresa (
    id_email_configuracion_empresa INT UNSIGNED NOT NULL AUTO_INCREMENT,
    id_empresa INT UNSIGNED NOT NULL,
    from_email VARCHAR(255) NOT NULL,
    nombre_remitente VARCHAR(150) DEFAULT NULL,
    estado INT NOT NULL DEFAULT 1,
    fecha_creacion TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    fecha_actualizacion DATETIME DEFAULT NULL,
    creado_por VARCHAR(50) DEFAULT NULL,

    PRIMARY KEY (id_email_configuracion_empresa),
    UNIQUE KEY uq_email_config_empresa_email (id_empresa, from_email),
    CONSTRAINT fk_email_config_empresa
        FOREIGN KEY (id_empresa)
        REFERENCES empresa_gestion_documental (ID_EMPRESA)
        ON UPDATE CASCADE
        ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- Registro aplicado en la base de pruebas. Requiere ID_EMPRESA = 2 existente.
-- Ejecutar este INSERT solamente si el remitente aun no esta registrado.
INSERT INTO ra_email_configuracion_empresa (
    id_empresa,
    from_email,
    nombre_remitente,
    estado,
    creado_por
) VALUES (
    2,
    'notificaciones@empresa.com',
    'Notificaciones de la empresa',
    1,
    'admin'
);
