-- SCRUM-293 - Permisos operativos para indexacion de contexto historico.
-- Motor objetivo: MySQL/MariaDB.
-- Tabla integrada al flujo existente de permisos:
--   remit_dest_interno_perfil_produccion.<columna 0/1>
--     -> GestionDocumentalClaimsBuilder
--     -> Claim type "perm"
--     -> JWT
--     -> RespuestaHistoricalContextIndexacionController
--
-- Claims esperados:
--   UTIL_GCOR_CTX_HIST_INDEX_ESTADO    -> gcor.ctxhist.index.estado
--   UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR -> gcor.ctxhist.index.reindexar
--   UTIL_GCOR_CTX_HIST_INDEX_OPERAR    -> gcor.ctxhist.index.operar

ALTER TABLE remit_dest_interno_perfil_produccion
    ADD COLUMN UTIL_GCOR_CTX_HIST_INDEX_ESTADO INT(10) NOT NULL DEFAULT 0
        COMMENT 'Permite consultar estado operativo de indexacion de contexto historico';

ALTER TABLE remit_dest_interno_perfil_produccion
    ADD COLUMN UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR INT(10) NOT NULL DEFAULT 0
        COMMENT 'Permite reindexacion puntual de contexto historico por respuesta';

ALTER TABLE remit_dest_interno_perfil_produccion
    ADD COLUMN UTIL_GCOR_CTX_HIST_INDEX_OPERAR INT(10) NOT NULL DEFAULT 0
        COMMENT 'Permite backfill, reconciliacion y reintento de fallidos de contexto historico';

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
-- UPDATE remit_dest_interno_perfil_produccion
-- SET UTIL_GCOR_CTX_HIST_INDEX_OPERAR = 1
-- WHERE id_perfil_produccion = <ID_PERFIL_E2E>;
