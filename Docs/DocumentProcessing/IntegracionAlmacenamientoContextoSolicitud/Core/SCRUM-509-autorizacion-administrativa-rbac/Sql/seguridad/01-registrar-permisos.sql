-- SCRUM-509: incremental administrativo de procesamiento de almacenamiento.
-- Ejecutar COMPLETO en conexion dedicada, sin trabajo pendiente ni escritores concurrentes.
-- Cliente con parada al PRIMER error; no usar --force. Ante error DML: ROLLBACK.
-- Configurar una copia por ambiente y conservar su SHA256. No asigna usuarios ni menus.
SET @admon_base_esperada := 'REEMPLAZAR_BASE';
SET @admon_actor_id := NULL;
SET @admon_fecha := UTC_TIMESTAMP();

START TRANSACTION;
SET @admon_ok := IF(
  (BINARY DATABASE()=BINARY @admon_base_esperada AND @admon_base_esperada<>'REEMPLAZAR_BASE')
  AND ((SELECT COUNT(*) FROM remit_dest_interno WHERE id_Remit_Dest_Int=@admon_actor_id AND Estado_Usuario=1)=1)
  AND ((SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND ENGINE='InnoDB' AND TABLE_NAME IN ('remit_dest_interno','adm_permiso'))=2)
  AND ((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_permiso' AND COLUMN_NAME='codigo' AND DATA_TYPE='varchar' AND CHARACTER_MAXIMUM_LENGTH>=120 AND IS_NULLABLE='NO')=1)
  AND (EXISTS(SELECT INDEX_NAME FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_permiso' GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)='codigo' AND MAX(NON_UNIQUE)=0))
  AND ((SELECT COUNT(*) FROM adm_permiso WHERE codigo='ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR')=0 OR ((SELECT COUNT(*) FROM adm_permiso WHERE codigo='ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR')=1 AND (SELECT COUNT(*) FROM adm_permiso WHERE BINARY codigo=BINARY 'ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR' AND BINARY nombre=BINARY 'Consultar procesamiento documental de almacenamiento' AND BINARY descripcion=BINARY 'Consultar politica, intenciones y operaciones administrativas de procesamiento de almacenamiento.' AND BINARY modulo=BINARY 'PROCESAMIENTO_DOCUMENTAL' AND activo=1)=1))
  AND ((SELECT COUNT(*) FROM adm_permiso WHERE codigo='ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR')=0 OR ((SELECT COUNT(*) FROM adm_permiso WHERE codigo='ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR')=1 AND (SELECT COUNT(*) FROM adm_permiso WHERE BINARY codigo=BINARY 'ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR' AND BINARY nombre=BINARY 'Configurar politica de procesamiento de almacenamiento' AND BINARY descripcion=BINARY 'Actualizar politica y limites de procesamiento de almacenamiento con revision y auditoria.' AND BINARY modulo=BINARY 'PROCESAMIENTO_DOCUMENTAL' AND activo=1)=1))
  AND ((SELECT COUNT(*) FROM adm_permiso WHERE codigo='ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR')=0 OR ((SELECT COUNT(*) FROM adm_permiso WHERE codigo='ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR')=1 AND (SELECT COUNT(*) FROM adm_permiso WHERE BINARY codigo=BINARY 'ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR' AND BINARY nombre=BINARY 'Operar procesamiento documental de almacenamiento' AND BINARY descripcion=BINARY 'Pausar, reintentar, iniciar backfill y reanudar operaciones durables de procesamiento de almacenamiento.' AND BINARY modulo=BINARY 'PROCESAMIENTO_DOCUMENTAL' AND activo=1)=1)),1,0);
SELECT DATABASE() AS base_actual,@admon_base_esperada AS base_esperada,@admon_ok AS precondiciones_ok;
SET @admon_control_sql := IF(@admon_ok=1,'SELECT 1 AS control_ok','SELECT * FROM information_schema.SCRUM509_PRECONDICION_INCUMPLIDA');
PREPARE admon_control FROM @admon_control_sql;
EXECUTE admon_control;
DEALLOCATE PREPARE admon_control;

INSERT INTO adm_permiso(codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT 'ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR','Consultar procesamiento documental de almacenamiento','Consultar politica, intenciones y operaciones administrativas de procesamiento de almacenamiento.','PROCESAMIENTO_DOCUMENTAL',1,@admon_fecha,@admon_actor_id FROM DUAL
WHERE @admon_ok=1 AND NOT EXISTS(SELECT 1 FROM adm_permiso WHERE codigo='ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR');
SELECT 'ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR' AS permiso,ROW_COUNT() AS filas_insertadas;

INSERT INTO adm_permiso(codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT 'ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR','Configurar politica de procesamiento de almacenamiento','Actualizar politica y limites de procesamiento de almacenamiento con revision y auditoria.','PROCESAMIENTO_DOCUMENTAL',1,@admon_fecha,@admon_actor_id FROM DUAL
WHERE @admon_ok=1 AND NOT EXISTS(SELECT 1 FROM adm_permiso WHERE codigo='ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR');
SELECT 'ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR' AS permiso,ROW_COUNT() AS filas_insertadas;

INSERT INTO adm_permiso(codigo,nombre,descripcion,modulo,activo,creado_en,creado_por)
SELECT 'ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR','Operar procesamiento documental de almacenamiento','Pausar, reintentar, iniciar backfill y reanudar operaciones durables de procesamiento de almacenamiento.','PROCESAMIENTO_DOCUMENTAL',1,@admon_fecha,@admon_actor_id FROM DUAL
WHERE @admon_ok=1 AND NOT EXISTS(SELECT 1 FROM adm_permiso WHERE codigo='ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR');
SELECT 'ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR' AS permiso,ROW_COUNT() AS filas_insertadas;

SELECT id_permiso,codigo,nombre,descripcion,modulo,activo,creado_en,creado_por,actualizado_en,actualizado_por FROM adm_permiso WHERE codigo IN ('ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR','ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR','ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR') ORDER BY codigo;
SELECT @admon_ok AS precondiciones_ok;
COMMIT;
