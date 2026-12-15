-- SCRUM-509: incremental administrativo de procesamiento de almacenamiento.
-- Ejecutar COMPLETO en conexion dedicada, sin trabajo pendiente ni escritores concurrentes.
-- Cliente con parada al PRIMER error; no usar --force. Ante error DML: ROLLBACK.
-- Configurar una copia por ambiente y conservar su SHA256. No asigna usuarios ni menus.
SET @admon_base_esperada := 'REEMPLAZAR_BASE';
SET @admon_actor_id := NULL;
SET @admon_fecha := UTC_TIMESTAMP();
SET @admon_perfil_codigo := 'REEMPLAZAR_PERFIL';
SET @admon_confirmar_concesiones := 0;
SET @admon_conceder_consultar := 0;
SET @admon_conceder_configurar := 0;
SET @admon_conceder_operar := 0;

START TRANSACTION;
SET @admon_ok := IF(
  (BINARY DATABASE()=BINARY @admon_base_esperada AND @admon_base_esperada<>'REEMPLAZAR_BASE')
  AND ((SELECT COUNT(*) FROM remit_dest_interno WHERE id_Remit_Dest_Int=@admon_actor_id AND Estado_Usuario=1)=1)
  AND ((SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND ENGINE='InnoDB' AND TABLE_NAME IN ('remit_dest_interno','adm_permiso','adm_perfil','adm_perfil_permiso'))=4)
  AND (@admon_confirmar_concesiones=1 AND @admon_perfil_codigo<>'REEMPLAZAR_PERFIL' AND CHAR_LENGTH(@admon_perfil_codigo) BETWEEN 1 AND 80)
  AND (@admon_conceder_consultar IN (0,1) AND @admon_conceder_configurar IN (0,1) AND @admon_conceder_operar IN (0,1) AND (@admon_conceder_consultar+@admon_conceder_configurar+@admon_conceder_operar)>0)
  AND ((SELECT COUNT(*) FROM adm_perfil WHERE codigo=@admon_perfil_codigo)=1 AND (SELECT COUNT(*) FROM adm_perfil WHERE BINARY codigo=BINARY @admon_perfil_codigo AND activo=1)=1)
  AND ((SELECT COUNT(*) FROM adm_permiso WHERE codigo='ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR')=1 AND (SELECT COUNT(*) FROM adm_permiso WHERE BINARY codigo=BINARY 'ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR' AND BINARY nombre=BINARY 'Consultar procesamiento documental de almacenamiento' AND BINARY descripcion=BINARY 'Consultar politica, intenciones y operaciones administrativas de procesamiento de almacenamiento.' AND BINARY modulo=BINARY 'PROCESAMIENTO_DOCUMENTAL' AND activo=1)=1)
  AND ((SELECT COUNT(*) FROM adm_permiso WHERE codigo='ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR')=1 AND (SELECT COUNT(*) FROM adm_permiso WHERE BINARY codigo=BINARY 'ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR' AND BINARY nombre=BINARY 'Configurar politica de procesamiento de almacenamiento' AND BINARY descripcion=BINARY 'Actualizar politica y limites de procesamiento de almacenamiento con revision y auditoria.' AND BINARY modulo=BINARY 'PROCESAMIENTO_DOCUMENTAL' AND activo=1)=1)
  AND ((SELECT COUNT(*) FROM adm_permiso WHERE codigo='ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR')=1 AND (SELECT COUNT(*) FROM adm_permiso WHERE BINARY codigo=BINARY 'ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR' AND BINARY nombre=BINARY 'Operar procesamiento documental de almacenamiento' AND BINARY descripcion=BINARY 'Pausar, reintentar, iniciar backfill y reanudar operaciones durables de procesamiento de almacenamiento.' AND BINARY modulo=BINARY 'PROCESAMIENTO_DOCUMENTAL' AND activo=1)=1)
  AND (NOT EXISTS(SELECT 1 FROM adm_perfil_permiso pp JOIN adm_perfil p ON p.id_perfil=pp.id_perfil JOIN adm_permiso pe ON pe.id_permiso=pp.id_permiso WHERE BINARY p.codigo=BINARY @admon_perfil_codigo AND ((@admon_conceder_consultar=1 AND BINARY pe.codigo=BINARY 'ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR') OR (@admon_conceder_configurar=1 AND BINARY pe.codigo=BINARY 'ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR') OR (@admon_conceder_operar=1 AND BINARY pe.codigo=BINARY 'ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR')) AND pp.activo<>1)),1,0);
SELECT DATABASE() AS base_actual,@admon_base_esperada AS base_esperada,@admon_ok AS precondiciones_ok;
SET @admon_control_sql := IF(@admon_ok=1,'SELECT 1 AS control_ok','SELECT * FROM information_schema.SCRUM509_PRECONDICION_INCUMPLIDA');
PREPARE admon_control FROM @admon_control_sql;
EXECUTE admon_control;
DEALLOCATE PREPARE admon_control;

-- Concede solo capacidades seleccionadas; no modifica adm_usuario_perfil ni crea perfiles.
INSERT INTO adm_perfil_permiso(id_perfil,id_permiso,activo,asignado_en,asignado_por)
SELECT p.id_perfil,pe.id_permiso,1,@admon_fecha,@admon_actor_id FROM adm_perfil p CROSS JOIN adm_permiso pe
WHERE @admon_ok=1 AND @admon_confirmar_concesiones=1 AND BINARY p.codigo=BINARY @admon_perfil_codigo AND pe.activo=1
AND ((@admon_conceder_consultar=1 AND BINARY pe.codigo=BINARY 'ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR') OR (@admon_conceder_configurar=1 AND BINARY pe.codigo=BINARY 'ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR') OR (@admon_conceder_operar=1 AND BINARY pe.codigo=BINARY 'ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR'))
AND NOT EXISTS(SELECT 1 FROM adm_perfil_permiso pp WHERE pp.id_perfil=p.id_perfil AND pp.id_permiso=pe.id_permiso);
SELECT ROW_COUNT() AS concesiones_insertadas;
SELECT p.codigo AS perfil,pe.codigo AS permiso,pe.modulo,pp.activo,pp.asignado_en,pp.asignado_por FROM adm_perfil p JOIN adm_perfil_permiso pp ON pp.id_perfil=p.id_perfil JOIN adm_permiso pe ON pe.id_permiso=pp.id_permiso WHERE BINARY p.codigo=BINARY @admon_perfil_codigo AND pe.codigo IN ('ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR','ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR','ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR') ORDER BY pe.codigo;
SELECT @admon_ok AS precondiciones_ok;
COMMIT;
