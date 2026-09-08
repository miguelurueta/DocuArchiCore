-- SCRUM-296 - Permisos operativos para indexacion de contexto historico.
-- Motor objetivo: MySQL/MariaDB.
-- Tabla integrada al flujo existente de permisos:
--   remit_dest_interno_perfil_produccion.<columna 0/1>
--     -> RemitDestInternoPerfilProduccion
--     -> GestionDocumentalClaimsBuilder
--     -> Claim type "perm"
--     -> JWT nuevo emitido por login
--     -> RespuestaHistoricalContextIndexacionController
--
-- Mapa final:
--   UTIL_GCOR_CTX_HIST_INDEX_ESTADO    -> perm=gcor.ctxhist.index.estado
--   UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR -> perm=gcor.ctxhist.index.reindexar
--   UTIL_GCOR_CTX_HIST_INDEX_OPERAR    -> perm=gcor.ctxhist.index.operar

DELIMITER $$

DROP PROCEDURE IF EXISTS add_ctx_hist_index_permission_columns $$

CREATE PROCEDURE add_ctx_hist_index_permission_columns()
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE()
          AND TABLE_NAME = 'remit_dest_interno_perfil_produccion'
          AND COLUMN_NAME = 'UTIL_GCOR_CTX_HIST_INDEX_ESTADO'
    ) THEN
        ALTER TABLE remit_dest_interno_perfil_produccion
            ADD COLUMN UTIL_GCOR_CTX_HIST_INDEX_ESTADO INT(10) NOT NULL DEFAULT 0
                COMMENT 'Permite consultar estado operativo de indexacion de contexto historico';
    END IF;

    IF NOT EXISTS (
        SELECT 1
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE()
          AND TABLE_NAME = 'remit_dest_interno_perfil_produccion'
          AND COLUMN_NAME = 'UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR'
    ) THEN
        ALTER TABLE remit_dest_interno_perfil_produccion
            ADD COLUMN UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR INT(10) NOT NULL DEFAULT 0
                COMMENT 'Permite reindexacion puntual de contexto historico por respuesta';
    END IF;

    IF NOT EXISTS (
        SELECT 1
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE()
          AND TABLE_NAME = 'remit_dest_interno_perfil_produccion'
          AND COLUMN_NAME = 'UTIL_GCOR_CTX_HIST_INDEX_OPERAR'
    ) THEN
        ALTER TABLE remit_dest_interno_perfil_produccion
            ADD COLUMN UTIL_GCOR_CTX_HIST_INDEX_OPERAR INT(10) NOT NULL DEFAULT 0
                COMMENT 'Permite backfill, reconciliacion, reintento de fallidos y extraccion documental de contexto historico';
    END IF;
END $$

CALL add_ctx_hist_index_permission_columns() $$

DROP PROCEDURE IF EXISTS add_ctx_hist_index_permission_columns $$

DELIMITER ;

-- Validacion posterior esperada:
SELECT
    COLUMN_NAME,
    COLUMN_TYPE,
    IS_NULLABLE,
    COLUMN_DEFAULT,
    COLUMN_COMMENT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
  AND TABLE_NAME = 'remit_dest_interno_perfil_produccion'
  AND COLUMN_NAME IN (
      'UTIL_GCOR_CTX_HIST_INDEX_ESTADO',
      'UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR',
      'UTIL_GCOR_CTX_HIST_INDEX_OPERAR'
  )
ORDER BY FIELD(
    COLUMN_NAME,
    'UTIL_GCOR_CTX_HIST_INDEX_ESTADO',
    'UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR',
    'UTIL_GCOR_CTX_HIST_INDEX_OPERAR'
);

-- Habilitacion E2E controlada, reemplazar el ID por el perfil del usuario tecnico de pruebas.
-- Despues de actualizar el perfil, cerrar sesion y hacer login nuevo para emitir el JWT con claim "perm".
-- UPDATE remit_dest_interno_perfil_produccion
-- SET UTIL_GCOR_CTX_HIST_INDEX_OPERAR = 1
-- WHERE id_perfil_produccion = <ID_PERFIL_E2E>;

-- Rollback manual, ejecutar solo si se confirma que ningun login/permiso depende de estas columnas:
-- ALTER TABLE remit_dest_interno_perfil_produccion
--     DROP COLUMN UTIL_GCOR_CTX_HIST_INDEX_ESTADO,
--     DROP COLUMN UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR,
--     DROP COLUMN UTIL_GCOR_CTX_HIST_INDEX_OPERAR;
