-- SCRUM-503. Verifica todos los campos nuevos de firma e historial.
-- Ejecutar en cada base seleccionada (DA y WF). Solo consulta metadatos.
-- Antes del cambio: comprobar si existen columnas para evitar repetir ALTER.
-- Despues: DA debe mostrar 8 campos (3 firma + 5 historial); WF, 1 historial.
-- Si DA y WF comparten base, se mostraran los 9 campos.
-- Todos deben indicar INT, IS_NULLABLE=NO y COLUMN_DEFAULT=0.
SELECT TABLE_SCHEMA, TABLE_NAME, COLUMN_NAME, COLUMN_TYPE,
       IS_NULLABLE, COLUMN_DEFAULT
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
  AND ((TABLE_NAME = 'perfilar_usuario_radicador'
        AND COLUMN_NAME = 'FIRMA_DIGITAL_DOCUMENTO_RA')
       OR (TABLE_NAME = 'remit_dest_interno_perfil_produccion'
           AND COLUMN_NAME IN ('FIRMA_DIGITAL_DOCUMENTO_MIG',
                               'FIRMA_DIGITAL_DOCUMENTO_COR',
                               'UTIL_VER_RA_CONSULTA_VERSION_DOCUMENTO',
                               'UTIL_VER_COR_CONSULTA_VERSION_DOCUMENTO',
                               'UTIL_VER_PR_CONSULTA_VERSION_DOCUMENTO',
                               'UTIL_VER_DA_CONSULTA_VERSION_DOCUMENTO',
                               'UTIL_VER_MIG_CONSULTA_VERSION_DOCUMENTO'))
       OR (TABLE_NAME = 'permisos_usuario_workflow'
           AND COLUMN_NAME = 'UTIL_VER_WF_CONSULTA_VERSION_DOCUMENTO'))
ORDER BY TABLE_NAME, COLUMN_NAME;
