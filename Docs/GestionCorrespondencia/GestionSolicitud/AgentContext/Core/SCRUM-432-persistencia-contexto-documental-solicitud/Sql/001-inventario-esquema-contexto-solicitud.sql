-- SCRUM-432: inventario previo a la aplicacion manual por el usuario.
-- SOLO LECTURA. Ejecutar con la base de datos de negocio seleccionada.
-- No crea ni modifica tablas/datos. No selecciona una base por nombre fijo.
-- Guardar los resultados para decidir instalacion nueva o migracion aditiva.

SELECT
    DATABASE() AS base_seleccionada,
    VERSION() AS version_servidor,
    CASE
        WHEN DATABASE() IS NULL THEN 'SELECCIONAR_BASE_ANTES_DE_CONTINUAR'
        WHEN EXISTS (
            SELECT 1
            FROM information_schema.TABLES
            WHERE TABLE_SCHEMA = DATABASE()
              AND TABLE_NAME IN (
                  'ra_contex_solic_context_index',
                  'ra_contex_solic_document_index',
                  'ra_contex_solic_document_fragment',
                  'ra_contex_solic_document_event',
                  'ra_contex_solic_checkpoint'
              )
        ) THEN 'EXISTEN_OBJETOS_REVISAR_MIGRACION_NO_APLICAR_002'
        ELSE 'NO_EXISTEN_LAS_CINCO_TABLAS_CANDIDATA_INSTALACION_002'
    END AS decision_previa;

-- Siempre lista los cinco nombres. Un objeto existente, incluso una vista,
-- requiere revision; su existencia no certifica compatibilidad de estructura.
SELECT
    esperada.nombre AS objeto_esperado,
    existente.TABLE_TYPE AS tipo_existente,
    existente.ENGINE AS motor_existente,
    existente.TABLE_COLLATION AS collation_existente,
    CASE
        WHEN DATABASE() IS NULL THEN 'BASE_NO_SELECCIONADA'
        WHEN existente.TABLE_NAME IS NULL THEN 'AUSENTE'
        ELSE 'EXISTE_REVISAR_ESTRUCTURA'
    END AS estado
FROM (
    SELECT 'ra_contex_solic_context_index' AS nombre
    UNION ALL SELECT 'ra_contex_solic_document_index'
    UNION ALL SELECT 'ra_contex_solic_document_fragment'
    UNION ALL SELECT 'ra_contex_solic_document_event'
    UNION ALL SELECT 'ra_contex_solic_checkpoint'
) AS esperada
LEFT JOIN information_schema.TABLES AS existente
    ON existente.TABLE_SCHEMA = DATABASE()
   AND existente.TABLE_NAME = esperada.nombre
ORDER BY esperada.nombre;

SELECT
    TABLE_NAME AS tabla,
    ORDINAL_POSITION AS posicion,
    COLUMN_NAME AS columna,
    COLUMN_TYPE AS tipo,
    IS_NULLABLE AS permite_null,
    COLUMN_DEFAULT AS valor_predeterminado,
    EXTRA AS extra,
    CHARACTER_SET_NAME AS charset_columna,
    COLLATION_NAME AS collation_columna
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
  AND TABLE_NAME IN (
      'ra_contex_solic_context_index',
      'ra_contex_solic_document_index',
      'ra_contex_solic_document_fragment',
      'ra_contex_solic_document_event',
      'ra_contex_solic_checkpoint'
  )
ORDER BY TABLE_NAME, ORDINAL_POSITION;

SELECT
    TABLE_NAME AS tabla,
    INDEX_NAME AS indice,
    NON_UNIQUE AS admite_duplicados,
    SEQ_IN_INDEX AS posicion,
    COLUMN_NAME AS columna,
    SUB_PART AS longitud_prefijo,
    INDEX_TYPE AS tipo_indice
FROM information_schema.STATISTICS
WHERE TABLE_SCHEMA = DATABASE()
  AND TABLE_NAME IN (
      'ra_contex_solic_context_index',
      'ra_contex_solic_document_index',
      'ra_contex_solic_document_fragment',
      'ra_contex_solic_document_event',
      'ra_contex_solic_checkpoint'
  )
ORDER BY TABLE_NAME, INDEX_NAME, SEQ_IN_INDEX;

SELECT
    TABLE_NAME AS tabla,
    CONSTRAINT_NAME AS restriccion,
    COLUMN_NAME AS columna,
    REFERENCED_TABLE_NAME AS tabla_referenciada,
    REFERENCED_COLUMN_NAME AS columna_referenciada
FROM information_schema.KEY_COLUMN_USAGE
WHERE TABLE_SCHEMA = DATABASE()
  AND REFERENCED_TABLE_NAME IS NOT NULL
  AND TABLE_NAME IN (
      'ra_contex_solic_context_index',
      'ra_contex_solic_document_index',
      'ra_contex_solic_document_fragment',
      'ra_contex_solic_document_event',
      'ra_contex_solic_checkpoint'
  )
ORDER BY TABLE_NAME, CONSTRAINT_NAME, ORDINAL_POSITION;

-- Estas sentencias se ENTREGAN como texto; no se ejecutan automaticamente.
-- Si existen objetos, ejecutar las correspondientes y compartir su resultado
-- para preparar una migracion concreta sin suponer columnas ni borrar datos.
SELECT CONCAT(
    'SHOW CREATE ',
    CASE WHEN TABLE_TYPE = 'VIEW' THEN 'VIEW' ELSE 'TABLE' END,
    ' `', REPLACE(TABLE_SCHEMA, '`', '``'),
    '`.`', REPLACE(TABLE_NAME, '`', '``'), '`;'
) AS sentencia_para_obtener_estructura
FROM information_schema.TABLES
WHERE TABLE_SCHEMA = DATABASE()
  AND TABLE_NAME IN (
      'ra_contex_solic_context_index',
      'ra_contex_solic_document_index',
      'ra_contex_solic_document_fragment',
      'ra_contex_solic_document_event',
      'ra_contex_solic_checkpoint'
  )
ORDER BY TABLE_NAME;
