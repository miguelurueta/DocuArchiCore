-- SCRUM-500: inspeccion de metadatos, solo SELECT.
-- Ejecutar por separado en cada esquema documental/workflow autorizado.
-- No lee documentos, usuarios, credenciales ni contenido de tablas de negocio.
-- Los gabinetes se descubren por sus columnas; comprobar despues su allowlist system1.

SELECT TABLE_NAME, ENGINE
FROM information_schema.TABLES
WHERE TABLE_SCHEMA = DATABASE()
  AND LOWER(TABLE_NAME) IN (
    'permisos_usuario_workflow', 'perfilar_usuario_radicador',
    'remit_dest_interno_perfil_produccion', 'ra_dig_config_digitalizacion',
    'ra_dig_tipos_docum_lista_chequeo', 'tipo_doc_series',
    'registro_producion_documental', 'ra_cert_indice_expediente',
    'expediente_archivo', 'ra_cert_registro_certificado_archivo',
    'system1', 'ra_pro_config_producion_documental'
  )
ORDER BY TABLE_NAME;

SELECT TABLE_NAME, COLUMN_NAME, ORDINAL_POSITION, COLUMN_TYPE,
       IS_NULLABLE, COLUMN_DEFAULT, COLUMN_KEY, EXTRA
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
  AND LOWER(TABLE_NAME) IN (
    'permisos_usuario_workflow', 'perfilar_usuario_radicador',
    'remit_dest_interno_perfil_produccion', 'ra_dig_config_digitalizacion',
    'ra_dig_tipos_docum_lista_chequeo', 'tipo_doc_series',
    'registro_producion_documental', 'ra_cert_indice_expediente',
    'expediente_archivo', 'ra_cert_registro_certificado_archivo',
    'system1', 'ra_pro_config_producion_documental'
  )
ORDER BY TABLE_NAME, ORDINAL_POSITION;

SELECT TABLE_NAME, INDEX_NAME, NON_UNIQUE, SEQ_IN_INDEX, COLUMN_NAME, SUB_PART
FROM information_schema.STATISTICS
WHERE TABLE_SCHEMA = DATABASE()
  AND LOWER(TABLE_NAME) IN (
    'permisos_usuario_workflow', 'perfilar_usuario_radicador',
    'remit_dest_interno_perfil_produccion', 'ra_dig_config_digitalizacion',
    'ra_dig_tipos_docum_lista_chequeo', 'tipo_doc_series',
    'registro_producion_documental', 'ra_cert_indice_expediente',
    'expediente_archivo', 'ra_cert_registro_certificado_archivo'
  )
ORDER BY TABLE_NAME, INDEX_NAME, SEQ_IN_INDEX;

SELECT TABLE_NAME, CONSTRAINT_NAME, COLUMN_NAME,
       REFERENCED_TABLE_NAME, REFERENCED_COLUMN_NAME, ORDINAL_POSITION
FROM information_schema.KEY_COLUMN_USAGE
WHERE TABLE_SCHEMA = DATABASE()
  AND LOWER(TABLE_NAME) IN (
    'ra_dig_config_digitalizacion', 'ra_dig_tipos_docum_lista_chequeo',
    'tipo_doc_series', 'registro_producion_documental',
    'ra_cert_indice_expediente', 'expediente_archivo'
  )
ORDER BY TABLE_NAME, CONSTRAINT_NAME, ORDINAL_POSITION;

SELECT TABLE_NAME, COLUMN_NAME, COLUMN_TYPE, IS_NULLABLE, COLUMN_DEFAULT
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
  AND UPPER(COLUMN_NAME) IN ('ESTADO_FIRMA_DIGITAL', 'ID_TIPODOCUMENTO')
ORDER BY TABLE_NAME, COLUMN_NAME;
